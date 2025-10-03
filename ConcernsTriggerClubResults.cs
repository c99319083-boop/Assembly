// Decompiled with JetBrains decompiler
// Type: ConcernsTriggerClubResults
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ConcernsTriggerClubResults : ConcernsTrigger, IPlayerConcernDebug
{
  private const int RunEveryNDays = 7;

  public override ConcernType PlayerConcernType => ConcernType.ClubResults;

  protected override bool IsTriggerPoint
  {
    get
    {
      return Season.HasRemainingFixturesThisSeason() && (Game.instance.CurrentDate - this.dateLastTriggered).Days >= 7;
    }
  }

  protected override void ProcessTriggerPoint()
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this, "ProcessTriggerPoint() adding all selected countries leagues to the queue");
    this.AddToQueue(ClubList.BuildSelectedCountriesClubList(), 7);
  }

  public override void RunConcernChecks(short clubId)
  {
    ClubResultsConcernData clubResultsConcernData = new ClubResultsConcernData(clubId);
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(clubId).squad.Players)
      player.Concerns.ClubResults.Process(player, clubResultsConcernData);
  }
}
