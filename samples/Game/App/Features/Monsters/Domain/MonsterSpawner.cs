using ABox.Types.Scan;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Monsters.Domain;

public sealed class MonsterSpawner(TypesOf typesOf, EntityList entityList)
{
    private const int SecondsBetweenMonsters = 3;
    private const int MaximumMonsters = 4;

    private readonly Type[] kinds = [.. typesOf.Of(typeof(Monster)).Select(monster => monster.Implementation).OrderBy(kind => kind.Name, StringComparer.Ordinal)];

    private int seconds;
    private int spawned;

    public void PassSecond()
    {
        seconds++;
        if(seconds % SecondsBetweenMonsters != 0 || entityList.All.OfType<Monster>().Count() >= MaximumMonsters)
        {
            return;
        }
        entityList.Add((Monster)Activator.CreateInstance(kinds[spawned % kinds.Length])!);
        spawned++;
    }
}
