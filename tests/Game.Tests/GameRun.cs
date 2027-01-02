using ABox.Composition;
using ABox.Composition.Microsoft;
using ABox.Composition.Scopes;
using ABox.Messages.Bus;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Messages;
using Game.App.Features.Board.Slices.PassTime;
using Game.App.Features.Board.Slices.ShowBoard;
using Game.App.Features.Players.Slices.JoinGame;
using Game.App.Plugins.Entities.Domain.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace Game.Tests;

internal sealed class GameRun: IAsyncDisposable
{
    private readonly OwnedScope root;
    private readonly OwnedScope scope;
    private readonly IBus bus;

    private GameRun()
    {
        root = new CompositionRoot().Detect(typeof(PassTimeCommand).Assembly).Build(new MicrosoftBridge());
        scope = root.CreateChild();
        bus = scope.Services.GetRequiredService<IBus>();
    }

    public EntityId Player { get; private set; } = new(Guid.Empty);

    public static async Task<GameRun> StartAsync()
    {
        GameRun gameRun = new();
        gameRun.Player = (await gameRun.SendAsync(new JoinGameCommand())).Player;
        return gameRun;
    }

    public async Task<TResponse> SendAsync<TResponse>(IMessage<TResponse> message)
    {
        Result<TResponse> result = await bus.Send(message);
        Assert.That(result.Error, Is.Null);
        return result.Value;
    }

    public async Task<string?> ErrorOfAsync<TResponse>(IMessage<TResponse> message)
    {
        return (await bus.Send(message)).Error?.Code;
    }

    public async Task<IReadOnlyList<BoardEntry>> BoardAsync()
    {
        return (await SendAsync(new ShowBoardCommand())).Entries;
    }

    public async Task<BoardEntry> PlayerEntryAsync()
    {
        return (await BoardAsync()).Single(entry => entry.EntityId == Player);
    }

    public async ValueTask DisposeAsync()
    {
        await scope.DisposeAsync();
        await root.DisposeAsync();
    }
}
