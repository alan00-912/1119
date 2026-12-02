using UnityEngine;

// Base class for anything you can select by gazing at it.
// GazeDoor and GazeInfoPoint both inherit from this.
public abstract class GazeTarget : MonoBehaviour
{
    public Color highlightColor = Color.yellow;

    private Renderer rend;
    private Color originalColor;

    protected virtual void Awake()
    {
        rend = GetComponent<Renderer>();
        if (rend != null) originalColor = rend.material.color;
    }

    public void SetHighlighted(bool state)
    {
        if (rend == null) return;
        rend.material.color = state ? highlightColor : originalColor;
    }

    // Runs once the gaze has stayed for the full dwell time.
    public abstract void Activate();
}
