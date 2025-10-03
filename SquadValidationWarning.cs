// Decompiled with JetBrains decompiler
// Type: SquadValidationWarning
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SquadValidationWarning
{
  public SquadWarningCode Code;
  public int Expected;
  public int Actual;

  public SquadValidationWarning(SquadWarningCode code, int expected, int actual)
  {
    this.Code = code;
    this.Expected = expected;
    this.Actual = actual;
  }
}
