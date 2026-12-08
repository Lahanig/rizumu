# rizumu

A lightweight, modern music player built with C#, GTK4, and raylib.

## Features
- **Native GTK4 Interface:** Clean, responsive, and modern desktop UI powered by Gir.Core.
- **MPRIS Integration:** Seamless desktop media control via system widgets, lock screen, and media keys.
- **Fast & Lightweight:** Low resource footprint backed by a high-performance raylib audio engine.

## Tech Stack
- **Language:** C# (.NET)
- **UI Framework:** GTK4 via Gir.Core
- **Audio Backend:** raylib
- **Architecture:** MVVM

---

# Installation

### Arch Linux

Download package from the latest release:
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

Download package from the latest release:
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
