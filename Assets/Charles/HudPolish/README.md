# Figma HUD polish

左上角氧气条来自 UI Copy / UI 页面（Figma 节点 1:18）。1920×1080 参考尺寸下：进度条位于 (78,83)，尺寸 600×41；青色 #95F8FF，绿色 #40D440。四个 PNG 是 Figma 原始图标的 2 倍尺寸导出。

两个 PauseMenu Canva prefab 的 HudPanel 均已更新。Game Manager 继续调用 HudPanel.SetProgress(oxygen / maxOxygen)：青色表示剩余氧气，绿色表示已消耗部分。无需修改 Game Manager。0 和 1 分别显示全绿色、全青色；Figma 静态示例是 365/600。

新增资源集中在本目录；共用修改为 HudPanel.cs 与两个 HUD prefab，没有保存或重写关卡 scene。合并时须同时提交资源、脚本、prefab 与全部 .meta 文件。

Preview.png 为 Unity 实际渲染，使用设计稿的 365/600 比例；Verification.txt 记录编辑器验证。
