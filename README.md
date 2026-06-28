# Sweet（Special Sweet Home）—— 甜品拖放制作游戏

Unity 2022.3.62f1 开发的甜品拖放制作游戏，独立负责全部核心逻辑脚本开发（13个自定义 MonoBehaviour），已实现完整3关可玩流程。

## 技术栈

Unity 2022.3.62f1 · C# · DOTween · Unity UI · TextMeshPro

---

## 核心系统

### 1. 拖放碰撞面积进度系统（FillProgress）

- 使用**采样点算法**计算甜品 2D 碰撞体与填充区域的覆盖面积，驱动进度条实时刷新
- 支持 `PolygonCollider2D` 和 `CompositeCollider2D` 两种碰撞体类型
- 拖拽、旋转、缩放后自动重新计算（`NotifyAreaChanged()`）
- 进度条使用 **DOTween** 动画平滑过渡（`DOValue()`）

### 2. 多关卡验证状态机（SubmitManager）

支持 3 种关卡类型动态配置（枚举 `LevelType`）：

| 关卡类型 | 说明 |
|----------|------|
| `Level1_Basic` | 基础通关：甜品覆盖面积达标即可提交 |
| `Level2_Forbidden` | 禁用素材：配置 `forbiddenNames` 列表，使用禁用素材时提交失败 |
| `Level3_Count` | 指定数量要求：要求放置指定数量的某类甜品（`requiredName` + `requiredCount`） |

提交失败触发 **NPC 动态对话反馈**（`ChefDialog`），根据错误类型显示不同提示文案。

### 3. NPC 对话反馈系统（ChefDialog）

- 支持两种失败类型（枚举 `DialogKind`）：
  - `NotFinish`：进度条未满（显示 `notFinishDialog`）
  - `WrongItems`：进度满但内容错（显示 `wrongItemsDialog`）
- 使用 **DOTween** 实现对话框淡出动画（`DOFade()`）
- 自动计时隐藏（`AutoHide()` 协程）

### 4. 音频管理系统（SoundManager）

- **单例模式** + `[RuntimeInitializeOnLoadMethod]` 自动创建实例（跨场景持久化）
- **BGM 管理**：`AudioSource` 循环播放，支持暂停/继续（`ToggleBGM()`）
- **音效管理**：`PlayOneShot()` 播放按钮音、提交成功/失败音、胜利音效
- 自动绑定 BGM 开关按钮（`Button_Voice`）

### 5. 甜品拖放控制（DragDessert）

- 鼠标拖拽（`OnMouseDown/Drag/Up`）
- 检测旋转/缩放变化，变化停止后自动刷新面积（`NotifyAreaChanged()`）
- 区域内甜品**分离逻辑**（`SeparateFromOthers()`）：防止多个甜品重叠
- `OnTriggerEnter2D/Exit2D` 检测是否进入填充区域

### 6. 结算面板（SettlementPanel）

- 最后一关（`pass3`）通关后显示
- 使用 **CanvasGroup** 控制显隐（支持动画）
- 提供「重玩」和「退出」按钮

---

## 游戏流程

