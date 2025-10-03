// Decompiled with JetBrains decompiler
// Type: AverageClubSquadStatusConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class AverageClubSquadStatusConfig : IClubSquadStatusManagerConfig
{
  private readonly (int Min, int Max) NumKeyPlayers = (3, 4);
  private readonly (int Min, int Max, int MaxTotal) NumFirstTeamPlayers = (7, 8, 11);
  private readonly (int Min, int Max, int MaxTotal) NumRotationPlayers = (6, 8, 25);
  private readonly (int Min, int Max) NumSquadPlayers = (22, 25);
  private const int MinSquadGoalKeepers = 3;

  public (int Min, int Max) GetNumKeyPlayers() => this.NumKeyPlayers;

  public (int Min, int Max, int MaxTotal) GetNumFirstTeamPlayers() => this.NumFirstTeamPlayers;

  public (int Min, int Max, int MaxTotal) GetNumRotationPlayers() => this.NumRotationPlayers;

  public (int Min, int Max) GetNumSquadPlayers() => this.NumSquadPlayers;

  public int GetMinSquadGoalKeepers() => 3;
}
