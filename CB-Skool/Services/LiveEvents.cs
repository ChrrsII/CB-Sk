namespace CB_Skool.Services;

/// <summary>
/// In-memory "something changed for this user" signal. Interactive components (the bell, the chat page)
/// subscribe and reload. Blazor Server already runs over SignalR, so no separate hub is needed on one server;
/// with several servers, replace this with a hub and a backplane.
/// </summary>
public class LiveEvents
{
    public event Action<string>? UserChanged;

    public void Notify(string userId) => UserChanged?.Invoke(userId);
}
