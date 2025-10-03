// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ConcernsLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ConcernsLogRec
{
  public string Date { get; set; }

  public int PlayerId { get; set; }

  public string PlayerName { get; set; }

  public int PlayerDataId { get; set; }

  public int Age { get; set; }

  public int PeakAge { get; set; }

  public int Rating { get; set; }

  public int Potential { get; set; }

  public int ClubID { get; set; }

  public string ClubName { get; set; }

  public string Ambition { get; set; }

  public string Loyalty { get; set; }

  public string HandlingPressure { get; set; }

  public int ConcernChange { get; set; }

  public int ConcernValue { get; set; }

  public ConcernsLogRec(PlayerConcernChangeDebug log)
  {
    PlayerData playerData = Game.playerData(log.PlayerID);
    this.Date = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.PlayerId = log.PlayerID;
    this.PlayerName = playerData.ShortName;
    this.PlayerDataId = playerData.WikiId;
    this.Age = playerData.Age;
    this.PeakAge = (int) playerData.PotentialAge;
    this.Rating = (int) playerData.Rating;
    this.Potential = (int) playerData.SupposedPotential;
    this.ClubID = (int) playerData.ClubId;
    this.ClubName = Club.GetName(playerData.ClubId);
    this.Ambition = playerData.Ambition.ToString();
    this.Loyalty = playerData.Loyalty.ToString();
    this.HandlingPressure = playerData.HandlingPressure.ToString();
    this.ConcernChange = (int) log.ConcernChange;
    this.ConcernValue = (int) log.ConcernValue;
  }
}
