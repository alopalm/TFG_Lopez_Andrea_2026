using UnityEngine;

public class SessionManager : PersistentSingleton<SessionManager>
{
    public SessionConfig CurrentConfig;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        if (CurrentConfig == null)
            CurrentConfig = new SessionConfig();
    }
}