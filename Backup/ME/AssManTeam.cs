// Decompiled with JetBrains decompiler
// Type: ME.AssManTeam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System.Collections.Generic;

#nullable disable
namespace ME;

public class AssManTeam
{
  public static Dictionary<int, AssManPlayer> teamMembers;
  public Dictionary<AssManPlayer, float> values;

  public void AddPlayer(
    int id,
    int lineupNum,
    string shortName,
    FormationData.TacticalPos position,
    float value)
  {
    if (AssManTeam.teamMembers == null)
      AssManTeam.teamMembers = new Dictionary<int, AssManPlayer>();
    AssManPlayer key;
    if (!AssManTeam.teamMembers.ContainsKey(id))
    {
      key = new AssManPlayer(id, lineupNum, shortName, position);
      AssManTeam.teamMembers.Add(id, key);
    }
    else
      key = AssManTeam.teamMembers[id];
    if (this.values == null)
      this.values = new Dictionary<AssManPlayer, float>();
    if (!this.values.ContainsKey(key))
      this.values.Add(key, value);
    else
      this.values[key] = value;
  }

  public float GetAverageValueForArea(FormationData.TacticalPos pos)
  {
    float averageValueForArea = 0.0f;
    int num = 0;
    foreach (KeyValuePair<int, AssManPlayer> teamMember in AssManTeam.teamMembers)
    {
      if ((teamMember.Value.position == pos || pos == FormationData.TacticalPos.ALL_ROLES) && this.values.ContainsKey(teamMember.Value))
      {
        averageValueForArea += this.values[teamMember.Value];
        ++num;
      }
    }
    if (num > 0)
      averageValueForArea /= (float) num;
    return averageValueForArea;
  }

  public float GetAverageValueForPitchArea(AssManTeam.PitchArea toGet)
  {
    float valueForPitchArea = 0.0f;
    int num = 0;
    foreach (KeyValuePair<int, AssManPlayer> teamMember in AssManTeam.teamMembers)
    {
      if (AssManTeam.GetPitchAreaFromTacticalPos(teamMember.Value.position) == toGet && this.values.ContainsKey(teamMember.Value))
      {
        valueForPitchArea += this.values[teamMember.Value];
        ++num;
      }
    }
    if (num > 0)
      valueForPitchArea /= (float) num;
    return valueForPitchArea;
  }

  public static AssManTeam.PitchArea GetPitchAreaFromTacticalPos(FormationData.TacticalPos pos)
  {
    switch (pos)
    {
      case FormationData.TacticalPos.DC:
        return AssManTeam.PitchArea.Defenders;
      case FormationData.TacticalPos.DLR:
        return AssManTeam.PitchArea.Defenders;
      case FormationData.TacticalPos.DM:
        return AssManTeam.PitchArea.Midfielders;
      case FormationData.TacticalPos.DMLR:
        return AssManTeam.PitchArea.Midfielders;
      case FormationData.TacticalPos.MC:
        return AssManTeam.PitchArea.Midfielders;
      case FormationData.TacticalPos.MLR:
        return AssManTeam.PitchArea.Midfielders;
      case FormationData.TacticalPos.AM:
        return AssManTeam.PitchArea.Midfielders;
      case FormationData.TacticalPos.AMLR:
        return AssManTeam.PitchArea.Midfielders;
      case FormationData.TacticalPos.FC:
        return AssManTeam.PitchArea.Forwards;
      case FormationData.TacticalPos.FLR:
        return AssManTeam.PitchArea.Forwards;
      default:
        return AssManTeam.PitchArea.None;
    }
  }

  public enum PitchArea
  {
    None,
    Defenders,
    Midfielders,
    Forwards,
  }

  public enum Mood
  {
    None,
    Neutral,
    Surprised,
    Happy,
    Angry,
    Advice,
  }
}
