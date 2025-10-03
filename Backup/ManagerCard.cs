// Decompiled with JetBrains decompiler
// Type: ManagerCard
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ManagerCard : PersonCard<ManagerData>
{
  [SerializeField]
  private TMP_Text managerName;
  [SerializeField]
  private Image managerImage;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private Image levelIcon;
  [SerializeField]
  private TMP_Text clubName;
  [SerializeField]
  private Image clubLogo;

  public override void Populate(ManagerData managerData)
  {
    this.managerName.SetText(ManagerList.GetName(managerData.Id));
    this.nationality.sprite = ManagerUI.GetNationalitySprite(managerData.Id);
    ManagerUI.SetManagerImage(managerData.Id, this.managerImage);
    this.levelIcon.sprite = ManagerList.GetManagerBadge(managerData.Id).GetSprite();
    if (managerData.ClubId != (short) -1)
    {
      this.clubName.SetText(managerData.Club?.Name);
      ImageController.GetInstance().LoadImage((int) managerData.ClubId, this.clubLogo, ImageType.Club);
    }
    else
    {
      this.clubName.SetText(Translation.GetText(managerData.Status == ManagerStatus.Retired ? "retired" : "unemployed"));
      this.clubLogo.sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.Club);
    }
  }
}
