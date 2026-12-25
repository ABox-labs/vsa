using ABox.Vsa.Presenters;
using Microsoft.AspNetCore.Components;

namespace ABox.Vsa.Blazor.Views;

public abstract class PresenterWatcher: ComponentBase, IDisposable
{
    private Presenter[] watched = [];
    private bool disposed;

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if(disposing)
        {
            disposed = true;
            Unwatch();
        }
    }

    protected void Watch(params Presenter[] presenters)
    {
        if(watched.SequenceEqual(presenters))
        {
            return;
        }
        Unwatch();
        watched = [.. presenters];
        foreach(Presenter presenter in watched)
        {
            presenter.Changed += OnChanged;
        }
    }

    private void Unwatch()
    {
        foreach(Presenter presenter in watched)
        {
            presenter.Changed -= OnChanged;
        }
        watched = [];
    }

    private async void OnChanged()
    {
        if(disposed)
        {
            return;
        }
        try
        {
            await InvokeAsync(StateHasChanged);
        }
        catch(Exception e)
        {
            await DispatchExceptionAsync(e);
        }
    }
}
