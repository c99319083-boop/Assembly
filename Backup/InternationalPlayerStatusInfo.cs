// Decompiled with JetBrains decompiler
// Type: InternationalPlayerStatusInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class InternationalPlayerStatusInfo : PlayerStatusInfo
{
  private const int DailyFitnessIncreaseCap = 10;
  public PlayerTeamCohesion cohesion = (PlayerTeamCohesion) new InternationalPlayerTeamCohesion();

  public int PlayerId { get; set; }

  public new PlayerTeamCohesion Cohesion
  {
    get
    {
      ((InternationalPlayerTeamCohesion) this.cohesion).Set(this.PlayerData);
      return this.cohesion;
    }
  }

  public PlayerData PlayerData => Game.playerData(this.PlayerId);

  public void Init(int playerId)
  {
    this.PlayerId = playerId;
    this.Fitness = this.PlayerData.Fitness;
  }

  public void ProcessFitness()
  {
    PlayerData playerData = this.PlayerData;
    if (playerData.IsInjured)
      this.Fitness = playerData.Fitness;
    else
      this.Fitness = (byte) Math.Min(100, (int) this.Fitness + Math.Min((int) ValueModifierController.ApplyModifier(ModifierType.Conditioning, playerData.Age < 32 /*0x20*/ ? (double) (Game.instance.Random.GetRand() % 5 + 2) : (double) (Game.instance.Random.GetRand() % 3 + 2)), 10));
  }
}
