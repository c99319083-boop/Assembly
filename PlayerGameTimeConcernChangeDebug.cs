// Decompiled with JetBrains decompiler
// Type: PlayerGameTimeConcernChangeDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerGameTimeConcernChangeDebug(
  PlayerData playerData,
  sbyte concernChange,
  sbyte concernValue) : PlayerConcernChangeDebug(playerData.Id, concernChange, concernValue)
{
  public bool IsGameTimeTooLow { get; set; }

  public string SquadStatus { get; set; }

  public float ExpectedGameTime { get; set; }

  public float ActualGameTime { get; set; }

  public float RecentGameTime { get; set; }

  public override string ToString()
  {
    return $"{base.ToString()}{$"GameTimeTooLow: <color={(this.IsGameTimeTooLow ? (object) "red" : (object) "green")}>{this.IsGameTimeTooLow}</color>, "}SquadStatus: {this.SquadStatus}, {$"ExpectedGameTime: {this.ExpectedGameTime}, "}{$"ActualGameTime: <color={((double) this.ActualGameTime < (double) this.ExpectedGameTime ? (object) "red" : (object) "green")}>{this.ActualGameTime}</color>, "}{$"RecentGameTime: <color={((double) this.RecentGameTime < (double) this.ExpectedGameTime ? (object) "red" : (object) "green")}>{this.RecentGameTime}</color>, "}";
  }
}
