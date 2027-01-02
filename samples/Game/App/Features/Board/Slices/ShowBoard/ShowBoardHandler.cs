using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Game.App.Plugins.Entities.Domain.Shared;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Board.Slices.ShowBoard;

public sealed class ShowBoardHandler(EntityList entityList): Handler<ShowBoardCommand, ShowBoardResponse>
{
    public override Task<Result<ShowBoardResponse>> HandleAsync(IEnvelope<ShowBoardCommand> envelope)
    {
        return Task.FromResult<Result<ShowBoardResponse>>(new ShowBoardResponse([.. entityList.All.Select(Entry)]));
    }

    private static BoardEntry Entry(Entity entity)
    {
        return new BoardEntry(
            entity.Id,
            entity.GetType().Name,
            entity.Position,
            entity.Attributes[EntityAttributes.Health].Value,
            entity.Attributes[EntityAttributes.Damage].Value,
            entity.Attributes[EntityAttributes.Experience].Value,
            entity.Attributes[EntityAttributes.Level].Value);
    }
}
