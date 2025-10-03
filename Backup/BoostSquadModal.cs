// Decompiled with JetBrains decompiler
// Type: BoostSquadModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public class BoostSquadModal : MonoBehaviour
{
  public static BoostSquadModal Instance;
  private List<BoostPlayerRow> playerRows = new List<BoostPlayerRow>();
  private int availableBoostTally;
  [Header("Squad List")]
  [SerializeField]
  private GameObject rowPrefab;
  [Header("Boosts")]
  [SerializeField]
  private TextMeshProUGUI availableBoosts;
  [SerializeField]
  private TextMeshProUGUI pendingBoosts;
  [Header("Buttons")]
  [SerializeField]
  private Button confirmBoostsBtn;
  [SerializeField]
  private Button resetBoostsBtn;
  public int PendingBoostTally;

  public Dictionary<TacticsPlayer, List<Boost>> BoostsToApply { get; set; } = new Dictionary<TacticsPlayer, List<Boost>>();

  public event Action<List<int>> OnPopulateModal;

  public event Action<int> OnUpdatePendingBoosts;

  private void Start()
  {
    this.confirmBoostsBtn.onClick.AddListener(new UnityAction(this.ApplyBoosts));
    this.resetBoostsBtn.onClick.AddListener(new UnityAction(this.ResetModal));
  }

  private void OnEnable()
  {
    this.OnUpdatePendingBoosts += new Action<int>(this.UpdatePendingBoostTally);
    this.OnPopulateModal += new Action<List<int>>(this.DrawPlayerList);
    this.ResetBoosts();
    if (!((UnityEngine.Object) BoostSquadModal.Instance == (UnityEngine.Object) null))
      return;
    BoostSquadModal.Instance = this;
  }

  private void OnDisable()
  {
    this.OnUpdatePendingBoosts -= new Action<int>(this.UpdatePendingBoostTally);
    this.OnPopulateModal -= new Action<List<int>>(this.DrawPlayerList);
  }

  public void PopulateModal(List<int> playerIDs = null)
  {
    Action<List<int>> onPopulateModal = this.OnPopulateModal;
    if (onPopulateModal == null)
      return;
    onPopulateModal(playerIDs);
  }

  public void UpdatePendingBoosts(int amount)
  {
    Action<int> updatePendingBoosts = this.OnUpdatePendingBoosts;
    if (updatePendingBoosts == null)
      return;
    updatePendingBoosts(amount);
  }

  private void DrawPlayerList(List<int> playerIDs = null) => this.DrawPlayerRows(playerIDs);

  private void DrawPlayerRows(List<int> playerIDs = null)
  {
    List<TacticsPlayer> source = TacticsController.GetInstance().TacticsPlayers.ToList<TacticsPlayer>();
    if (playerIDs != null)
    {
      List<TacticsPlayer> tacticsPlayerList = new List<TacticsPlayer>();
      for (int i = 0; i < playerIDs.Count; i++)
        tacticsPlayerList.Add(source.Where<TacticsPlayer>((Func<TacticsPlayer, bool>) (x => x.PlayerID == playerIDs[i])).FirstOrDefault<TacticsPlayer>());
      source = tacticsPlayerList;
    }
    for (int index = 0; index < source.Count; ++index)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.rowPrefab, this.rowPrefab.transform.parent);
      gameObject.GetComponent<BoostPlayerRow>().DrawBoostPlayerRow(source[index]);
      this.playerRows.Add(gameObject.GetComponent<BoostPlayerRow>());
    }
    this.rowPrefab.SetActive(false);
  }

  private void UpdatePendingBoostTally(int amount)
  {
    this.PendingBoostTally += amount;
    this.pendingBoosts.text = $"x{this.PendingBoostTally}";
    this.availableBoostTally -= amount;
    this.availableBoosts.text = $"x{this.availableBoostTally}";
  }

  private void ApplyBoosts()
  {
    if (this.BoostsToApply.Count <= 0)
    {
      Helpers.ShowToast(Translation.GetText("no-boosts-selected"));
    }
    else
    {
      global::UI.GetInstance().ShowGenericLoading();
      this.confirmBoostsBtn.interactable = false;
      Dictionary<string, object> callBackedVars = new Dictionary<string, object>()
      {
        {
          "playerBoosts",
          (object) this.GetPendingBoostPlayers()
        }
      };
      CustomerDataController.Instance.ConsumeItem(this.PendingBoostTally, 0, new AjaxRequestUnityWebRequestCallback(this.GiveBoostCallBack), callBackedVars);
    }
  }

  private List<BoostSquadModal.BoostPlayer> GetPendingBoostPlayers()
  {
    return this.BoostsToApply.Select<KeyValuePair<TacticsPlayer, List<Boost>>, BoostSquadModal.BoostPlayer>((Func<KeyValuePair<TacticsPlayer, List<Boost>>, BoostSquadModal.BoostPlayer>) (x => new BoostSquadModal.BoostPlayer()
    {
      PlayerID = x.Key.PlayerID,
      FitnessBoosts = x.Value.Where<Boost>((Func<Boost, bool>) (y => y.boostType == BoostType.Fitness)).ToList<Boost>().Sum<Boost>((Func<Boost, int>) (y => y.boostAmount)),
      MoraleBoosts = x.Value.Where<Boost>((Func<Boost, bool>) (y => y.boostType == BoostType.Morale)).ToList<Boost>().Sum<Boost>((Func<Boost, int>) (y => y.boostAmount)),
      ChemistryBoosts = x.Value.Where<Boost>((Func<Boost, bool>) (y => y.boostType == BoostType.Chemistry)).ToList<Boost>().Sum<Boost>((Func<Boost, int>) (y => y.boostAmount)),
      SuspensionBoosts = x.Value.Where<Boost>((Func<Boost, bool>) (y => y.boostType == BoostType.Suspension)).ToList<Boost>().Sum<Boost>((Func<Boost, int>) (y => y.boostAmount))
    })).ToList<BoostSquadModal.BoostPlayer>();
  }

  private void ResetBoosts()
  {
    this.BoostsToApply.Clear();
    this.availableBoostTally = CustomerDataController.Instance.BoostsBalance;
    this.availableBoosts.text = $"x{this.availableBoostTally}";
    this.PendingBoostTally = 0;
    this.pendingBoosts.text = $"x{this.PendingBoostTally}";
  }

  private void ResetModal()
  {
    foreach (BoostPlayerRow playerRow in this.playerRows)
      playerRow.DrawBoostPlayerRow(playerRow.tacticsPlayer);
    this.ResetBoosts();
  }

  private void GiveBoostCallBack(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      if (data["callback"] == null)
        CrashReportLogging.LogToConsole("The key 'callback' is missing from jsonData");
      if (data["updatedvalues"] == null)
        CrashReportLogging.LogToConsole("The key 'updatedvalues' is missing from jsonData");
      JObject jobject = JObject.Parse(data["callback"].ToString());
      List<BoostSquadModal.BoostPlayer> boostPlayerList = new List<BoostSquadModal.BoostPlayer>();
      foreach (JToken jtoken in (IEnumerable<JToken>) jobject["playerBoosts"])
        boostPlayerList.Add(jtoken.ToObject<BoostSquadModal.BoostPlayer>());
      int num = (int) data["updatedvalues"][(object) "Boosts"];
      CustomerDataController.Instance.SetCurUserBoostAmount(num);
      CrashReportLogging.LogToConsole($"BoostSquadModal.GiveBoostCallback() - UI Instance is null? {(UnityEngine.Object) global::UI.GetInstance() == (UnityEngine.Object) null}");
      List<TacticsPlayer> list = this.BoostsToApply.Keys.ToList<TacticsPlayer>();
      foreach (BoostSquadModal.BoostPlayer player in boostPlayerList)
      {
        TacticsPlayer tacticsPlayerToBoost = this.GetTacticsPlayerToBoost(list, player.PlayerID);
        PlayerData playerData = Game.playerData(player.PlayerID);
        CrashReportLogging.LogToConsole($"BoostSquadModal.GiveBoostCallback() - tacticsPlayer is null? {(UnityEngine.Object) tacticsPlayerToBoost == (UnityEngine.Object) null}");
        CrashReportLogging.LogToConsole($"BoostSquadModal.GiveBoostCallback() - playerData is null? {playerData == null}");
        this.ApplyBoosts(player, tacticsPlayerToBoost, playerData);
      }
      CrashReportLogging.LogToConsole($"BoostSquadModal.GiveBoostCallback() - confirmBoostsBtn is null? {(UnityEngine.Object) this.confirmBoostsBtn == (UnityEngine.Object) null}");
      if ((UnityEngine.Object) this.confirmBoostsBtn != (UnityEngine.Object) null)
        this.confirmBoostsBtn.interactable = true;
      ModalController.Instance().CloseModal();
      Save.SaveData();
    }
    global::UI.GetInstance().HideGenericLoading();
  }

  private void ApplyBoosts(
    BoostSquadModal.BoostPlayer player,
    TacticsPlayer tacticsPlayer,
    PlayerData playerData)
  {
    if (!((UnityEngine.Object) tacticsPlayer != (UnityEngine.Object) null) || playerData == null)
      return;
    this.FitnessBoost(player, tacticsPlayer, playerData);
    this.MoraleBoost(player, tacticsPlayer, playerData);
    if (global::UI.IsClubMode)
      this.ChemistryBoost(player, tacticsPlayer, playerData);
    else
      this.InternationalChemistryBoost(player, tacticsPlayer, playerData);
    if (global::UI.Mode == GameMode.Club)
      this.SuspensionBoost(player, tacticsPlayer);
    else
      this.InternationalSuspensionBoost(player);
  }

  private TacticsPlayer GetTacticsPlayerToBoost(List<TacticsPlayer> tacticsPlayers, int playerID)
  {
    for (int index = 0; index < tacticsPlayers.Count; ++index)
    {
      if (tacticsPlayers[index].PlayerID == playerID)
        return tacticsPlayers[index];
    }
    return (TacticsPlayer) null;
  }

  private void FitnessBoost(
    BoostSquadModal.BoostPlayer player,
    TacticsPlayer tacticsPlayer,
    PlayerData playerData)
  {
    if (player.FitnessBoosts <= 0)
      return;
    PlayerStatusInfo status = playerData.StatusInfo;
    if (global::UI.Mode == GameMode.International)
      status = (PlayerStatusInfo) InternationalController.Instance.PlayerController.Get(playerData).Status;
    playerData.ApplyFitnessBoost(10 * player.FitnessBoosts, status);
    tacticsPlayer.playerFitness = (float) playerData.Fitness;
    if (playerData.IsInjured)
    {
      if (playerData.Fitness >= (byte) 100)
        Game.instance.g_injuredPlayers.ForceRecover(playerData.Id);
      else
        Game.instance.g_injuredPlayers.ReduceInjuryLength(playerData.Id, -7 * player.FitnessBoosts);
    }
    tacticsPlayer.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount = tacticsPlayer.playerFitness;
    tacticsPlayer.transform.Find("Condition/Image").GetComponent<Image>().color = App.instance.getColourForFitnessText(tacticsPlayer.transform.Find("Condition").GetComponent<ProgressBar>().targetAmount);
    AnalyticsController.TrackBoostOutEvent(BoostType.Fitness, "Token");
  }

  private void MoraleBoost(
    BoostSquadModal.BoostPlayer player,
    TacticsPlayer tacticsPlayer,
    PlayerData playerData)
  {
    if (player.MoraleBoosts <= 0)
      return;
    PlayerStatusInfo playerStatus = !global::UI.IsClubMode ? (PlayerStatusInfo) InternationalController.Instance.PlayerController.Get(playerData).Status : playerData.StatusInfo;
    playerData.ApplyMoraleBoost(player.MoraleBoosts, playerStatus);
    tacticsPlayer.PlayerMorale = (int) playerData.Morale;
    this.UpdateMoraleDonut(tacticsPlayer);
    AnalyticsController.TrackBoostOutEvent(BoostType.Morale, "Token");
    tacticsPlayer.GetComponent<Animation>().Play("TacticsBoostMorale");
  }

  private void UpdateMoraleDonut(TacticsPlayer tacticsPlayer)
  {
    tacticsPlayer.moraleInfo.transform.Find("Donut/Image").GetComponent<Image>().sprite = global::UI.GetInstance().GetMoralSprite(tacticsPlayer.PlayerMorale);
    tacticsPlayer.moraleInfo.transform.Find("Donut").GetComponent<Image>().fillAmount = (float) tacticsPlayer.PlayerMorale / 10f;
    tacticsPlayer.moraleInfo.transform.Find("Donut").GetComponent<Image>().color = Helpers.GetDonutFillColour(tacticsPlayer.transform.Find("MoraleInfoRowPanel/Donut").GetComponent<Image>().fillAmount);
  }

  private void ChemistryBoost(
    BoostSquadModal.BoostPlayer player,
    TacticsPlayer tacticsPlayer,
    PlayerData playerData)
  {
    if (player.ChemistryBoosts <= 0)
      return;
    PlayerTeamCohesion teamCohesion = playerData.TeamCohesion;
    float amount = (float) (10 * player.ChemistryBoosts);
    int match = PlayerTeamCohesion.PercentageDistribution.Match;
    int training = PlayerTeamCohesion.PercentageDistribution.Training;
    if ((double) tacticsPlayer.PlayerCohesionTraining < (double) training)
    {
      teamCohesion.AlterTrainingCohesion(amount);
      tacticsPlayer.PlayerCohesionTraining += amount;
      if ((double) tacticsPlayer.PlayerCohesionTraining > (double) training)
      {
        amount = tacticsPlayer.PlayerCohesionTraining - (float) training;
        tacticsPlayer.PlayerCohesionTraining = (float) training;
      }
      else
        amount = 0.0f;
    }
    if ((double) amount > 0.0 && (double) tacticsPlayer.PlayerCohesionTactics < (double) match)
    {
      teamCohesion.AlterTacticsCohesion(amount);
      tacticsPlayer.PlayerCohesionTactics += amount;
      if ((double) tacticsPlayer.PlayerCohesionTactics > (double) match)
        tacticsPlayer.PlayerCohesionTactics = (float) match;
    }
    tacticsPlayer.PlayerCohesion = playerData.TeamCohesion.Total;
    tacticsPlayer.transform.Find("Chemistry/Text").GetComponent<TextMeshProUGUI>().text = tacticsPlayer.PlayerCohesion.ToString();
    TacticsController.GetInstance().tacticsScreen.UpdateTeamCohesion();
    tacticsPlayer.GetComponent<Animation>().Play("TacticsBoostChem");
  }

  private void InternationalChemistryBoost(
    BoostSquadModal.BoostPlayer player,
    TacticsPlayer tacticsPlayer,
    PlayerData playerData)
  {
    if (player.ChemistryBoosts <= 0)
      return;
    float amount = (float) (10 * player.ChemistryBoosts);
    InternationalPlayer internationalPlayer = InternationalController.Instance.PlayerController.Get(playerData);
    internationalPlayer.Cohesion.AlterBoostAmount(amount);
    tacticsPlayer.PlayerCohesion = internationalPlayer.Cohesion.Total;
    tacticsPlayer.transform.Find("Chemistry/Text").GetComponent<TextMeshProUGUI>().text = tacticsPlayer.PlayerCohesion.ToString();
    TacticsController.GetInstance().tacticsScreen.UpdateTeamCohesion();
    Dictionary<string, string> dictionary = new Dictionary<string, string>()
    {
      {
        "gameMode",
        FirebaseEventParam.GetGameModeParamValue()
      },
      {
        "number",
        player.ChemistryBoosts.ToString()
      }
    };
    AnalyticsController.TrackBoostOutEvent(BoostType.Chemistry, "Token");
    tacticsPlayer.GetComponent<Animation>().Play("TacticsBoostChem");
  }

  private void SuspensionBoost(BoostSquadModal.BoostPlayer player, TacticsPlayer tacticsPlayer)
  {
    if (player.SuspensionBoosts <= 0)
      return;
    if (TacticsController.GetInstance().NextFixture.fixture.competitiontype == eCompetitionType.Continental)
    {
      Competition gCompetition = Game.instance.g_competitions[TacticsController.GetInstance().NextFixture.fixture.CompetitionID];
      CrashReportLogging.LogToConsole($"Is var continentalCompetition null? {gCompetition == null}");
      if (gCompetition.MatchBan.ContainsKey(player.PlayerID))
      {
        CrashReportLogging.LogToConsole("matchBan contains the Key: player.PlayerID");
        gCompetition.MatchBan[player.PlayerID] -= player.SuspensionBoosts;
        if (gCompetition.MatchBan[player.PlayerID] <= 0)
        {
          CrashReportLogging.LogToConsole("matchBan less than or equal to 0");
          gCompetition.MatchBan.Remove(player.PlayerID);
        }
      }
    }
    else
    {
      Association userClubAssociation = Game.CurrentUserClubAssociation;
      if (userClubAssociation.MatchBan.ContainsKey(player.PlayerID))
      {
        userClubAssociation.MatchBan[player.PlayerID] -= player.SuspensionBoosts;
        if (userClubAssociation.MatchBan[player.PlayerID] <= 0)
          userClubAssociation.MatchBan.Remove(player.PlayerID);
      }
    }
    tacticsPlayer.transform.Find("RC").gameObject.SetActive(tacticsPlayer.Suspended);
    AnalyticsController.TrackBoostOutEvent(BoostType.Suspension, "Token");
  }

  private void InternationalSuspensionBoost(BoostSquadModal.BoostPlayer player)
  {
    Competition competition;
    if (player.SuspensionBoosts <= 0 || !Game.instance.CurrentManagedInternationalTeam.TryGetCurrentOrNextCompetition(out competition))
      return;
    PlayerSuspensions suspensions = competition.Suspensions;
    if (!suspensions.IsPlayerSuspended(player.PlayerID))
      return;
    for (int index = 0; index < player.SuspensionBoosts; ++index)
      suspensions.ReduceMatchBans(player.PlayerID);
  }

  private struct BoostPlayer
  {
    public int PlayerID { get; set; }

    public int FitnessBoosts { get; set; }

    public int MoraleBoosts { get; set; }

    public int ChemistryBoosts { get; set; }

    public int SuspensionBoosts { get; set; }
  }
}
