// Decompiled with JetBrains decompiler
// Type: FixtureHelpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public static class FixtureHelpers
{
  public static string GetClubShortNameForMatchDay(short clubID, short opponentID)
  {
    Club club1 = Game.clubData(clubID);
    Club club2 = Game.clubData(opponentID);
    return club1.WikiId == (short) 1513 && club2.WikiId == (short) 403 ? "HDH" : club1.ShortName;
  }

  public static string GetInternationalShortNameForMatchDay(short teamID)
  {
    return Game.GetInternationalTeam((CountryAssociationID) teamID).ShortName;
  }
}
