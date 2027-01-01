# 夜城驾驶 · Night City Driving

**v3.0.0** · 50 款车型 · 8 张地图 · 新增夜城人生

![夜城驾驶车库](assets/garage.png)

[下载 v3.0.0](https://github.com/zzzcode7/Night-City-Driving/releases/tag/v3.0.0) · [更新日志](CHANGELOG.md)

## v3.0.0 · 夜城人生

从一辆白色 Polo 开始，到中央广场接客，或顺路捎上几位去机场的乘客。只想兜风时，选「自由驾驶」就能关掉派单。

- 新增 36 个地点、路口信号灯、城市车流和逐步导航，走错路会重新规划。
- 新增网约车、顺风车、多人拼车和乘客上下车动画。
- 新增二手车市场、车辆置换、维修、前车预警、AEB 和定速巡航。
- 重做转弯视角，支持掉头和倒车。修复静止变道、行李架悬空等问题。
- 手机默认远距跟车，网页版新增横屏提示。各平台统一为标准版。

**按键调整：** `S` 改为倒车，刹车请用 `T` 或 `↓`。

| 平台 | 下载 |
| --- | --- |
| Android 8.0 及以上 | [APK 安装包](https://github.com/zzzcode7/Night-City-Driving/releases/download/v3.0.0/NightCityDriving-3.0.0.apk) |
| Windows 64 位 | [完整便携版](https://github.com/zzzcode7/Night-City-Driving/releases/download/v3.0.0/NightCityDriving-3.0.0-Win64.zip) |
| 离线网页 | [HTML 单文件](https://github.com/zzzcode7/Night-City-Driving/releases/download/v3.0.0/NightCityDriving-3.0.0.html) |

升级前建议在设置中导出存档。Windows 版自带浏览器，请完整解压后运行 `NightCityDriving.exe`。

## 开始驾驶

- **网页**：下载 [index.html](index.html)，用浏览器打开。若已启用 GitHub Pages，可从仓库 About 的网站入口直接游玩。
- **Windows 64 位**：从 Releases 下载 Win64.zip，完整解压后双击 NightCityDriving.exe，保留 Browser 文件夹。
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
| 油门 / 刹车 | W / T 或 ↑ / ↓ |
| 倒车 | S |
| 接单 / 拒单 | 1 / 2 |
| 导航设置 | Shift + V |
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


