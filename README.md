# Adaptive Ground Anchor / 自适应地面固定

## English

Experimental KSP 1.12.5 plugin for parked rovers, aircraft and landers. Merge the ZIP’s GameData folder into KSP and restart. No new parts, Harmony or USI installation required. The flight controls in this build are in Simplified Chinese.

| Build | SHA-256 |
| --- | --- |
| [v0.1.2 test ZIP](https://github.com/starmatch666-droid/AdaptiveGroundAnchor/releases/download/v0.1.2/AdaptiveGroundAnchor-v0.1.2.zip) | 0111869ABC019FD941F908A27B2C2DC20B7552CDF9B85CB673646A6BF8E62B5C |

Click the turquoise anchor on the flight toolbar. The panel tracks the active vessel. Click 模式 to cycle Auto (自动), Permanent (永久) and Off (关闭). The panel shows status and a release button. No part menu entries are added. Permanent ignores movement commands once held. Release before driving or launching. Releasing Permanent switches to Off. Manual MKS anchors must be released separately.

Auto requires 3 seconds within 9 cm of the start on the surface. From 0.5 s it checks mean absolute surface speed, vertical speed and rotation against 0.085 m/s, 0.06 m/s and 1.25°/s. Peaks at 0.35 m/s, 0.25 m/s or 8°/s reset the timer immediately. The panel shows the last interruption. Check [AGA] warp and resume entries in Player.log for held=True. Bound flight and rover keys, joystick axes, wheel and translation commands, staging and propulsion can release it. After release, a 5 s cooldown precedes the next settling period. Pure autopilot attitude corrections are ignored. Loaded nearby craft are eligible. EVA, debris, launch clamps, splashed and airborne craft are excluded.

The vessel module saves mode and hold state. It damps rigidbody motion and reasserts the hold on unpack. Stock and RSS terrain repositioning remain enabled. This cannot guarantee zero displacement. No save files are edited externally. Back up your save and test on a parked craft before relying on it. Exit KSP and remove GameData/AdaptiveGroundAnchor to uninstall.

Build on Windows with PowerShell using ./Source/build.ps1 -Game "path to KSP". The script compiles against local KSP assemblies and runs policy tests. In-game performance, docking, robotics, MJ and kOS remain unverified.

## 简体中文

适用于 KSP 1.12.5 的实验版。下载上表 ZIP，将 GameData 合并到游戏目录并重启。无需新增部件，无需安装 MKS 或 Harmony。

飞行中点击工具栏的青色锚图标打开当前载具的控制面板，点击“模式”循环切换，点击解除按钮松开固定。部件右键菜单不再添加任何按钮。每艘载具独立保存模式和固定状态。

- 自动为默认模式。连续 3 秒距起点水平距离小于 9 厘米，且没有移动指令或有效推力时才可固定。计时满 0.5 秒后，地速、垂速绝对值和角速度的均值上限分别为 0.085 m/s、0.06 m/s 和 1.25°/s。单帧达到 0.35 m/s、0.25 m/s 或 8°/s 仍立即重置。面板显示上次中断原因，Player.log 中的 [AGA] warp 和 resume 记录加速前后的固定状态。驾驶、转向、姿态键、平移、摇杆、分级或推进可解除。松开后先冷却 5 秒，再重新计时。自动驾驶单纯调整姿态不会触发解除。
- 永久模式在固定后忽略移动指令。起步或点火前手动解除，解除后切换为关闭。已有 MKS 手动固定仍须在原菜单解除。
- 关闭模式适合做对照测试。已加载的周边载具可独立工作。排除舱外人员、碎片、有发射夹的载具、水面及空中载具。

插件抑制刚体速度，在恢复物理时重新施加固定。保留原版和 RSS 的地面高度修正，仍可能出现位置变化。建议先备份存档，在平地停车确认“已固定”，进行几次普通加速并回到 1×，再按驾驶键测试起步。切换关闭模式，在同一位置重复对照。

已通过编译与逻辑测试，尚待游戏内验证弹跳、对接、机械部件、MJ 和 kOS。卸载时退出游戏并移除 GameData/AdaptiveGroundAnchor。

## License / 许可

[STARM-NC-1.0](LICENSE)

Only original code, configuration and documentation by starmatch666-droid are covered. Third-party material, including upstream text, assets and dependencies, remains subject to its original terms.

仅适用于本项目作者的原创代码、配置和文档。第三方内容沿用原许可。

### Noncommercial use / 非商业使用

[STARM-NC-1.0](LICENSE) applies only to the author’s original contributions. Free sharing and modifications require attribution. Free public videos and streams may earn platform ad revenue. Other commercial use requires written permission. Anthropic is excluded. Third-party terms remain in effect.

仅限作者原创部分。允许署名后免费转载和修改，免费公开的实况、展示、评测和教程可获得平台广告分成。其他商用须另获书面许可。禁止 Anthropic 使用。第三方内容沿用原授权。
