// Decompiled with JetBrains decompiler
// Type: DflLicenseHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class DflLicenseHelper
{
  public const DflLicenseHelper.eLicenseType LicenseType = DflLicenseHelper.eLicenseType.Global;

  public static bool IsDflLicensedLeague(eLeagueDataId leagueId)
  {
    return DflLicenseHelper.IsFromLicensedCountry && LeagueData.IsLeagueForDFLLicense(leagueId);
  }

  public static bool IsDflLicensedClub(short clubDataId)
  {
    return DflLicenseHelper.IsFromLicensedCountry && ClubIDData.IsBundesligaTeam((int) clubDataId);
  }

  public static bool IsFromLicensedCountry => true;

  public enum eLicenseType
  {
    None,
    Domestic,
    Global,
  }
}
