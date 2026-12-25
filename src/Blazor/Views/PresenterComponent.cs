using ABox.Vsa.Presenters;
using Microsoft.AspNetCore.Components;

namespace ABox.Vsa.Blazor.Views;

public abstract class PresenterComponent<T>: PresenterWatcher where T : Presenter
{
    [Parameter, EditorRequired]
    public T Presenter { get; set; } = default!;

    protected override void OnParametersSet()
    {
        Watch(Presenter);
    }
}
