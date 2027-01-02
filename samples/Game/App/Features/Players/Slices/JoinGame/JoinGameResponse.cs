using ABox.Vsa.Messages;
using Game.App.Plugins.Entities.Domain.Shared;

namespace Game.App.Features.Players.Slices.JoinGame;

public sealed record JoinGameResponse(EntityId Player): IResponse;
