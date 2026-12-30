# Playnite Wine Bridge Plugin

This plugin allows you to integrate [Playnite](https://playnite.link/) running under Wine on Linux with native
applications. It is designed to fix certain issues caused by running under Wine, mainly related to library
integrations and game launching. It aims to restore the original Windows experience as much as possible.

How does it work? It uses [Harmony](https://harmony.pardeike.net/) to patch specific methods in Playnite and library
plugins to redirect them to a custom script that allows you to launch and track any process on Linux.

## Motivation

After I moved my primary gaming PC to Linux, I've experimented with running Playnite under Wine and finally managed
to get it working with my existing library of games. As expected, many things such as game installation and launching
were not working at all. After some research, I've managed to create scripts that allow me to run native terminal
commands from Playnite, which in turn allows me to launch any game regardless of how it was installed. However, it
quickly became cumbersome to write custom play actions for every game I wanted to launch. And thus, this plugin
was created.

## Features

- [integration for Playnite libraries such as Steam, GOG, Epic etc.](https://github.com/Yalgrin/playnite-wine-bridge-plugin/wiki/Libraries)
- [emulator support](https://github.com/Yalgrin/playnite-wine-bridge-plugin/wiki/Emulators)
- [play actions for any supported launcher and custom actions](https://github.com/Yalgrin/playnite-wine-bridge-plugin/wiki/Play-Actions)
- [custom tools](https://github.com/Yalgrin/playnite-wine-bridge-plugin/wiki/Tools)
- open folders and links inside default apps in Linux

## Integrations

| Linux launcher |                                                                                                                                                                                                                   Integrated plugins/libraries                                                                                                                                                                                                                   |           Detecting installed games           |                                                                 Installation & uninstallation                                                                  | Launching |
|:--------------:|:----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------:|:---------------------------------------------:|:--------------------------------------------------------------------------------------------------------------------------------------------------------------:|:---------:|
|     Steam      |                                                                                                                                                                                                 [Steam](https://playnite.link/addons.html#SteamLibrary_Builtin)                                                                                                                                                                                                  |                      ✅                       |                                                                               ✅                                                                               |    ✅     |
|     Heroic     |          [GOG](https://playnite.link/addons.html#GogLibrary_Builtin)<br/>[Amazon](https://playnite.link/addons.html#AmazonLibrary_Builtin)<br/>[Epic](https://playnite.link/addons.html#EpicGamesLibrary_Builtin)<br/>[Steam](https://playnite.link/addons.html#SteamLibrary_Builtin)<br/>[Itch.io](https://playnite.link/addons.html#ItchioLibrary_Builtin)<br/>Humble Bundle (no plugin, custom actions only)<br/>Custom games (custom actions only)           |                      ✅                       | ⚠️ <br/>Cannot install/uninstall from Playnite; it will launch Heroic client for you to do that manually. After it completes Playnite will properly detect it. |    ✅     |
|     Lutris     | [GOG](https://playnite.link/addons.html#GogLibrary_Builtin)<br/>[Amazon](https://playnite.link/addons.html#AmazonLibrary_Builtin)<br/>[Epic](https://playnite.link/addons.html#EpicGamesLibrary_Builtin)<br/>[EA App](https://playnite.link/addons.html#OriginLibrary_Builtin)<br/>[Battle.net](https://playnite.link/addons.html#BattlenetLibrary_Builtin)<br/>[Itch.io](https://playnite.link/addons.html#ItchioLibrary_Builtin)<br/>Any (custom actions only) |                      ✅                       |     ️⚠️ <br/>Cannot uninstall games from Playnite; it will launch Lutris for you to do that manually. After it completes Playnite will properly detect it.      |    ✅     |
|    Itch.io     |                                                                                                                                                                                                [Itch.io](https://playnite.link/addons.html#ItchioLibrary_Builtin)                                                                                                                                                                                                |                      ✅                       |                                                                               ✅                                                                               |    ✅     |
|     Faugus     |                                                                                                                                                                                                                    Any (custom actions only)                                                                                                                                                                                                                     | ✅<br/>For the purpose of custom actions only |                                                                               ❌                                                                               |    ✅     |

## Planned features

- basic support for Playnite 11 Alpha
- support for more libraries such as GOG OSS, Legendary and Nile

## Instructions

Visit the [wiki](https://github.com/Yalgrin/playnite-wine-bridge-plugin/wiki) for detailed instructions.

## Known issues

Visit the [wiki page](https://github.com/Yalgrin/playnite-wine-bridge-plugin/wiki/Issues) for a list of known issues and
potential solutions.

## Donate

If you like what I do, feel free to buy me a coffee.

[![ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/yalgrin)

## Credits

- [Playnite](https://playnite.link/) by [JosefNemec](https://github.com/JosefNemec)
- [Harmony](https://harmony.pardeike.net/) by [Pardeike](https://github.com/pardeike)
- [Wine project](https://www.winehq.org/)
- [VDFParser](https://github.com/BrianLima/VDFParser) by [Brian Lima](https://github.com/BrianLima)
- [Wine icons created by Freepik - Flaticon](https://www.flaticon.com/free-icons/wine)
