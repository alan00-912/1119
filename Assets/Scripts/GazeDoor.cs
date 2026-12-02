using UnityEngine;

public class GazeDoor : GazeTarget
{
    public Material nextSkybox;       // second 360 room
    public GameObject[] hideOnEnter;  // old room's info points
    public GameObject[] showOnEnter;  // new room's info points

    public override void Activate()
    {
        if (nextSkybox != null)
        {
            RenderSettings.skybox = nextSkybox;
            DynamicGI.UpdateEnvironment();
        }

        foreach (GameObject obj in hideOnEnter)
            if (obj != null) obj.SetActive(false);

        foreach (GameObject obj in showOnEnter)
            if (obj != null) obj.SetActive(true);

        Destroy(gameObject);  // remove the door in the new room
    }
}
