// Decompiled with JetBrains decompiler
// Type: LeagueBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
internal class LeagueBox
{
  internal eLeagueDataId LeagueID { get; set; }

  internal ChosenLeague League { get; set; }

  internal int CurrentPos { get; set; }

  internal int WinPrize { get; set; }

  internal int CurrentPrize { get; set; }

  internal CompetitionProgress CompetitionProgress
  {
    get
    {
      return new CompetitionProgress()
      {
        CompetitionImage = TrophyImageController.GetInstance().GetLeagueTrophyImage(this.LeagueID),
        CompetitionName = LeagueData.GetName(this.LeagueID).ToUpper(),
        WinnerPrize = MonetaryHelpers.GetValueText((double) this.WinPrize),
        CurrentPosition = this.CurrentPos.ToString(),
        ExpectedPrize = MonetaryHelpers.GetValueText((double) this.CurrentPrize)
      };
    }
  }
}
