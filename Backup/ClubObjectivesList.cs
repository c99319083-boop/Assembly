// Decompiled with JetBrains decompiler
// Type: ClubObjectivesList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class ClubObjectivesList
{
  public List<ClubObjectivesData> ClubObjectives { get; set; } = new List<ClubObjectivesData>();

  public void ClearObjectives(bool fullReset)
  {
    for (int index = this.ClubObjectives.Count - 1; index >= 0; --index)
    {
      ClubObjectivesData clubObjective = this.ClubObjectives[index];
      if (fullReset || clubObjective.IsExpiredFreshSeason())
      {
        UnityEngine.Debug.Log((object) $"Matt: ClearObjectives() {clubObjective.SubType.ToString()} is to be cleared.");
        this.ClubObjectives.RemoveAt(index);
      }
      else
        UnityEngine.Debug.Log((object) $"Matt: ClearObjectives() {clubObjective.SubType.ToString()} is STILL active.");
    }
  }

  public void Add(ClubObjectivesList objectivesList)
  {
    this.ClubObjectives.AddRange((IEnumerable<ClubObjectivesData>) objectivesList.ClubObjectives);
  }

  public bool TryGetObjective(ClubObjectiveSubType subType, out ClubObjectivesData foundObjective)
  {
    foreach (ClubObjectivesData clubObjective in this.ClubObjectives)
    {
      if (clubObjective.SubType == subType)
      {
        foundObjective = clubObjective;
        return true;
      }
    }
    foundObjective = (ClubObjectivesData) null;
    return false;
  }
}
