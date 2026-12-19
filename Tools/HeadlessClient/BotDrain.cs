using ContinentOfCY.Shared.Net;

namespace HeadlessClient;

public static class BotDrain
{
    public static async Task RunAsync(TcpGameConnection game, CancellationToken cancellationToken)
    {
        try
        {
            while (await game.ReceiveAsync(cancellationToken) != null)
            {
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (IOException)
        {
        }
    }
}
