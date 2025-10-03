// Decompiled with JetBrains decompiler
// Type: PlayerSquadStatusConcernChangeDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerSquadStatusConcernChangeDebug(
  PlayerData playerData,
  sbyte concernChange,
  sbyte concernValue) : PlayerConcernChangeDebug(playerData.Id, concernChange, concernValue)
{
  public bool IsTransferBanned { get; set; }

  public bool IsNotNeeded { get; set; }

  public bool HappyWithSquadStatus { get; set; }

  public string ExpectedSquadStatus { get; set; }

  public string ActualSquadStatus { get; set; }

  public bool IsGameTimeTooHigh { get; set; }

  public float ActualGameTime { get; set; }

  public float MaxGameTime { get; set; }

  public bool IsSpotlightSigning { get; set; }

  public override string ToString()
  {
    return $"{base.ToString()}{$"IsTransferBanned: <color={(this.IsTransferBanned ? (object) "green" : (object) "red")}>{this.IsTransferBanned}</color>, "}{$"IsNotNeeded: <color={(this.IsNotNeeded ? (object) "red" : (object) "green")}>{this.IsNotNeeded}</color>, "}{$"HappyWithSquadStatus: <color={(this.HappyWithSquadStatus ? (object) "green" : (object) "red")}>{this.HappyWithSquadStatus}</color>, "}SquadStatus:<color={(this.ExpectedSquadStatus == "" || this.ExpectedSquadStatus == this.ActualSquadStatus ? "green" : "red")}>{this.ActualSquadStatus}</color> (Expected: {this.ExpectedSquadStatus}), {$"GameTimeTooHigh: <color={(this.IsGameTimeTooHigh ? (object) "red" : (object) "green")}>{this.IsGameTimeTooHigh}</color>, "}{$"ActualGameTime: {this.ActualGameTime}, "}{$"MaxGameTime: {this.MaxGameTime}, "}{$"IsSpotlightSigning: <color={(this.IsSpotlightSigning ? (object) "green" : (object) "red")}>{this.IsSpotlightSigning}</color>, "}";
  }
}
