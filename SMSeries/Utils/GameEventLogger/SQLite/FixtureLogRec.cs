// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.FixtureLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class FixtureLogRec
{
  public string Date { get; set; }

  public int seasonId { get; set; }

  public int countryId { get; set; }

  public int competitionType { get; set; }

  public int competitionId { get; set; }

  public bool isViewMatch { get; set; }

  public short homeClubId { get; set; }

  public short awayClubId { get; set; }

  public int stadiumId { get; set; }

  public int attendance { get; set; }

  public int manofmatch { get; set; }

  public int homeScore { get; set; }

  public byte awayScore { get; set; }

  public sbyte homeLeg1Score { get; set; }

  public sbyte awayLeg1Score { get; set; }

  public sbyte homePenalty { get; set; }

  public sbyte awayPenalty { get; set; }

  public int homePossession { get; set; }

  public int awayPossession { get; set; }

  public int homeShotsongoal { get; set; }

  public int awayShotsongoal { get; set; }

  public int homeShotsontarget { get; set; }

  public int awayShotsontarget { get; set; }

  public int homeCorners { get; set; }

  public int awayCorners { get; set; }

  public int homeFormationId { get; set; }

  public int awayFormationId { get; set; }

  public int homeGkRating { get; set; }

  public int awayGkRating { get; set; }

  public int homeDefRating { get; set; }

  public int awayDefRating { get; set; }

  public int homeMidRating { get; set; }

  public int awayMidRating { get; set; }

  public int homeAttRating { get; set; }

  public int awayAttRating { get; set; }
}
