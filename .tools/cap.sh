#!/bin/zsh
# uso: cap.sh nombre [ancho alto]  -> .tools/cap/nombre.png
W=${2:-1080}; H=${3:-2400}
~/AutoMundoAR/.tools/u capture_game_view --width $W --height $H --save_path "$HOME/AutoMundoAR/.tools/cap/$1.png" >/dev/null 2>&1
mv ~/AutoMundoAR/Assets/.tools/cap/$1.png ~/AutoMundoAR/.tools/cap/$1.png
