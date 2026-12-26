# 夜城驾驶 · Night City Driving

**v2.5.1** · 50 款车型 · 8 张地图 · 6 种驾驶模式

![夜城驾驶车库](assets/garage.png)

从一辆原厂 Polo 开始，改好动力和刹车，再带它去跑 400 米直线赛。也可以关闭车流，在夜色里慢慢熟悉路线。

[下载 v2.5.1](https://github.com/zzzcode7/Night-City-Driving/releases/tag/v2.5.1) · [更新日志](CHANGELOG.md)

## v2.5.1 · 液态版与毛玻璃版

两版的车型、地图、驾驶模式和存档格式一致。按文件名中的英文选择版本：

- **Frosted · 毛玻璃版（默认）**：用静态高光和半透明材质替代实时折射，适合手机和出现卡顿的电脑。
- **Liquid · 液态版**：保留 Glisse 实时折射，适合喜欢动态玻璃效果的玩家。

两版都缓存小地图路线坐标，精简远处道路绘制，并限制手机画布像素和车库帧率。驾驶帧率仍可在设置中选择。

| 平台 | 毛玻璃版 | 液态版 |
| --- | --- | --- |
| Android | [Frosted](https://github.com/zzzcode7/Night-City-Driving/releases/download/v2.5.1/NightCityDriving-2.5.1-Frosted.apk) | [Liquid](https://github.com/zzzcode7/Night-City-Driving/releases/download/v2.5.1/NightCityDriving-2.5.1-Liquid.apk) |
| Windows 轻量版 | [Frosted](https://github.com/zzzcode7/Night-City-Driving/releases/download/v2.5.1/NightCityDriving-2.5.1-Frosted-Lite.exe) | [Liquid](https://github.com/zzzcode7/Night-City-Driving/releases/download/v2.5.1/NightCityDriving-2.5.1-Liquid-Lite.exe) |
| Windows 便携版 | [Frosted](https://github.com/zzzcode7/Night-City-Driving/releases/download/v2.5.1/NightCityDriving-2.5.1-Frosted-Win64.zip) | [Liquid](https://github.com/zzzcode7/Night-City-Driving/releases/download/v2.5.1/NightCityDriving-2.5.1-Liquid-Win64.zip) |
| 离线网页 | [Frosted](https://github.com/zzzcode7/Night-City-Driving/releases/download/v2.5.1/NightCityDriving-2.5.1-Frosted.html) | [Liquid](https://github.com/zzzcode7/Night-City-Driving/releases/download/v2.5.1/NightCityDriving-2.5.1-Liquid.html) |

Android 两版使用相同包名和签名，安装另一版会覆盖当前版本，不能同时安装。切换前建议在设置中导出存档。Windows 便携版请完整解压后运行 NightCityDriving.exe。

## 开始驾驶

- **网页**：下载 [index.html](index.html)，用浏览器打开。若已启用 GitHub Pages，可从仓库 About 的网站入口直接游玩。
- **Windows 64 位**：从 Releases 下载 Win64.zip，完整解压后双击 NightCityDriving.exe，保留 Browser 文件夹。轻量版 Lite.exe 优先使用本机 Edge。
- **Android 8.0 及以上**：从 Releases 下载 APK，安装后横屏游玩。

第一次建议选「自由」→「无车流」。在车库点击「改装」预览车漆和轮毂，调整发动机、变速箱、轮胎和刹车。每项可升三级，按车型保存。想撤销改装，选择「恢复原厂」再保存。存档保存在当前设备和浏览器环境中，不跨平台同步。

车手中心支持搜索、收藏和车型对比。打开游戏设置可以导入、导出存档。

## 选择玩法

| 模式 | 目标 |
| --- | --- |
| 普通竞速 | 对战 1、2、3 或 5 名 AI，环形赛道可自选 1–99 圈 |
| 狂暴 | 无限跑圈，练习连续弯道 |
| 计时赛 | 在相同地图和季节追赶自己的幽灵车 |
| 直线赛 | 选择 400、800 或 1000 米，和对手比拼起步与加速 |
| 高速 | 单向或双向车流，连续超车累积分数，碰撞三次结束 |
| 自由 | 选择车流密度，不限时、不排名 |

![引擎盖视角与手机横屏操作](assets/road.png)

## 操作

车库用 ← → 选车，T 切换地图，Y 切换季节，G 切换变速箱，Enter 出发。倒计时期间先松开油门，看到 GO 后 0.3 秒内踩下可触发完美起步。

| 操作 | 键盘 |
| --- | --- |
| 油门 / 刹车 | W / S 或 ↑ / ↓ |
| 转向 | A / D 或 ← / → |
| 氮气 / 尾气 | 空格 / E |
| 手动降挡 / 升挡 | Z / X |
| 雨刮 / 静音 | V / M |
| 切换视角 / 后视镜 | P / I |
| 车灯 / 鸣笛 | L / B |
| 左转灯 / 双闪 / 右转灯 | Q / J / C |
| 暂停 / 指南 | Esc / H |

手机端转动左侧方向盘或横拖中心，松手回正。右侧绿色踏板加速，红色踏板刹车。

## 项目与反馈

游戏主体为单文件 HTML、Canvas 和 JavaScript，无需安装依赖即可运行网页版。[更新日志](CHANGELOG.md) · [打包源码说明](packaging/README.md)

反馈问题时请在 Issues 中附上设备、系统版本、游戏模式、车型及复现步骤。车辆性能为游戏调校值。第三方品牌、标识和运行时归各自权利人所有。本项目暂未指定开源许可证。


