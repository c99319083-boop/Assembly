// Decompiled with JetBrains decompiler
// Type: GoalEventState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System;

#nullable disable
public class GoalEventState : ManyMatchCheckState
{
  private string generatedText;

  public override bool CheckOnce() => false;

  public override bool CheckState(cState toCheck)
  {
    if (toCheck.engineState != 2)
      return false;
    this.GenerateDebugText(toCheck);
    return true;
  }

  private void GenerateDebugText(cState state)
  {
    this.generatedText = $"{DateTime.Now.TimeOfDay.ToString()}|{state.time.ToString()}|";
    this.generatedText += Environment.NewLine;
    this.generatedText += Environment.NewLine;
    if (state.engineStateInfo.ContainsKey("players"))
    {
      cPlayerID[] cPlayerIdArray = (cPlayerID[]) state.engineStateInfo["players"];
      this.generatedText = $"{this.generatedText}Scorer {ManyMatchesDebugChecker.Instance.GetName(cPlayerIdArray[0].team, cPlayerIdArray[0].playerNum)}";
    }
    else
      this.generatedText += "Could not get scorer data";
  }

  public override string GetDescription() => "Pauses whenever a goal state is generated.";

  public override bool PauseOnHit() => true;

  public override string Title() => "Goal Check";

  public override string GetOutputText() => this.generatedText;
}
