using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using Newtonsoft.Json;
using Playnite.SDK;
using WineBridgePlugin.Patchers;

namespace WineBridgePlugin.Utils
{
    public class UniversalLoggingPatcher
    {
        private static readonly ILogger Logger = LogManager.GetLogger();

        private static bool PatchLoggedMethods(Assembly assembly, string typeName)
        {
            var targetType = assembly.GetType(typeName);
            if (targetType == null)
            {
                Logger.Warn($"{typeName} type not found!");
                return false;
            }

            var methods = targetType.GetMethods(
                BindingFlags.Instance | BindingFlags.Static |
                BindingFlags.Public | BindingFlags.NonPublic |
                BindingFlags.DeclaredOnly);

            if (methods.Length == 0)
            {
                Logger.Warn($"No patchable methods found on {typeName}!");
                return false;
            }

            var prefix = new HarmonyMethod(
                AccessTools.Method(typeof(MethodLoggingPatches), "LogArguments"));
            var voidPostfix = new HarmonyMethod(
                AccessTools.Method(typeof(MethodLoggingPatches), "LogVoidResult"));
            var resultPostfix = new HarmonyMethod(
                AccessTools.Method(typeof(MethodLoggingPatches), "LogResult"));

            var patchedCount = 0;
            foreach (var method in methods)
            {
                try
                {
                    Logger.Debug($"Patching {method.DeclaringType?.FullName}.{method}!");
                    HarmonyPatcher.HarmonyInstance.Patch(method,
                        prefix: prefix,
                        postfix: method.ReturnType == typeof(void)
                            ? voidPostfix
                            : resultPostfix);
                    patchedCount++;
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, $"Failed to patch {method.DeclaringType?.FullName}.{method}!");
                }
            }

            Logger.Info($"Patched {patchedCount}/{methods.Length} methods on {typeName}.");
            return patchedCount == methods.Length;
        }

        internal static class MethodLoggingPatches
        {
            private static readonly ILogger Logger = LogManager.GetLogger();

            private static string MethodName(MethodBase method)
            {
                return $"{method.DeclaringType?.FullName}.{method}";
            }

            private static void LogArguments(MethodBase __originalMethod, object[] __args)
            {
                try
                {
                    var parameters = __originalMethod.GetParameters();
                    var arguments = parameters.Select((parameter, index) =>
                        $"{parameter.Name}={Format(__args[index])}");

                    Logger.Debug(
                        $"{MethodName(__originalMethod)} arguments: {string.Join(", ", arguments)}");
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, "Failed to log method arguments!");
                }
            }

            private static void LogVoidResult(MethodBase __originalMethod)
            {
                try
                {
                    Logger.Debug($"{MethodName(__originalMethod)} returned void");
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, "Failed to log method result!");
                }
            }

            private static void LogResult(MethodBase __originalMethod, object __result)
            {
                try
                {
                    if (__result is Task task)
                    {
                        Logger.Debug(
                            $"{MethodName(__originalMethod)} returned Task (status: {task.Status})");

                        if (task.IsCompleted)
                        {
                            LogCompletedTask(__originalMethod, task);
                        }
                        else
                        {
                            task.ContinueWith(
                                completed => LogCompletedTask(__originalMethod, completed),
                                TaskScheduler.Default);
                        }

                        return;
                    }

                    Logger.Debug(
                        $"{MethodName(__originalMethod)} returned {Format(__result)}");
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, "Failed to log method result!");
                }
            }

            private static void LogCompletedTask(MethodBase method, Task task)
            {
                try
                {
                    var message =
                        $"{MethodName(method)} Task completed (status: {task.Status})";

                    if (task.IsFaulted)
                    {
                        message += $", exception: {Format(task.Exception)}";
                    }
                    else if (task.Status == TaskStatus.RanToCompletion)
                    {
                        var resultProperty = task.GetType().GetProperty("Result");
                        if (resultProperty != null)
                        {
                            message += $", result: {Format(resultProperty.GetValue(task))}";
                        }
                    }
                    else if (task.Status == TaskStatus.Canceled)
                    {
                        message += ", canceled";
                    }

                    Logger.Debug(message);
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, "Failed to log completed Task!");
                }
            }

            private static string Format(object value)
            {
                try
                {
                    try
                    {
                        return JsonConvert.SerializeObject(value);
                    }
                    catch (Exception e)
                    {
                        return value?.ToString() ?? "null";
                    }
                }
                catch (Exception ex)
                {
                    return $"<Format failed: {ex.GetType().Name}>";
                }
            }
        }
    }
}