// Decompiled with JetBrains decompiler
// Type: PlayerClubStatusConcernChangeDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerClubStatusConcernChangeDebug(
  PlayerData playerData,
  sbyte concernChange,
  sbyte concernValue) : PlayerConcernChangeDebug(playerData.Id, concernChange, concernValue)
{
  public PlayerConcernSummary OverallHappiness { get; set; }

  public PlayerConcernSummary HappyWithClubStatus { get; set; }

  public PlayerConcernSummary HappyAfterRelegation { get; set; }

  public PlayerConcernSummary HappyAfterTransferBan { get; set; }

  public PlayerConcernSummary HappyAfterLoyalty { get; set; }

  public PlayerConcernSummary HappyAfterColourCode { get; set; }

  public PlayerConcernSummary HappyAfterSpotlight { get; set; }

  public float DesiredClubAverageRatingDiff { get; set; }

  public int PlayerRating { get; set; }

  public int PlayerPotential { get; set; }

  public int ClubAverageRating { get; set; }

  public bool WasRelegated { get; set; }

  public override string ToString()
  {
    return base.ToString() + $"OverallHappiness = <color={this.GetPlayerConcernHappinessDebugColour(this.OverallHappiness)}>{this.OverallHappiness}</color> " + $"HappyWithClubStatus = <color={this.GetPlayerConcernHappinessDebugColour(this.HappyWithClubStatus)}>{this.HappyWithClubStatus}</color> " + $"HappyAfterRelegation = <color={this.GetPlayerConcernHappinessDebugColour(this.HappyAfterRelegation)}>{this.HappyAfterRelegation}</color> " + $"HappyAfterTransferBan = <color={this.GetPlayerConcernHappinessDebugColour(this.HappyAfterTransferBan)}>{this.HappyAfterTransferBan}</color> " + $"HappyAfterLoyalty = <color={this.GetPlayerConcernHappinessDebugColour(this.HappyAfterLoyalty)}>{this.HappyAfterLoyalty}</color> " + $"HappyAfterColourCode = <color={this.GetPlayerConcernHappinessDebugColour(this.HappyAfterColourCode)}>{this.HappyAfterColourCode}</color> " + $"HappyAfterSpotlight = <color={this.GetPlayerConcernHappinessDebugColour(this.HappyAfterSpotlight)}>{this.HappyAfterSpotlight}</color> " + $"DesiredClubAverageRatingDiff = <color={((double) this.DesiredClubAverageRatingDiff >= 0.0 ? (object) "green" : (object) "red")}>{this.DesiredClubAverageRatingDiff}</color> " + $"PlayerRating = {this.PlayerRating} " + $"PlayerPotential = {this.PlayerPotential} " + $"ClubAverageRating = {this.ClubAverageRating} " + $"WasRelegated = {this.WasRelegated} ";
  }
}
