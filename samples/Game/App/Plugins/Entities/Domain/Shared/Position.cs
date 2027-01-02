namespace Game.App.Plugins.Entities.Domain.Shared;

public sealed record Position(int X, int Y)
{
    public int DistanceTo(Position other)
    {
        return Math.Max(Math.Abs(other.X - X), Math.Abs(other.Y - Y));
    }

    public Position StepTo(Position other)
    {
        return new Position(X + Math.Sign(other.X - X), Y + Math.Sign(other.Y - Y));
    }
}
