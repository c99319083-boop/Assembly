// Decompiled with JetBrains decompiler
// Type: ManyMatchesPlayerInCircleDebugger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System;

#nullable disable
public class ManyMatchesPlayerInCircleDebugger : ManyMatchCheckState
{
  private static bool HitFlag;
  private static string extraData;
  private string generatedText;

  public static void SetHitErrorFlag(string extraText)
  {
    ManyMatchesPlayerInCircleDebugger.HitFlag = true;
    ManyMatchesPlayerInCircleDebugger.extraData = extraText;
  }

  public override bool CheckOnce() => true;

  public override bool CheckState(cState toCheck)
  {
    int num = ManyMatchesPlayerInCircleDebugger.HitFlag ? 1 : 0;
    return ManyMatchesPlayerInCircleDebugger.HitFlag;
  }

  private void GenerateDebugText(cState state)
  {
    this.generatedText = $"{DateTime.Now.TimeOfDay.ToString()}|{state.time.ToString()}|";
    this.generatedText += ManyMatchesPlayerInCircleDebugger.extraData;
  }

  public override string GetDescription()
  {
    return "Pauses when an error is hit from GetPlayersInCircleQuick";
  }

  public override bool PauseOnHit() => true;

  public override string Title() => "Get Players in circle quick error check";

  public override string GetOutputText() => this.generatedText;
}
