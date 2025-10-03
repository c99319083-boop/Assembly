// Decompiled with JetBrains decompiler
// Type: PlayerContractWageConcernChangeDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerContractWageConcernChangeDebug(
  int playerID,
  sbyte concernChange,
  sbyte concernValue) : PlayerConcernChangeDebug(playerID, concernChange, concernValue)
{
  public PlayerConcernSummary IsHappy { get; set; }

  public int CurrentWage { get; set; }

  public int ExpectedWage { get; set; }

  public float AcceptableWage { get; set; }

  public float AboveExpectedWage { get; set; }

  public override string ToString()
  {
    return base.ToString() + $"IsHappy = <color={this.GetPlayerConcernHappinessDebugColour(this.IsHappy)}>{this.IsHappy}</color> " + $"CurrentWage = <color={this.GetGreenOrangeRedValue((double) this.AcceptableWage, (double) this.AboveExpectedWage, (double) this.CurrentWage)}>{this.CurrentWage}</color> " + $"ExpectedWage = {this.ExpectedWage}, " + $"AcceptableWage = {this.AcceptableWage}, " + $"AboveExpectedWage = {this.AboveExpectedWage}";
  }
}
