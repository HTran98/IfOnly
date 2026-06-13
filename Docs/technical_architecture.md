# 🏗️ Technical Architecture
## Nếu Cả Đời Không Rực Rỡ — Unity 6 Android

---

## 1. Cấu trúc Project Unity

```
Assets/
├── _Game/
│   ├── Scripts/
│   │   ├── Core/
│   │   │   ├── GameManager.cs
│   │   │   ├── GlobalStateManager.cs
│   │   │   ├── SaveLoadManager.cs
│   │   │   └── EventBus.cs
│   │   ├── Dialogue/
│   │   │   ├── DialogueRunner.cs
│   │   │   ├── ConditionEvaluator.cs
│   │   │   └── EffectProcessor.cs
│   │   ├── Shipper/
│   │   │   ├── ShipperManager.cs
│   │   │   └── RouteOptimizer.cs
│   │   ├── Systems/
│   │   │   ├── ItemManager.cs
│   │   │   ├── DailyMoodSystem.cs
│   │   │   └── InteractionEventSystem.cs
│   │   ├── UI/
│   │   │   ├── UIManager.cs
│   │   │   ├── DialoguePanel.cs
│   │   │   ├── ChoicePanel.cs
│   │   │   ├── StatsOverlay.cs
│   │   │   ├── ItemPanel.cs
│   │   │   └── TransitionController.cs
│   │   └── Audio/
│   │       └── AudioManager.cs
│   ├── Data/
│   │   ├── Nodes/         ← ScriptableObjects cho từng node
│   │   │   ├── Branch1/
│   │   │   └── Branch2/
│   │   ├── Items/         ← ScriptableObjects cho từng item (3 tầng)
│   │   └── Config/        ← GameConfig, StatConfig
│   ├── Prefabs/
│   ├── Sprites/
│   │   ├── Characters/
│   │   ├── Backgrounds/
│   │   └── UI/
│   ├── Audio/
│   │   ├── Music/
│   │   └── SFX/
│   └── Scenes/
│       ├── Bootstrap.unity
│       ├── MainMenu.unity
│       ├── Game.unity        ← Scene chính duy nhất
│       └── ShipperMap.unity
└── Plugins/
    └── DOTween/              ← Tween animations
```

---

## 2. Scene Architecture

### 2.1 Bootstrap Scene (entry point)
- Load đầu tiên khi game khởi động
- Khởi tạo tất cả Singleton managers (DontDestroyOnLoad)
- Check save file → chuyển sang MainMenu

### 2.2 MainMenu Scene
- New Game, Continue, Gallery, Settings
- Kiểm tra save để enable/disable "Continue"
- Gallery chỉ show sau khi có ít nhất 1 ending

### 2.3 Game Scene (scene chính)
- **Một scene duy nhất** cho toàn bộ gameplay
- Dùng Panels/Canvas Groups để show/hide từng trạng thái
- Background Renderer thay đổi theo môi trường hiện tại
- DialoguePanel luôn tồn tại, nội dung thay đổi theo node

### 2.4 ShipperMap Scene
- Scene riêng cho mini-game tối ưu đường đi
- Load additively hoặc chuyển scene khi vào giai đoạn Shipper

---

## 3. Core Systems

---

### 3.1 GameManager

```csharp
// Singleton — DontDestroyOnLoad
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GlobalStateManager State { get; private set; }
    public DialogueRunner Dialogue { get; private set; }
    public SaveLoadManager Save { get; private set; }
    public AudioManager Audio { get; private set; }
    public UIManager UI { get; private set; }

    public void StartNewGame(BranchType branch);
    public void LoadGame();
    public void TriggerEnding(string endingId);
    public void StartTimeLoop();
}
```

---

### 3.2 GlobalStateManager

```csharp
public class GlobalStateManager : MonoBehaviour
{
    // Stats
    public float Energy    { get; private set; } = 80f;
    public float Stress    { get; private set; } = 20f;
    public float Money     { get; private set; } = 5_000_000f;
    public float Affection { get; private set; } = 0f;

    // Meta
    public int LoopCount              { get; private set; } = 0;
    public BranchType SelectedBranch  { get; private set; }
    public List<string> UnlockedEndings { get; private set; }

    // Flags
    private Dictionary<string, bool> _flags = new();

    // Convenience store tracking
    public int ConvenienceVisits { get; private set; } = 0;

    // Route memory: area_id → số lần đã giao thành công
    private Dictionary<string, int> _routeMemory = new();

    public void ModifyStat(StatType stat, float delta);
    public void SetStat(StatType stat, float value);
    public float GetStat(StatType stat);

    public void SetFlag(string key, bool value);
    public bool GetFlag(string key);
    public bool HasFlag(string key);

    public void IncrementLoop();
    public void IncrementConvenienceVisits();
    public void IncrementRouteMemory(string areaId);

    // Hidden ending trigger flags — set true sau khi đã dùng (không trigger lại)
    // hidden_trigger_b1: gọi về nhà trong Nhánh 1
    // hidden_trigger_b2: quay đầu tại Nhánh 2
    // Cả hai flag lưu trong _flags dictionary như mọi flag khác

    // Returns baseCost * 0.8 nếu routeMemory[areaId] >= 3
    public float GetRouteEnergyCost(string areaId, float baseCost);
}

public enum StatType   { Energy, Stress, Money, Affection }
public enum BranchType { Startup, StableJob, Home }
```

**Passive stat interactions (cập nhật mỗi in-game day):**
```csharp
private void ApplyPassiveEffects()
{
    if (Stress > 70f)
        ModifyStat(StatType.Energy, -energyDecayMultiplier * 2f);

    if (Affection >= 50f && GetFlag("at_flower_shop"))
        ModifyStat(StatType.Energy, +10f);

    if (GetFlag("working_corporate_tower"))
        ModifyStat(StatType.Affection, -5f);
}
```

---

### 3.3 DialogueRunner

```csharp
public class DialogueRunner : MonoBehaviour
{
    [SerializeField] private DialoguePanel _panel;
    [SerializeField] private ChoicePanel _choicePanel;

    private DialogueNodeSO _currentNode;

    public void StartNode(string nodeId);
    public void StartNode(DialogueNodeSO node);

    private IEnumerator PlayNode(DialogueNodeSO node);
    private void ShowChoices(ChoiceData[] choices);
    private void OnChoiceSelected(ChoiceData choice);
    private void AdvanceToNext(string nextNodeId);
}
```

**Quy trình xử lý một Node:**
```
Load Node → Check entryConditions → Run onEnterEffects
→ Display dialogueLines (typewriter) → Show valid choices
→ Player chọn → Run choice.effects → Load nextNodeId
```

---

### 3.4 ConditionEvaluator

```csharp
public static class ConditionEvaluator
{
    public static bool Evaluate(ConditionData[] conditions)
    {
        // Default: AND logic giữa các conditions
        foreach (var cond in conditions)
        {
            if (!EvaluateSingle(cond)) return false;
        }
        return true;
    }

    private static bool EvaluateSingle(ConditionData c)
    {
        return c.type switch
        {
            ConditionType.StatComparison => CompareStatValue(c),
            ConditionType.FlagCheck      => CheckFlag(c),
            ConditionType.LoopCount      => CheckLoopCount(c),
            _ => true
        };
    }
}
```

---

### 3.5 SaveLoadManager

```csharp
public class SaveLoadManager : MonoBehaviour
{
    private string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    public void Save();
    public bool Load();       // returns false nếu không có save
    public bool HasSave();
    public void DeleteSave();
}

[Serializable]
public class SaveData
{
    public int saveVersion = 1;  // tăng khi schema thay đổi — dùng để migrate save cũ
    public float energy, stress, money, affection;
    public int loopCount;
    public string currentNodeId;
    public string selectedBranch;
    public SerializableDictionary<string, bool> flags;
    public List<string> unlockedEndings;
    public int convenienceVisits;
    public SerializableDictionary<string, int> routeMemory;
    public string timestamp;
}
```

---

### 3.6 EventBus

```csharp
public static class EventBus
{
    public static event Action<StatType, float, float> OnStatChanged;        // stat, oldVal, newVal
    public static event Action<string, bool>           OnFlagChanged;        // key, value
    public static event Action<string>                 OnNodeEntered;        // nodeId
    public static event Action<string>                 OnEndingReached;      // endingId
    public static event Action                         OnLoopStarted;
    public static event Action<string>                 OnItemUsed;           // itemId
    public static event Action<string>                 OnMoodEventTriggered; // eventId
    public static event Action<string>                 OnInteractionTriggered; // eventId

    public static void Publish_StatChanged(StatType s, float o, float n) => OnStatChanged?.Invoke(s, o, n);
    // ... etc
}

```

---

### 3.7 ItemManager

```csharp
public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance { get; private set; }

    private List<OwnedItem> _inventory = new();
    private List<ActiveItemEffect> _activeEffects = new();

    public void UseItem(string itemId);
    public bool CanUseItem(string itemId);   // check unlock conditions (vd: Affection ≥ 50 cho Trà Linh)
    public void AddItem(string itemId, int quantity = 1);
    public void UpdateActiveEffects();       // gọi mỗi in-game day — giảm duration, xóa hết hạn
    public List<OwnedItem> GetInventory();
}

[Serializable]
public class ItemSO : ScriptableObject
{
    public string itemId;
    public string displayName;
    public ItemTier tier;
    public EffectData[] effects;
    public ConditionData[] unlockConditions; // rỗng = không có điều kiện
    public bool isPersistent;                // true: effect kéo dài N ngày (Vitamin, Playlist, Trà)
    public int durationDays;
    [TextArea] public string flavorText;
}

[Serializable]
public class OwnedItem  { public string itemId; public int quantity; }
[Serializable]
public class ActiveItemEffect { public string itemId; public int remainingDays; public EffectData[] effects; }

public enum ItemTier { Earnable, IAP_Standard, IAP_Premium }
```

---

### 3.8 DailyMoodSystem

```csharp
public class DailyMoodSystem : MonoBehaviour
{
    [SerializeField] private MoodEventSO[] _eventPool;  // 8+ events, assign in Inspector

    // Gọi đầu mỗi in-game day — pick 1 event ngẫu nhiên, apply effect, return cho UI hiển thị
    public MoodEventSO RollAndApply();
}

[CreateAssetMenu(menuName = "Game/Mood Event")]
public class MoodEventSO : ScriptableObject
{
    public string eventId;
    [TextArea] public string description;    // text hiển thị cho player
    public EffectData[] effects;
    public float weight = 1f;               // tần suất xuất hiện tương đối
}
```

---

### 3.9 InteractionEventSystem

```csharp
public class InteractionEventSystem : MonoBehaviour
{
    [SerializeField] private InteractionEventSO[] _deliveryEvents;   // pool giao hàng
    [SerializeField] private InteractionEventSO[] _workEvents;       // pool công việc

    private Dictionary<string, int> _eventCooldowns = new();        // tránh lặp liên tiếp

    // Gọi trong ShipperManager sau mỗi đơn giao
    public InteractionEventSO? TryTriggerDeliveryEvent();

    // Gọi đầu mỗi ngày làm việc (xác suất, 1 lần / 2–3 ngày)
    public InteractionEventSO? TryTriggerWorkEvent();
}

[CreateAssetMenu(menuName = "Game/Interaction Event")]
public class InteractionEventSO : ScriptableObject
{
    public string eventId;
    public string triggerContext;            // "delivery" | "work_startup" | "work_corporate"
    public string[] dialogueLines;
    public ChoiceData[] choices;
    public int cooldownDays = 2;            // ngày tối thiểu trước khi event này xuất hiện lại
}
```

---

### 3.10 AudioManager

```csharp
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private AudioSource _ambientSource;
    [SerializeField] private AudioSource[] _sfxPool;

    public void PlayMusic(AudioClip clip, float fadeDuration = 1f);
    public void PlayAmbient(AudioClip clip);
    public void PlaySFX(string sfxName);
    public void StopMusic(float fadeDuration = 1f);
    public void SetMusicVolume(float volume);  // 0–1, persisted via PlayerPrefs
}
```

---

## 4. Data Schemas (ScriptableObjects)

---

### 4.1 DialogueNodeSO

```csharp
[CreateAssetMenu(menuName = "Game/Dialogue Node")]
public class DialogueNodeSO : ScriptableObject
{
    [Header("Identity")]
    public string nodeId;           // Unique, e.g. "branch1_corporate_day1"
    public NodeType nodeType;       // Dialogue, Cutscene, Branch, Ending

    [Header("Content")]
    public string speakerName;      // "" = narrator voice
    [TextArea(3, 8)]
    public string[] dialogueLines;  // Hiển thị từng dòng theo thứ tự

    [Header("Choices")]
    public ChoiceData[] choices;    // Rỗng = auto-advance sang defaultNextNode

    [Header("Flow")]
    public string defaultNextNodeId;

    [Header("Conditions & Effects")]
    public ConditionData[] entryConditions;  // Điều kiện để vào node này
    public EffectData[] onEnterEffects;      // Chạy ngay khi node được load
}

public enum NodeType { Dialogue, Cutscene, AutoTransition, Ending }
```

### 4.2 ChoiceData

```csharp
[Serializable]
public class ChoiceData
{
    public string label;                         // Text hiển thị trên nút
    public ConditionData[] visibilityConditions; // Rỗng = luôn hiện
    public EffectData[] effects;                 // Chạy khi chọn
    public string nextNodeId;
}
```

### 4.3 ConditionData

```csharp
[Serializable]
public class ConditionData
{
    public ConditionType type;
    public string key;           // Tên stat (Energy, Stress...) hoặc tên flag
    public CompareOp op;         // LT, LTE, GT, GTE, EQ, NEQ
    public float numericValue;   // Dùng khi type = StatComparison hoặc LoopCount
    public bool boolValue;       // Dùng khi type = FlagCheck
    public LogicOp combineWith;  // AND, OR — cách kết hợp với condition tiếp theo
}

public enum ConditionType { StatComparison, FlagCheck, LoopCount }
public enum CompareOp     { LT, LTE, GT, GTE, EQ, NEQ }
public enum LogicOp       { AND, OR }
```

**Ví dụ JSON tương đương:**
```json
{
  "conditions": [
    { "type": "StatComparison", "key": "Affection", "op": "GTE", "numericValue": 30 },
    { "type": "FlagCheck", "key": "met_linh", "boolValue": true, "combineWith": "AND" }
  ]
}
```

### 4.4 EffectData

```csharp
[Serializable]
public class EffectData
{
    public EffectType type;
    public string key;          // Stat name, flag name, scene name, audio name...
    public float numericValue;  // Dùng khi ModifyStat / SetStat
    public bool boolValue;      // Dùng khi SetFlag
    public string stringValue;  // Dùng khi LoadScene / PlayMusic / ShowCutscene
}

public enum EffectType
{
    ModifyStat,      // key=stat, numericValue=delta
    SetStat,         // key=stat, numericValue=value
    SetFlag,         // key=flagName, boolValue=true/false
    UnlockEnding,    // key=endingId
    LoadScene,       // stringValue=sceneName
    PlayMusic,       // stringValue=clipName
    ShowCutscene,    // stringValue=cutsceneName
    ChangeBackground // stringValue=backgroundName
}
```

---

## 5. Node Graph — Naming Convention

Để quản lý hàng trăm nodes, dùng prefix naming:

```
b1_corp_d1         = Branch 1, Corporate, Day 1
b1_freefall_cv01   = Branch 1, Free Fall, CV submission 01
b1_shipper_meet_linh = Branch 1, Shipper phase, first meeting Linh
b1_collapse_hospital = Branch 1, Collapse, hospital route
b1_ending_alone    = Branch 1, Ending: alone

b2_stable_y1       = Branch 2, Stable phase, year 1
b2_debt_family     = Branch 2, Family debt event
b2_betrayal        = Branch 2, Friend betrayal
b2_riverside       = Branch 2, Breaking point cutscene
b2_recovery_choice = Branch 2, Recovery: 3 choices
b2_corp_tower_d1   = Branch 2, Corporate Tower, day 1
b2_ending_empty    = Branch 2, Ending: empty win

meta_loop_prompt   = Time Loop question screen
meta_home_ending   = Hidden ending: go home
```

---

## 6. Shipper Mini-game Architecture

```csharp
public class RouteOptimizer : MonoBehaviour
{
    // Graph: node = delivery point, edge = road with cost (time + energy)
    private Dictionary<string, List<RouteEdge>> _graph;

    // Returns ordered list of stops, minimizing energy cost
    public List<string> FindOptimalRoute(string start, List<string> destinations);

    // Called per route option presented to player
    public RouteOption[] GenerateOptions(string from, string to, int numOptions = 3);
}

[Serializable]
public class RouteEdge
{
    public string toNode;
    public float timeCost;    // seconds
    public float energyCost;
    public bool blockedByRain;
    public bool blockedByTraffic;
}

[Serializable]
public class RouteOption
{
    public List<string> path;
    public float totalTime;
    public float totalEnergy;
    public bool isOptimal;    // UI highlights this in green nếu Stress < 50
}
```

---

## 7. Android-specific Considerations

### Back Button
```csharp
// Trong Game Scene: override back button
void Update()
{
    if (Input.GetKeyDown(KeyCode.Escape))
        UIManager.Instance.TogglePauseMenu();
}
```

### Screen Orientation
```csharp
// Trong Bootstrap.cs
void Awake()
{
    Screen.orientation = ScreenOrientation.Portrait;
    Screen.sleepTimeout = SleepTimeout.NeverSleep; // giữ màn hình sáng khi đang đọc
}
```

### Safe Area (notch support)
```csharp
// Áp dụng safe area cho Canvas root
void ApplySafeArea(RectTransform panel)
{
    var safeArea = Screen.safeArea;
    var anchorMin = safeArea.position;
    var anchorMax = safeArea.position + safeArea.size;
    anchorMin.x /= Screen.width;  anchorMin.y /= Screen.height;
    anchorMax.x /= Screen.width;  anchorMax.y /= Screen.height;
    panel.anchorMin = anchorMin;
    panel.anchorMax = anchorMax;
}
```

### Performance Targets
| Chỉ số | Target | Minimum |
|---|---|---|
| Frame rate | 60 FPS | 30 FPS |
| Memory (RAM) | < 300 MB | < 512 MB |
| APK size | < 100 MB | < 150 MB |
| Load time (cold start) | < 3s | < 5s |
| Save file size | < 50 KB | — |

### Build Settings
- **Rendering:** URP, 2D Renderer
- **Color Space:** Linear
- **Scripting Backend:** IL2CPP
- **API Compatibility:** .NET Standard 2.1
- **Target Architecture:** ARM64 (+ ARMv7 cho thiết bị cũ)
- **Minimum API Level:** Android 9.0 (API 28)
- **Target API Level:** Android 14 (API 34)

---

## 8. Dependency & Third-party

| Package | Mục đích | Nguồn |
|---|---|---|
| DOTween (HOTween v2) | UI animations, fade in/out, typewriter | Unity Asset Store (free) |
| TextMeshPro | Text rendering (đã built-in Unity 6) | Package Manager |
| Unity IAP | In-App Purchase | Package Manager |
| Newtonsoft.Json | JSON serialization cho SaveData | Package Manager |
| Unity Ads (tùy chọn) | Quảng cáo nếu F2P | Package Manager |
