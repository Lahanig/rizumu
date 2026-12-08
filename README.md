# rizumu

A lightweight, modern music player built with C#, GTK4, and raylib.

## Features
- **Native GTK4 Interface:** Clean, responsive, and modern desktop UI powered by Gir.Core.
- **Custom Playback Flow:** Seamlessly toggle track looping, auto-play next, and queue behavior.
- **Fast & Lightweight:** Low resource footprint backed by a high-performance raylib audio engine.

## Tech Stack
- **Language:** C# (.NET)
- **UI Framework:** GTK4 via [Gir.Core](https://github.com)
- **Audio Backend:** [raylib](https://raysan5.com)
- **Architecture:** MVVM

---

# Installation

### Arch Linux

Download package from the latest release:
```bash
cd /directory/where/package/downloaded
sudo pacman -U rizumu-{pkgver}-1-x86_64.pkg.tar.zst 
```

or build from source:
```bash
git clone https://github.com
cd rizumu
./build/make-pkg.sh # or makepkg -si
```
