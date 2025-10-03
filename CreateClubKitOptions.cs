// Decompiled with JetBrains decompiler
// Type: CreateClubKitOptions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.CreateClub.UI;

#nullable disable
public class CreateClubKitOptions
{
  public static short GetStyleIDFromIndex(KitStyleAssetID index)
  {
    switch (index)
    {
      case KitStyleAssetID.Block:
        return 0;
      case KitStyleAssetID.Halves:
        return 356;
      case KitStyleAssetID.Hoops:
        return 199;
      case KitStyleAssetID.Sleeves:
        return 172;
      case KitStyleAssetID.Stripes:
        return 235;
      default:
        return 0;
    }
  }
}
