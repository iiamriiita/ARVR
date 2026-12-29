using UnityEngine;

// Bonus g + h: swaps materials when the grab interactable is selected / deselected.
// OnSelected / OnDeselected are wired to the XR Grab Interactable's
// "Interactable Events" (Select Entered / Select Exited) in the Inspector.
public class ColorOnSelect : MonoBehaviour
{
    [Tooltip("Renderers whose material changes. Bonus g: only this object. Bonus h: this object + a nearby object.")]
    public Renderer[] targets;

    public Material defaultMaterial;   // grey
    public Material selectedMaterial;  // green
    public Material deselectedMaterial; // red

    void Start()
    {
        Apply(defaultMaterial);
    }

    public void OnSelected()
    {
        Apply(selectedMaterial);
    }

    public void OnDeselected()
    {
        Apply(deselectedMaterial);
    }

    void Apply(Material m)
    {
        if (m == null || targets == null) return;
        foreach (var r in targets)
            if (r != null) r.sharedMaterial = m;
    }
}
