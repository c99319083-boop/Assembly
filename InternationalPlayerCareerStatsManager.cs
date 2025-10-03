// Decompiled with JetBrains decompiler
// Type: InternationalPlayerCareerStatsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class InternationalPlayerCareerStatsManager : PlayerCareerStatsManager
{
  private static InternationalPlayerCareerStatsManager instance { get; set; }

  public static InternationalPlayerCareerStatsManager Instance
  {
    get
    {
      if (InternationalPlayerCareerStatsManager.instance == null)
        InternationalPlayerCareerStatsManager.instance = new InternationalPlayerCareerStatsManager();
      return InternationalPlayerCareerStatsManager.instance;
    }
  }

  public override void RecordAllPlayerStats(Fixture fix)
  {
    this.fixture = fix;
    this.RecordAllPlayerStats();
  }

  public bool ArchiveOldSeasons()
  {
    if ((Game.instance.CurrentDate.Month != 12 ? 0 : (Game.instance.CurrentDate.Day == 31 /*0x1F*/ ? 1 : 0)) == 0)
      return false;
    int currentSeasonId = Game.instance.g_season.FindCurrentSeasonID();
    foreach (InternationalPlayer internationalPlayer in InternationalController.Instance.PlayerController.InternationalPlayers.Values)
    {
      InternationalCareerItemRec internationalCareerItemRec = new InternationalCareerItemRec();
      internationalCareerItemRec.PlayerId = internationalPlayer.ID;
      InternationalCareerItemRec _Record = internationalCareerItemRec;
      foreach (StatContainer allStat in internationalPlayer.InternationalCareerStats.SeasonStats.AllStats)
      {
        _Record.Add(allStat, currentSeasonId);
        Game.instance.sqLiteService.internationalCareerTbl.AddItem(_Record);
      }
      internationalPlayer.InternationalCareerStats.SeasonStats.AllStats.Clear();
    }
    return true;
  }

  protected override IPlayerCareerStats GetPlayerCareerStats(int playerId)
  {
    return (IPlayerCareerStats) InternationalController.Instance.PlayerController.CreateOrGetPlayer(Game.playerData(playerId)).InternationalCareerStats;
  }

  protected override short GetPlayerTeamId(int playerId)
  {
    return (short) Game.playerData(playerId).CountryDataId;
  }
}
