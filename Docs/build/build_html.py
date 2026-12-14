# -*- coding: utf-8 -*-
"""把 build 目录下的 css / js / template 组装成单个 HTML"""
import os, io

BUILD = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(BUILD, "..", ".."))
OUT = os.path.join(ROOT, "麻将游戏界面原型与说明.html")

parts = ["app.js", "screens_lobby.js", "screens_game.js", "screens_meta.js", "framework.js", "docs.js"]

with io.open(os.path.join(BUILD, "template.html"), "r", encoding="utf-8") as f:
    html = f.read()

with io.open(os.path.join(BUILD, "style.css"), "r", encoding="utf-8") as f:
    style = f.read()

js = []
for name in parts:
    p = os.path.join(BUILD, name)
    with io.open(p, "r", encoding="utf-8") as f:
        js.append("/* ===== %s ===== */\n%s" % (name, f.read()))

html = html.replace("/*__STYLE__*/", style)
html = html.replace("/*__APP__*/", "\n".join(js))

with io.open(OUT, "w", encoding="utf-8", newline="\n") as f:
    f.write(html)

print("written:", OUT, len(html), "chars")
