using ABox.Messages.Messages;

namespace Game.App.Features.Board.Slices.ShowBoard;

public sealed record ShowBoardCommand: Command<ShowBoardResponse>
{
    public override string Key => "board/show-board";

    public override Effect Effect => Effect.Read;
}
