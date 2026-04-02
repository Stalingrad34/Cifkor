using System;
using System.Collections.Generic;

namespace Infrastructure.UI
{
  public abstract class GUIPresenter
  {
    protected List<IDisposable> Disposables = new ();

    public virtual void Dispose()
    {
      Disposables.ForEach(d => d.Dispose());
    }
  }
  
  public abstract class GUIPresenter<TModel, TView> : GUIPresenter where TModel : GUIModel where TView : GUIViewBase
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