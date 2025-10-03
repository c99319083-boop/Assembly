// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.KitCustomisationData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

public class KitCustomisationData
{
  public bool IsHome { get; set; }

  public CreateClubKitData KitData { get; set; }

  public Sprite KitStyleImage { get; set; }

  public Sprite PremiumKitImage { get; set; }

  public KitCustomisationData()
  {
  }

  public KitCustomisationData(bool isHomeKit)
  {
    this.IsHome = isHomeKit;
    this.KitData = isHomeKit ? CreateClubScreen.TempHomeKit : CreateClubScreen.TempAwayKit;
    this.KitStyleImage = (Sprite) null;
    this.PremiumKitImage = (Sprite) null;
  }
}
