// Decompiled with JetBrains decompiler
// Type: ScoutRecommendations
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ScoutRecommendations
{
  public List<ScoutSearchPlayer> PlayerRecommendations = new List<ScoutSearchPlayer>();
  public List<ScoutSearchPlayer> PlayerPerfectRecommendations = new List<ScoutSearchPlayer>();
  public List<ScoutSearchPlayer> FinalPlayerList = new List<ScoutSearchPlayer>();
  public int PlayersToFind;

  public ScoutRecommendations()
  {
    this.PlayersToFind = Scouting.GetResultsAmount(Facilities.GetFacilityLevel(Facility.Scouting));
  }
}
