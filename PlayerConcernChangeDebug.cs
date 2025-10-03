// Decompiled with JetBrains decompiler
// Type: PlayerConcernChangeDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public abstract class PlayerConcernChangeDebug
{
  public DateTime Date { get; }

  public int PlayerID { get; }

  public sbyte ConcernChange { get; }

  public sbyte ConcernValue { get; }

  public PlayerConcernChangeDebug(int playerID, sbyte concernChange, sbyte concernValue)
  {
    this.Date = Game.instance.CurrentDate;
    this.PlayerID = playerID;
    this.ConcernChange = concernChange;
    this.ConcernValue = concernValue;
  }

  public override string ToString()
  {
    string str = "";
    PlayerData playerData = Game.playerData(this.PlayerID);
    return (this.ConcernChange == (sbyte) 0 ? str + $"{playerData.ShortName} ({this.PlayerID}) " : str + $"<color={(this.ConcernChange > (sbyte) 0 ? (object) "red" : (object) "green")}>{playerData.ShortName} ({this.PlayerID}) " + $"Player Concern Change:{this.ConcernChange}</color> " + $"(Total: <color={(this.ConcernValue > (sbyte) 0 ? (object) "red" : (object) "green")}>{this.ConcernValue}</color>), ") + this.GetPlayerDebugString(playerData);
  }

  public string GetPlayerDebugString(PlayerData playerData)
  {
    string str1 = "";
    string str2 = "";
    RGYBCompatibility compatibilityWithCurrentClub = RGYBCodeHelpers.GetPlayerCompatibilityWithCurrentClub(playerData);
    switch (compatibilityWithCurrentClub)
    {
      case RGYBCompatibility.Low:
        str2 = "red";
        break;
      case RGYBCompatibility.Medium:
        str2 = "orange";
        break;
      case RGYBCompatibility.High:
        str2 = "green";
        break;
    }
    return str1 + $"Color:<color={str2}>{compatibilityWithCurrentClub}</color> " + $"Ambition:<color={this.GetHiddenAttributeDebugColour(playerData.Ambition)}>{playerData.Ambition}</color> " + $"Loyalty:<color={this.GetHiddenAttributeDebugColour(playerData.Loyalty)}>{playerData.Loyalty}</color> " + $"HandlingPressure:<color={this.GetHiddenAttributeDebugColour(playerData.HandlingPressure)}>{playerData.HandlingPressure}</color> ";
  }

  protected string GetHiddenAttributeDebugColour(AttributeDiscreteValue value)
  {
    switch (value)
    {
      case AttributeDiscreteValue.Low:
        return "red";
      case AttributeDiscreteValue.Medium:
        return "orange";
      case AttributeDiscreteValue.High:
        return "green";
      default:
        return "";
    }
  }

  protected string GetPlayerConcernHappinessDebugColour(PlayerConcernSummary concern)
  {
    switch (concern)
    {
      case PlayerConcernSummary.VeryHappy:
      case PlayerConcernSummary.Happy:
        return "green";
      case PlayerConcernSummary.Indifferent:
        return "orange";
      case PlayerConcernSummary.Unhappy:
      case PlayerConcernSummary.VeryUnhappy:
        return "red";
      default:
        return "";
    }
  }

  protected string GetGreenOrangeRedValue(double okay, double good, double val)
  {
    if (val >= good)
      return "green";
    return val >= okay ? "orange" : "red";
  }
}
