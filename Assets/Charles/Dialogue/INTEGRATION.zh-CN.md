# Dialogue 接入说明（Game Manager / 场景负责人）

## 交付内容和分工

本模块已完成 6 段剧情、29 条显示内容，其中 24 句角色台词有配音，5 条屏幕／场景提示无配音。第二具尸体的第一句已改为 `That's not an empty suit.`。

Charles 提供对白数据、播放组件、字幕 UI、逐句配音和演示场景。游戏负责人负责触发时机、只播放一次的记录、玩家控制、氧气计时、正式 HUD 和结局切换。正式森林场景及 GameManager 尚未接入本模块。

| 文件 | 用途 |
| --- | --- |
| `Scenes/Charles_DialogueDemo.unity` | 独立演示：Play 后选择剧情，空格或 NEXT 推进 |
| `Prefabs/DialogueUI.prefab` | 正式游戏可复用的字幕 Canvas、DialogueSystem、AudioSource 和已绑定的 24 个 AudioClip |
| `Scripts/DialogueSystem.cs` | 播放、推进、取消和事件接口 |
| `Data/Dialogues.json` | 每句的 speaker、text、cue、voice |
| `Audio/` | 24 个 MP3 文件及其 Unity .meta |
| `VoiceVerification.txt` | 编号绑定和 Unity Play 模式播放检查结果 |

上述路径均相对 `Assets/Charles/Dialogue/`。合并时提交整个目录和 `Assets/Charles/Dialogue.meta`，保留所有 .meta，以维持音频、字体、脚本和 Prefab 引用。无需把演示场景加入正式游戏的场景列表。

## 1. 最快接入：使用现成字幕面板

1. 把 `DialogueUI.prefab` 拖入正式游戏场景。不要把整个 demo 场景或 demo 摄像机复制过去。
2. 场景保留一个 EventSystem，使用 InputSystemUIInputModule；保留一个有效的 AudioListener。
3. 在游戏接入脚本中增加 `[SerializeField] DialogueSystem dialogue;`，并在 Inspector 把 Prefab 上的 DialogueSystem 拖到该字段。
4. 保持 DialogueSystem 所在根对象启用，让 Awake 初始化。字幕子面板会自动隐藏，Play 时出现。首次调用安排在 Start 或后续剧情事件中，避免在其他脚本的 Awake 中抢先调用。
5. 在剧情事件发生时调用 `dialogue.Play(id)`。

```csharp
using Charles.Dialogue;
using UnityEngine;

public sealed class CorpseDialogueTrigger : MonoBehaviour
{
    [SerializeField] private DialogueSystem dialogue;
    [SerializeField] private string dialogueId = "dead_body_1";
    private bool accepted;

    // 由你们现有交互系统调用，或绑定到交互事件。
    public void OnPlayerInteract()
    {
        if (accepted) return;
        if (dialogue.Play(dialogueId)) accepted = true;
    }
}
```

这里的 accepted 表示本次触发已被播放器接收。若要求取消后可以重播，应改为在 completed 回调中记录“已完成”，并在 cancelled 时允许重试。保存／读档和重开关卡后的重置由游戏负责人处理。

## 2. 剧情 ID 和触发位置

| Play 参数 | 建议触发事件 | 配音文件 |
| --- | --- | --- |
| `landing` | 开场降落 | Landing Sequence_1 至 _8；开头导航屏文字无配音 |
| `dead_body_1` | 首次交互第一具尸体 | Dead Body I_1 至 _6 |
| `shining_device` | 首次发现发光装置 | Shining device |
| `dead_body_2` | 首次交互第二具尸体 | Dead Body II_1 至 _5 |
| `tornado` | 首次遇到龙卷风 | Encounter The Tornado |
| `ending` | 最后一个所需扫描完成，结算之前 | The End_1、_2、_3 |

结局 The End_3 对应欢迎 Jade 的台词；BEEP、血迹、黑屏是演示提示／场景事件，不会播放这段人声。

## 3. 接到正式游戏底部的 text block

现有底部区域由 `Assets/_Shared/UI/HUD/Scripts/HudPanel.cs` 管理，已有接口：

```csharp
hud.SetInformation("AGENT 33", "这一句的正文");
```

当前 DialogueSystem 默认写入自己的 speakerText/bodyText，**没有当前对白变化事件，不能直接在 Inspector 选择一个不存在的 lineChanged 事件**。接入负责人可以选择以下方式。

### 推荐：增加逐句通知，再由 HUD 接收

在 DialogueSystem 中新增一个传递 speaker 和 text 的事件，并在 ShowLine 已经设置文字后发送它。例如：

```csharp
// DialogueSystem 类内部新增：
public event System.Action<string, string> LineChanged;

// ShowLine 内，更新字幕后新增：
LineChanged?.Invoke(line.speaker, line.text);
```

在你的接入脚本中订阅：

```csharp
// Start 中：
dialogue.LineChanged += hud.SetInformation;

// OnDestroy 中（先检查 dialogue != null）：
dialogue.LineChanged -= hud.SetInformation;
```

以上是需要集成时新增的代码，尚未写入当前交付组件。保持原有字幕引用有效；若只显示正式 HUD，可以在 DialogueUI 根对象增加 CanvasGroup，设置 Alpha=0、Interactable=false、Blocks Raycasts=false。不要关闭根对象或禁用 DialogueSystem，否则播放器无法接收空格推进，且会停止音频。透明面板模式下使用空格或外部按钮调用 Advance，不使用隐藏的 NEXT 按钮。

### 不修改组件的替代接法

在自己的桥接脚本 LateUpdate 中，当 `dialogue.IsPlaying` 时读取公开的 `dialogue.speakerText.text` 和 `dialogue.bodyText.text`，内容变化时调用 hud.SetInformation。先缓存上次两段文字，避免每帧重复写入。首次播放需要清空缓存；对白结束／取消后恢复任务提示。不要把整个 HUD 对象赋给 dialogue.panel，因为播放器会在结束时隐藏它。

### HUD 需要同时调整的两处

- `KingsHudController.RefreshInformation` 会在游戏状态变化时写任务／暂停提示。对白播放期间暂停这部分信息更新，避免覆盖台词；氧气条和清单是否继续刷新由游戏流程决定。若跳过更新，不要提前把 lastState 标记为已处理。对白完成或取消后主动刷新当前状态对应的任务提示。
- 底部 Information 区域目前约 580×76，正文使用较小字号。开场最后一段很长，需要扩大对白区域或拆分显示，不能直接假定短提示框能装下。若拆分一条已有配音的字幕，应设计同一音频下的字幕分段，或同时拆分音频，避免每次换字幕重复播放整段人声。

## 4. 播放接口和回调

| 接口／事件 | 行为 |
| --- | --- |
| `bool Play(string id)` | 正在播放或 ID 不存在时返回 false；成功时返回 true |
| `Advance()` | 下一条；到末尾后关闭面板并发送 completed |
| `Cancel()` | 停止当前对白并发送 cancelled，不发送 completed |
| `IsPlaying` | 是否有活动对白；不是 AudioSource 是否正在发声 |
| `started(id)` | 成功开始剧情后发送 |
| `completed(id)` | 整段自然完成后发送一次 |
| `cancelled(id)` | 主动取消后发送 |
| `cueRequested(cue)` | 显示带 cue 的条目时发送，用于镜头／音效／特效 |

这些 UnityEvent 可在 Inspector 中绑定，也可以用 AddListener，销毁接入脚本时用 RemoveListener 移除。取消与完成要分开处理。

Play 返回 false 时，不要把新触发点标记为已经完成。当前播放器没有自动排队；重要剧情应由负责人排队或稍后重试，防止同时碰到两个触发点时丢失剧情。

## 5. 配音和设置

每条 JSON 的 voice key 对应 Prefab 的 voices 数组中的 AudioClip。显示台词时自动播放；推进、取消、完成或禁用组件会停止并清空上一段音频，避免重叠。声音播完后不会自动 Advance。

AudioSource 使用 2D 播放，Play On Awake 关闭；Time.timeScale=0 时仍可播放。ignoreListenerPause=true，所以 AudioListener.pause=true 也不会暂停对白。若暂停菜单需要暂停对白，请另行处理该 AudioSource 的 Pause/UnPause，并协调输入。

游戏负责人可以把 voiceSource.outputAudioMixerGroup 接到 Dialogue/Voice 混音组，让 Audio 设置控制人声。组件尚未连接 Settings UI 或 AudioMixer。没有人声的提示条目正常显示，只发送已有 cue。

新增／替换配音时：导入 Audio 文件，设置 JSON 的 voice key，并更新 prefab 和 demo scene 的 voices 映射。可通过 Tools > Charles > Bind Dialogue Voices 重新绑定当前目录的音频；现有检查针对本版本的 24 个文件，扩展对白后需要同步调整检查数量。不要只改 demo 场景而遗漏可复用 Prefab。

## 6. 游戏状态与结局（必须协调）

started 回调里由负责人保存并处理移动、扫描、鼠标和氧气计时状态。普通对白 completed/cancelled 后按先前状态恢复，不能无条件覆盖玩家已经打开的暂停菜单。组件不会调用 GameManager.PauseGame，也不会改变 Time.timeScale。

当前 GameManager 满足目标会立即进入 MissionComplete，GameResultUI 会显示结算。接入结局时需要：

```text
最后一次所需扫描完成
→ 进入 Ending/Dialogue 中间状态（或拦住结算显示）
→ 停止普通游戏操作和氧气倒计时
→ Play("ending")，若 busy 则排队
→ cueRequested 驱动对应镜头／特效
→ completed("ending")
→ 显示最终结算
```

不能先显示结果，再开始结局对白。结局完成后不要走普通对白的“恢复游戏”分支。取消结局时如何继续由剧情负责人决定，cancelled 不等于任务结局已完成。

场景事件：

| Cue | 负责人可连接的效果 |
| --- | --- |
| landing.monitor | 开场导航屏 |
| landing.shake_warning | 船体摇晃／警示灯 |
| landing.crash | 落地冲击 |
| landing.cabin_lights | 舱内灯亮 |
| body_1.reveal / body_2.reveal | 尸体发现效果 |
| device.blue_glow | 装置蓝光 |
| tornado.scanner_crackle | 扫描器杂音／龙卷风登场 |
| ending.scan_complete | 最后扫描完成提示 |
| ending.beep | 三声 BEEP |
| ending.blood | 头盔血迹 |
| ending.black | 第一次黑屏 |
| ending.jade_cabin | Jade 舱内镜头 |
| ending.final_black | 最终黑屏 |

landing 完成后可开外舱门并播放警报。当前 cue 只是通知，没有真实血迹、摄像机切换或 BEEP 音效；演示的 SCENE/SOUND 文字占位在最终游戏中应由负责人替换为演出。原文的 `[PLANET NAME]` 仍需剧情负责人填写。

## 7. 合并后的验收

1. 在 demo 中确认六段都能开始；空格和 NEXT 正常推进，每句配音对应字幕。
2. 第二具尸体第一句字幕只有 `That's not an empty suit.`。
3. 快速推进和取消时不叠音，结束后不残留音频。
4. 正式场景内触发时不会重复播放，busy 时重要剧情没有丢失。
5. 对白期间任务提示不覆盖字幕，最长文字不溢出；结束后任务提示恢复。
6. 需要暂停氧气和操作的剧情确实暂停，并正确恢复。
7. 最后扫描先播放结局；只有结局完成后才显示结算。

本版本已在 Unity Play 模式检查 24 个匹配 AudioClip 均可启动，完成／取消会停止音频；正式 HUD 和 GameManager 的验收需在集成后执行。
