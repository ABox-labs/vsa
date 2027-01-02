using ABox.Vsa.Messages;

namespace Game.App.Features.Board.Slices.ShowBoard;

public sealed record ShowBoardResponse(IReadOnlyList<BoardEntry> Entries): IResponse;
