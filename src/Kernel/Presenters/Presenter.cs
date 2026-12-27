using ABox.Messages.Behaviours;
using ABox.Messages.Bus;
using ABox.Messages.Envelopes.Results;

namespace ABox.Vsa.Presenters;

public abstract class Presenter(IBus bus): IBehaviour
{
    public event Action? Changed;

    public virtual TriggerScope? Scope => null;

    public virtual int Priority => 0;

    protected IBus Bus => bus;

    protected Task<Result> Show()
    {
        return Show(Result.Success);
    }

    protected Task<Result> Show(Result result)
    {
        Changed?.Invoke();
        return Task.FromResult(result);
    }

    protected async Task Run(OpState operation, Func<Task<Error?>> body)
    {
        operation.Busy = true;
        operation.Error = null;
        Changed?.Invoke();
        try
        {
            operation.Error = (await body())?.Message;
        }
        finally
        {
            operation.Busy = false;
            Changed?.Invoke();
        }
    }
}
