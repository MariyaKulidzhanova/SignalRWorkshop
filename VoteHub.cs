using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Threading.Tasks;

public class VoteHub : Hub
{
    private static readonly ConcurrentDictionary<string, int> Votes =
        new ConcurrentDictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["A"] = 0,
            ["B"] = 0,
            ["C"] = 0
        };

    public Task SendVote(string option)
    {
        if (string.IsNullOrWhiteSpace(option)) option = "A";
        Votes.AddOrUpdate(option, 1, (_, old) => old + 1);
        return Clients.All.SendAsync("UpdateCounts", Votes);
    }

    public Task SendMessage(string user, string text)
        => Clients.All.SendAsync("ReceiveMessage", user, text);

    public override Task OnConnectedAsync()
    {
        // При подключении клиенту отправляем текущие счётчики
        return Clients.Caller.SendAsync("UpdateCounts", Votes);
    }
}
