// Decompiled with JetBrains decompiler
// Type: PrizeMoneyDetail
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
internal class PrizeMoneyDetail
{
  internal LeagueBox LeagueBox { get; set; } = new LeagueBox();

  internal DomesticCupBox DomesticCupBox { get; set; } = new DomesticCupBox();

  internal List<Competition> ContinentalCompetitions { get; set; } = new List<Competition>();

  internal Dictionary<CompetitionID, int> ContinentalPrizeMoney { get; set; } = new Dictionary<CompetitionID, int>();

  public CompetitionProgress ContinentalCompetitionProgress
  {
    get
    {
      CompetitionProgress competitionProgress = new CompetitionProgress();
      foreach (Competition continentalCompetition in this.ContinentalCompetitions)
      {
        if (continentalCompetition.IsClubMode && continentalCompetition.ClubIDs.Contains(Game.GetCurrentUserClubID()) && continentalCompetition.Stage != CompetitionStage.NotInitialised)
        {
          competitionProgress = this.GetCompetitionProgress(continentalCompetition);
          break;
        }
      }
      return competitionProgress;
    }
  }

  public CompetitionProgress SuperCupProgress
  {
    get
    {
      CompetitionProgress superCupProgress = new CompetitionProgress();
      foreach (Competition continentalCompetition in this.ContinentalCompetitions)
      {
        if (continentalCompetition.Cup.InCup.Contains(Game.GetCurrentUserClubID()) && continentalCompetition.Stage != CompetitionStage.NotInitialised && continentalCompetition.ID == CompetitionID.UefaSuperCup)
        {
          superCupProgress = this.GetCompetitionProgress(continentalCompetition);
          break;
        }
      }
      return superCupProgress;
    }
  }

  public CompetitionProgress ClubWorldCupProgress
  {
    get
    {
      CompetitionProgress worldCupProgress = new CompetitionProgress();
      foreach (Competition continentalCompetition in this.ContinentalCompetitions)
      {
        if (continentalCompetition.Cup.InCup.Contains(Game.GetCurrentUserClubID()) && continentalCompetition.Stage != CompetitionStage.NotInitialised && continentalCompetition.ID == CompetitionID.ClubWorldCup)
        {
          worldCupProgress = this.GetCompetitionProgress(continentalCompetition);
          break;
        }
      }
      return worldCupProgress;
    }
  }

  private CompetitionProgress GetCompetitionProgress(Competition comp)
  {
    CompetitionProgress competitionProgress = new CompetitionProgress()
    {
      CompetitionName = Competition.GetName(comp.ID).ToUpper(),
      CurrentPosition = comp.GetRoundName(),
      CompetitionImage = TrophyImageController.GetInstance().GetContiTrophyImage(comp.ID),
      WinnerPrize = MonetaryHelpers.GetValueText(Economy.GetTotalContCompWinnings(comp.ID))
    };
    if (this.ContinentalPrizeMoney.ContainsKey(comp.ID))
      competitionProgress.ExpectedPrize = MonetaryHelpers.GetValueText((double) this.ContinentalPrizeMoney[comp.ID]);
    return competitionProgress;
  }
}
