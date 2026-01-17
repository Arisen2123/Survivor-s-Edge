using UnityEngine;

public class MainMenuFacade : MonoBehaviour
{
    public void StartGame()
    {
        var tmp = FindAnyObjectByType<MainMenuMultiplayerUI>();
        tmp.HostDirectIP();
    }

    public void JoinDirectIp()
    {
        var tmp = FindAnyObjectByType<MainMenuMultiplayerUI>();
        tmp.JoinDirectIP();
    }
}
