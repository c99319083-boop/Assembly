// Decompiled with JetBrains decompiler
// Type: DomesticCupBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
internal class DomesticCupBox
{
  internal List<CupInfo> CupsInfo { get; set; } = new List<CupInfo>();

  internal Dictionary<CompetitionID, int> PrizeMoney { get; set; } = new Dictionary<CompetitionID, int>();

  internal CompetitionProgress CompetitionProgressOne
  {
    get
    {
      return this.CupsInfo.Count > 0 ? this.GetCompetitionProgress(this.CupsInfo[0]) : new CompetitionProgress();
    }
  }

  internal CompetitionProgress CompetitionProgressTwo
  {
    get
    {
      return this.CupsInfo.Count > 1 ? this.GetCompetitionProgress(this.CupsInfo[1]) : new CompetitionProgress();
    }
  }

  private CompetitionProgress GetCompetitionProgress(CupInfo cup)
  {
    CompetitionProgress competitionProgress = new CompetitionProgress()
    {
      CompetitionName = CupData.GetName(cup.CupID).ToUpper(),
      CurrentPosition = cup.CupRound,
      CompetitionImage = cup.CupImage
    };
    if (this.PrizeMoney.ContainsKey((CompetitionID) cup.CupID))
    {
      competitionProgress.WinnerPrize = MonetaryHelpers.GetValueText(cup.Total);
      competitionProgress.WinnerPrize = MonetaryHelpers.GetValueText((double) this.PrizeMoney[(CompetitionID) cup.CupID]);
      if ((double) this.PrizeMoney[(CompetitionID) cup.CupID] > cup.Total)
        competitionProgress.WinnerPrize = MonetaryHelpers.GetValueText((double) this.PrizeMoney[(CompetitionID) cup.CupID]);
    }
    return competitionProgress;
  }
}
