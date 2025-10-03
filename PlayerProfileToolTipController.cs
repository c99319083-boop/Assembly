// Decompiled with JetBrains decompiler
// Type: PlayerProfileToolTipController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class PlayerProfileToolTipController : MonoBehaviour
{
  private PlayerData playerData;
  private InternationalPlayer internationalPlayer;

  private byte Fitness
  {
    get => !global::UI.IsClubMode ? this.internationalPlayer.Fitness : this.playerData.Fitness;
  }

  private byte Morale => !global::UI.IsClubMode ? this.internationalPlayer.Morale : this.playerData.Morale;

  private PlayerTeamCohesion Cohesion
  {
    get => !global::UI.IsClubMode ? this.internationalPlayer.Cohesion : this.playerData.TeamCohesion;
  }

  public void DrawBoostToolTip(BoostType type, int playerID)
  {
    this.playerData = Game.playerData(playerID);
    if (global::UI.Mode == GameMode.International && Game.instance.CurrentManagedInternationalTeam.Squad.Players.Contains(this.playerData))
      this.internationalPlayer = InternationalController.Instance.PlayerController.Get(this.playerData);
    switch (type)
    {
      case BoostType.Fitness:
        this.DrawFitnessToolTip();
        break;
      case BoostType.Morale:
        this.DrawMoraleToolTip();
        break;
      case BoostType.Chemistry:
        this.DrawChemistryToolTip();
        break;
      case BoostType.Suspension:
        if (global::UI.Mode == GameMode.Club)
        {
          this.DrawSuspensionToolTip();
          break;
        }
        this.DrawInternationalSuspension();
        break;
      default:
        throw new ArgumentException();
    }
  }

  private void DrawMoraleToolTip()
  {
    this.transform.Find("Container/Content/Morale").gameObject.SetActive(true);
    this.transform.Find("Container/TopPanel/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("Squad-Morale");
    GameObject gameObject1 = this.transform.Find("Container/Content/Morale/Container").gameObject;
    GameObject gameObject2 = gameObject1.transform.Find("Panel/MoraleInfoRowPanel/Donut").gameObject;
    gameObject2.transform.Find("Image").GetComponent<Image>().sprite = global::UI.GetInstance().GetMoralSprite((int) this.Morale);
    gameObject2.GetComponent<Image>().fillAmount = (float) this.Morale / 10f;
    gameObject2.GetComponent<Image>().color = Helpers.GetDonutFillColour(gameObject2.GetComponent<Image>().fillAmount);
    gameObject1.transform.Find("Panel/MoraleText").GetComponent<TextMeshProUGUI>().text = Player.MoraleValueToString((int) this.Morale);
    this.DrawPlayerConcerns();
  }

  private void DrawPlayerConcerns()
  {
    Transform transform = this.transform.Find("Container/Content/Morale/Container/MoraleDesc");
    Transform parent1 = transform.Find("GoodText");
    Transform parent2 = transform.Find("BadText");
    GameObject gameObject1 = parent1.Find("Row").gameObject;
    GameObject gameObject2 = parent2.Find("Row").gameObject;
    gameObject1.SetActive(false);
    gameObject2.SetActive(false);
    List<IMoraleHandler> allConcerns = PlayerConcernsManager.GetAllConcerns(this.playerData);
    List<PlayerConcern> list1 = allConcerns.OfType<PlayerConcern>().ToList<PlayerConcern>();
    List<EventMoraleModifier> list2 = allConcerns.OfType<EventMoraleModifier>().DistinctBy<EventMoraleModifier, EventMoraleModifier.MoraleModifierID>((Func<EventMoraleModifier, EventMoraleModifier.MoraleModifierID>) (x => x.EventID)).ToList<EventMoraleModifier>();
    foreach (PlayerConcern playerConcern in list1)
    {
      if (playerConcern.IsConcerned)
      {
        GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2, parent2, false);
        gameObject3.transform.Find("ContentTextGray").GetComponent<TextMeshProUGUI>().text = Translation.GetText(playerConcern.GetReasonTextID(this.playerData));
        gameObject3.SetActive(true);
      }
      else if (playerConcern.IsHappy)
      {
        GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, parent1, false);
        gameObject4.transform.Find("ContentTextGray").GetComponent<TextMeshProUGUI>().text = Translation.GetText(playerConcern.GetReasonTextID(this.playerData));
        gameObject4.SetActive(true);
      }
    }
    foreach (EventMoraleModifier eventMoraleModifier in list2)
    {
      if (!string.IsNullOrEmpty(eventMoraleModifier.MoraleText))
      {
        GameObject gameObject5 = eventMoraleModifier.MoraleModifier >= 0 ? UnityEngine.Object.Instantiate<GameObject>(gameObject1, parent1, false) : UnityEngine.Object.Instantiate<GameObject>(gameObject2, parent2, false);
        gameObject5.transform.Find("ContentTextGray").GetComponent<TextMeshProUGUI>().text = eventMoraleModifier.MoraleText;
        gameObject5.SetActive(true);
      }
    }
  }

  private void DrawFitnessToolTip()
  {
    this.transform.Find("Container/TopPanel/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("training-type-fitness");
    this.transform.Find("Container/Content/Fitness").gameObject.SetActive(true);
    Transform transform = this.transform.Find("Container/Content/Fitness/Container");
    GameObject gameObject = transform.transform.Find("Fitness/progbar").gameObject;
    gameObject.GetComponent<ProgressBar>().maxAmount = 100f;
    gameObject.GetComponent<ProgressBar>().targetAmount = (float) this.Fitness;
    gameObject.transform.Find("PlayerCondition").GetComponent<TextMeshProUGUI>().text = this.Fitness.ToString() + "%";
    gameObject.GetComponent<ProgressBar>().StartFilling();
    transform.transform.Find("FitnessText/NMFText").gameObject.SetActive(false);
    transform.transform.Find("FitnessText/FitnessText").gameObject.SetActive(false);
    transform.transform.Find("FitnessText/FitnessValue").gameObject.SetActive(false);
    this.DrawFitnessText();
    if (this.playerData.IsInjured)
    {
      this.DrawGamesMissedPanel();
      gameObject.transform.Find("FitnessBar").GetComponent<Image>().color = Color.red;
      gameObject.transform.Find("FitnessBar/injuredicon").gameObject.SetActive(true);
    }
    else
    {
      gameObject.transform.Find("FitnessBar").GetComponent<Image>().color = App.instance.getColourForFitnessText((float) this.Fitness);
      gameObject.transform.Find("FitnessBar/injuredicon").gameObject.SetActive(false);
    }
  }

  private void DrawGamesMissedPanel()
  {
    List<FirstFixtureDetails> injuryFixtures = Messages.GetInjuryFixtures(this.playerData.Id);
    GameObject gameObject = this.transform.Find("Container/Content/Fitness/Container/MissedGames").gameObject;
    if (injuryFixtures.Count > 0)
    {
      gameObject.SetActive(true);
      for (int index = 0; index < 3; ++index)
      {
        if (index < injuryFixtures.Count<FirstFixtureDetails>())
          this.DisplayFixture(injuryFixtures[index], gameObject.transform.Find("Panel/Fixture" + (index + 1).ToString()).gameObject);
        else
          gameObject.transform.Find("Panel/Fixture" + (index + 1).ToString()).gameObject.SetActive(false);
      }
    }
    else
      gameObject.SetActive(false);
  }

  private void DisplayFixture(FirstFixtureDetails match, GameObject fixturePanel)
  {
    ImageController.GetInstance().LoadImage((int) match.Opponent, fixturePanel.transform.Find("Image").GetComponent<Image>(), ImageType.Club);
    fixturePanel.SetActive(true);
    string str = match.Venue == "[H]" || match.Venue == "home" ? Translation.GetText("next-fixture-home") : Translation.GetText("next-fixture-away");
    fixturePanel.transform.Find("LocationText").GetComponent<TextMeshProUGUI>().text = str;
    fixturePanel.transform.Find("ClubName").GetComponent<TextMeshProUGUI>().text = Club.GetShortName(match.Opponent);
    fixturePanel.transform.Find("Date").GetComponent<TextMeshProUGUI>().SetText(TimeDateHelpers.FormatShorterDateForVersion(match.Date));
  }

  private void DrawFitnessText()
  {
    Transform transform = this.transform.Find("Container/Content/Fitness/Container/FitnessText");
    if (this.playerData.IsInjured)
    {
      TimeSpan timeSpan = this.playerData.InjuryReturnDate - Game.instance.CurrentDate;
      transform.Find("FitnessText").gameObject.SetActive(true);
      if (timeSpan.TotalDays > 10.0)
      {
        transform.Find("FitnessText/Text").GetComponent<TextMeshProUGUI>().text = this.playerData.InjuryName + Environment.NewLine;
        TextMeshProUGUI component = transform.Find("FitnessText/Text").GetComponent<TextMeshProUGUI>();
        component.text = $"{component.text}{Math.Ceiling(timeSpan.TotalDays / 7.0).ToString()} {Translation.GetText("weeks")} ({TimeDateHelpers.FormatShortDateForVersion(this.playerData.InjuryReturnDate)})";
      }
      else
      {
        transform.Find("FitnessText/Text").GetComponent<TextMeshProUGUI>().text = this.playerData.InjuryName + Environment.NewLine;
        transform.Find("FitnessText/Text").GetComponent<TextMeshProUGUI>().text += Translation.TemplateReplace(Translation.GetText("number-of-days"), new Dictionary<string, string>()
        {
          {
            "number",
            Math.Ceiling(timeSpan.TotalDays).ToString()
          }
        });
      }
    }
    else
    {
      if (!this.playerData.IsNotMatchFit)
        return;
      GameObject gameObject = this.transform.Find("Container/Content/Fitness/Container/captext").gameObject;
      gameObject.SetActive(true);
      gameObject.GetComponent<TextMeshProUGUI>().text = Translation.GetText("not-match-fit");
      transform.Find("NMFText").gameObject.SetActive(true);
      transform.Find("NMFText/Text").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("not-match-fit")} - {Translation.TemplateReplace(Translation.GetText("match-fitness-description"), new Dictionary<string, string>()
      {
        {
          "Player Name",
          this.playerData.GetSurname()
        }
      })}";
    }
  }

  private void DrawChemistryToolTip()
  {
    this.transform.Find("Container/TopPanel/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("team-chemistry");
    this.transform.Find("Container/Content/Chemistry").gameObject.SetActive(true);
    Transform panel = this.transform.Find("Container/Content/Chemistry/Container");
    if ((int) this.playerData.ClubId == (int) Game.GetCurrentUserClubID())
      this.DrawOwnPlayerChemistry(panel);
    else
      this.DrawNotOwnPlayerChemistry(panel);
    this.DrawChemistryTextPanel();
  }

  private void DrawOwnPlayerChemistry(Transform panel)
  {
    PlayerTeamCohesion cohesion = this.Cohesion;
    panel.Find("ChemText/Chemistry/Text").GetComponent<TextMeshProUGUI>().text = cohesion.Total.ToString();
    panel.Find("ChemText/Squad/ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("squad");
    panel.Find("ChemText/Squad/Value").GetComponent<TextMeshProUGUI>().text = $"{Mathf.Round(cohesion.RGYBAmount)}/{PlayerTeamCohesion.PercentageDistribution.RGYB}";
    panel.Find("ChemText/Training/ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("training");
    panel.Find("ChemText/Training/Value").GetComponent<TextMeshProUGUI>().text = $"{Mathf.Round(cohesion.TrainingAmount)}/{PlayerTeamCohesion.PercentageDistribution.Training}";
    panel.Find("ChemText/Tactics/ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("tactics");
    panel.Find("ChemText/Tactics/Value").GetComponent<TextMeshProUGUI>().text = $"{Mathf.Round(cohesion.MatchAmount)}/{PlayerTeamCohesion.PercentageDistribution.Match}";
    panel.Find("ChemText/Harmony/ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("manager-boost");
    panel.Find("ChemText/Harmony/Value").GetComponent<TextMeshProUGUI>().text = $"+{Math.Round((double) cohesion.ManagerAmount, 1)}%";
  }

  private void DrawNotOwnPlayerChemistry(Transform panel)
  {
    panel.Find("ChemText/Chemistry/Text").GetComponent<TextMeshProUGUI>().text = "-";
    panel.Find("ChemText/Squad/ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("squad");
    panel.Find("ChemText/Squad/Value").GetComponent<TextMeshProUGUI>().text = $"-/{PlayerTeamCohesion.PercentageDistribution.RGYB}";
    panel.Find("ChemText/Training/ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("training");
    panel.Find("ChemText/Training/Value").GetComponent<TextMeshProUGUI>().text = $"-/{PlayerTeamCohesion.PercentageDistribution.Training}";
    panel.Find("ChemText/Tactics/ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("tactics");
    panel.Find("ChemText/Tactics/Value").GetComponent<TextMeshProUGUI>().text = $"-/{PlayerTeamCohesion.PercentageDistribution.Match}";
    panel.Find("ChemText/Harmony/ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("squad-harmony");
    panel.Find("ChemText/Harmony/Value").GetComponent<TextMeshProUGUI>().text = "-";
  }

  private void DrawChemistryTextPanel()
  {
    Transform transform = this.transform.Find("Container/Content/Chemistry/Container/ChemText");
    Club club = Game.clubData(this.playerData.ClubId);
    if (this.playerData.IsFreeAgent)
    {
      transform.Find("Squad/Description").GetComponent<TextMeshProUGUI>().text = "";
      transform.Find("Training/Description").GetComponent<TextMeshProUGUI>().text = "";
      transform.Find("Tactics/Description").GetComponent<TextMeshProUGUI>().text = "";
      transform.Find("Harmony/Description").GetComponent<TextMeshProUGUI>().text = "";
    }
    else
    {
      PlayerTeamCohesion cohesion = this.Cohesion;
      string key1;
      switch (RGYBCodeHelpers.GetCodeCompatibility(club.RGYBCode, this.playerData.RGYBCode))
      {
        case RGYBCompatibility.Medium:
          key1 = "medium-squad-chemistry";
          break;
        case RGYBCompatibility.High:
          key1 = "high-squad-chemistry";
          break;
        default:
          key1 = "low-squad-chemistry";
          break;
      }
      transform.Find("Squad/Description").GetComponent<TextMeshProUGUI>().text = Translation.TemplateReplace(Translation.GetText(key1), new Dictionary<string, string>()
      {
        {
          "Player Name",
          this.playerData.GetSurname()
        },
        {
          "Club Name",
          club.GetName()
        }
      });
      string key2 = (double) cohesion.TrainingAmount < 15.0 ? ((double) cohesion.TrainingAmount < 10.0 ? "low-training-chemistry" : "medium-training-chemistry") : "high-training-chemistry";
      transform.Find("Training/Description").GetComponent<TextMeshProUGUI>().text = Translation.TemplateReplace(Translation.GetText(key2), new Dictionary<string, string>()
      {
        {
          "Player Name",
          this.playerData.GetSurname()
        },
        {
          "Club Name",
          club.GetName()
        }
      });
      string key3 = (double) cohesion.MatchAmount < 15.0 ? ((double) cohesion.MatchAmount < 10.0 ? "low-tactics-chemistry" : "medium-tactics-chemistry") : "high-tactics-chemistry";
      transform.Find("Tactics/Description").GetComponent<TextMeshProUGUI>().text = Translation.TemplateReplace(Translation.GetText(key3), new Dictionary<string, string>()
      {
        {
          "Player Name",
          this.playerData.GetSurname()
        },
        {
          "Club Name",
          club.GetName()
        }
      });
      transform.Find("Harmony/Description").GetComponent<TextMeshProUGUI>().text = Translation.GetText("manager-boost-desc");
    }
  }

  private void DrawSuspensionToolTip()
  {
    this.transform.Find("Container/TopPanel/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("suspensions");
    this.transform.Find("Container/Content/Suspensions").gameObject.SetActive(true);
    Transform transform = this.transform.Find("Container/Content/Suspensions/Container");
    transform.Find("FitnessText/None/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("None");
    transform.Find("FitnessText/suspension1").gameObject.SetActive(false);
    transform.Find("FitnessText/suspension2").gameObject.SetActive(false);
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(this.playerData.ClubId);
    if (nextFixtureForTeam == null || !this.playerData.IsSuspended(this.playerData.AssociationID, nextFixtureForTeam.fixture.competitiontype, nextFixtureForTeam.fixture.CompetitionID))
      return;
    int num1 = this.playerData.SuspendedNumGames(this.playerData.AssociationID, nextFixtureForTeam.fixture.competitiontype, nextFixtureForTeam.fixture.CompetitionID);
    transform.Find("FitnessText/suspension1").gameObject.SetActive(true);
    transform.transform.Find("FitnessText/suspension1/Text").GetComponent<TextMeshProUGUI>().text = $"{num1.ToString()} {Translation.GetText("games")}";
    List<FixtureScheduleInfo> list = Game.CurrentUserClubData.Schedule.Where<FixtureScheduleInfo>((Func<FixtureScheduleInfo, bool>) (x => x.Date > Game.instance.CurrentDate)).ToList<FixtureScheduleInfo>();
    for (int index = 0; index < 3; ++index)
    {
      GameObject gameObject = transform.transform.Find("MissedGames/Panel/Fixture" + (index + 1).ToString()).gameObject;
      if (index < list.Count<FixtureScheduleInfo>() && index < num1)
      {
        transform.transform.Find("MissedGames").gameObject.SetActive(true);
        gameObject.SetActive(true);
        short num2 = (int) list[index].Fixture.HomeTeamID == (int) Game.GetCurrentUserClubID() ? list[index].Fixture.AwayTeamID : list[index].Fixture.HomeTeamID;
        gameObject.transform.Find("ClubName").GetComponent<TextMeshProUGUI>().text = Club.GetShortName(num2);
        ImageController.GetInstance().LoadImage((int) num2, gameObject.transform.Find("Image").GetComponent<Image>(), ImageType.Club);
        if ((int) list[index].Fixture.HomeTeamID == (int) Game.instance.CurrentManagedClubId)
          gameObject.transform.Find("LocationText").GetComponent<TextMeshProUGUI>().text = $"[{Translation.GetText("next-fixture-home")}]";
        else
          gameObject.transform.Find("LocationText").GetComponent<TextMeshProUGUI>().text = $"[{Translation.GetText("next-fixture-away")}]";
        gameObject.transform.Find("Date").GetComponent<TextMeshProUGUI>().SetText(TimeDateHelpers.FormatShortDateForVersion(list[index].Date));
      }
      else
        gameObject.SetActive(false);
    }
    transform.Find("FitnessText/None").gameObject.SetActive(false);
  }

  private void DrawInternationalSuspension()
  {
    this.transform.Find("Container/TopPanel/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("suspensions");
    this.transform.Find("Container/Content/Suspensions").gameObject.SetActive(true);
    Transform transform = this.transform.Find("Container/Content/Suspensions/Container/FitnessText");
    transform.Find("None/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("None");
    transform.Find("suspension1").gameObject.SetActive(false);
    transform.Find("suspension2").gameObject.SetActive(false);
    Competition competition;
    if (!Game.instance.CurrentManagedInternationalTeam.TryGetCurrentOrNextCompetition(out competition))
      return;
    PlayerSuspensions suspensions = competition.Suspensions;
    if (!suspensions.IsPlayerSuspended(this.playerData.Id))
      return;
    transform.Find("None").gameObject.SetActive(false);
    int num = suspensions.MatchBanCount(this.playerData.Id);
    transform.Find("suspension1").gameObject.SetActive(true);
    transform.transform.Find("suspension1/Text").GetComponent<TextMeshProUGUI>().text = $"{num.ToString()} {Translation.GetText("games")}";
  }
}
