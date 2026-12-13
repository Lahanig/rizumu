# rizumu

A lightweight, modern music player built with C#, GTK4, and raylib.

## Features
- **Native GTK4 Interface:** Clean, responsive, and modern desktop UI powered by Gir.Core.
- **MPRIS Integration:** Seamless desktop media control via system widgets, lock screen, and media keys. On Windows the same role is played by SMTC - media keys, the volume overlay, the quick settings mini-player and the media flyout.
- **Fast & Lightweight:** Low resource footprint backed by a high-performance raylib audio engine.

## Tech Stack
- **Language:** C# (.NET)
- **UI Framework:** GTK4 via Gir.Core
- **Audio Backend:** raylib
- **Architecture:** MVVM

## Installation

### Arch Linux

Download the package from the latest release:
```bash
cd /directory/where/package/downloaded
sudo pacman -U ./rizumu-{pkgver}-1-x86_64.pkg.tar.zst 
```

or build from source:
```bash
git clone https://github.com/Lahanig/rizumu.git
cd rizumu
./build/make-pkg.sh # or makepkg -si
```

### Debian / Ubuntu / Linux Mint

Download the package from the latest release:
```bash
cd /directory/where/package/downloaded
sudo apt install ./rizumu_{pkgver}-1_amd64.deb
```

or build from source:
```bash
git clone https://github.com/Lahanig/rizumu.git
cd rizumu
./build/make-deb.sh
sudo apt install ./packages/rizumu_{pkgver}-1_amd64.deb
```

### Windows

Download `Rizumu-{pkgver}-win-x64-setup.exe` from the releases page and run it.
The installer is self-contained — it carries the .NET runtime and the GTK4 runtime
with it, so nothing else has to be installed. It offers a desktop shortcut, an
option to make Rizumu the default player for `.mp3`, and a proper uninstaller.

To build the installer yourself:
```bash
./build/setup-gtk-win.sh        # once: fetches the GTK4 runtime into .gtk/
./build/make-installer-win.sh   # -> artifacts/installer/Rizumu-{pkgver}-win-x64-setup.exe
```
Requires the .NET 10 SDK and [Inno Setup 6 or 7](https://jrsoftware.org/isdl.php).

Once installed on Linux or Windows, Rizumu can be set as your default `.mp3` player,
and double-clicking an `.mp3` file opens it in the running instance instead of starting a second one.

