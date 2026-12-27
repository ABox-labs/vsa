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
}
