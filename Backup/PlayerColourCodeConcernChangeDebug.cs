// Decompiled with JetBrains decompiler
// Type: PlayerColourCodeConcernChangeDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerColourCodeConcernChangeDebug(
  int playerID,
  sbyte concernChange,
  sbyte concernValue) : PlayerConcernChangeDebug(playerID, concernChange, concernValue)
{
  public PlayerConcernSummary IsHappy { get; set; }

  public PlayerConcernSummary HappinessAfterColourCode { get; set; }

  public PlayerConcernSummary HappinessAfterSpotlight { get; set; }

  public override string ToString()
  {
    return base.ToString() + $"happiness = <color={this.GetPlayerConcernHappinessDebugColour(this.IsHappy)}>{this.IsHappy}</color>" + $"happinessAfterColour = <color={this.GetPlayerConcernHappinessDebugColour(this.HappinessAfterColourCode)}>{this.HappinessAfterColourCode}</color>" + $"happinessAfterSpotlight = <color={this.GetPlayerConcernHappinessDebugColour(this.HappinessAfterSpotlight)}>{this.HappinessAfterSpotlight}</color>";
  }
}
