// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.TransfersScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen;

public class TransfersScreen : ScreenBase
{
  [SerializeField]
  private Toggle worldTransfersToggle;
  [SerializeField]
  private Toggle clubTransfersToggle;
  [SerializeField]
  private Toggle shortlistToggle;
  [SerializeField]
  private Toggle searchToggle;
  [SerializeField]
  private Toggle advancedSearchToggle;

  protected override void OnEnable()
  {
    base.OnEnable();
    this.clubTransfersToggle.gameObject.SetActive(global::UI.IsClubMode);
    this.shortlistToggle.gameObject.SetActive(global::UI.IsClubMode);
  }

  protected override void OnScreenChange(int screenID, object optionalScreenData = null)
  {
    switch (screenID)
    {
      case 6:
      case 50:
      case 92:
        this.SelectToggle(this.searchToggle);
        break;
      case 40:
        this.SelectToggle(this.clubTransfersToggle);
        break;
      case 46:
        this.SelectToggle(this.shortlistToggle);
        break;
      case 71:
        this.SelectToggle(this.worldTransfersToggle);
        break;
      case 214:
        this.SelectToggle(this.advancedSearchToggle);
        break;
    }
  }
}
