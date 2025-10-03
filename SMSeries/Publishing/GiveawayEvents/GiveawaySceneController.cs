// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.GiveawayEvents.GiveawaySceneController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.Publishing.GiveawayEvents;

public class GiveawaySceneController : MonoBehaviour
{
  private void Start()
  {
    GameObject gameObject = Object.Instantiate<GameObject>(Resources.Load<GameObject>(this.GetScenePrefabName()));
    gameObject.transform.SetParent(this.transform);
    gameObject.GetComponent<GiveawayScene3D>().Populate();
  }

  private string GetScenePrefabName()
  {
    string scenePrefabName;
    switch (GiveawayEvent.ActiveEventId)
    {
      case "sm25_halloween_event":
        scenePrefabName = "GiveawayEvent_Halloween_Scene";
        break;
      case "sm25_xmas_event":
        scenePrefabName = "GiveawayEvent_Xmas_Scene";
        break;
      default:
        scenePrefabName = "GiveawayEvent_Scene";
        break;
    }
    return scenePrefabName;
  }
}
