using UnityEngine;

public class OrientationManager : MonoBehaviour
{
    public GameObject contactUsPanel; // Reference to your "Contact Us" panel

    void Update()
    {
        if (contactUsPanel.activeSelf)
        {
            // If the "Contact Us" panel is open, set orientation to Portrait
            Screen.orientation = ScreenOrientation.Portrait;
        }
        else
        {
            // Otherwise, set orientation back to Landscape
            Screen.orientation = ScreenOrientation.LandscapeRight;
        }
    }
}
