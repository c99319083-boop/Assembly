// Decompiled with JetBrains decompiler
// Type: FinancePrizeMoneyScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class FinancePrizeMoneyScreen : MonoBehaviour
{
  private FinanceReport FinanceReport;
  private List<int> drawnComps = new List<int>();

  public void DrawScreen(FinanceReport financeReport)
  {
    this.FinanceReport = financeReport;
    this.drawnComps = new List<int>();
    Transform transform = this.transform.Find("Container/FacilityBonuses");
    this.DrawLeagueBox(transform.Find("TopRow/League"));
    this.DrawContCupBox(transform.Find("TopRow/Europe"));
    this.DrawDomesticCupBox(transform.Find("MiddleRow/Cup1"));
    this.DrawDomesticCupBox(transform.Find("MiddleRow/Cup2"));
    this.DrawWorldCupBox(transform.Find("BottomRow/Cup3"));
    this.DrawSuperCupBox(transform.Find("BottomRow/Cup4"));
  }

  private void DrawLeagueBox(Transform box)
  {
    LeagueBox leagueBox = this.FinanceReport.PrizeMoneyDetail.LeagueBox;
    box.Find("ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = LeagueData.GetName(leagueBox.LeagueID).ToUpper();
    box.Find("WinningTotal/Total").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText((double) leagueBox.WinPrize);
    box.Find("CurrentPosition/Value").GetComponent<TextMeshProUGUI>().text = leagueBox.CurrentPos.ToString();
    box.Find("PrizeMoneyPanel/Value").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText((double) leagueBox.CurrentPrize);
    box.Find("CurrentPosition/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("current-position");
    box.Find("PrizeMoneyPanel/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("expected-prize");
    box.Find("WinningTotal/LevelBonus").GetComponent<TextMeshProUGUI>().text = Translation.GetText("CompetitionWinners");
    box.Find("TrophyImage").GetComponent<Image>().sprite = TrophyImageController.GetInstance().GetLeagueTrophyImage(leagueBox.LeagueID);
  }

  private void DrawContCupBox(Transform box)
  {
    CompetitionID compID = CompetitionID.None;
    foreach (Competition continentalCompetition in this.FinanceReport.PrizeMoneyDetail.ContinentalCompetitions)
    {
      if (continentalCompetition.ClubIDs.Contains(Game.GetCurrentUserClubID()) && continentalCompetition.Stage != CompetitionStage.NotInitialised && continentalCompetition.ID != CompetitionID.ClubWorldCup && continentalCompetition.ID != CompetitionID.UefaSuperCup)
      {
        double total;
        this.TranslateContinentalCupBox(box, out compID, continentalCompetition, out total);
        TextMeshProUGUI component = box.Find("PrizeMoneyPanel/Value").GetComponent<TextMeshProUGUI>();
        component.text = MonetaryHelpers.GetValueText(0.0);
        Dictionary<CompetitionID, int> continentalPrizeMoney = this.FinanceReport.PrizeMoneyDetail.ContinentalPrizeMoney;
        if (continentalPrizeMoney.ContainsKey(compID))
        {
          component.text = MonetaryHelpers.GetValueText((double) continentalPrizeMoney[compID]);
          if (total < (double) continentalPrizeMoney[compID])
            box.Find("WinningTotal/Total").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText((double) continentalPrizeMoney[compID]);
        }
        this.AssignContiTrophyImage(box, compID);
        break;
      }
    }
    box.gameObject.SetActive(compID != CompetitionID.None);
  }

  private void DrawDomesticCupBox(Transform box)
  {
    box.gameObject.SetActive(false);
    foreach (CupInfo cup in this.FinanceReport.PrizeMoneyDetail.DomesticCupBox.CupsInfo)
    {
      if (!this.drawnComps.Contains(cup.CupID))
      {
        this.TranslateDomesticCupBox(box, cup);
        TextMeshProUGUI component = box.Find("PrizeMoneyPanel/Value").GetComponent<TextMeshProUGUI>();
        Dictionary<CompetitionID, int> prizeMoney = this.FinanceReport.PrizeMoneyDetail.DomesticCupBox.PrizeMoney;
        if (prizeMoney.ContainsKey((CompetitionID) cup.CupID))
        {
          component.text = MonetaryHelpers.GetValueText((double) prizeMoney[(CompetitionID) cup.CupID]);
          if ((double) prizeMoney[(CompetitionID) cup.CupID] > cup.Total)
            box.Find("WinningTotal/Total").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText((double) prizeMoney[(CompetitionID) cup.CupID]);
        }
        this.drawnComps.Add(cup.CupID);
        box.Find("TrophyImage").GetComponent<Image>().sprite = cup.CupImage;
        box.gameObject.SetActive(true);
        break;
      }
    }
  }

  private void DrawSuperCupBox(Transform box)
  {
    CompetitionID compID = CompetitionID.None;
    foreach (Competition continentalCompetition in this.FinanceReport.PrizeMoneyDetail.ContinentalCompetitions)
    {
      if (continentalCompetition.Cup.InCup.Contains(Game.GetCurrentUserClubID()) && continentalCompetition.Stage != CompetitionStage.NotInitialised && continentalCompetition.ID == CompetitionID.UefaSuperCup)
      {
        double total;
        this.TranslateContinentalCupBox(box, out compID, continentalCompetition, out total);
        TextMeshProUGUI component = box.Find("PrizeMoneyPanel/Value").GetComponent<TextMeshProUGUI>();
        component.text = MonetaryHelpers.GetValueText(0.0);
        Dictionary<CompetitionID, int> continentalPrizeMoney = this.FinanceReport.PrizeMoneyDetail.ContinentalPrizeMoney;
        if (continentalPrizeMoney.ContainsKey(compID))
        {
          component.text = MonetaryHelpers.GetValueText((double) continentalPrizeMoney[CompetitionID.UefaSuperCup]);
          if ((double) continentalPrizeMoney[CompetitionID.UefaSuperCup] > total)
            box.transform.Find("WinningTotal/Total").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText((double) continentalPrizeMoney[CompetitionID.UefaSuperCup]);
        }
        this.AssignContiTrophyImage(box, compID);
        break;
      }
    }
    box.gameObject.SetActive(compID != CompetitionID.None);
  }

  private void DrawWorldCupBox(Transform box)
  {
    CompetitionID compID = CompetitionID.None;
    foreach (Competition continentalCompetition in this.FinanceReport.PrizeMoneyDetail.ContinentalCompetitions)
    {
      if (continentalCompetition.Cup.InCup.Contains(Game.GetCurrentUserClubID()) && continentalCompetition.Stage != CompetitionStage.NotInitialised && continentalCompetition.ID == CompetitionID.ClubWorldCup)
      {
        double total;
        this.TranslateContinentalCupBox(box, out compID, continentalCompetition, out total);
        TextMeshProUGUI component = box.Find("PrizeMoneyPanel/Value").GetComponent<TextMeshProUGUI>();
        component.text = MonetaryHelpers.GetValueText(0.0);
        Dictionary<CompetitionID, int> continentalPrizeMoney = this.FinanceReport.PrizeMoneyDetail.ContinentalPrizeMoney;
        if (continentalPrizeMoney.ContainsKey(compID))
        {
          component.text = MonetaryHelpers.GetValueText((double) continentalPrizeMoney[CompetitionID.ClubWorldCup]);
          if (total > (double) continentalPrizeMoney[CompetitionID.ClubWorldCup])
            box.Find("WinningTotal/Total").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText((double) continentalPrizeMoney[CompetitionID.ClubWorldCup]);
        }
        this.AssignContiTrophyImage(box, compID);
        break;
      }
    }
    box.gameObject.SetActive(compID != CompetitionID.None);
  }

  private void AssignContiTrophyImage(Transform box, CompetitionID compID)
  {
    box.Find("TrophyImage").GetComponent<Image>().sprite = TrophyImageController.GetInstance().GetContiTrophyImage(compID);
    box.gameObject.SetActive(true);
  }

  private void TranslateDomesticCupBox(Transform box, CupInfo cup)
  {
    box.Find("ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = CupData.GetName(cup.CupID).ToUpper();
    box.Find("CurrentPosition/Value").GetComponent<TextMeshProUGUI>().text = cup.CupRound;
    this.TranslateCupBoxBase(box, cup.Total);
  }

  private void TranslateContinentalCupBox(
    Transform box,
    out CompetitionID compID,
    Competition comp,
    out double total)
  {
    compID = comp.ID;
    total = Economy.GetTotalContCompWinnings(compID);
    box.Find("ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Competition.GetName(compID).ToUpper();
    box.Find("CurrentPosition/Value").GetComponent<TextMeshProUGUI>().text = comp.GetRoundName();
    this.TranslateCupBoxBase(box, total);
  }

  private void TranslateCupBoxBase(Transform box, double total)
  {
    box.Find("WinningTotal/Total").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText(total);
    box.Find("CurrentPosition/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("current-position");
    box.Find("PrizeMoneyPanel/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("prize-money");
    box.Find("WinningTotal/LevelBonus").GetComponent<TextMeshProUGUI>().text = Translation.GetText("CompetitionWinners");
  }
}
