// Decompiled with JetBrains decompiler
// Type: PlayerRespawnController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayerRespawnController
{
  private const byte InstantRespawnAge = 18;
  private const float FacilityPowerMultiplier = 0.35f;
  private const float RatingBaseMultiplier = 0.45f;
  private const float PotentialBaseMultiplier = 0.75f;
  private const int FacilityLevelMultiplier = 2;
  private const int MaxFacilityPotential = 97;

  public static int RespawnPlayer(
    int originalPlayerId,
    int age,
    CountryAssociationID nationality,
    RespawnReason reason)
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((int) (seed + originalPlayerId + age + nationality) * 1234 % 32768 /*0x8000*/);
    PlayerData originalPlayerData = Game.playerData(originalPlayerId);
    PlayerData respawn = PlayerRespawnController.CreateRespawn(originalPlayerData, nationality, age);
    Game.instance.g_PlayerData.Add(respawn);
    originalPlayerData.IsRespawned = true;
    respawn.InitRespawn(originalPlayerId);
    Game.instance.Random.SetSeed(seed);
    return respawn.Id;
  }

  private static PlayerData CreateRespawn(
    PlayerData originalPlayerData,
    CountryAssociationID nationality,
    int age)
  {
    Generator.NameParts name = Generator.GetName(nationality);
    (int, int) valueTuple = !originalPlayerData.IsGoalKeeper ? Game.instance.WeightForHeight.GenerateOutfieldPlayer() : Game.instance.WeightForHeight.GenerateGoalkeeper();
    PlayerData respawn = new PlayerData();
    respawn.WikiId = -1;
    respawn.Forename = name.Forename;
    respawn.Surname = name.Surname;
    respawn.ClubId = (short) -1;
    respawn.Position = originalPlayerData.Position;
    respawn.PreferredPosition = originalPlayerData.PreferredPosition;
    respawn.CountryDataId = nationality;
    respawn.DateOfBirth = Generator.GetPlayerDOB(age);
    respawn.Foot = originalPlayerData.Foot;
    respawn.Height = (byte) valueTuple.Item1;
    respawn.Weight = (byte) valueTuple.Item2;
    respawn.SupposedPotential = originalPlayerData.SupposedPotential;
    respawn.Description = originalPlayerData.Description;
    respawn.HairColour = originalPlayerData.HairColour;
    respawn.HairStyle = originalPlayerData.HairStyle;
    respawn.SkinColour = originalPlayerData.SkinColour;
    respawn.FacialHair = originalPlayerData.FacialHair;
    respawn.GeneratedPotential = originalPlayerData.SupposedPotential;
    respawn.RGYBCode = originalPlayerData.RGYBCode;
    respawn.PhotoFileName = "";
    return respawn;
  }

  public static PlayerData RespawnRetiredPlayer(PlayerData playerData)
  {
    CountryAssociationID nationality = PlayerRespawnController.PickNationalityForRespawn(playerData);
    return Game.playerData(PlayerRespawnController.RespawnPlayer(playerData.Id, 16 /*0x10*/, nationality, RespawnReason.Retirement));
  }

  public static CountryAssociationID PickNationalityForRespawn(PlayerData retiredPlayer)
  {
    return Game.instance.g_player_respawnprofile.PickNationalityForRespawn(retiredPlayer);
  }

  public static bool PickClubForRespawn(PlayerData player)
  {
    short clubId1 = -1;
    (Club, int, bool) valueTuple = ((Club) null, 0, false);
    List<short> list = Game.instance.PlayerRespawnClubManager.SuitableClubsForRespawn(player);
    list.Remove(Game.instance.CurrentManagedClubId);
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((Game.instance.Seed + player.Id) * 1234 % 32768 /*0x8000*/);
    list.Shuffle<short>();
    Game.instance.Random.SetSeed(seed);
    foreach (short clubId2 in list)
    {
      Club clubData = Game.clubData(clubId2);
      bool flag = clubData.TransferTier.RespawnIsSuitable(player, clubData);
      int capacityForTransferTier = clubData.squad.CapacityForTransferTier;
      if (valueTuple.Item1 == null || flag && !valueTuple.Item3 || flag && capacityForTransferTier > valueTuple.Item2)
        valueTuple = (clubData, capacityForTransferTier, flag);
      if (flag && (double) clubData.squad.Under21ActualCount < (double) clubData.TransferTier.SquadComposition.AverageU21Count.Calculate)
      {
        clubId1 = clubData.ID;
        break;
      }
    }
    if (clubId1 == (short) -1 && valueTuple.Item1 != null)
      clubId1 = valueTuple.Item1.ID;
    if (clubId1 != (short) -1)
    {
      TransferPlayer transferPlayer = new TransferPlayer();
      transferPlayer.PlayerId = player.Id;
      transferPlayer.TransferRespawnToClub(clubId1);
    }
    return clubId1 != (short) -1;
  }

  public static PlayerData RespawnYouthPlayerForClub(
    PlayerData originalPlayerData,
    int age,
    CountryAssociationID nationality,
    byte potential,
    RGYBCode colour)
  {
    PlayerData respawn = PlayerRespawnController.CreateRespawn(originalPlayerData, nationality, age);
    respawn.SupposedPotential = potential;
    respawn.GeneratedPotential = potential;
    respawn.RGYBCode = colour;
    respawn.SquadStatus = ePlayerSquadStatus.Youngster;
    respawn.Status = ePlayerStatus.RESPAWNED;
    respawn.RespawnDate = Game.instance.CurrentDate;
    respawn.InitRespawnForClubYouth(originalPlayerData);
    return respawn;
  }

  public static void RegisterYouthAcademySigning(PlayerData player)
  {
    Game.instance.g_PlayerData.Add(player);
  }

  public static int GiveRespawnToManagedClub(short clubId, int position = 0)
  {
    int club = PlayerRespawnController.GiveRespawnToClub(clubId, position, PlayerRespawnController.GenerateYouthPotential());
    if (club > 0)
    {
      PlayerData playerData = Game.playerData(club);
      playerData.SetSquadStatus(ePlayerSquadStatus.Youngster);
      Game.instance.CurrentManagedClub.AddPlayer(playerData, false);
      MessageManager.ChairmanSignsPlayer(club);
    }
    return club;
  }

  public static int GiveRespawnToClub(short clubId, int position = 0, byte maxPotential = 75)
  {
    Game.instance.Random.SetSeed((int) clubId + position);
    maxPotential = (byte) Math.Max(60, (int) maxPotential);
    int club = -1;
    CountryAssociationID countryDataId = Game.clubData(clubId).CountryDataId;
    for (int playerId = Game.instance.g_PlayerData.Count - Game.instance.Random.GetRand(3000, 4000); playerId < Game.instance.g_PlayerData.Count; ++playerId)
    {
      PlayerData playerData;
      if (Game.instance.g_PlayerData.TryGetValue(playerId, out playerData) && (position == 0 || (playerData.Position & position) > 0) && !playerData.IsRespawned)
      {
        club = playerId;
        if ((int) playerData.SupposedPotential < (int) maxPotential)
          break;
      }
    }
    if (club != -1)
    {
      club = PlayerRespawnController.RespawnPlayer(club, 18, countryDataId, RespawnReason.EmergencyRespawn);
      Game.playerData(club).GenerateRating(maxPotential);
      TransferPlayer transferPlayer = new TransferPlayer();
      transferPlayer.PlayerId = club;
      transferPlayer.TransferRespawnToClub(clubId);
    }
    return club;
  }

  public static byte GenerateYouthRating(int potentialRating)
  {
    int averageRating = (int) Game.CurrentUserClubData.AverageRating;
    int facilityLevel = Facilities.GetFacilityLevel(Facility.YouthAcademy);
    int num1 = (int) MathSM.Clamp<double>(Math.Round((double) averageRating * 0.44999998807907104 + (double) facilityLevel), 60.0, 97.0);
    int num2 = (int) MathSM.Clamp<double>(Math.Round(Math.Pow((double) averageRating * 0.44999998807907104, 1.05) + 7.0 * Math.Pow((double) (2 * facilityLevel), 0.34999999403953552)), 60.0, 97.0);
    int num3 = Game.Rand.Next(num1, num2 + 1);
    int youthRating = Math.Min(Game.Rand.Next(num1, num3 + 1), potentialRating);
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.Wonderkids, out trait))
    {
      int num4;
      youthRating = MathSM.Clamp<int>(num4 = youthRating + (int) trait.CurrentLevelData.AffectAmount, num1, 99);
    }
    return (byte) youthRating;
  }

  public static byte GenerateYouthPotential()
  {
    int averageRating = (int) Game.CurrentUserClubData.AverageRating;
    int num1 = 0;
    int facilityLevel = Facilities.GetFacilityLevel(Facility.YouthAcademy);
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.FutureStar, out trait))
      num1 += (int) trait.CurrentLevelData.AffectAmount;
    int minValue = (int) MathSM.Clamp<double>(Math.Round((double) averageRating * 0.75 + (double) facilityLevel) + (double) num1, 60.0, 99.0);
    int num2 = (int) MathSM.Clamp<double>(Math.Round(Math.Pow((double) averageRating * 0.75, 1.05) + 7.0 * Math.Pow((double) (2 * facilityLevel), 0.34999999403953552)) + (double) num1, 60.0, 99.0);
    int num3 = Game.Rand.Next(minValue, num2 + 1);
    return (byte) Math.Min(Game.Rand.Next(minValue, num3 + 1), 97);
  }

  public static CountryAssociationID GetYouthAcademyRespawnNationality(int potential, int pos)
  {
    if (potential <= 90)
      return Game.CurrentUserClubData.CountryDataId;
    byte index = potential > 94 ? (byte) 5 : (byte) 4;
    try
    {
      return (CountryAssociationID) WeightedRand.GetValue(Game.instance.g_player_respawnprofile.nationalitychance[(int) Helpers.GetPlayerBasicPosition(pos), (int) index].Get());
    }
    catch
    {
      Game.instance.g_player_respawnprofile.RespawnProfileSetNationalityChance();
      return (CountryAssociationID) WeightedRand.GetValue(Game.instance.g_player_respawnprofile.nationalitychance[(int) Helpers.GetPlayerBasicPosition(pos), (int) index].Get());
    }
  }

  public static RGYBCode GetColourForYouth()
  {
    int rand = Game.instance.Random.GetRand(0, 100);
    int num1 = FacilitiesConfig.YOUTH_COMPATIBILITY_CHANCE_SAME[Facilities.GetUpgradeLevel(16 /*0x10*/)];
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.YouthIntegrator, out trait))
      num1 += (int) trait.CurrentLevelData.AffectAmount;
    int num2 = num1 + FacilitiesConfig.YOUTH_COMPATIBILITY_CHANCE_ADJ;
    if (rand < num1)
      return Game.CurrentUserClubData.RGYBCode;
    return rand < num2 ? RGYBCodeHelpers.GetNextCodeClockwise(Game.CurrentUserClubData.RGYBCode) : RGYBCodeHelpers.GetOppositeCode(Game.CurrentUserClubData.RGYBCode);
  }
}
