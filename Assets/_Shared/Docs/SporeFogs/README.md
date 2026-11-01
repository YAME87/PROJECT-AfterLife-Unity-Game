# 固定孢子毒雾

Unity 6000.3，内置渲染管线。参考红紫色森林孢子雾，自制噪声贴图，没有提取游戏资源。

首次导入会自动生成 `Prefabs/SporeFogs/Forest Spore Fog.prefab`、材质、两张贴图、独立演示场景和预览图。
菜单 `GameObject > Effects > Kings Forest Spore Fog` 可放置在 Scene 视图中心；也可以直接拖入 prefab。
根节点位置是雾区底部。Inspector 中调整 Radius、Height、Density、颜色后点 Apply Fog Settings。
雾区固定为宽深 Radius × 2、高 Height 的盒形范围，Shader 对整张烟团面片裁切并柔化边缘。内部烟团和孢子继续漂动、旋转、呼吸变化，但不会显示在区域之外。根节点不自动移动或缩放。Boundary Softness 控制固定边界的淡出宽度，选中对象可见粉色边框。主要烟团、外围烟团、发光孢子共三个粒子系统。

需要碰撞时柔和融合，可在 Quality Settings 开启 Soft Particles，摄像机提供深度纹理。
粉色孢子使用加法混合；想要额外光晕，可使用工程已有的 Post Processing Bloom。
默认只是视觉效果。如需连接现有氧气伤害，在根节点添加 Box Collider（Is Trigger）及 HazardousArea，再点击 Apply Fog Settings 对齐雾区盒子。视觉边缘是软边，伤害范围是明确盒形。

`Scenes/Demos/Spore Fog Demo.unity` 是独立展示场景，不改已有森林场景。
`Tools > Kings > Spore Fog > Build Assets and Preview` 会重建生成资源；请将自行修改的 prefab 另存以免重建覆盖。
演示场景使用 layer 30 隔离预览渲染；实际 prefab 保持默认 layer。
