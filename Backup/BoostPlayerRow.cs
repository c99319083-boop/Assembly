// Decompiled with JetBrains decompiler
// Type: BoostPlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class BoostPlayerRow : MonoBehaviour
{
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private Button boostAllBtn;
  public TacticsPlayer tacticsPlayer;
  private PlayerData playerData;
  private InternationalPlayer internationalPlayer;
  private Animation anim;
  private int projectedMorale;
  private int projectedFitnessBoosts;
  private int banLength;
  private int projectedBansLifted;
  [Header("Fitness")]
  [SerializeField]
  private ProgressionBar playerCondition;
  [SerializeField]
  private GameObject injuryIndicator;
  [SerializeField]
  private Button fitnessPosBtn;
  [SerializeField]
  private Button fitnessNegBtn;
  [Header("Morale")]
  [SerializeField]
  private MoraleIcon playerMoral;
  [SerializeField]
  private Button moralePosBtn;
  [SerializeField]
  private Button moraleNegBtn;
  [Header("Chemistry")]
  [SerializeField]
  private TMP_Text playerChemistry;
  [SerializeField]
  private Button chemPosBtn;
  [SerializeField]
  private Button chemNegBtn;
  [Header("Suspension")]
  [SerializeField]
  private GameObject suspensionIndicator;
  [SerializeField]
  private TextMeshProUGUI suspensionAmount;
  [SerializeField]
  private Button suspendedPosBtn;
  [SerializeField]
  private Button suspendedNegBtn;

  private byte Fitness
  {
    get => !global::UI.IsClubMode ? this.internationalPlayer.Fitness : this.playerData.Fitness;
  }

  private byte Morale => !global::UI.IsClubMode ? this.internationalPlayer.Morale : this.playerData.Morale;

  private PlayerTeamCohesion Cohesion
  {
    get => !global::UI.IsClubMode ? this.internationalPlayer.Cohesion : this.playerData.TeamCohesion;
  }

  public int ProjectedBansLifted
  {
    get => this.projectedBansLifted;
    set => this.projectedBansLifted = Mathf.Clamp(value, 0, this.banLength);
  }

  private float ProjectedFitness
  {
    get => (float) Mathf.Clamp((int) this.Fitness + 10 * this.projectedFitnessBoosts, 0, 100);
  }

  private void Start() => this.anim = this.GetComponent<Animation>();

  public void DrawBoostPlayerRow(TacticsPlayer player)
  {
    if ((UnityEngine.Object) player == (UnityEngine.Object) null)
      return;
    this.tacticsPlayer = player;
    this.playerData = Game.playerData(player.PlayerID);
    if (global::UI.Mode == GameMode.International)
      this.internationalPlayer = InternationalController.Instance.PlayerController.Get(this.playerData);
    this.projectedMorale = (int) this.Morale;
    this.ProjectedBansLifted = 0;
    this.SetUIElements();
    this.suspensionAmount.text = Translation.GetText("None");
    if (global::UI.Mode == GameMode.Club)
    {
      this.SetPlayerLeagueBans();
      this.SetContinentalBans(player);
    }
    else
      this.SetInternationalBans();
    this.AssignButtonEvents(player);
    this.GreyOutButtons();
  }

  private void SetPlayerLeagueBans()
  {
    int num;
    if (!Game.CurrentUserClubAssociation.MatchBan.TryGetValue(this.playerData.Id, out num))
      return;
    this.banLength = num;
  }

  private void SetContinentalBans(TacticsPlayer player)
  {
    int num;
    if (TacticsController.GetInstance().NextFixture != null && Game.instance.g_competitions.ContainsKey(TacticsController.GetInstance().NextFixture.fixture.CompetitionID) && Game.instance.g_competitions[TacticsController.GetInstance().NextFixture.fixture.CompetitionID].MatchBan.TryGetValue(player.PlayerID, out num))
    {
      this.banLength += num;
      this.suspensionAmount.text = $"{this.banLength} {Translation.GetText("games")}";
    }
    this.suspensionIndicator.SetActive(this.banLength > 0);
  }

  private void SetInternationalBans()
  {
    InternationalTeam internationalTeam = Game.instance.CurrentManagedInternationalTeam;
    bool flag = false;
    Competition competition;
    ref Competition local = ref competition;
    if (internationalTeam.TryGetCurrentOrNextCompetition(out local))
    {
      PlayerSuspensions suspensions = competition.Suspensions;
      this.banLength = 0;
      flag = suspensions.IsPlayerSuspended(this.playerData.Id);
      if (flag)
      {
        this.banLength = suspensions.MatchBanCount(this.playerData.Id);
        this.suspensionAmount.text = $"{this.banLength} {Translation.GetText("games")}";
      }
    }
    this.suspensionIndicator.SetActive(flag);
  }

  private void GreyOutButtons()
  {
    this.fitnessNegBtn.interactable = this.projectedFitnessBoosts > 0;
    this.fitnessPosBtn.interactable = (double) this.ProjectedFitness < 100.0 || this.playerData.IsInjured && (double) this.ProjectedFitness == (double) this.playerData.Fitness;
    this.moraleNegBtn.interactable = this.projectedMorale != (int) this.Morale;
    this.moralePosBtn.interactable = this.projectedMorale < 10;
    this.chemNegBtn.interactable = int.Parse(this.playerChemistry.text) != this.Cohesion.Total;
    this.chemPosBtn.interactable = (double) this.Cohesion.TrainingAmount < (double) PlayerTeamCohesion.PercentageDistribution.Training && int.Parse(this.playerChemistry.text) != 100;
    this.suspendedNegBtn.interactable = this.projectedBansLifted != 0;
    this.suspendedPosBtn.interactable = this.projectedBansLifted < this.banLength;
  }

  private void SetUIElements()
  {
    this.playerCard.Populate(this.playerData);
    this.playerMoral.Populate((int) this.Morale);
    this.injuryIndicator.SetActive(this.playerData.IsInjured);
    this.playerChemistry.text = this.Cohesion.Total.ToString();
    this.playerCondition.Populate(0.0f, (float) this.Fitness, 100f);
  }

  private void AssignButtonEvents(TacticsPlayer player)
  {
    ((IEnumerable<Button>) this.GetComponentsInChildren<Button>()).ToList<Button>().ForEach((Action<Button>) (x => x.onClick.RemoveAllListeners()));
    this.fitnessPosBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.anim.Play("PlayerRowBoostFitness");
      this.AddBoostToList(player, BoostType.Fitness);
    }));
    this.fitnessNegBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.anim.Play("PlayerRowBoostFitness");
      this.RemoveBoostFromList(player, BoostType.Fitness);
    }));
    this.moralePosBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.anim.Play("BoostPlayerRowMorale");
      this.AddBoostToList(player, BoostType.Morale);
    }));
    this.moraleNegBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.anim.Play("BoostPlayerRowMorale");
      this.RemoveBoostFromList(player, BoostType.Morale);
    }));
    this.chemPosBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.anim.Play("BoostPlayerRowChem");
      this.AddBoostToList(player, BoostType.Chemistry);
    }));
    this.chemNegBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.anim.Play("BoostPlayerRowChem");
      this.RemoveBoostFromList(player, BoostType.Chemistry);
    }));
    this.suspendedPosBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.anim.Play("BoostPlayerRowSuspension");
      this.AddBoostToList(player, BoostType.Suspension);
    }));
    this.suspendedNegBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.anim.Play("BoostPlayerRowSuspension");
      this.RemoveBoostFromList(player, BoostType.Suspension);
    }));
    this.boostAllBtn.onClick.AddListener((UnityAction) (() =>
    {
      this.anim.Play("PlayerBoostRowAll");
      this.BoostAllMax(player);
    }));
  }

  public void UpdateBoostPlayerRow(BoostType boostType, bool positive)
  {
    switch (boostType)
    {
      case BoostType.Fitness:
        float projectedFitness = this.ProjectedFitness;
        this.projectedFitnessBoosts = positive ? ++this.projectedFitnessBoosts : --this.projectedFitnessBoosts;
        this.playerCondition.Populate(projectedFitness, this.ProjectedFitness, 100f);
        this.ToggleInjuryUI();
        break;
      case BoostType.Morale:
        this.projectedMorale = positive ? ++this.projectedMorale : --this.projectedMorale;
        this.playerMoral.Populate(this.projectedMorale);
        break;
      case BoostType.Chemistry:
        int num = int.Parse(this.playerChemistry.text);
        this.playerChemistry.text = positive ? Mathf.Clamp(num + 10, 0, 100).ToString() : (num - 10).ToString();
        break;
      case BoostType.Suspension:
        this.ProjectedBansLifted = positive ? ++this.ProjectedBansLifted : --this.ProjectedBansLifted;
        this.suspensionAmount.text = this.banLength - this.projectedBansLifted == 1 ? $"{this.banLength - this.ProjectedBansLifted} {Translation.GetText("games")}" : $"{this.banLength - this.projectedBansLifted} {Translation.GetText("games")}";
        this.suspensionIndicator.SetActive(this.banLength - this.projectedBansLifted > 0);
        break;
    }
    this.GreyOutButtons();
  }

  private void ToggleInjuryUI()
  {
    bool flag = this.playerData.IsInjured;
    if (flag)
    {
      DateTime dateTime = this.playerData.InjuryReturnDate.AddDays(-7.0 * (((double) this.ProjectedFitness - (double) this.playerData.Fitness) / 10.0));
      if (((this.playerData.Fitness >= (byte) 100 ? 0 : ((double) this.ProjectedFitness >= 100.0 ? 1 : 0)) | (this.playerData.Fitness != (byte) 100 ? (false ? 1 : 0) : ((double) this.ProjectedFitness >= 110.0 ? 1 : 0))) != 0)
        dateTime = Game.instance.CurrentDate;
      flag = dateTime > Game.instance.CurrentDate;
    }
    this.injuryIndicator.SetActive(flag);
  }

  public void AddBoostToList(TacticsPlayer player, BoostType boostType)
  {
    if (CustomerDataController.Instance.BoostsBalance > BoostSquadModal.Instance.PendingBoostTally)
    {
      if (!this.CheckValidBoost(boostType))
        return;
      if (!BoostSquadModal.Instance.BoostsToApply.ContainsKey(player))
      {
        List<Boost> boostList = new List<Boost>()
        {
          new Boost(1, boostType)
        };
        BoostSquadModal.Instance.BoostsToApply.Add(player, boostList);
      }
      else
      {
        KeyValuePair<TacticsPlayer, List<Boost>> keyValuePair = BoostSquadModal.Instance.BoostsToApply.Where<KeyValuePair<TacticsPlayer, List<Boost>>>((Func<KeyValuePair<TacticsPlayer, List<Boost>>, bool>) (x => x.Key.PlayerID == player.PlayerID)).FirstOrDefault<KeyValuePair<TacticsPlayer, List<Boost>>>();
        List<Boost> source = keyValuePair.Value;
        Boost boost = source.Where<Boost>((Func<Boost, bool>) (x => x.boostType == boostType)).FirstOrDefault<Boost>();
        if (boost.boostType == boostType)
        {
          ++boost.boostAmount;
          keyValuePair.Value.Remove(keyValuePair.Value.Where<Boost>((Func<Boost, bool>) (x => x.boostType == boostType)).FirstOrDefault<Boost>());
          source.Add(boost);
        }
        else
          source.Add(new Boost(1, boostType));
      }
      BoostSquadModal.Instance.UpdatePendingBoosts(1);
      this.UpdateBoostPlayerRow(boostType, true);
    }
    else
      Helpers.ShowToast(Translation.GetText("not-enough-boosts"));
  }

  private bool CheckValidBoost(BoostType boostType)
  {
    if (BoostSquadModal.Instance.PendingBoostTally >= CustomerDataController.Instance.BoostsBalance)
      return false;
    switch (boostType)
    {
      case BoostType.Fitness:
        if (((double) this.ProjectedFitness < 100.0 ? 1 : (!this.playerData.IsInjured ? 0 : ((double) this.ProjectedFitness == (double) this.playerData.Fitness ? 1 : 0))) == 0)
          return false;
        break;
      case BoostType.Morale:
        if (this.projectedMorale >= 10)
          return false;
        break;
      case BoostType.Chemistry:
        int num = int.Parse(this.playerChemistry.text);
        if ((double) this.Cohesion.TrainingAmount >= (double) PlayerTeamCohesion.PercentageDistribution.Training || num >= 100)
          return false;
        break;
      case BoostType.Suspension:
        if (global::UI.Mode == GameMode.Club)
        {
          NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(this.playerData.ClubId);
          bool flag = this.playerData.IsSuspended(this.playerData.AssociationID, nextFixtureForTeam.fixture.competitiontype, nextFixtureForTeam.fixture.CompetitionID);
          if (this.ProjectedBansLifted >= this.banLength)
            return false;
          Association association;
          if (Game.instance.g_association.TryGetValue(Game.CurrentUserClubAssociationID, out association) && association.MatchBan.TryGetValue(this.playerData.Id, out int _))
            flag = true;
          if (!flag)
            return false;
          break;
        }
        if (this.ProjectedBansLifted >= this.banLength)
          return false;
        break;
    }
    return true;
  }

  private void BoostAllMax(TacticsPlayer player)
  {
    int num = 0;
    while (this.CheckValidBoost(BoostType.Fitness))
    {
      this.AddBoostToList(player, BoostType.Fitness);
      ++num;
    }
    while (this.CheckValidBoost(BoostType.Chemistry))
    {
      this.AddBoostToList(player, BoostType.Chemistry);
      ++num;
    }
    while (this.CheckValidBoost(BoostType.Morale))
    {
      this.AddBoostToList(player, BoostType.Morale);
      ++num;
    }
    for (int index = 0; index < this.banLength; ++index)
    {
      this.AddBoostToList(player, BoostType.Suspension);
      if (this.projectedBansLifted != this.banLength)
      {
        ++this.ProjectedBansLifted;
        ++num;
      }
    }
    if (num > 0)
      return;
    if (this.fitnessPosBtn.interactable || this.moralePosBtn.interactable || this.chemPosBtn.interactable || this.suspendedPosBtn.interactable)
      Helpers.ShowToast(Translation.GetText("not-enough-boosts"));
    else
      Helpers.ShowToast(Translation.GetText("maximum-value"));
  }

  public void RemoveBoostFromList(TacticsPlayer player, BoostType boostType)
  {
    if (!BoostSquadModal.Instance.BoostsToApply.ContainsKey(player))
      return;
    List<Boost> source = BoostSquadModal.Instance.BoostsToApply.Where<KeyValuePair<TacticsPlayer, List<Boost>>>((Func<KeyValuePair<TacticsPlayer, List<Boost>>, bool>) (x => (UnityEngine.Object) x.Key == (UnityEngine.Object) player)).FirstOrDefault<KeyValuePair<TacticsPlayer, List<Boost>>>().Value;
    Boost boost = source.Where<Boost>((Func<Boost, bool>) (x => x.boostType == boostType)).FirstOrDefault<Boost>();
    if (boost.boostType == boostType)
    {
      if (boost.boostAmount > 1)
      {
        --boost.boostAmount;
        source.Remove(source.Where<Boost>((Func<Boost, bool>) (x => x.boostType == boostType)).FirstOrDefault<Boost>());
        source.Add(boost);
      }
      else
        source.Remove(boost);
      BoostSquadModal.Instance.UpdatePendingBoosts(-1);
      this.UpdateBoostPlayerRow(boostType, false);
    }
    if (source.Count > 0)
      return;
    BoostSquadModal.Instance.BoostsToApply.Remove(player);
  }
}
