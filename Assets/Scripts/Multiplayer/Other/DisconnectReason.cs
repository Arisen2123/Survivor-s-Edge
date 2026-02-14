public static class DisconnectReason
{
    // True = the local user intentionally left (ReturnToMenu/LeaveLobby).
    // False = session ended externally (host terminated / connection lost).
    public static bool LocalUserInitiated = true;

    public static bool ExpectedRefusal = false;

    public static void Reset()
    {
        LocalUserInitiated = false;
        ExpectedRefusal = false;
    }
}