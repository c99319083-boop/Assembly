// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamShirtIcon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class TeamShirtIcon : MonoBehaviour
{
  [SerializeField]
  private Image baseImage;
  [SerializeField]
  private Image halves;
  [SerializeField]
  private Image hoops;
  [SerializeField]
  private Image sleeves;
  [SerializeField]
  private Image stripes;

  public void Populate(TeamShirtData shirtData)
  {
    this.baseImage.color = shirtData.PrimaryColour;
    if (shirtData.KitStyle == ClubKitStyle.Block)
      return;
    Image kitStyleImage = this.GetKitStyleImage(shirtData.KitStyle);
    kitStyleImage.color = shirtData.SecondaryColour;
    kitStyleImage.gameObject.SetActive(true);
  }

  private Image GetKitStyleImage(ClubKitStyle kitStyle)
  {
    switch (kitStyle)
    {
      case ClubKitStyle.Stripes:
        return this.stripes;
      case ClubKitStyle.Sleeves:
        return this.sleeves;
      case ClubKitStyle.HalfHalf:
        return this.halves;
      case ClubKitStyle.Hoops:
        return this.hoops;
      default:
        return (Image) null;
    }
  }
}
