using ABox.Messages.Messages;

namespace Game.App.Features.Players.Slices.JoinGame;

public sealed record JoinGameCommand: Command<JoinGameResponse>
{
    public override string Key => "players/join-game";
}
