using Game.App.Features.Board.Slices.PassTime;
using Game.App.Features.Board.Slices.ShowBoard;
using Game.App.Features.Equipment.Slices.EquipItem;
using Game.App.Features.Equipment.Slices.UnequipItem;
using Game.App.Features.Players.Slices.AttackNearest;

namespace Game.Tests;

public sealed class GameTests
{
    [Test]
    public async Task Monsters_spawn_every_three_seconds_up_to_the_limit()
    {
        await using GameRun gameRun = await GameRun.StartAsync();

        await gameRun.SendAsync(new PassTimeCommand(6));
        Assert.That(await KindsAsync(gameRun), Is.EqualTo(new[] { "Player", "Archer", "Goblin" }));

        await gameRun.SendAsync(new EquipItemCommand(gameRun.Player, "Shield"));
        await gameRun.SendAsync(new PassTimeCommand(9));
        Assert.That(await KindsAsync(gameRun), Has.Exactly(4).Not.EqualTo("Player"));
    }

    [Test]
    public async Task Item_changes_an_attribute_until_it_is_removed()
    {
        await using GameRun gameRun = await GameRun.StartAsync();

        await gameRun.SendAsync(new EquipItemCommand(gameRun.Player, "Sword"));
        Assert.That((await gameRun.PlayerEntryAsync()).Damage, Is.EqualTo(5));

        await gameRun.SendAsync(new UnequipItemCommand(gameRun.Player, "Sword"));
        Assert.That((await gameRun.PlayerEntryAsync()).Damage, Is.EqualTo(3));
    }

    [Test]
    public async Task Slot_holds_one_item()
    {
        await using GameRun gameRun = await GameRun.StartAsync();
        await gameRun.SendAsync(new EquipItemCommand(gameRun.Player, "Sword"));

        Assert.That(await gameRun.ErrorOfAsync(new EquipItemCommand(gameRun.Player, "Sword")), Is.EqualTo("equipment.slot_in_use"));
    }

    [Test]
    public async Task Player_gains_levels_and_skills_from_monsters()
    {
        await using GameRun gameRun = await GameRun.StartAsync();
        await gameRun.SendAsync(new EquipItemCommand(gameRun.Player, "Sword"));
        await gameRun.SendAsync(new EquipItemCommand(gameRun.Player, "Shield"));

        for(int second = 1; second <= 20; second++)
        {
            await gameRun.SendAsync(new PassTimeCommand(1));
            await gameRun.SendAsync(new AttackNearestCommand(gameRun.Player));
            await TestContext.Out.WriteLineAsync($"{second,2}s {string.Join(" | ", (await gameRun.BoardAsync()).Select(Text))}");
        }

        BoardEntry player = await gameRun.PlayerEntryAsync();
        using(Assert.EnterMultipleScope())
        {
            Assert.That(player.Level, Is.GreaterThanOrEqualTo(3));
            Assert.That(player.Damage, Is.EqualTo(7));
        }
    }

    private static async Task<IEnumerable<string>> KindsAsync(GameRun gameRun)
    {
        return (await gameRun.BoardAsync()).Select(entry => entry.Kind);
    }

    private static string Text(BoardEntry entry)
    {
        return $"{entry.Kind} ({entry.Position.X},{entry.Position.Y}) health {entry.Health} level {entry.Level}";
    }
}
