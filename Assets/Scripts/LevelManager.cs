using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class LevelManager : MonoBehaviour
{
    [Header("UI References (auto-created if null)")]
    public Text gravityIndicatorText;
    public Text phaseIndicatorText;
    public Text levelTitleText;
    public GameObject pausePanel;

    private GravityController gravityController;
    private PhaseController phaseController;
    private bool isPaused = false;
    private Button resumeButton;
    private Button restartButton;
    private Button mainMenuButton;

    void Start()
    {
        gravityController = FindFirstObjectByType<GravityController>();
        phaseController = FindFirstObjectByType<PhaseController>();

        EnsureEventSystem();
        Canvas canvas = EnsureCanvas();
        EnsurePauseUI(canvas);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
    }

    Canvas EnsureCanvas()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
        }
        return canvas;
    }

    void EnsurePauseUI(Canvas canvas)
    {
        if (pausePanel != null) return;

        Transform existing = canvas.transform.Find("PausePanel");
        if (existing != null)
        {
            pausePanel = existing.gameObject;
            resumeButton = existing.Find("ResumeBtn")?.GetComponent<Button>();
            restartButton = existing.Find("RestartBtn")?.GetComponent<Button>();
            mainMenuButton = existing.Find("MainMenuBtn")?.GetComponent<Button>();
        }
        else
        {
            pausePanel = CreatePausePanel(canvas.transform);
        }

        pausePanel.SetActive(false);

        if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
        if (restartButton != null) restartButton.onClick.AddListener(RestartLevel);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(LoadMainMenu);
    }

    void Update()
    {
        if (gravityController != null && gravityIndicatorText != null)
        {
            gravityIndicatorText.text = GravityLabel();
        }
        if (phaseController != null && phaseIndicatorText != null)
        {
            phaseIndicatorText.text = phaseController.currentPhase == PhaseController.WorldPhase.PhaseA
                ? "Phase: <color=#4488cc>BLUE</color> [Q]"
                : "Phase: <color=#cc4422>RED</color> [Q]";
        }

        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();

        if (Input.GetKeyDown(KeyCode.R) && !isPaused)
            RestartLevel();
    }

    string GravityLabel()
    {
        Vector3 d = Physics.gravity.normalized;
        string dir;
        if (Vector3.Dot(d, Vector3.down) > 0.9f) dir = "DOWN";
        else if (Vector3.Dot(d, Vector3.up) > 0.9f) dir = "UP";
        else if (Vector3.Dot(d, Vector3.left) > 0.9f) dir = "LEFT";
        else if (Vector3.Dot(d, Vector3.right) > 0.9f) dir = "RIGHT";
        else if (Vector3.Dot(d, Vector3.forward) > 0.9f) dir = "FWD";
        else if (Vector3.Dot(d, Vector3.back) > 0.9f) dir = "BACK";
        else dir = d.ToString("F2");
        return "Gravity: " + dir + " [E]";
    }

    void TogglePause()
    {
        if (pausePanel == null) return;
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }


    Font GetFont()
    {
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 14);
        if (f == null) f = Font.CreateDynamicFontFromOSFont("Liberation Sans", 14);
        return f;
    }

    GameObject CreatePausePanel(Transform parent)
    {
        Font font = GetFont();
        GameObject panel = NewUI("PausePanel", parent, Vector2.zero, Vector2.one);
        panel.AddComponent<Image>().color = new Color(0, 0, 0, 0.85f);

        GameObject box = NewUI("MenuBox", panel.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        box.GetComponent<RectTransform>().sizeDelta = new Vector2(320, 300);
        box.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        box.AddComponent<Image>().color = new Color(0.08f, 0.08f, 0.12f, 0.95f);

        MakeText("Title", box.transform, "PAUSED", 34, Color.white,
            new Vector2(0, 100), new Vector2(260, 44));

        resumeButton = MakeButton("ResumeBtn", box.transform, "Resume",
            new Vector2(0, 40), new Vector2(230, 48), new Color(0.2f, 0.55f, 0.2f));
        restartButton = MakeButton("RestartBtn", box.transform, "Restart",
            new Vector2(0, -20), new Vector2(230, 48), new Color(0.2f, 0.4f, 0.6f));
        mainMenuButton = MakeButton("MainMenuBtn", box.transform, "Main Menu",
            new Vector2(0, -80), new Vector2(230, 48), new Color(0.55f, 0.25f, 0.15f));

        MakeText("Hint", box.transform, "ESC = close | R = quick restart", 14,
            new Color(0.5f, 0.5f, 0.5f), new Vector2(0, -130), new Vector2(260, 26));

        return panel;
    }

    GameObject NewUI(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return go;
    }

    void MakeText(string name, Transform parent, string text, int size, Color color,
        Vector2 anchoredPos, Vector2 sizeDelta)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = sizeDelta;
        rt.anchoredPosition = anchoredPos;
        Text t = go.GetComponent<Text>();
        t.text = text;
        t.font = GetFont();
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.raycastTarget = false;
    }

    Button MakeButton(string name, Transform parent, string label,
        Vector2 anchoredPos, Vector2 sizeDelta, Color bgColor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = sizeDelta;
        rt.anchoredPosition = anchoredPos;
        go.GetComponent<Image>().color = bgColor;

        Button btn = go.GetComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = bgColor;
        cb.highlightedColor = bgColor * 1.4f;
        cb.pressedColor = bgColor * 0.7f;
        cb.selectedColor = bgColor * 1.2f;
        cb.colorMultiplier = 1f;
        btn.colors = cb;

        GameObject lbl = new GameObject("Label", typeof(RectTransform), typeof(Text));
        lbl.transform.SetParent(go.transform, false);
        RectTransform lrt = lbl.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
        lrt.offsetMin = lrt.offsetMax = Vector2.zero;
        Text lt = lbl.GetComponent<Text>();
        lt.text = label;
        lt.font = GetFont();
        lt.fontSize = 22;
        lt.color = Color.white;
        lt.alignment = TextAnchor.MiddleCenter;
        lt.raycastTarget = false;

        return btn;
    }
}
