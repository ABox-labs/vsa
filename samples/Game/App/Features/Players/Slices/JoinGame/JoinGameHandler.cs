using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Game.App.Features.Players.Domain;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Players.Slices.JoinGame;

public sealed class JoinGameHandler(EntityList entityList): Handler<JoinGameCommand, JoinGameResponse>
{
    public override Task<Result<JoinGameResponse>> HandleAsync(IEnvelope<JoinGameCommand> envelope)
    {
        Player player = new();
        entityList.Add(player);
        return Task.FromResult<Result<JoinGameResponse>>(new JoinGameResponse(player.Id));
    }
}
