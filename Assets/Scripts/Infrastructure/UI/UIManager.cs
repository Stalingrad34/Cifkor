using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Scripts.UI;
using UnityEngine;
using Zenject;

namespace Infrastructure.UI
{
  public class UIManager : MonoBehaviour
  {
    [SerializeField] private Camera uiCamera;
    [SerializeField] private Canvas guiCanvas;
    [SerializeField] private CanvasHolder canvasHolder;
    [SerializeField] private Transform popupsRoot;

    private IAssetProvider _assetProvider;
    private readonly Dictionary<Type, GUIViewBase> _openedGui = new();
    private readonly Dictionary<Type, PopupViewBase> _openedPopups = new();

    public void Awake()
    {
      DontDestroyOnLoad(gameObject);
    }

    [Inject]
    public void Construct(IAssetProvider assetProvider)
    {
      _assetProvider = assetProvider;
    }

    public TView ShowGUI<TView>() where TView : GUIViewBase
    {
      var prefab = _assetProvider.GetGUI<TView>();
      var view = Instantiate(prefab, guiCanvas.transform);
      _openedGui[typeof(TView)] = view;
      return view;
    }

    public void HideGUI<TView>() where TView : GUIViewBase
    {
      if (_openedGui.TryGetValue(typeof(TView), out var view))
      {
        Destroy(view.gameObject);
        _openedGui.Remove(typeof(TView));
      }
    }

    public TView ShowPopup<TView>() where TView : PopupViewBase
    {
      var prefab = _assetProvider.GetPopup<TView>();
      var canvas = GetPopupCanvas();
      var view = Instantiate(prefab, guiCanvas.transform, false);
      
      view.SetCanvasHolder(canvas);
      _openedPopups[typeof(TView)] = view;
      
      var showTween = view.GetShowTween();
      showTween.Play();
      
      return view;
    }

    public void HidePopup<TView>() where TView : PopupViewBase
    {
      if (_openedPopups.TryGetValue(typeof(TView), out var view))
      {
        _openedPopups.Remove(typeof(TView));
        
        var hideTween = view.GetHideTween();
        hideTween.OnComplete(() => Destroy(view.gameObject));
        hideTween.Play();
      }
    }
    
    private CanvasHolder GetPopupCanvas()
    {
      var canvas = Instantiate(canvasHolder, popupsRoot);
      canvas.name = $"Canvas {_openedPopups.Count}";
      canvas.SetCamera(uiCamera);

      return canvas;
    }
  }
}