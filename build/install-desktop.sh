#!/bin/bash

cd "$(dirname "$0")"/..

mkdir -p ~/.local/share/icons/hicolor/scalable/apps
cp src/Rizumu/Assets/icon.svg ~/.local/share/icons/hicolor/scalable/apps/org.lahanig.rizumu.svg

cp src/Rizumu/Assets/org.lahanig.rizumu.desktop ~/.local/share/applications/org.lahanig.rizumu.desktop

update-desktop-database ~/.local/share/applications
