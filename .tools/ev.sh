#!/bin/zsh
~/AutoMundoAR/.tools/u eval --code "$1" 2>&1 | tail -1 | python3 -c "
import sys,re
l=sys.stdin.read()
m=re.search(r'\"result\":(.*?)\}\t', l)
print(m.group(1)[:220] if m else l[:300])"
