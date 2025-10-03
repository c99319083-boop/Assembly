// Decompiled with JetBrains decompiler
// Type: MatchdayBoost
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Networking;

#nullable disable
public class MatchdayBoost
{
  public const int MaxPlayers = 3;
  private const float PlayerBoostAmount = 5f;
  public static System.Action OnBoostApplied;
  public bool ReshowBoost;
  private bool success;

  public bool MatchdayBoostingValid
  {
    get
    {
      return RemoteConfig.GetValue(RemoteKeys.FirstMatchBoostsEnabled, true) || App.instance.NumGamesPlayedThisSave >= 1;
    }
  }

  public bool PlayerBoostedThisMatchday => this.success;

  public List<MatchdayBoostPlayer> BoostPlayers { get; private set; } = new List<MatchdayBoostPlayer>();

  public int SelectedPlayerIndex { get; private set; } = -1;

  public bool FillPlayerOptions()
  {
    List<int> eligiblePlayers = this.GetEligiblePlayers();
    if (eligiblePlayers.Count < 3)
      return false;
    eligiblePlayers.Shuffle<int>();
    for (int index = 0; index < eligiblePlayers.Count && this.BoostPlayers.Count < 3; ++index)
    {
      int num = eligiblePlayers[index];
      PlayerData playerData = Game.playerData(num);
      if (!ManagerTraitsController.Instance.TryGetTrait(TraitId.GiveYouthAChance, out UnlockedManagerTraitData _) || !playerData.IsYouthPlayer)
        this.BoostPlayers.Add(new MatchdayBoostPlayer(num));
    }
    if (this.BoostPlayers.Count < 3)
      return false;
    float originalValue = 5f;
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.PepTalk, out trait))
      originalValue = Math.Max(0.0f, Helpers.ApplyPercentageModifier(originalValue, trait.CurrentLevelData.AffectAmount));
    for (int index = 0; index < 3; ++index)
    {
      this.BoostPlayers[index].BoostAmount = originalValue;
      byte displayRating = (byte) Game.playerData(this.BoostPlayers[index].PlayerID).DisplayRating;
      this.BoostPlayers[index].NewRating = (byte) Math.Min((double) displayRating + Math.Ceiling((double) this.BoostPlayers[index].BoostAmount / 100.0 * (double) displayRating), 99.0);
    }
    return true;
  }

  public void AddPlayer(PlayerData playerData, byte ratingIncrease)
  {
    MatchdayBoostPlayer matchdayBoostPlayer = new MatchdayBoostPlayer(playerData.Id);
    byte displayRating = (byte) playerData.DisplayRating;
    byte num;
    matchdayBoostPlayer.NewRating = num = (byte) ((uint) displayRating + (uint) ratingIncrease);
    matchdayBoostPlayer.HasBeenBoosted = true;
    this.BoostPlayers.Add(matchdayBoostPlayer);
  }

  public void BoostButtonClicked(int index, int boostAmount)
  {
    this.SelectedPlayerIndex = index;
    UI.GetInstance().ShowGenericLoading();
    CustomerDataController.Instance.ConsumeItem(boostAmount, 0, new AjaxRequestUnityWebRequestCallback(this.BoostPlayerCallback));
    this.ReshowBoost = CustomerDataController.Instance.BoostsBalance >= boostAmount;
  }

  private void BoostPlayerCallback(UnityWebRequest response)
  {
    UI.GetInstance().HideGenericLoading();
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (!CustomerDataController.JsonDataGetSuccess(data))
      return;
    int num = (int) data["updatedvalues"][(object) "Boosts"];
    CustomerDataController.Instance.SetCurUserBoostAmount(num);
    App.instance.matchdayBoost.AwardPreMatchBoost();
    System.Action onBoostApplied = MatchdayBoost.OnBoostApplied;
    if (onBoostApplied == null)
      return;
    onBoostApplied();
  }

  public void WatchAdButtonClicked(int index)
  {
    this.SelectedPlayerIndex = index;
    AdMobController.Instance.ShowAd(RewardVideoType.PreMatchPlayerBoost);
  }

  public List<int> GetSelectedPreMatchBoostPlayers()
  {
    List<int> matchBoostPlayers = new List<int>();
    if (this.success)
    {
      for (int index = 0; index < this.BoostPlayers.Count; ++index)
      {
        if (this.BoostPlayers[index].HasBeenBoosted)
          matchBoostPlayers.Add(this.BoostPlayers[index].PlayerID);
      }
    }
    return matchBoostPlayers;
  }

  public bool TryGetPlayer(int playerID, out MatchdayBoostPlayer boostPlayer)
  {
    for (int index = 0; index < this.BoostPlayers.Count; ++index)
    {
      if (this.BoostPlayers[index].PlayerID == playerID)
      {
        boostPlayer = this.BoostPlayers[index];
        return true;
      }
    }
    boostPlayer = (MatchdayBoostPlayer) null;
    return false;
  }

  public bool GetBoostedPlayer(int playerID, out MatchdayBoostPlayer boostPlayer)
  {
    if (this.TryGetPlayer(playerID, out boostPlayer) && boostPlayer.HasBeenBoosted)
      return true;
    boostPlayer = (MatchdayBoostPlayer) null;
    return false;
  }

  public float GetSelectedPreMatchBoostAmount() => this.success ? 5f : 0.0f;

  public byte GetSelectedPreMatchNewRating(int playerId)
  {
    if (this.success)
    {
      for (int index = 0; index < this.BoostPlayers.Count; ++index)
      {
        if (this.BoostPlayers[index].PlayerID == playerId)
          return this.BoostPlayers[index].NewRating;
      }
    }
    return 0;
  }

  public void AwardPreMatchBoost()
  {
    this.BoostPlayers[this.SelectedPlayerIndex].HasBeenBoosted = true;
    this.success = true;
  }

  private List<int> GetEligiblePlayers()
  {
    List<int> list = UI.Mode != GameMode.Club ? ((IEnumerable<int>) InternationalController.Instance.ManagedAssociation.CurrentTactics.lineUp).Take<int>(11).ToList<int>() : ((IEnumerable<int>) Game.instance.CurrentManagedClub.currentTactics.lineUp).Take<int>(11).ToList<int>();
    list.Shuffle<int>();
    return list;
  }
}
