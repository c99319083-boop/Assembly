// Decompiled with JetBrains decompiler
// Type: GameCanvas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class GameCanvas : MonoBehaviour
{
  private CanvasGroup canvasGroup;

  private void Awake()
  {
    this.canvasGroup = this.GetComponent<CanvasGroup>();
    this.GetComponent<CanvasScaler>().SetCanvasReferenceSize();
    if (Save.SaveSlotLoaded)
      return;
    this.LoadLandingScreen();
  }

  private void OnEnable()
  {
    EventManager.Instance.Subscribe<OnModalPanelCreatedEvent>(new Action<OnModalPanelCreatedEvent>(this.OnModalPanelCreated));
    EventManager.Instance.Subscribe<OnModalPanelDestroyedEvent>(new Action<OnModalPanelDestroyedEvent>(this.OnModalPanelDestroyed));
    TutorialData.OnTutorialDisplayed += new System.Action(this.EnableCanvasGroup);
  }

  private void OnDisable()
  {
    EventManager.Instance.Unsubscribe<OnModalPanelCreatedEvent>(new Action<OnModalPanelCreatedEvent>(this.OnModalPanelCreated));
    EventManager.Instance.Unsubscribe<OnModalPanelDestroyedEvent>(new Action<OnModalPanelDestroyedEvent>(this.OnModalPanelDestroyed));
    TutorialData.OnTutorialDisplayed -= new System.Action(this.EnableCanvasGroup);
  }

  private void Start()
  {
    this.GetComponent<Canvas>().worldCamera = DontDestroySingleton<SceneController>.Instance.MainCamera;
  }

  private void OnModalPanelCreated(OnModalPanelCreatedEvent eventArgs) => this.DisableCanvasGroup();

  private void OnModalPanelDestroyed(OnModalPanelDestroyedEvent eventArgs)
  {
    this.EnableCanvasGroup();
  }

  private void DisableCanvasGroup() => this.ToggleCanvasGroup(false);

  private void EnableCanvasGroup() => this.ToggleCanvasGroup(true);

  private void LoadLandingScreen()
  {
    UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("GameLanding_Screen"), this.transform);
  }

  private void ToggleCanvasGroup(bool enable) => this.canvasGroup.alpha = enable ? 1f : 0.0f;
}
