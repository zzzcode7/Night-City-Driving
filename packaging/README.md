# 打包源码说明

这里仅保留平台入口源码与图标，不含编译工具、运行时、签名密钥或凭据。修改游戏时以根目录 index.html 为准。

- Android：Game.java 与 AndroidManifest.xml。将 index.html 放入 assets，将 assets/icon.png 复制到 res/drawable-nodpi/icon.png。使用自己的签名配置；覆盖安装需沿用原签名并提高版本代码。
- Windows 轻量版：编译 Game.cs，将 index.html 作为名为 game 的嵌入资源，图标为 game.ico。
- Windows 便携版：Portable.cs 启动 Browser/electron.exe。将 main.js、index.html、game.ico 和指定 main.js 为入口的 package.json 放入 Browser/resources/app。分发时保留运行时自带的许可证和第三方声明。
双版本入口：index.html 为毛玻璃版，liquid.html 为液态版。打包时把所选入口复制为 index.html。液态版 Android 应将应用标签改为「夜城驾驶·液态版」。
