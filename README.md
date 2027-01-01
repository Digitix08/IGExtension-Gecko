# IGExtension-Gecko
An extension for WebBrowserCS that adds support for Firefox 60 inside the tabbed ui
_<sub>internally called (MazillaFirafox)</sub>_

![MazillaFirafox tab](readme-data/MazFiraTab.png)

## Features:

- Firefox 60 based tab (shown above)
- Firefox 60 based window

![MazillaFirafox window](readme-data/MazFiraWindow.png)

- Error console

![Console showing errors](readme-data/MazFiraErrConsole.png)

- Rudimentary history system

![Window showing history entries](readme-data/MazFiraHist.png)

## Notes:
- This extension doesn't work on Anycpu WebBrowserCS installs that are on 64bit CPUs
- Prior to version `1.1.0.1`, it didn't work on Anycpu WebBrowserCS installs on x86 hardware
- As of WebBrowserCS `1.2.5.1` (1.2.2), the extension files must be placed in the root of the runtime folder of WebBrowserCS
- Version `1.1.0.0` of this extension implements an early alpha of IGExtv2, which may no longer work in the future

## How to install
1. Download the desired release
2. Go to your WebBrowserCS (usually `C:/Program Files (x86)/WebBrowserCS`, `WebBrowserCS x64` for 64bit version) folder
3. Extract all files from the archive EXCEPT `AvailableExtensions.txt` into said directory
4. Check for an `AvailableExtensions.txt` file in the folder
   - If you have one, append the contents of the file in the archive there, using a text editor running as Administrator
   - If you don't have one, copy the one in the archive to the folder
5. Start WebBrowserCS and use the extension
   - The tab version will be available under the dropdown next to the `Go!` button and in the `File > New tab` menu, both times as `Maz Fira Tab`
   - The window version will be available under the `File > New window` menu as `MazillaFirafox`