using UnityEngine;
using System.Collections.Generic;

public class PhaseController : MonoBehaviour
{
    public enum WorldPhase { PhaseA, PhaseB }

    [Header("Phase Settings")]
    public WorldPhase currentPhase = WorldPhase.PhaseA;
    public KeyCode phaseShiftKey = KeyCode.Q;
    public float phaseShiftCooldown = 0.2f;

    [Header("Phase Sky Colors")]
    public Color phaseASkyColor = new Color(0.15f, 0.35f, 0.55f);
    public Color phaseBSkyColor = new Color(0.55f, 0.2f, 0.15f);

    private float lastShiftTime;
    private List<PhaseObject> phaseObjects = new List<PhaseObject>();

    public static PhaseController Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Start()
    {
        RefreshPhaseObjects();
        ApplyPhaseState();
    }

    void Update()
    {
        if (Input.GetKeyDown(phaseShiftKey) && Time.time - lastShiftTime > phaseShiftCooldown)
        {
            TogglePhase();
            lastShiftTime = Time.time;
        }
    }

    void TogglePhase()
    {
        currentPhase = (currentPhase == WorldPhase.PhaseA) ? WorldPhase.PhaseB : WorldPhase.PhaseA;
        ApplyPhaseState();
    }

    public void RefreshPhaseObjects()
    {
        phaseObjects.Clear();
        phaseObjects.AddRange(FindObjectsByType<PhaseObject>(FindObjectsSortMode.None));
    }

    void ApplyPhaseState()
    {
        foreach (PhaseObject obj in phaseObjects)
        {
            if (obj != null)
                obj.UpdatePhaseState(currentPhase);
        }

        Color targetColor = (currentPhase == WorldPhase.PhaseA) ? phaseASkyColor : phaseBSkyColor;
        if (Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = targetColor;
        }
        RenderSettings.ambientLight = targetColor * 0.8f;
    }

    public void RegisterPhaseObject(PhaseObject obj)
    {
        if (!phaseObjects.Contains(obj))
            phaseObjects.Add(obj);
    }
}
