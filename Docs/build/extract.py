import re, io
html = io.open(r"E:\Unity Project\TTMJ\麻将游戏界面原型与说明.html", encoding="utf-8").read()
scripts = re.findall(r"<script>(.*?)</script>", html, re.S)
js = "\n;\n".join(scripts)
io.open("_check.js", "w", encoding="utf-8").write(js)
print("script chars:", len(js), "blocks:", len(scripts))
