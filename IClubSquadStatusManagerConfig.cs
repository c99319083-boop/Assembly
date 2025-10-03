// Decompiled with JetBrains decompiler
// Type: IClubSquadStatusManagerConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public interface IClubSquadStatusManagerConfig
{
  (int Min, int Max) GetNumKeyPlayers();

  (int Min, int Max, int MaxTotal) GetNumFirstTeamPlayers();

  (int Min, int Max, int MaxTotal) GetNumRotationPlayers();

  (int Min, int Max) GetNumSquadPlayers();

  int GetMinSquadGoalKeepers();
}
