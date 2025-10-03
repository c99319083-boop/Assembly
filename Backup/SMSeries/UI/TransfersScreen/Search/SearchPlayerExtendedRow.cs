// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.Search.SearchPlayerExtendedRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.Search;

public class SearchPlayerExtendedRow : SearchPlayerRow
{
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private TMP_Text teamName;

  public override void Populate(PlayerData playerData)
  {
    if (!playerData.IsFreeAgent)
    {
      ImageController.GetInstance().LoadImage((int) playerData.ClubId, this.teamImage, ImageType.Club);
      this.teamName.SetText(playerData.ClubData.Name);
    }
    else
      this.teamName.SetText(Translation.GetText("free-agent"));
    base.Populate(playerData);
  }
}
