using System;
using System.IO;
using System.Text;
using System.Globalization;
using UnityEngine;

public class GazeAwayLogger : MonoBehaviour
{
    [Header("Output directory")]
    [Tooltip("若勾選則寫入這個資料夾；支援絕對路徑")]
    public bool useCustomDirectory = true;
    [Tooltip("自訂輸出資料夾")]
    public string customDirectory = @"D:\chengsinhan\unityProject\bomURP\Assets\TXT";

    [Header("Gaze source & target")]
    [Tooltip("通常是主相機或眼睛的 Transform（以其 forward 發射視線）")]
    public Transform eyeOrigin;
    [Tooltip("代表『書頁』的 Collider（Ray 擊中它才視為正在看書）")]
    public Collider bookCollider;
    [Tooltip("視線的最遠檢測距離（請與你現有設定一致）")]
    public float rayDistance = 1.0f;
    [Tooltip("可選：限制 Raycast 的圖層")]
    public LayerMask layerMask = ~0;

    [Header("Debounce / robustness")]
    [Tooltip("小於此秒數的短暫離開不記錄（去抖）")]
    public float minAwayDuration = 0.2f;

    [Header("File naming (依題意組成)")]
    [Tooltip("受測者編號（數字）")]
    public int subjectId = 1;

    public enum StoryType { 砂之器, 第一律法, 地海巫師 }
    public StoryType storyType = StoryType.砂之器;

    public enum PartType { 第一部分, 第二部分, 第三部分 }
    public PartType part = PartType.第一部分;

    public enum ConditionType { HiFi, LowFi, Baseline } // H/L/B
    public ConditionType condition = ConditionType.HiFi;

    [Tooltip("第幾次（數字），例如本次實驗/關卡第幾輪）")]
    public int runIndex = 1;

    [Header("Optional override")]
    [Tooltip("是否自訂完整檔名（含副檔名），若勾選則忽略上面四段式命名")]
    public bool overrideFileName = false;
    public string customFileName = "custom_name.txt";

    [Header("What to log")]
    public bool logWallClockTime = true;   // DateTime.Now
    public bool logUnityTime = true;       // Time.time
    public bool echoToConsole = true;

    [Header("Panoramic material to inspect")]
    [Tooltip("指向你使用的 SwitchPanoramicURP 材質")]
    public Material panoramicMaterial;
    [Tooltip("Panorama 1 的屬性名稱（預設 _Tex1）")]
    public string pano1Property = "_Tex1";
    [Tooltip("Panorama 2 的屬性名稱（預設 _Tex2）")]
    public string pano2Property = "_Tex2";

    [Header("Context")]
    [Tooltip("拖進 PageChange 以記錄目前頁面 index")]
    public PageChange pageChange;

#if UNITY_EDITOR
    [Tooltip("Editor 中記錄素材檔名（含副檔名），需使用 AssetDatabase")]
    public bool editorUseAssetFileName = true;
#endif

    private string _filePath;
    private StreamWriter _writer;

    // Gaze state
    private bool _isOnBook = false;
    private bool _hasAwayOpen = false;
    private float _awayStartTimeGame = -1f;
    private DateTime _awayStartWallClock;
    private int _awayCount = 0;
    private double _totalAwayDuration = 0.0; // 累計 off-book 持續秒數

    void Start()
    {
        if (eyeOrigin == null)
        {
            var cam = Camera.main;
            if (cam != null) eyeOrigin = cam.transform;
        }

        if (eyeOrigin == null)
        {
            Debug.LogError("[GazeAwayLogger] 請指定 Eye Origin。");
            enabled = false;
            return;
        }
        if (bookCollider == null)
        {
            Debug.LogError("[GazeAwayLogger] 請指定 Book Collider。");
            enabled = false;
            return;
        }

        PrepareFile();
        WriteHeader();

        // 初始化當前「是否在看書」
        _isOnBook = CheckOnBook();
    }

    void Update()
    {
        bool nowOnBook = CheckOnBook();

        // 看書 -> 沒看書：開始離開
        if (_isOnBook && !nowOnBook)
        {
            _hasAwayOpen = true;
            _awayStartTimeGame = Time.time;
            _awayStartWallClock = DateTime.Now;
        }

        // 沒看書 -> 看書：結束離開並記錄
        if (!_isOnBook && nowOnBook)
        {
            if (_hasAwayOpen)
            {
                float endT = Time.time;
                float dur = endT - _awayStartTimeGame;
                if (dur >= minAwayDuration)
                {
                    _awayCount++;
                    LogOneAway(_awayCount, _awayStartWallClock, _awayStartTimeGame, DateTime.Now, endT, dur);
                }
                _hasAwayOpen = false;
            }
        }

        _isOnBook = nowOnBook;
    }

    void OnApplicationQuit()
    {
        FinalizeOpenAwayIfAny();
        CloseFile();
    }

    void OnDisable()
    {
        FinalizeOpenAwayIfAny();
        CloseFile();
    }

    private bool CheckOnBook()
    {
        Ray ray = new Ray(eyeOrigin.position, eyeOrigin.forward);
        if (Physics.Raycast(ray, out var hit, rayDistance, layerMask, QueryTriggerInteraction.Collide))
        {
            if (hit.collider == bookCollider) return true;
            if (hit.collider.transform.IsChildOf(bookCollider.transform)) return true;
        }
        return false;
    }

    private void PrepareFile()
    {
        // 產生檔名
        string fileName;
        if (overrideFileName)
            fileName = string.IsNullOrWhiteSpace(customFileName) ? "log.txt" : customFileName;
        else
            fileName = $"{subjectId}_{storyType}_{part}_{condition}_{runIndex}.txt";

        foreach (var c in Path.GetInvalidFileNameChars()) fileName = fileName.Replace(c, '_');

        // 解析輸出資料夾
        string dir;
        if (useCustomDirectory && !string.IsNullOrWhiteSpace(customDirectory))
        {
            dir = customDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
        else
        {
#if UNITY_EDITOR
            var projectRoot = Directory.GetParent(Application.dataPath).FullName;
            dir = Path.Combine(projectRoot, "TXT");
#else
            dir = Application.persistentDataPath;
#endif
        }

        try { Directory.CreateDirectory(dir); }
        catch (Exception e)
        {
            Debug.LogError($"[GazeAwayLogger] 無法建立資料夾：{dir}\n{e}\n改用 persistentDataPath。");
            dir = Application.persistentDataPath;
            Directory.CreateDirectory(dir);
        }

        _filePath = Path.Combine(dir, fileName);

        try
        {
            _writer = new StreamWriter(_filePath, true, Encoding.UTF8);
            _writer.AutoFlush = true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[GazeAwayLogger] 無法寫入：{_filePath}\n{e}\n改用 persistentDataPath。");
            dir = Application.persistentDataPath;
            Directory.CreateDirectory(dir);
            _filePath = Path.Combine(dir, fileName);
            _writer = new StreamWriter(_filePath, true, Encoding.UTF8);
            _writer.AutoFlush = true;
        }

        if (echoToConsole) Debug.Log($"[GazeAwayLogger] Logging to: {_filePath}");
    }

    private void WriteHeader()
    {
        if (_writer == null) return;

        // 表頭用反斜線分隔；資料行用 Tab 分隔
        string header =
$@"==== Eye-off-book log ====
Subject: {subjectId}
Type: {storyType}
Part: {part}
Condition: {condition}
RunIndex: {runIndex}
RayDistance: {rayDistance} m
MinAwayDuration: {minAwayDuration} s
StartAt: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}
UnityVersion: {Application.unityVersion}
Product: {Application.productName}
Scene: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}
PanoramicMat: {(panoramicMaterial != null ? panoramicMaterial.name : "None")}
---------------------------
#\StartTime\EndTime\GameStart(s)\GameEnd(s)\Dur(s)\Panorama1\Panorama2\Index
";
        _writer.WriteLine(header);
    }

    private void LogOneAway(int idx, DateTime wallStart, float gameStart, DateTime wallEnd, float gameEnd, float duration)
    {
        string pano1 = GetPanoramaFileLabel(panoramicMaterial, pano1Property);
        string pano2 = GetPanoramaFileLabel(panoramicMaterial, pano2Property);
        string pageIdx = pageChange != null
            ? pageChange.index.ToString(CultureInfo.InvariantCulture)
            : "NA";

        // 累計總離開秒數
        _totalAwayDuration += duration;

        string startStr = logWallClockTime ? wallStart.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) : "NA";
        string endStr = logWallClockTime ? wallEnd.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) : "NA";
        string gStart = logUnityTime ? gameStart.ToString("F3", CultureInfo.InvariantCulture) : "NA";
        string gEnd = logUnityTime ? gameEnd.ToString("F3", CultureInfo.InvariantCulture) : "NA";

        // 資料行用 Tab 分隔，欄位順序與表頭一致
        string line = string.Join("\t", new string[] {
            idx.ToString(CultureInfo.InvariantCulture),
            startStr,
            endStr,
            gStart,
            gEnd,
            duration.ToString("F3", CultureInfo.InvariantCulture),
            pano1,
            pano2,
            pageIdx
        });

        _writer.WriteLine(line);

        if (echoToConsole)
            Debug.Log($"[GazeAwayLogger] #{idx} off-book {duration:F3}s (P1={pano1}, P2={pano2}, Index={pageIdx})");
    }

    // 回傳貼圖的「檔名」：Editor 可取到 .png/.jpg 檔名；打包後回傳 Texture 物件名
    private string GetPanoramaFileLabel(Material mat, string propertyName)
    {
        if (mat == null || string.IsNullOrEmpty(propertyName) || !mat.HasProperty(propertyName))
            return "None";

        var tex = mat.GetTexture(propertyName);
        if (tex == null) return "None";

        string label = tex.name; // 預設用 Unity 物件名

#if UNITY_EDITOR
        if (editorUseAssetFileName)
        {
            try
            {
                string path = UnityEditor.AssetDatabase.GetAssetPath(tex);
                if (!string.IsNullOrEmpty(path))
                {
                    // 只取檔名含副檔名
                    label = Path.GetFileName(path);
                }
            }
            catch { /* 取不到時退回物件名 */ }
        }
#endif
        return label;
    }

    private void FinalizeOpenAwayIfAny()
    {
        // 若退出前仍未回到書面，補一筆到當前時間
        if (_hasAwayOpen)
        {
            float endT = Time.time;
            float dur = endT - _awayStartTimeGame;
            if (dur >= minAwayDuration)
            {
                _awayCount++;
                LogOneAway(_awayCount, _awayStartWallClock, _awayStartTimeGame, DateTime.Now, endT, dur);
            }
            _hasAwayOpen = false;
        }
    }

    private void CloseFile()
    {
        if (_writer != null)
        {
            double avg = (_awayCount > 0) ? (_totalAwayDuration / _awayCount) : 0.0;

            _writer.WriteLine(
                $"-- EndOfRun | total_off_book={_awayCount} | " +
                $"total_off_book_duration={_totalAwayDuration.ToString("F3", CultureInfo.InvariantCulture)} | " +
                $"average_off_book_duration={avg.ToString("F3", CultureInfo.InvariantCulture)} | " +
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}"
            );

            _writer.Flush();
            _writer.Close();
            _writer.Dispose();
            _writer = null;
        }
    }
}
