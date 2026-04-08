using UnityEngine;

public class MainMenuFacade : MonoBehaviour
{
    public void HostGame()
    {
        var tmp = FindAnyObjectByType<MainMenuMultiplayerUI>();
        tmp.HostDirectIP();
    }
    public void StartGame()
    {
        var tmp = FindAnyObjectByType<MainMenuMultiplayerUI>();
        tmp.StartGameFromLobby();
    }

    public void JoinDirectIp()
    {
        var tmp = FindAnyObjectByType<MainMenuMultiplayerUI>();
        tmp.JoinDirectIP();
    }
    
    public void LeaveLobby()
    {
        var tmp = FindAnyObjectByType<MainMenuMultiplayerUI>();
        tmp.LeaveLobby();
    }
}
