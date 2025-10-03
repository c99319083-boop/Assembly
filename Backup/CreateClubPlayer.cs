// Decompiled with JetBrains decompiler
// Type: CreateClubPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[Serializable]
public class CreateClubPlayer
{
  public string Forename;
  public string Surname;
  public int Age;
  public CountryAssociationID Nationality;
  public int PrimaryPos;
  public int SecondryPos;
  public byte Role;
  public string Attributes;
  public sbyte MinRating;
  public sbyte MaxRating;
  public byte MinPotential;
  public byte MaxPotential;
  public int Contract;
  public int ColourCode;
  public byte Loyalty;
  public byte Pressure;
  public byte Ambition;
  public byte SquadNo;
  public byte Height;
  public byte Weight;
  public byte HairColour;
  public byte HairStyle;
  public byte SkinColour;
  public byte FacialHair;
  public bool MatchingColourCode;
  public byte Foot;
  public string PhotoFileName;

  public PlayerData CreatePlayerData(short clubID, byte leagueRating, int wikiId)
  {
    byte num1 = (byte) ((uint) leagueRating + (uint) Game.instance.Random.Range((int) this.MinRating, (int) this.MaxRating + 1));
    byte num2 = (byte) ((uint) leagueRating + (uint) Game.instance.Random.Range((int) this.MinPotential, (int) this.MaxPotential + 1));
    Game.clubData(clubID).AvailableSquadNo.Remove(this.SquadNo);
    PlayerData playerData = new PlayerData();
    playerData.WikiId = wikiId;
    playerData.Forename = this.Forename;
    playerData.Surname = this.Surname;
    playerData.DateOfBirth = Generator.GetPlayerDOB(this.Age);
    playerData.Foot = this.Foot;
    playerData.Height = this.Height;
    playerData.Weight = this.Weight;
    playerData.CountryDataId = this.Nationality;
    playerData.Position = this.SecondryPos | this.PrimaryPos;
    playerData.PreferredPosition = this.PrimaryPos;
    playerData.Description = this.Role;
    playerData.HairColour = this.HairColour;
    playerData.HairStyle = this.HairStyle;
    playerData.SkinColour = this.SkinColour;
    playerData.FacialHair = this.FacialHair;
    playerData.RGYBCode = this.MatchingColourCode ? Game.clubData(Game.instance.g_startClubID).RGYBCode : RGYBCodeHelpers.GetNextCodeClockwise(Game.clubData(Game.instance.g_startClubID).RGYBCode);
    playerData.PhotoFileName = this.PhotoFileName ?? "";
    playerData.AttributesRank = this.Attributes;
    playerData.AttributesRankVotes = (byte) 20;
    playerData.StartRating = num1;
    playerData.CacheRating = num1;
    playerData.GeneratedPotential = num2;
    playerData.SupposedPotential = num2;
    playerData.Contract = new PlayerContract()
    {
      ExpiryDate = Game.instance.StartDate.AddYears(this.Contract)
    };
    playerData.ClubId = clubID;
    playerData.SquadNo = this.SquadNo;
    return playerData;
  }

  public void SetHiddenAttributes(PlayerData playerData)
  {
    if (this.Ambition != (byte) 0)
      playerData.HiddenAttributes.AmbitionValue = this.Ambition;
    if (this.Pressure != (byte) 0)
      playerData.HiddenAttributes.HandlingPressureValue = this.Pressure;
    if (this.Loyalty == (byte) 0)
      return;
    playerData.HiddenAttributes._loyaltyValue = this.Loyalty;
  }
}
