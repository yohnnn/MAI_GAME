using UnityEngine;

public class PhaseObject : MonoBehaviour
{
    public enum PhaseVisibility
    {
        VisibleInA,
        VisibleInB
    }

    [Header("Phase Settings")]
    public PhaseVisibility visibility = PhaseVisibility.VisibleInA;

    [Header("Object Type")]
    public bool affectColliders = true;
    public bool affectRenderers = true;

    private Renderer[] renderers;
    private Collider[] colliders;

    void Start()
    {
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();

        if (PhaseController.Instance != null)
            PhaseController.Instance.RegisterPhaseObject(this);

        UpdatePhaseState(PhaseController.Instance != null
            ? PhaseController.Instance.currentPhase
            : PhaseController.WorldPhase.PhaseA);
    }

    public void UpdatePhaseState(PhaseController.WorldPhase currentPhase)
    {
        bool isVisible = (visibility == PhaseVisibility.VisibleInA && currentPhase == PhaseController.WorldPhase.PhaseA)
                      || (visibility == PhaseVisibility.VisibleInB && currentPhase == PhaseController.WorldPhase.PhaseB);

        if (affectRenderers)
        {
            foreach (Renderer r in renderers)
            {
                if (r != null)
                    r.enabled = isVisible;
            }
        }

        if (affectColliders)
        {
            foreach (Collider c in colliders)
            {
                if (c != null)
                    c.enabled = isVisible;
            }
        }
    }

    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        if (PhaseController.Instance != null)
            PhaseController.Instance.RefreshPhaseObjects();
    }
}
