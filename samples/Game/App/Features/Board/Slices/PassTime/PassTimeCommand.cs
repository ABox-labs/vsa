using ABox.Messages.Messages;

namespace Game.App.Features.Board.Slices.PassTime;

public sealed record PassTimeCommand(int Seconds): Command<Unit>
{
    public override string Key => "board/pass-time";
}
