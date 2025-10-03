// Decompiled with JetBrains decompiler
// Type: SponsorUIData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SponsorUIData
{
  public static string GetName(int id)
  {
    string name;
    switch (id)
    {
      case 1:
        name = "Sport Social";
        break;
      case 2:
        name = "Spud Bros";
        break;
      case 3:
        name = "Undr The Cosh";
        break;
      case 4:
        name = "SpecialEffect";
        break;
      default:
        name = "UNKNOWN";
        break;
    }
    return name;
  }

  public static string GetLogoFileName(int id) => "KitBanners/" + SponsorUIData.GetName(id);
}
