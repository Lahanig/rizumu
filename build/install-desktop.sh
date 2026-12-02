#!/bin/bash

cd "$(dirname "$0")"/..

mkdir -p ~/.local/share/icons/hicolor/scalable/apps
cp src/Rizumu/Assets/icon.svg ~/.local/share/icons/hicolor/scalable/apps/org.lahanig.rizumu.svg

mkdir -p ~/.local/share/icons/hicolor/256x256/apps
cp src/Rizumu/Assets/icon.png ~/.local/share/icons/hicolor/256x256/apps/org.lahanig.rizumu.png

cp src/Rizumu/Assets/org.lahanig.rizumu.desktop ~/.local/share/applications/org.lahanig.rizumu.desktop

update-desktop-database ~/.local/share/applications

gtk-update-icon-cache -f -t ~/.local/share/icons/hicolor
