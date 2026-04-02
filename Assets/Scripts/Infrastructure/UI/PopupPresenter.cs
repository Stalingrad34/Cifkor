using System;
using System.Collections.Generic;
using Game.Scripts.UI;
using UniRx;

namespace Infrastructure.UI
{
  public abstract class PopupPresenter
  {
    public readonly ReactiveCommand Close = new();
    protected List<IDisposable> Disposables = new ();

    public virtual void Dispose()
    {
      Disposables.ForEach(d => d.Dispose());
    }
  }
  
  public abstract class PopupPresenter<TModel, TView> : PopupPresenter where TModel : PopupModel where TView : PopupViewBase
  {
    protected TModel Model;
    protected TView View;

    public void Init(TModel model, TView view)
    {
      View = view;
      Model = model;
      Bind();
    }

    protected abstract void Bind();
  }
}