using ABox.Umpire.Architectures.Placements.Steps;
using ABox.Umpire.Architectures.Relations.Steps;

namespace ABox.Vsa.Rules.Messages;

public static class MessageSteps
{
    public static void AreHandledOnce(this TypeSubject typeSubject)
    {
        typeSubject.Then(new HandledOnce());
    }

    public static void AreHandledInTheirSlice(this TypeSubject typeSubject)
    {
        typeSubject.Then(new HandledInItsSlice());
    }

    public static void HasOneKindOfMessage(this PlaceSubject placeSubject)
    {
        placeSubject.Then(new OneKindOfMessage());
    }
}
