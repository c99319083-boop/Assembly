// Decompiled with JetBrains decompiler
// Type: InjuredPlayers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class InjuredPlayers
{
  public const int BoostInjuryReductionAmount = -7;
  public Dictionary<int, InjuredPlayer> Injuries = new Dictionary<int, InjuredPlayer>();
  public Dictionary<int, List<InjuredPlayer>> InjuriesThisSeason = new Dictionary<int, List<InjuredPlayer>>();
  public Dictionary<int, List<InjuredPlayer>> InjuriesCompleted = new Dictionary<int, List<InjuredPlayer>>();

  public void AddPlayerInjury(int playerId, DateTime startDate, DateTime endDate, int type)
  {
    if (endDate > Game.instance.CurrentDate)
      this.Injuries[playerId] = new InjuredPlayer()
      {
        Start = startDate,
        End = endDate,
        Type = type
      };
    else
      this.AddInjuryToSeasonList(playerId, new InjuredPlayer()
      {
        Start = startDate,
        End = endDate,
        Type = type
      });
  }

  public bool ReduceInjuryLength(int playerId, int NumDays)
  {
    this.Injuries[playerId].End = this.Injuries[playerId].End.AddDays((double) NumDays);
    return this.isRecovered(playerId);
  }

  public void ForceRecover(int playerId)
  {
    this.Injuries[playerId].End = Game.instance.CurrentDate.AddDays(-1.0);
    this.Recovered(playerId);
  }

  public void Process()
  {
    foreach (KeyValuePair<int, InjuredPlayer> keyValuePair in this.Injuries.Reverse<KeyValuePair<int, InjuredPlayer>>())
    {
      if (keyValuePair.Value.End <= Game.instance.CurrentDate)
        this.isRecovered(keyValuePair.Key);
    }
  }

  public void ClearSeasonHistory()
  {
    this.InjuriesThisSeason = new Dictionary<int, List<InjuredPlayer>>();
  }

  public bool isRecovered(int playerId)
  {
    if (!(this.Injuries[playerId].End <= Game.instance.CurrentDate))
      return false;
    this.Recovered(playerId);
    return true;
  }

  public void Recovered(int playerId)
  {
    this.AddInjuryToCompletedList(playerId, this.Injuries[playerId]);
    this.AddInjuryToSeasonList(playerId, this.Injuries[playerId]);
    this.Injuries.Remove(playerId);
  }

  public void AddInjuryToCompletedList(int playerId, InjuredPlayer injury)
  {
    if (!this.InjuriesCompleted.ContainsKey(playerId))
      this.InjuriesCompleted[playerId] = new List<InjuredPlayer>();
    this.InjuriesCompleted[playerId].Add(injury);
  }

  public void AddInjuryToSeasonList(int playerId, InjuredPlayer injury)
  {
    if (!this.InjuriesThisSeason.ContainsKey(playerId))
      this.InjuriesThisSeason[playerId] = new List<InjuredPlayer>();
    this.InjuriesThisSeason[playerId].Add(injury);
  }

  public void Persist()
  {
    Game.instance.sqLiteService.CreateInjuryTbl();
    foreach (KeyValuePair<int, InjuredPlayer> injury in this.Injuries)
      Game.instance.sqLiteService.playerInjuryTbl.Add(injury.Key, injury.Value);
    foreach (KeyValuePair<int, List<InjuredPlayer>> keyValuePair in this.InjuriesThisSeason)
    {
      foreach (InjuredPlayer playerInjury in keyValuePair.Value)
        Game.instance.sqLiteService.playerInjuryTbl.Add(keyValuePair.Key, playerInjury);
    }
  }

  public void Clear() => this.InjuriesCompleted.Clear();
}
