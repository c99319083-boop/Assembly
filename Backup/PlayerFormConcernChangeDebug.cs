// Decompiled with JetBrains decompiler
// Type: PlayerFormConcernChangeDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerFormConcernChangeDebug(
  PlayerData playerData,
  sbyte concernChange,
  sbyte concernValue) : PlayerConcernChangeDebug(playerData.Id, concernChange, concernValue)
{
  public PlayerConcernSummary IsHappy { get; set; }

  public float AverageRating { get; set; }

  public override string ToString()
  {
    return base.ToString() + $"IsHappy: <color={this.GetPlayerConcernHappinessDebugColour(this.IsHappy)}>{this.IsHappy}</color> " + $"AverageRating: {this.AverageRating}";
  }
}
