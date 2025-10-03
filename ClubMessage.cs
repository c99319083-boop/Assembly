// Decompiled with JetBrains decompiler
// Type: ClubMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ClubMessage
{
  public short ClubId { get; set; } = -1;

  public short ClubId2 { get; set; } = -1;

  public int StringToUse { get; set; } = -1;

  public int OwnPlayerCount { get; set; }

  public CompetitionID CompetitionID { get; set; } = CompetitionID.None;

  public eCompetitionType CompetitionType { get; set; } = eCompetitionType.None;

  public eLeagueDataId LeagueID { get; set; } = eLeagueDataId.NoLeague;

  public int Balance { get; set; }

  public string SeasonID { get; set; } = "";

  public BudgetMessageData BudgetData { get; set; } = new BudgetMessageData();

  public int PrizeMoney { get; set; }

  public byte LeaguePosition { get; set; }

  public DateTime MessageDate { get; set; }

  public DateTime ExtraMessageDate { get; set; }

  public Facility? FacilityID { get; set; }

  public AwardType AwardType { get; set; }

  public List<short> ClubIDs { get; set; } = new List<short>();

  public int StadiumID { get; set; } = -1;

  public int SponsorID { get; set; } = -1;

  public int MonthsRemaining { get; set; }

  public bool IsEventType { get; set; }

  public int SeedNumber { get; set; }

  public int EventID { get; set; }

  public ClubEvent ClubEvent { get; set; }

  public int ManagerId { get; set; } = -1;
}
