using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using Game.App.Features.Players.Slices.GainExperience;
using Game.App.Features.Skills.Domain;
using Game.App.Features.Skills.Domain.Content;
using Game.App.Plugins.Entities.Model;

namespace Game.App.Features.Skills.Slices.UnlockSkills;

public sealed class UnlockSkillsHandler(EntityList entityList): Handler<LevelReached>
{
    public override Task<Result> HandleAsync(IEnvelope<LevelReached> envelope)
    {
        if(entityList.Find(envelope.Message.EntityId) is Entity entity)
        {
            foreach(Skill skill in AllSkills.Skills.Where(skill => skill.Level == envelope.Message.Level))
            {
                skill.ApplyTo(entity);
            }
        }
        return Task.FromResult(Result.Success);
    }
}
