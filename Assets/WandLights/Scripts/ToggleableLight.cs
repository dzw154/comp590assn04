using UnityEngine;

/// <summary>A lamp the wand can switch on and off. Lives on the lamp root next to its collider.</summary>
public class ToggleableLight : MonoBehaviour, IPointerTarget
{
    [SerializeField] private Light targetLight;

    public bool IsOn => targetLight != null && targetLight.enabled;

    private void Awake()
    {
        if (targetLight == null) targetLight = GetComponentInChildren<Light>(true);
    }

    public void OnPointerHit(PointerTool tool, RaycastHit hit) => Toggle();

    public void Toggle()
    {
        if (targetLight == null) return;
        targetLight.enabled = !targetLight.enabled;
    }
}
