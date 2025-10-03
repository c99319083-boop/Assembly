// Decompiled with JetBrains decompiler
// Type: PlayerPotentialManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class PlayerPotentialManager
{
  public static short[][][] PotentialAlterationChance = new short[6][][]
  {
    new short[1][]{ new short[2]{ (short) 0, (short) 10 } },
    new short[3][]
    {
      new short[2]{ (short) -1, (short) 15 },
      new short[2]{ (short) 0, (short) 70 },
      new short[2]{ (short) 1, (short) 15 }
    },
    new short[5][]
    {
      new short[2]{ (short) -2, (short) 10 },
      new short[2]{ (short) -1, (short) 15 },
      new short[2]{ (short) 0, (short) 50 },
      new short[2]{ (short) 1, (short) 15 },
      new short[2]{ (short) 2, (short) 10 }
    },
    new short[7][]
    {
      new short[2]{ (short) -3, (short) 6 },
      new short[2]{ (short) -2, (short) 10 },
      new short[2]{ (short) -1, (short) 15 },
      new short[2]{ (short) 0, (short) 38 },
      new short[2]{ (short) 1, (short) 15 },
      new short[2]{ (short) 2, (short) 10 },
      new short[2]{ (short) 3, (short) 6 }
    },
    new short[9][]
    {
      new short[2]{ (short) -4, (short) 1 },
      new short[2]{ (short) -3, (short) 2 },
      new short[2]{ (short) -2, (short) 3 },
      new short[2]{ (short) -1, (short) 4 },
      new short[2]{ (short) 0, (short) 5 },
      new short[2]{ (short) 1, (short) 4 },
      new short[2]{ (short) 2, (short) 3 },
      new short[2]{ (short) 3, (short) 2 },
      new short[2]{ (short) 4, (short) 1 }
    },
    new short[11][]
    {
      new short[2]{ (short) -5, (short) 1 },
      new short[2]{ (short) -4, (short) 2 },
      new short[2]{ (short) -3, (short) 3 },
      new short[2]{ (short) -2, (short) 4 },
      new short[2]{ (short) -1, (short) 5 },
      new short[2]{ (short) 0, (short) 6 },
      new short[2]{ (short) 1, (short) 5 },
      new short[2]{ (short) 2, (short) 4 },
      new short[2]{ (short) 3, (short) 3 },
      new short[2]{ (short) 4, (short) 2 },
      new short[2]{ (short) 5, (short) 1 }
    }
  };
  public const byte PotentialAllocationMinAge = 14;
  public const byte PotentialAllocationMaxAge = 32 /*0x20*/;
  public const int TopPlayerPotential = 85;
  private const int GoalKeeperMaxPotential = 96 /*0x60*/;
  private const int DefenderDefensiveMidMaxPotential = 96 /*0x60*/;
  private const int AttackingMidForwardMaxPotential = 98;
  private const int MidfielderMaxPotential = 97;

  public static void GenerateAllPlayersPotential()
  {
    List<int> topPlayers = new List<int>();
    PlayerPotentialManager.GenerateAllPlayersPotentialAndSetTopPlayers(topPlayers);
    PlayerPotentialManager.AdjustTopPlayersPotentialsOnTotalAllocation(topPlayers);
  }

  private static void GenerateAllPlayersPotentialAndSetTopPlayers(List<int> topPlayers)
  {
    for (int playerId = 0; playerId < Game.instance.g_PlayerData.Count; ++playerId)
    {
      PlayerData playerData;
      if (Game.instance.g_PlayerData.TryGetValue(playerId, out playerData))
      {
        playerData.GeneratedPotential = PlayerPotentialManager.GeneratePlayerPotential(playerId);
        if (playerData.GeneratedPotential > (byte) 85)
          topPlayers.Add(playerId);
      }
    }
  }

  private static void AdjustTopPlayersPotentialsOnTotalAllocation(List<int> topPlayers)
  {
    PlayerDataList playerDatadict = Game.instance.g_PlayerData;
    List<int> list = topPlayers.OrderBy<int, int>((Func<int, int>) (playerID => playerDatadict[playerID].Age)).ThenByDescending<int, byte>((Func<int, byte>) (playerID => playerDatadict[playerID].SupposedPotential)).ToList<int>();
    byte num1 = 0;
    PlayerPotentialManager.PlayerPotentialAllocationManager allocationManager = new PlayerPotentialManager.PlayerPotentialAllocationManager();
    for (int index = 0; index < list.Count; ++index)
    {
      int id = list[index];
      PlayerData playerData = playerDatadict[id];
      byte age = (byte) playerData.Age;
      byte startRating = playerData.StartRating;
      byte generatedPotential = playerData.GeneratedPotential;
      if ((int) age != (int) num1)
      {
        allocationManager.Reset();
        num1 = age;
      }
      if (age >= (byte) 14 && age <= (byte) 32 /*0x20*/)
      {
        byte num2 = allocationManager.ReducePotentialIfAllocationIsTooHigh(generatedPotential);
        if ((int) num2 > (int) startRating)
          playerData.GeneratedPotential = num2;
        else
          playerData.GeneratedPotential = startRating;
        PlayerPotentialManager.IncreasePotentialIfAdjustedTooLow(playerData);
      }
    }
  }

  private static byte GeneratePlayerPotential(int playerId)
  {
    PlayerData playerData = Game.playerData(playerId);
    byte num1 = playerData.SupposedPotential;
    byte startAge = !playerData.IsRespawn ? playerData.AgeAtDate(Game.instance.StartDate) : (byte) 0;
    byte startRating = playerData.StartRating;
    int position = playerData.PreferredPosition;
    if (position == 0)
      position = playerData.Position;
    if (startAge < (byte) 28 && playerData.StartInDecline)
    {
      playerData.StartInDecline = false;
      byte maximumPlayerPotential = PlayerPotentialManager.GetMaximumPlayerPotential(startAge, position, startRating);
      num1 = Math.Min(playerData.SupposedPotential, maximumPlayerPotential);
    }
    byte potentialRandomness = PlayerPotentialManager.GetPlayerPotentialRandomness((short) startAge);
    byte num2 = (byte) ((uint) num1 - (uint) potentialRandomness);
    byte minimumPlayerPotential = PlayerPotentialManager.GetMinimumPlayerPotential(startAge, startRating);
    if ((int) num2 < (int) minimumPlayerPotential)
      num2 = minimumPlayerPotential;
    byte num3 = (byte) ((uint) num1 + (uint) potentialRandomness);
    byte num4 = PlayerPotentialManager.GetMaximumPlayerPotential(startAge, position, startRating);
    if ((int) num4 < (int) num1)
      num4 = num1;
    if ((int) num3 > (int) num4)
      num3 = num4;
    short num5 = WeightedRand.GetValue(PlayerPotentialManager.PotentialAlterationChance[(int) potentialRandomness]);
    byte playerPotential = (byte) ((uint) num1 + (uint) num5);
    if ((int) playerPotential > (int) num3)
      playerPotential = num3;
    else if ((int) playerPotential < (int) num2)
      playerPotential = num2;
    return playerPotential;
  }

  private static void IncreasePotentialIfAdjustedTooLow(PlayerData playerData)
  {
    int age = (int) (byte) playerData.Age;
    int startRating = (int) playerData.StartRating;
    int minimumPlayerPotential = (int) PlayerPotentialManager.GetMinimumPlayerPotential((byte) age, playerData.StartRating);
    int potentialRandomness = (int) PlayerPotentialManager.GetPlayerPotentialRandomness((short) age);
    if ((int) playerData.GeneratedPotential >= minimumPlayerPotential && (int) playerData.SupposedPotential - (int) playerData.GeneratedPotential <= potentialRandomness)
      return;
    playerData.GeneratedPotential = (byte) Math.Max(minimumPlayerPotential, startRating - potentialRandomness);
  }

  public static byte GetPlayerPotentialRandomness(short startAge)
  {
    byte potentialRandomness = 5;
    if (startAge > (short) 26)
      potentialRandomness = (byte) 1;
    else if (startAge > (short) 21)
      potentialRandomness = (byte) 2;
    else if (startAge > (short) 20)
      potentialRandomness = (byte) 3;
    else if (startAge > (short) 19)
      potentialRandomness = (byte) 4;
    return potentialRandomness;
  }

  public static byte GetMinimumPlayerPotential(byte startAge, byte startRating)
  {
    if (startAge <= (byte) 15)
      return (byte) ((uint) startRating + 4U);
    if (startAge <= (byte) 18)
      return (byte) ((uint) startRating + 3U);
    if (startAge <= (byte) 20)
      return (byte) ((uint) startRating + 2U);
    return startAge <= (byte) 21 ? (byte) ((uint) startRating + 1U) : startRating;
  }

  public static byte GetMaximumPlayerPotential(byte startAge, int position, byte startRating)
  {
    bool isKeeper = position == 1;
    bool flag1 = (position & 14) > 0;
    bool flag2 = (position & 7168) > 0;
    bool flag3 = (position & 57344 /*0xE000*/) > 0;
    byte potentialFromAge = PlayerPotentialManager.GetMaxPotentialFromAge(startRating, startAge, isKeeper);
    byte num = !isKeeper ? (!flag1 ? (!(flag2 | flag3) ? (byte) 97 : (byte) 98) : (byte) 96 /*0x60*/) : (byte) 96 /*0x60*/;
    return (int) potentialFromAge > (int) num ? num : potentialFromAge;
  }

  public static byte GetMaxPotentialFromAge(byte rating, byte age, bool isKeeper)
  {
    byte potentialFromAge;
    switch (age)
    {
      case 22:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 18U) : (byte) ((uint) rating + 10U);
        break;
      case 23:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 10U) : (byte) ((uint) rating + 6U);
        break;
      case 24:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 6U) : (byte) ((uint) rating + 4U);
        break;
      case 25:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 3U) : (byte) ((uint) rating + 2U);
        break;
      case 26:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 3U) : (byte) ((uint) rating + 2U);
        break;
      case 27:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 2U) : (byte) ((uint) rating + 1U);
        break;
      case 28:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 2U) : (byte) ((uint) rating + 1U);
        break;
      case 29:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 2U) : (byte) ((uint) rating + 1U);
        break;
      case 30:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 2U) : (byte) ((uint) rating + 1U);
        break;
      case 31 /*0x1F*/:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 1U) : (byte) ((uint) rating + 1U);
        break;
      case 32 /*0x20*/:
        potentialFromAge = isKeeper ? (byte) ((uint) rating + 1U) : rating;
        break;
      default:
        potentialFromAge = age < (byte) 22 ? (byte) 99 : rating;
        break;
    }
    return potentialFromAge;
  }

  private class PlayerPotentialAllocationManager
  {
    public readonly Dictionary<int, int> PotentialAllocationGuide = new Dictionary<int, int>()
    {
      {
        99,
        0
      },
      {
        98,
        0
      },
      {
        97,
        1
      },
      {
        96 /*0x60*/,
        1
      },
      {
        95,
        2
      },
      {
        94,
        3
      },
      {
        93,
        3
      },
      {
        92,
        7
      },
      {
        91,
        14
      },
      {
        90,
        21
      },
      {
        89,
        38
      },
      {
        88,
        59
      },
      {
        87,
        87
      },
      {
        86,
        102
      },
      {
        85,
        142
      }
    };
    private Dictionary<int, int> potentialAllocationCount;
    private int minPotentialRating;
    private int maxPotentialRating;

    public PlayerPotentialAllocationManager()
    {
      this.potentialAllocationCount = new Dictionary<int, int>((IDictionary<int, int>) this.PotentialAllocationGuide);
      this.minPotentialRating = this.PotentialAllocationGuide.Keys.Min();
      this.maxPotentialRating = this.PotentialAllocationGuide.Keys.Max();
    }

    public void Reset()
    {
      foreach (KeyValuePair<int, int> keyValuePair in this.PotentialAllocationGuide)
        this.potentialAllocationCount[keyValuePair.Key] = keyValuePair.Value;
    }

    public byte ReducePotentialIfAllocationIsTooHigh(byte playerPotential)
    {
      bool flag = false;
      while (!flag)
      {
        if ((int) playerPotential <= this.maxPotentialRating && (int) playerPotential >= this.minPotentialRating)
        {
          if (this.potentialAllocationCount[(int) playerPotential] > 0)
          {
            this.potentialAllocationCount[(int) playerPotential]--;
            flag = true;
          }
          else
            --playerPotential;
        }
        else
          flag = true;
      }
      return playerPotential;
    }
  }
}
