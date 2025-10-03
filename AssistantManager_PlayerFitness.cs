// Decompiled with JetBrains decompiler
// Type: AssistantManager_PlayerFitness
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System.Collections.Generic;

#nullable disable
public class AssistantManager_PlayerFitness
{
  private Dictionary<int, float> initialFitnessLevels;
  private float fitnessWarningPoint = 45f;
  private float fitnessSubstitutionPoint = 60f;

  public void OnMatchStart()
  {
    if (this.initialFitnessLevels == null)
      this.initialFitnessLevels = new Dictionary<int, float>();
    else
      this.initialFitnessLevels.Clear();
    foreach (KeyValuePair<int, cPlayer> keyValuePair in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[SeController.instance.match.managedTeam].playerCache)
    {
      if (!this.initialFitnessLevels.ContainsKey(keyValuePair.Value.attributes.id))
        this.initialFitnessLevels.Add(keyValuePair.Value.attributes.id, 100f);
    }
  }

  public void PerformCheck()
  {
  }

  private void PerformOpponentFitnessCheck()
  {
  }

  private List<int> CheckForPotentialSub(int player)
  {
    if (SeController.instance.match.teams[SeController.instance.match.managedTeam].numSubs > 0)
    {
      int num = AssistantManager.Instance.IsFirstHalf ? 1 : 0;
    }
    return (List<int>) null;
  }

  private int GetPositionWeight(int toSwapPosition, int toCheckPrefered) => 0;
}
