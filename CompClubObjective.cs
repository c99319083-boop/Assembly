// Decompiled with JetBrains decompiler
// Type: CompClubObjective
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Diagnostics;
using System.Linq;

#nullable disable
[DebuggerDisplay("Type: {ObjType}-{SubType} | Length: {Length} | Claimed: {Claimed}")]
public class CompClubObjective : ClubObjectivesData
{
  public CompetitionID CompID;
  public int ValueRequired;

  public CompClubObjective()
  {
  }

  public CompClubObjective(ClubObjectiveSubType objectiveType, ClubObjectiveLength objectiveLength)
  {
    this.SubType = objectiveType;
    this.Length = objectiveLength;
    this.SetUp();
    this.SetObjectiveTimeSpan();
    this.SetUniqueProperties();
  }

  public override void SetUniqueProperties()
  {
    this.SetCompID();
    switch (this.SubType)
    {
      case ClubObjectiveSubType.WinLeagueShort:
      case ClubObjectiveSubType.WinLeagueLong:
        this.ValueRequired = 1;
        break;
      case ClubObjectiveSubType.FinishTopPercent:
        this.ValueRequired = Game.CurrentUserClubData.PredictedLeaguePosition;
        break;
    }
  }

  public void SetCompID()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.WinContComp:
      case ClubObjectiveSubType.QualifyCont:
        this.CompID = Competition.GetCompetitionsListForGivenContinent(Game.instance.ManagedClubCountry.ContinentId).First<CompetitionID>();
        break;
      default:
        this.CompID = (CompetitionID) Club.GetLeagueDataId(Game.GetCurrentUserClubID());
        break;
    }
  }

  public override string GetTitle()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.WinLeagueShort:
        return Translation.GetText("club-obj-winleague");
      case ClubObjectiveSubType.WinLeagueLong:
        return Translation.GetText("club-obj-winleague-by").Replace("{Year}", this.EndSeasonID.ToString());
      case ClubObjectiveSubType.FinishTopPercent:
        return Translation.GetText("club-obj-top-num").Replace("{number}", this.ValueRequired.ToString());
      case ClubObjectiveSubType.PlayOffsShort:
      case ClubObjectiveSubType.PlayOffsLong:
        return Translation.GetText("club-obj-playoff");
      case ClubObjectiveSubType.PromotedShort:
      case ClubObjectiveSubType.PromotedLong:
        return Translation.GetText("club-obj-promoted");
      case ClubObjectiveSubType.WinContComp:
        return Translation.GetText("club-obj-winconti").Replace("{Competition Name}", Competition.GetName(this.CompID));
      case ClubObjectiveSubType.QualifyCont:
        return Translation.GetText("club-obj-contiqual").Replace("{Competition Name}", Competition.GetName(this.CompID));
      case ClubObjectiveSubType.AvoidRelegation:
        return Translation.GetText("club-obj-relegate");
      case ClubObjectiveSubType.MaintainLeagueStatus:
        return Translation.GetText("club-obj-secureleague").Replace("{Competition Name}", LeagueData.GetName((eLeagueDataId) this.CompID));
      default:
        return "";
    }
  }

  public override string GetCurrentAmountDisplayText()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.WinLeagueShort:
      case ClubObjectiveSubType.WinLeagueLong:
      case ClubObjectiveSubType.FinishTopPercent:
      case ClubObjectiveSubType.PlayOffsShort:
      case ClubObjectiveSubType.PromotedShort:
      case ClubObjectiveSubType.PromotedLong:
      case ClubObjectiveSubType.AvoidRelegation:
      case ClubObjectiveSubType.MaintainLeagueStatus:
        return !this.Completed ? $"{Translation.GetText("current-position")}: {Helpers.GetOrdinalString(LeagueList.GetLeaguePosition(Game.GetCurrentUserClubID()))}" : Translation.GetText("completed-challenge");
      case ClubObjectiveSubType.WinContComp:
      case ClubObjectiveSubType.QualifyCont:
        if (this.Completed)
          return Translation.GetText("completed-challenge");
        return this.Failed ? Translation.GetText("failed-challenge") : Translation.GetText("scout-report-in-progress");
      default:
        return Helpers.GetOrdinalString(LeagueList.GetLeaguePosition(Game.GetCurrentUserClubID()));
    }
  }

  public override void CheckObjectiveComplete()
  {
  }

  public override void CheckObjectiveEndSeason()
  {
    switch (this.SubType)
    {
      case ClubObjectiveSubType.WinLeagueShort:
      case ClubObjectiveSubType.WinLeagueLong:
        this.CheckWonLeague();
        break;
      case ClubObjectiveSubType.FinishTopPercent:
        this.CheckFinishedLeaguePosition();
        break;
      case ClubObjectiveSubType.PlayOffsShort:
      case ClubObjectiveSubType.PlayOffsLong:
        this.CheckPlayoffs();
        break;
      case ClubObjectiveSubType.PromotedShort:
      case ClubObjectiveSubType.PromotedLong:
        this.CheckPromotion();
        break;
      case ClubObjectiveSubType.WinContComp:
        this.CheckWonContinentalComp();
        break;
      case ClubObjectiveSubType.QualifyCont:
        this.CheckQualifiedContComp();
        break;
      case ClubObjectiveSubType.AvoidRelegation:
      case ClubObjectiveSubType.MaintainLeagueStatus:
        this.CheckAvoidedRelegation();
        break;
    }
  }

  private void CheckWonLeague()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    if (currentUserClubData.ChosenLeague.LeagueTable.LeaguePositionOfClub(currentUserClubData.ID) == 1)
    {
      this.CompleteObjective();
    }
    else
    {
      if (!this.IsExpired())
        return;
      this.FailObjective();
    }
  }

  private void CheckFinishedLeaguePosition()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    if (currentUserClubData.ChosenLeague.LeagueTable.LeaguePositionOfClub(currentUserClubData.ID) <= this.ValueRequired)
    {
      this.CompleteObjective();
    }
    else
    {
      if (!this.IsExpired())
        return;
      this.FailObjective();
    }
  }

  private void CheckWonContinentalComp()
  {
    if ((int) Season.GetContinentalWinner(this.CompID, Season.GetCurrentSeasonID()) == (int) Game.GetCurrentUserClubID())
    {
      this.CompleteObjective();
    }
    else
    {
      if (!this.IsExpired())
        return;
      this.FailObjective();
    }
  }

  private void CheckQualifiedContComp()
  {
    if (!Game.instance.g_competitions[this.CompID].ClubIDs.Contains(Game.GetCurrentUserClubID()))
      return;
    this.CompleteObjective();
  }

  private void CheckPlayoffs()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    LeagueData leagueData = LeagueData.GetLeagueData((eLeagueDataId) this.CompID);
    if (currentUserClubData.ChosenLeague.LeagueTable.LeaguePositionOfClub(currentUserClubData.ID) <= (int) leagueData.NumPlayoffPromoted + (int) leagueData.NumPromoted - 1)
    {
      this.CompleteObjective();
    }
    else
    {
      if (!this.IsExpired())
        return;
      this.FailObjective();
    }
  }

  private void CheckPromotion()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    if (this.GetCurrentSeasonLog().Leagues[(int) currentUserClubData.Division].IsPromoted(currentUserClubData.ID))
    {
      this.CompleteObjective();
    }
    else
    {
      if (!this.IsExpired())
        return;
      this.FailObjective();
    }
  }

  private void CheckAvoidedRelegation()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    if (this.GetCurrentSeasonLog().Leagues[(int) currentUserClubData.Division].IsRelegated(currentUserClubData.ID))
    {
      this.FailObjective();
    }
    else
    {
      if (!this.IsExpired())
        return;
      this.CompleteObjective();
    }
  }

  public override float GetPercentageCompletion() => this.Completed ? 100f : 0.0f;

  public override double GetCurrentAmount() => this.Completed ? (double) this.ValueRequired : 0.0;

  public override double GetRequiredAmount() => (double) this.ValueRequired;

  public override void SetClaimed() => this.Claimed = true;
}
