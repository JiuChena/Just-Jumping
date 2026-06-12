using UnityEngine;

public class StartMain : MonoBehaviour
{
    private static bool openGameSelectOnStart;

    public static void RequestOpenGameSelect()
    {
        openGameSelectOnStart = true;
    }

    private static bool ConsumeOpenGameSelectRequest()
    {
        bool shouldOpen = openGameSelectOnStart;
        openGameSelectOnStart = false;
        return shouldOpen;
    }

    private void Start()
    {
        if (ConsumeOpenGameSelectRequest())
        {
            PanelManager.Instance.PanelDisplay<GameSelectPanel>("GameSelect/", "Game Select Panel", UILayer.Bot);
            return;
        }

        PanelManager.Instance.PanelDisplay<GameTitleStartPanel>("Start/", "Game Title Start Panel", UILayer.Top);
    }
}
