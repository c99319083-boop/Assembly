// Decompiled with JetBrains decompiler
// Type: CustomLogoHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public static class CustomLogoHelper
{
  public static bool IsCustomLogoLeague(eLeagueDataId leagueId)
  {
    if (DataPackController.instance.IsCustomLogoForLeague(leagueId))
      return true;
    return !DflLicenseHelper.IsDflLicensedLeague(leagueId) && CustomLogoHelper.IsUsingDefaultDataPack(CustomLogoHelper.GetDataPackID());
  }

  public static bool IsCustomLogoClub(short clubDataID)
  {
    int dataPackId = CustomLogoHelper.GetDataPackID();
    return CustomLogoHelper.IsCustomLogoClub(clubDataID, dataPackId);
  }

  public static bool IsCustomLogoClub(short clubDataID, int dataPackID)
  {
    if (DataPackController.instance.IsCustomLogoForClub(clubDataID))
      return true;
    return !DflLicenseHelper.IsDflLicensedClub(clubDataID) && CustomLogoHelper.IsUsingDefaultDataPack(dataPackID);
  }

  private static bool IsUsingDefaultDataPack(int dataPackID) => dataPackID == 11;

  private static int GetDataPackID()
  {
    return Save.CurrentSlot <= -1 ? App.instance.LoadedDataPackId : Save.DataPackID;
  }

  public static string GetClubCustomLogo(short clubDataId)
  {
    return $"https://smimgs.com/images/logos/clubs/Default-{clubDataId.ToString()}.png";
  }

  public static string GetLeagueCustomLogo(int leagueId)
  {
    return $"https://smimgs.com/images/logos/leagues/Default-{leagueId.ToString()}.png";
  }
}
