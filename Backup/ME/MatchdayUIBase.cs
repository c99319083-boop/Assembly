// Decompiled with JetBrains decompiler
// Type: ME.MatchdayUIBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.MatchdayEvent;
using UnityEngine;

#nullable disable
namespace ME;

public class MatchdayUIBase
{
  protected MatchdayEventManager uiEvents;
  protected MatchdayEventManager events;
  protected MatchdayData matchdayData;

  public SeController seController { get; private set; }

  public Canvas matchCanvas { get; private set; }

  public static GameObject matchOverlayObject { get; protected set; }

  public static MatchOverlay matchOverlayComponent { get; protected set; }

  public GameObject topPanel { get; protected set; }

  public static GameObject tacticsScreen { get; protected set; }

  public static GameObject overviewScreen { get; protected set; }

  public static GameObject backgroundElements { get; protected set; }

  public GameObject matchOverviewScreen { get; protected set; }

  public static GameObject postMatchScreen { get; protected set; }

  public MatchdayUIBase()
  {
    this.matchdayData = MatchdayData.instance;
    this.uiEvents = this.matchdayData.uiEvents;
    this.events = this.matchdayData.events;
    this.uiEvents.AddListener<ControllerReadyForUI>(new MatchdayEventManager.EventDelegate<ControllerReadyForUI>(this.OnControllerReadyForUI));
    this.uiEvents.AddListener<SetAndShowMatchOver>(new MatchdayEventManager.EventDelegate<SetAndShowMatchOver>(this.OnShowMatchOverDialog));
    this.uiEvents.AddListener<MatchStartOutro>(new MatchdayEventManager.EventDelegate<MatchStartOutro>(this.OnMatchOutroStart));
  }

  public virtual void Load(Canvas matchCanvas) => this.matchCanvas = matchCanvas;

  public virtual void OnMatchOutroStart(MatchStartOutro e)
  {
  }

  public virtual void OnControllerReadyForUI(ControllerReadyForUI e)
  {
  }

  public virtual void OnShowMatchOverDialog(SetAndShowMatchOver e)
  {
  }

  public virtual void Destroy()
  {
    this.uiEvents.RemoveListener<ControllerReadyForUI>(new MatchdayEventManager.EventDelegate<ControllerReadyForUI>(this.OnControllerReadyForUI));
    this.uiEvents.RemoveListener<SetAndShowMatchOver>(new MatchdayEventManager.EventDelegate<SetAndShowMatchOver>(this.OnShowMatchOverDialog));
    this.uiEvents.RemoveListener<MatchStartOutro>(new MatchdayEventManager.EventDelegate<MatchStartOutro>(this.OnMatchOutroStart));
  }
}
