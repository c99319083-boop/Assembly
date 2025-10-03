// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class ManagerUI
{
  public static Sprite GetNationalitySprite(int id)
  {
    if (id == 0)
    {
      int nationalityId = (int) Game.instance.managerCreationSaveData.NationalityID;
      CountryData countryData = Game.instance.g_CountryData[nationalityId];
      return CountryFlagImageController.GetInstance().GetFlagImage(countryData.Code);
    }
    ManagerData managerData;
    return Game.instance.ManagerController.ManagerDataList.TryGetValue(id, out managerData) ? CountryFlagImageController.GetInstance().GetFlagImage(managerData.CountryData().Code) : CountryFlagImageController.GetInstance().GetDefaultSprite();
  }

  public static void SetManagerImage(int id, Image image)
  {
    if (id == 0)
      image.sprite = ImageController.GetInstance().LoadUserManagerImage();
    else
      ImageController.GetInstance().LoadImage(id, image, ImageType.Manager);
  }
}
