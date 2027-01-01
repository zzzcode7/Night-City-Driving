# 夜城驾驶更新日志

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

## 夜城驾驶 Night City Driving v2.5.0 · 霓虹之夜

相比 v2.1.1，车库从 **33 款增至 50 款**，地图从 **4 张增至 8 张**。推荐先选一辆熟悉的车，按 P 切到引擎盖视角，跑完一场再用半速回看最后一个弯。

### 驾驶与比赛
- 新增标准、近距、远距跟车和引擎盖四种视角。引擎盖镜头已稍微抬高，方便观察前方路面。
- 加入近远光灯、左右转向灯、双闪、鸣笛和后视镜。手机端点「车控」即可操作。
- 完赛或高速结算后可回看最后 20 秒，支持拖动进度、切换视角和半速播放。
- 修复高速模式下与车流穿车的问题，调整冬季场景显示。全程固定夜景，保留四季和天气变化。

### 车库与车手中心
- 支持搜索、收藏和对比车型。车手中心可直接发起挑战，查看个人里程、胜率、成就和最近驾驶记录。
- 改装可保存 A、B 两套方案，方便对比不同调校。支持导入、导出本地存档，换设备前请先备份。

### 界面与操作
- 主要按钮换用 Glisse 液态玻璃，采用中性灰透明底色和银白色高光，缩小「对手设置」和「车手中心」的文字。
- 优化手机横屏车库布局，减少车辆参数与模式按钮的遮挡，保留方向盘和大踏板。

### 下载选择
- **网页版**：下载 `.html`，用浏览器打开即可离线游玩。
- **Android**：下载 `.apk`，安装后横屏游玩。
- **Windows**：有 Edge 可选 `Lite.exe`；需要自带浏览器请下载 `Win64.zip`，完整解压后运行 `NightCityDriving.exe`。
- `SHA256SUMS.txt` 用于校验文件。GitHub 自动生成的 Source code 压缩包不含便携版浏览器。

## v2.1.1 · 2026-12-19

- 车库从 25 款扩展至 33 款，加入高尔夫、桑塔纳、帕萨特、飞度、卡罗拉、普拉多、宝马 3 系和 Model 3。
- 新增自由驾驶，可关闭车流或选择三档密度，记录里程、时长、平均时速和最高时速。
- 新增车辆改装：车漆、轮毂配色、四项性能升级、独立存档与恢复原厂。
- 手机端增加虚拟方向盘和踏板，调整横屏布局与仪表位置。
- 提供 Android、Windows 轻量版及自带浏览器的便携版。
- 实验性出租车模式暂未收录。

## 早期版本回顾

- Apex Night City 更名为 Night City Driving，加入完美起步、自定义圈数、直线赛与高速车流挑战。
- 调整 AI 过弯抖动、加速平衡和窗口缩放后的车辆位置，优化车辆绘制缓存。
- 加入大众 Polo 与途安 L，重新绘制车身比例、尾灯及车尾细节。


