# 豆豆卫兵：自动战斗示例

这是 Unity 资源包，不是完整工程。用 Unity Hub 安装 Unity 6 LTS，新建 **Universal 3D** 项目即可，不需要 Blender 或移动端构建模块。

1. 将 `Assets/BeanGuard` 整个目录复制到项目的 `Assets` 下，确认模型路径是 `Assets/BeanGuard/BeanGuard.fbx`。
2. 等脚本编译完成，选择 **Tools → Bean Guard → Create Battle Scene**。如果提示保存当前场景，先保存。生成的新场景可另存为 `Battle.unity`。
3. 点击 **Play**，在 Game 窗口查看。角色在运行时生成，点击 **Restart** 重新开始。

橙色卫兵会先跑向较近的蓝色守卫。两名蓝色守卫原地反击，每人承受两剑后倒下。橙色卫兵最终剩 52/100 生命值，回到待机状态。

## 调整示例

- 在 `Battle.cs` 的 `Battle.Demo()` 中调整阵营、初始位置、生命、伤害和速度。战斗以每秒 24 步推进，挥剑开始后第 12 步再次检查 1.4 米攻击距离。
- 在运行前选中层级里的 **Bean Guard**，把武器预制体拖到 **Weapon Override**。握柄应在原点，剑尖朝上，可用 `ShortSword.fbx` 作为尺寸参考。留空时使用角色自带的短剑。更换武器仅影响外观。
- FBX 包含 Idle、Walk、Run、Attack、Hit、Death；示例追击用 Run，未使用 Walk。

仅验证战斗逻辑时，在本目录使用 .NET 10 SDK 执行 `dotnet run --project Tests/BattleTests.csproj`。不要把 `Tests` 复制到 Unity 的 `Assets` 下。
