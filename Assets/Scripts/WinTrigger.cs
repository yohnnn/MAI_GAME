using UnityEngine;
using UnityEngine.SceneManagement;

public class WinTrigger : MonoBehaviour
{
    [Header("Win Settings")]
    public string nextSceneName = "";
    public float winDelay = 1.5f;

    [Header("Visual")]
    public float pulseSpeed = 3f;
    public float pulseIntensity = 2f;
    public float rotateSpeed = 30f;
    public Color glowColor = Color.yellow;

    private bool triggered = false;
    private Material mat;
    private Color baseEmission;
    private Light beaconLight;

    void Start()
    {
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            mat = rend.material;
            mat.EnableKeyword("_EMISSION");
            baseEmission = glowColor * 0.5f;
            mat.SetColor("_EmissionColor", baseEmission);
        }

        beaconLight = GetComponent<Light>();
        if (beaconLight == null)
        {
            beaconLight = gameObject.AddComponent<Light>();
            beaconLight.type = LightType.Point;
            beaconLight.color = glowColor;
            beaconLight.intensity = 0.8f;
            beaconLight.range = 8f;
        }
    }

    void Update()
    {
        if (triggered || mat == null) return;

        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * 0.5f;
        mat.SetColor("_EmissionColor", baseEmission * pulse * pulseIntensity);
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);

        if (beaconLight != null)
            beaconLight.intensity = 0.5f + Mathf.Sin(Time.time * pulseSpeed) * 0.3f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;

            if (mat != null)
            {
                mat.SetColor("_EmissionColor", glowColor * 4f);
                mat.color = Color.green;
            }
            if (beaconLight != null)
                beaconLight.intensity = 3f;

            Invoke(nameof(Win), winDelay);
        }
    }

    void Win()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
