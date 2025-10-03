// Decompiled with JetBrains decompiler
// Type: Attribs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class Attribs
{
  public const byte Aggression = 0;
  public const byte Composure = 1;
  public const byte Concentration = 2;
  public const byte Determination = 3;
  public const byte Pace = 4;
  public const byte Strength = 5;
  public const byte AerialAbility = 6;
  public const byte Flair = 7;
  public const byte Leadership = 8;
  public const byte Longthrows = 9;
  public const byte HiddenFitness = 28;
  public const byte Marking = 10;
  public const byte Tackling = 11;
  public const byte Positioning = 12;
  public const byte Creativity = 13;
  public const byte Movement = 14;
  public const byte Finishing = 15;
  public const byte Dribbling = 16 /*0x10*/;
  public const byte LongShots = 17;
  public const byte Crossing = 18;
  public const byte Control = 19;
  public const byte LongPassing = 20;
  public const byte Passing = 21;
  public const byte Corners = 22;
  public const byte FreeKicks = 23;
  public const byte Penalties = 24;
  public const byte Stamina = 25;
  public const byte Volleying = 26;
  public const byte WorkRate = 27;
  public const byte KeeperCommandOfArea = 10;
  public const byte KeeperDistribution = 11;
  public const byte KeeperHandling = 12;
  public const byte KeeperOneOnOnes = 13;
  public const byte KeeperShotStopping = 14;
  public const byte KeeperPositioning = 15;
  public const byte KeeperSavingPenalties = 16 /*0x10*/;
  public const byte Technical = 0;
  public const byte Mental = 1;
  public const byte Physical = 2;
  public const int ATTR_MAX_PLAYER_RATING = 40;
  public const int CONST_ATTRIBUTE_MAX_VALUE = 29;
  public static int[] allAttributesKeeper = new int[14]
  {
    10,
    12,
    13,
    14,
    15,
    16 /*0x10*/,
    1,
    4,
    5,
    6,
    0,
    2,
    8,
    11
  };
  public static int[] allAttributesOutfield = new int[25]
  {
    10,
    11,
    12,
    14,
    15,
    16 /*0x10*/,
    17,
    18,
    1,
    19,
    20,
    21,
    4,
    5,
    6,
    25,
    27,
    0,
    2,
    7,
    8,
    13,
    24,
    23,
    22
  };
  public static Dictionary<int, int> keeperAttributeTypes = new Dictionary<int, int>()
  {
    {
      10,
      0
    },
    {
      11,
      0
    },
    {
      12,
      0
    },
    {
      13,
      0
    },
    {
      14,
      0
    },
    {
      15,
      0
    },
    {
      16 /*0x10*/,
      0
    },
    {
      6,
      2
    },
    {
      4,
      2
    },
    {
      5,
      2
    },
    {
      0,
      1
    },
    {
      1,
      1
    },
    {
      2,
      1
    },
    {
      8,
      1
    }
  };
  public static Dictionary<int, int> outfieldAttributeTypes = new Dictionary<int, int>()
  {
    {
      10,
      0
    },
    {
      11,
      0
    },
    {
      12,
      0
    },
    {
      14,
      0
    },
    {
      19,
      0
    },
    {
      20,
      0
    },
    {
      21,
      0
    },
    {
      24,
      0
    },
    {
      23,
      0
    },
    {
      22,
      0
    },
    {
      18,
      0
    },
    {
      17,
      0
    },
    {
      13,
      0
    },
    {
      15,
      0
    },
    {
      16 /*0x10*/,
      0
    },
    {
      6,
      2
    },
    {
      4,
      2
    },
    {
      25,
      2
    },
    {
      5,
      2
    },
    {
      27,
      2
    },
    {
      0,
      1
    },
    {
      1,
      1
    },
    {
      2,
      1
    },
    {
      7,
      1
    },
    {
      8,
      1
    }
  };
  public static List<int> defenderOnlyAttributes = new List<int>()
  {
    10,
    11,
    12,
    2
  };
  public static List<int> attackerOnlyAttributes = new List<int>()
  {
    14,
    15,
    16 /*0x10*/,
    17,
    18,
    24,
    23,
    22,
    13,
    7
  };
  private static Dictionary<int, string> attrConverterBase = new Dictionary<int, string>()
  {
    {
      0,
      "attr-aggression"
    },
    {
      1,
      "attr-composure"
    },
    {
      2,
      "attr-concentration"
    },
    {
      4,
      "attr-pace"
    },
    {
      5,
      "attr-strength"
    },
    {
      6,
      "attr-aerialAbility"
    },
    {
      7,
      "attr-flair"
    },
    {
      8,
      "attr-leadership"
    }
  };
  private static Dictionary<int, string> attrConverterOutfield = new Dictionary<int, string>()
  {
    {
      7,
      "attr-flair"
    },
    {
      10,
      "attr-marking"
    },
    {
      11,
      "attr-tackling"
    },
    {
      12,
      "attr-positioning"
    },
    {
      13,
      "attr-creativity"
    },
    {
      14,
      "attr-movement"
    },
    {
      15,
      "attr-finishing"
    },
    {
      16 /*0x10*/,
      "attr-dribbling"
    },
    {
      17,
      "attr-longshots"
    },
    {
      18,
      "attr-crossing"
    },
    {
      19,
      "attr-control"
    },
    {
      20,
      "attr-longPassing"
    },
    {
      21,
      "attr-passing"
    },
    {
      22,
      "attr-corners"
    },
    {
      23,
      "attr-freekicks"
    },
    {
      24,
      "attr-penalties"
    },
    {
      25,
      "attr-stamina"
    },
    {
      27,
      "attr-workrate"
    }
  };
  private static Dictionary<int, string> attrConverterKeeper = new Dictionary<int, string>()
  {
    {
      10,
      "attr-commandOfArea"
    },
    {
      11,
      "attr-distribution"
    },
    {
      12,
      "attr-handling"
    },
    {
      13,
      "attr-oneOnOnes"
    },
    {
      14,
      "attr-shotStopping"
    },
    {
      15,
      "attr-positioning"
    },
    {
      16 /*0x10*/,
      "attr-savingPenalties"
    }
  };
  public static Dictionary<GroupedGKAttributes, byte[]> gkGroupAttributes = new Dictionary<GroupedGKAttributes, byte[]>()
  {
    {
      GroupedGKAttributes.Defense,
      new byte[8]
      {
        (byte) 10,
        (byte) 12,
        (byte) 13,
        (byte) 14,
        (byte) 15,
        (byte) 16 /*0x10*/,
        (byte) 2,
        (byte) 6
      }
    },
    {
      GroupedGKAttributes.Attack,
      new byte[10]
      {
        (byte) 11,
        (byte) 19,
        (byte) 20,
        (byte) 21,
        (byte) 22,
        (byte) 23,
        (byte) 24,
        (byte) 25,
        (byte) 26,
        (byte) 27
      }
    },
    {
      GroupedGKAttributes.Saving,
      new byte[5]
      {
        (byte) 12,
        (byte) 14,
        (byte) 15,
        (byte) 2,
        (byte) 16 /*0x10*/
      }
    },
    {
      GroupedGKAttributes.Passing,
      new byte[1]{ (byte) 11 }
    },
    {
      GroupedGKAttributes.OneOnOne,
      new byte[1]{ (byte) 13 }
    },
    {
      GroupedGKAttributes.Aerial,
      new byte[1]{ (byte) 6 }
    }
  };
  public static Dictionary<GroupedOutfieldAttributes, byte[]> outfieldGroupAttributes = new Dictionary<GroupedOutfieldAttributes, byte[]>()
  {
    {
      GroupedOutfieldAttributes.Defense,
      new byte[1]
    },
    {
      GroupedOutfieldAttributes.Attack,
      new byte[1]
    },
    {
      GroupedOutfieldAttributes.Tackling,
      new byte[3]{ (byte) 11, (byte) 12, (byte) 10 }
    },
    {
      GroupedOutfieldAttributes.Shooting,
      new byte[2]{ (byte) 15, (byte) 17 }
    },
    {
      GroupedOutfieldAttributes.Passing,
      new byte[3]{ (byte) 21, (byte) 1, (byte) 20 }
    },
    {
      GroupedOutfieldAttributes.Pace,
      new byte[1]{ (byte) 4 }
    },
    {
      GroupedOutfieldAttributes.Strength,
      new byte[1]{ (byte) 5 }
    },
    {
      GroupedOutfieldAttributes.Dribbling,
      new byte[2]{ (byte) 16 /*0x10*/, (byte) 7 }
    }
  };
  public static Dictionary<int, double[]> attributesByDescription = new Dictionary<int, double[]>()
  {
    {
      1,
      new double[14]
      {
        1.0,
        1.0,
        1.0,
        1.0,
        1.0,
        1.0,
        0.9,
        0.7,
        0.8,
        1.0,
        0.8,
        1.0,
        0.5,
        1.0
      }
    },
    {
      10,
      new double[25]
      {
        1.0,
        1.0,
        1.0,
        0.5,
        0.5,
        0.5,
        0.6,
        0.6,
        0.95,
        0.95,
        0.8,
        0.8,
        0.7,
        0.9,
        1.0,
        0.8,
        0.8,
        1.0,
        1.0,
        0.5,
        0.5,
        0.5,
        0.6,
        0.6,
        0.6
      }
    },
    {
      11,
      new double[25]
      {
        1.0,
        1.0,
        1.0,
        0.6,
        0.5,
        0.5,
        0.6,
        0.6,
        0.95,
        0.95,
        0.8,
        0.9,
        0.7,
        0.8,
        1.0,
        0.8,
        0.8,
        0.9,
        1.0,
        0.5,
        0.5,
        0.6,
        0.6,
        0.6,
        0.6
      }
    },
    {
      12,
      new double[25]
      {
        1.0,
        1.0,
        1.0,
        0.8,
        0.6,
        0.8,
        0.8,
        0.7,
        1.0,
        1.0,
        0.9,
        1.0,
        0.7,
        0.8,
        0.9,
        0.8,
        0.8,
        0.9,
        1.0,
        0.6,
        0.5,
        0.8,
        0.7,
        0.7,
        0.7
      }
    },
    {
      13,
      new double[25]
      {
        1.0,
        1.0,
        1.0,
        0.8,
        0.6,
        0.7,
        0.7,
        0.9,
        0.95,
        0.95,
        0.8,
        0.9,
        0.8,
        0.7,
        0.6,
        0.9,
        1.0,
        0.8,
        1.0,
        0.5,
        0.5,
        0.6,
        0.7,
        0.7,
        0.8
      }
    },
    {
      14,
      new double[25]
      {
        0.9,
        0.9,
        0.9,
        0.9,
        0.7,
        0.9,
        0.8,
        1.0,
        0.95,
        0.95,
        0.9,
        0.9,
        0.9,
        0.7,
        0.6,
        1.0,
        1.0,
        0.8,
        0.9,
        0.6,
        0.6,
        0.8,
        0.8,
        0.8,
        0.9
      }
    },
    {
      20,
      new double[25]
      {
        1.0,
        1.0,
        1.0,
        0.8,
        0.7,
        0.7,
        0.7,
        0.7,
        0.95,
        0.95,
        0.8,
        0.9,
        0.8,
        0.8,
        0.6,
        1.0,
        1.0,
        1.0,
        1.0,
        0.5,
        0.5,
        0.7,
        0.7,
        0.8,
        0.8
      }
    },
    {
      21,
      new double[25]
      {
        0.7,
        0.9,
        0.9,
        0.9,
        0.8,
        0.8,
        0.9,
        0.9,
        1.0,
        1.0,
        1.0,
        1.0,
        0.7,
        0.7,
        0.7,
        0.8,
        0.8,
        0.8,
        0.9,
        0.8,
        0.5,
        1.0,
        0.8,
        0.9,
        0.9
      }
    },
    {
      22,
      new double[25]
      {
        0.8,
        0.9,
        0.9,
        1.0,
        0.9,
        0.9,
        1.0,
        0.9,
        0.95,
        0.95,
        0.9,
        1.0,
        0.8,
        0.8,
        0.8,
        1.0,
        1.0,
        0.9,
        0.8,
        0.8,
        0.5,
        0.9,
        0.8,
        0.9,
        0.8
      }
    },
    {
      23,
      new double[25]
      {
        0.8,
        0.9,
        0.9,
        0.9,
        0.9,
        0.8,
        0.9,
        0.8,
        0.95,
        0.95,
        0.9,
        1.0,
        0.8,
        0.7,
        0.8,
        1.0,
        1.0,
        0.8,
        0.8,
        0.8,
        0.5,
        0.8,
        0.8,
        0.9,
        0.8
      }
    },
    {
      24,
      new double[25]
      {
        0.8,
        0.8,
        1.0,
        1.0,
        0.9,
        0.9,
        1.0,
        0.9,
        1.0,
        1.0,
        1.0,
        1.0,
        0.7,
        0.7,
        0.7,
        0.9,
        0.9,
        0.7,
        0.8,
        0.8,
        0.5,
        1.0,
        0.8,
        0.9,
        0.9
      }
    },
    {
      25,
      new double[25]
      {
        0.8,
        0.9,
        0.8,
        0.9,
        0.8,
        0.9,
        0.9,
        1.0,
        0.95,
        0.95,
        0.9,
        0.9,
        0.8,
        0.7,
        0.6,
        1.0,
        1.0,
        0.8,
        0.7,
        0.8,
        0.5,
        0.9,
        0.8,
        0.9,
        0.9
      }
    },
    {
      27,
      new double[25]
      {
        0.6,
        0.6,
        0.6,
        1.0,
        0.9,
        1.0,
        0.9,
        1.0,
        0.95,
        0.95,
        0.9,
        0.9,
        0.9,
        0.7,
        0.6,
        0.9,
        0.9,
        0.6,
        0.6,
        1.0,
        0.5,
        1.0,
        0.8,
        0.9,
        1.0
      }
    },
    {
      28,
      new double[25]
      {
        0.6,
        0.6,
        0.9,
        1.0,
        0.9,
        1.0,
        1.0,
        0.9,
        1.0,
        1.0,
        1.0,
        1.0,
        0.7,
        0.7,
        0.7,
        0.8,
        0.8,
        0.6,
        0.7,
        1.0,
        0.5,
        1.0,
        0.8,
        1.0,
        0.9
      }
    },
    {
      40,
      new double[25]
      {
        0.4,
        0.4,
        0.4,
        0.9,
        1.0,
        0.8,
        0.9,
        0.7,
        0.95,
        0.95,
        0.6,
        0.8,
        0.7,
        0.9,
        1.0,
        0.9,
        1.0,
        0.9,
        0.8,
        0.8,
        0.5,
        0.7,
        0.9,
        0.8,
        0.6
      }
    },
    {
      41,
      new double[25]
      {
        0.3,
        0.3,
        0.3,
        1.0,
        1.0,
        0.8,
        0.9,
        0.7,
        1.0,
        1.0,
        0.6,
        0.8,
        0.8,
        0.7,
        0.9,
        0.8,
        0.8,
        0.8,
        0.8,
        0.8,
        0.5,
        0.7,
        1.0,
        0.8,
        0.6
      }
    },
    {
      42,
      new double[25]
      {
        0.3,
        0.3,
        0.3,
        1.0,
        1.0,
        1.0,
        0.9,
        0.9,
        0.95,
        0.95,
        0.7,
        0.9,
        0.9,
        0.7,
        0.7,
        0.9,
        0.9,
        0.6,
        0.6,
        1.0,
        0.5,
        0.9,
        1.0,
        1.0,
        0.9
      }
    },
    {
      43,
      new double[25]
      {
        0.3,
        0.3,
        0.3,
        1.0,
        1.0,
        1.0,
        1.0,
        0.9,
        0.95,
        0.95,
        0.8,
        1.0,
        0.7,
        0.8,
        0.8,
        0.8,
        0.9,
        0.8,
        0.8,
        1.0,
        0.5,
        1.0,
        0.9,
        0.9,
        0.8
      }
    },
    {
      44,
      new double[25]
      {
        0.3,
        0.3,
        0.3,
        1.0,
        1.0,
        0.9,
        0.9,
        0.9,
        0.95,
        0.95,
        0.8,
        0.9,
        0.8,
        0.8,
        0.9,
        0.8,
        1.0,
        0.8,
        0.7,
        0.8,
        0.5,
        0.8,
        0.9,
        0.9,
        0.8
      }
    }
  };

  public static string attributeIdToFullName(int attr, bool isKeeper)
  {
    if (Attribs.attrConverterBase.ContainsKey(attr))
      return Translation.GetText(Attribs.attrConverterBase[attr]);
    if (isKeeper)
    {
      if (Attribs.attrConverterKeeper.ContainsKey(attr))
        return Translation.GetText(Attribs.attrConverterKeeper[attr]);
    }
    else if (Attribs.attrConverterOutfield.ContainsKey(attr))
      return Translation.GetText(Attribs.attrConverterOutfield[attr]);
    return "Unknown";
  }

  public static PlayerAttributes GetAttributesForDisplay(PlayerData playerData, AttrOpts opts = null)
  {
    if (opts == null)
    {
      opts = new AttrOpts();
      opts.SetDefaultAttrOpts();
    }
    return Attribs.SetAttributesForPlayer(playerData, opts);
  }

  public static PlayerAttributes GetAttributesForMatchEngine(PlayerData playerData, AttrOpts opts = null)
  {
    if (opts == null)
    {
      opts = new AttrOpts();
      opts.SetDefaultAttrOpts();
    }
    return Attribs.SetAttributesForPlayer(playerData, opts);
  }

  public static PlayerAttributes SetAttributesForPlayer(PlayerData playerData, AttrOpts opts = null)
  {
    if (opts == null)
    {
      opts = new AttrOpts();
      opts.SetDefaultAttrOpts();
    }
    return Attribs.SetAttributesForPlayer(Attribs.GetPlayerDataObj(playerData, opts), opts);
  }

  public static PlayerAttributes SetAttributesForPlayer(AttrPlayerStruct playerdata, AttrOpts opts = null)
  {
    if (opts == null)
    {
      opts = new AttrOpts();
      opts.SetDefaultAttrOpts();
    }
    if (playerdata.usevotes && playerdata.attrsstr != null && playerdata.attrsstr != "" && playerdata.numvotes != 0)
      playerdata.orderAttrVotes = Attribs.GetAttributeVotesOrderArray(playerdata.attrsstr);
    if ((playerdata.pos & 1) != 0 && playerdata.desc != 1 || (playerdata.pos & 1) == 0 && playerdata.desc == 1)
      playerdata.desc = 0;
    if (playerdata.desc == 0)
      playerdata.desc = playerdata.prefpos == 0 ? Attribs.GetPlayerDescriptionFromPosition(playerdata.pos) : Attribs.GetPlayerDescriptionFromPosition(playerdata.prefpos);
    playerdata.allattributes = new double[30];
    Attribs.SetAttributesByDescription(playerdata, opts);
    PlayerAttributes playerAttributes = new PlayerAttributes()
    {
      attrs = playerdata.allattributes
    };
    playerAttributes.attrsDisplay = ((IEnumerable<double>) playerAttributes.attrs).Select<double, float>((Func<double, float>) (attribute => Attribs.ConvertToDisplayRating(attribute))).ToArray<float>();
    playerAttributes.groupedAttrs = Attribs.GetGroupedPlayerAttributes(playerAttributes.attrsDisplay, playerdata.desc);
    playerAttributes.desc = playerdata.desc;
    playerAttributes.orderedAttrsVotes = playerdata.orderAttrVotes;
    playerAttributes.isKeeper = playerdata.pos == 1;
    return playerAttributes;
  }

  public static AttrPlayerStruct GetPlayerDataObj(PlayerData playerData, AttrOpts opts)
  {
    AttrPlayerStruct playerDataObj = new AttrPlayerStruct()
    {
      playerid = playerData.Id,
      pos = playerData.Position,
      prefpos = playerData.PreferredPosition,
      desc = (int) playerData.Description,
      potential = (int) playerData.SupposedPotential,
      age = (int) playerData.AgeAtDate(opts.date),
      dob = playerData.DateOfBirth,
      attrsstr = playerData.AttributesRank,
      numvotes = (int) playerData.AttributesRankVotes,
      usevotes = opts.usevotes
    };
    playerDataObj.rating = playerData.GetRatingPrecise(opts.date);
    if (opts.randonage)
    {
      int seed1 = Game.instance.Seed;
      RNG random = Game.instance.Random;
      int seed2 = random.GetSeed();
      int playerid = playerDataObj.playerid;
      int seed3 = (seed1 + playerid + playerDataObj.age) % 32768 /*0x8000*/;
      random.SetSeed(seed3);
      int num1 = (Game.instance.Random.GetRand() % 365 + Game.instance.Random.GetRand() % 365) / 2;
      long num2 = playerDataObj.dob.GetEpochSecondsLong() + (long) (playerDataObj.age * 31557600);
      if (Game.instance.CurrentDate.GetEpochSecondsLong() > num2 + (long) (num1 * 86400))
        ++playerDataObj.age;
      random.SetSeed(seed2);
    }
    return playerDataObj;
  }

  public static float[] GetGroupedPlayerAttributes(float[] attributes, int playerDesc)
  {
    return playerDesc != 1 ? Attribs.GroupOutfieldAttributes(attributes, playerDesc) : Attribs.GroupGKAttributes(attributes);
  }

  public static float ConvertToDisplayRating(double value)
  {
    return (float) Math.Pow((value * 5.0 / 2.0 + 50.0) / 100.0, 1.5) * 100f;
  }

  private static float[] GroupGKAttributes(float[] attributes)
  {
    float[] numArray1 = new float[Attribs.gkGroupAttributes.Count];
    foreach (KeyValuePair<GroupedGKAttributes, byte[]> gkGroupAttribute in Attribs.gkGroupAttributes)
    {
      int key = (int) gkGroupAttribute.Key;
      byte[] numArray2 = gkGroupAttribute.Value;
      int index1 = key;
      double num = 0.0;
      for (int index2 = 0; index2 < numArray2.Length; ++index2)
      {
        int index3 = (int) numArray2[index2];
        double attribute = (double) attributes[index3];
        num += attribute;
      }
      double a = num / (double) numArray2.Length;
      numArray1[index1] = (float) (int) Math.Round(a);
    }
    return numArray1;
  }

  private static float[] GroupOutfieldAttributes(float[] attributes, int desc)
  {
    float[] numArray1 = new float[Attribs.outfieldGroupAttributes.Count];
    foreach (KeyValuePair<GroupedOutfieldAttributes, byte[]> outfieldGroupAttribute in Attribs.outfieldGroupAttributes)
    {
      GroupedOutfieldAttributes key = outfieldGroupAttribute.Key;
      byte[] numArray2 = outfieldGroupAttribute.Value;
      int index1 = (int) key;
      double num = 0.0;
      if (desc != 1 && key == GroupedOutfieldAttributes.Defense)
      {
        if (desc < 20)
          numArray2 = new byte[6]
          {
            (byte) 10,
            (byte) 11,
            (byte) 12,
            (byte) 0,
            (byte) 2,
            (byte) 6
          };
        else
          numArray2 = new byte[5]
          {
            (byte) 10,
            (byte) 11,
            (byte) 12,
            (byte) 0,
            (byte) 2
          };
      }
      else if (desc != 1 && key == GroupedOutfieldAttributes.Attack)
      {
        if (desc >= 40)
          numArray2 = new byte[10]
          {
            (byte) 14,
            (byte) 15,
            (byte) 16 /*0x10*/,
            (byte) 17,
            (byte) 19,
            (byte) 1,
            (byte) 7,
            (byte) 6,
            (byte) 4,
            (byte) 5
          };
        else
          numArray2 = new byte[12]
          {
            (byte) 14,
            (byte) 15,
            (byte) 16 /*0x10*/,
            (byte) 17,
            (byte) 18,
            (byte) 19,
            (byte) 20,
            (byte) 21,
            (byte) 13,
            (byte) 1,
            (byte) 7,
            (byte) 4
          };
      }
      for (int index2 = 0; index2 < numArray2.Length; ++index2)
      {
        int index3 = (int) numArray2[index2];
        double attribute = (double) attributes[index3];
        num += attribute;
      }
      double a = num / (double) numArray2.Length;
      numArray1[index1] = (float) (int) Math.Round(a);
    }
    return numArray1;
  }

  private static List<int[]> GetAttributeVotesOrderArray(string attrsstr)
  {
    List<int[]> attributeVotesOrderArray = new List<int[]>();
    int[] numArray = Array.ConvertAll<string, int>(attrsstr.Split(',', StringSplitOptions.None), new Converter<string, int>(int.Parse));
    for (int index = 0; index < numArray.Length; ++index)
    {
      if (numArray[index] > 0)
        attributeVotesOrderArray.Add(new int[2]
        {
          index,
          30 - numArray[index]
        });
      else
        attributeVotesOrderArray.Add(new int[2]{ index, 0 });
    }
    attributeVotesOrderArray.Sort((Comparison<int[]>) ((a, b) => b[1] - a[1]));
    return attributeVotesOrderArray;
  }

  public static int GetPlayerDescriptionFromPosition(int position)
  {
    int descriptionFromPosition = 0;
    if ((position & 1) > 0)
      descriptionFromPosition = 1;
    else if ((position & 14) > 0)
      descriptionFromPosition = (position & 4) <= 0 || (position & 2) <= 0 && (position & 8) <= 0 ? ((position & 4) <= 0 || (position & 16 /*0x10*/) <= 0 && (position & 64 /*0x40*/) <= 0 ? ((position & 4) <= 0 ? ((position & 16 /*0x10*/) > 0 || (position & 64 /*0x40*/) > 0 ? 14 : ((position & 2) > 0 || (position & 8) > 0 ? 13 : 11)) : 10) : 11) : 11;
    else if ((position & 112 /*0x70*/) > 0)
      descriptionFromPosition = (position & 32 /*0x20*/) <= 0 ? ((position & 16 /*0x10*/) > 0 || (position & 64 /*0x40*/) > 0 ? 14 : 20) : 20;
    else if ((position & 7168) > 0)
      descriptionFromPosition = (position & 2048 /*0x0800*/) <= 0 || (position & 57344 /*0xE000*/) <= 0 ? ((position & 2048 /*0x0800*/) <= 0 ? ((position & 1024 /*0x0400*/) > 0 || (position & 4096 /*0x1000*/) > 0 ? 27 : 28) : 28) : 43;
    else if ((position & 896) > 0)
      descriptionFromPosition = (position & 256 /*0x0100*/) <= 0 ? ((position & 128 /*0x80*/) > 0 || (position & 512 /*0x0200*/) > 0 ? 25 : 23) : 23;
    else if ((position & 57344 /*0xE000*/) > 0)
      descriptionFromPosition = (position & 8192 /*0x2000*/) <= 0 || (position & 16384 /*0x4000*/) <= 0 || (position & 8192 /*0x2000*/) <= 0 ? ((position & 8192 /*0x2000*/) > 0 || (position & 32768 /*0x8000*/) > 0 ? 42 : ((position & 16384 /*0x4000*/) <= 0 ? 44 : 40)) : 44;
    return descriptionFromPosition;
  }

  private static void SetAttributesByDescription(AttrPlayerStruct playerdata, AttrOpts opts)
  {
    int num1 = playerdata.pos == 1 ? 1 : 0;
    double num2 = playerdata.rating - 59.0;
    if (num2 < 1.0)
      num2 = 1.0;
    int playerrating = playerdata.potential - 59;
    if (playerrating < 1)
      playerrating = 1;
    AttrPlayerStruct playerdata1 = new AttrPlayerStruct();
    playerdata1.playerid = playerdata.playerid;
    playerdata1.pos = playerdata.pos;
    playerdata1.prefpos = playerdata.prefpos;
    playerdata1.desc = playerdata.desc;
    playerdata1.rating = num2;
    playerdata1.potential = playerrating;
    playerdata1.age = playerdata.age;
    playerdata1.numvotes = playerdata.numvotes;
    playerdata1.usevotes = playerdata.usevotes;
    playerdata1.orderAttrVotes = playerdata.orderAttrVotes;
    int[] numArray = num1 == 0 ? Attribs.allAttributesOutfield : Attribs.allAttributesKeeper;
    int votedAttributesToUse = Attribs.GetNumberOfVotedAttributesToUse(playerrating, playerdata.desc);
    int numberOfTopAttributes = (int) Math.Round((double) votedAttributesToUse / 3.0);
    int[] attrVoteOrder = new int[30];
    if (playerdata.usevotes && playerdata.numvotes > 0 && playerdata.orderAttrVotes.Count > 0)
    {
      for (int index1 = 0; index1 < votedAttributesToUse; ++index1)
      {
        if (playerdata.orderAttrVotes[index1][1] > 0)
        {
          int index2 = playerdata.orderAttrVotes[index1][0];
          attrVoteOrder[index2] = index1 + 1;
        }
      }
    }
    for (int index = 0; index < numArray.Length; ++index)
    {
      int attrid = numArray[index];
      Attribs.SetAttribute(playerdata.allattributes, attrid, Attribs.attributesByDescription[playerdata.desc][index], playerdata1, numberOfTopAttributes, attrVoteOrder, true);
    }
  }

  public static int GetNumberOfVotedAttributesToUse(int playerrating, int desc)
  {
    playerrating += 59;
    int votedAttributesToUse;
    if (playerrating < 70)
      votedAttributesToUse = 1;
    else if (playerrating < 75)
      votedAttributesToUse = 2;
    else if (playerrating < 77)
      votedAttributesToUse = 3;
    else if (playerrating < 79)
      votedAttributesToUse = 4;
    else if (playerrating < 85)
      votedAttributesToUse = 5;
    else if (playerrating < 88)
      votedAttributesToUse = 6;
    else if (playerrating < 90)
    {
      votedAttributesToUse = 7;
    }
    else
    {
      switch (playerrating)
      {
        case 90:
          votedAttributesToUse = 8;
          break;
        case 91:
          votedAttributesToUse = 8;
          break;
        case 92:
          votedAttributesToUse = 9;
          break;
        case 93:
          votedAttributesToUse = 9;
          break;
        case 94:
          votedAttributesToUse = 10;
          break;
        case 95:
          votedAttributesToUse = 11;
          break;
        case 96 /*0x60*/:
          votedAttributesToUse = 12;
          break;
        case 97:
          votedAttributesToUse = 13;
          break;
        default:
          votedAttributesToUse = 14;
          break;
      }
    }
    if (desc == 1)
      votedAttributesToUse = (int) Math.Ceiling((double) votedAttributesToUse / 2.0);
    else if (desc < 20)
      votedAttributesToUse = (int) Math.Ceiling((double) votedAttributesToUse * 0.66);
    return votedAttributesToUse;
  }

  private static void SetAttribute(
    double[] attributes,
    int attrid,
    double attrrank,
    AttrPlayerStruct playerdata,
    int numberOfTopAttributes,
    int[] attrVoteOrder,
    bool doNotRound)
  {
    Func<double, bool, double> func = (Func<double, bool, double>) ((value, noNotRound) => doNotRound ? value : Math.Round(value));
    double rating = playerdata.rating;
    int age = playerdata.age;
    bool isKeeper = playerdata.pos == 1;
    int potential = playerdata.potential;
    attrrank = AttributesFunctions.GetAttributeType(attrid, isKeeper) == 0 ? attrrank - 0.2 : attrrank - 0.1;
    double num1 = attrrank;
    int num2;
    int num3;
    if (rating >= 39.0)
    {
      num2 = 19;
      num3 = 19;
    }
    else if (rating >= 37.0)
    {
      num2 = 18;
      num3 = 18;
    }
    else
    {
      num2 = 17;
      num3 = 17;
    }
    int num4 = 0;
    if (playerdata.usevotes && playerdata.numvotes > 0)
      num4 = attrVoteOrder[attrid];
    if (num4 != 0)
    {
      num1 = num4 > numberOfTopAttributes ? 0.9 : 1.0;
      if (num1 < attrrank)
        num1 = attrrank;
      num2 += 2;
      num3 = num3;
      double num5 = num4 == 0 || num4 > numberOfTopAttributes ? 0.8 : 0.9;
      if (num5 > attrrank)
        attrrank = num5;
    }
    if (isKeeper)
    {
      switch (attrid)
      {
        case 0:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 4);
          break;
        case 2:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 7);
          break;
        case 3:
          attributes[attrid] = num4 == 0 ? func((double) potential / 40.0 * (double) num3, true) : func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 6);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(29, age, 0.5);
          break;
        case 4:
          attributes[attrid] = func(num1 * (double) num2, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 4);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(age, 18, 0.3);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(29, age, 0.3);
          break;
        case 5:
          attributes[attrid] = func(num1 * (double) num2, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 4);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(age, 22, 0.3);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(34, age, 0.3);
          break;
        case 6:
          attributes[attrid] = func(num1 * (double) num2, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 8);
          break;
        case 7:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 10);
          break;
        case 8:
          if (num4 != 0)
          {
            attributes[attrid] = func(num1 * (double) num3, true);
            break;
          }
          int num6 = 0;
          if (age > 29)
            num6 = age - 29;
          attributes[attrid] = func(rating / 40.0 * 20.0 * 0.55 + (double) potential / 40.0 * 20.0 * 0.35 + (double) num6 * 0.75, true);
          break;
        case 9:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 6);
          break;
        case 11:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 10);
          break;
        default:
          attributes[attrid] = num4 == 0 ? func(attrrank * (rating / 40.0 * 20.0), true) + 1.0 : (num4 > numberOfTopAttributes ? func(attrrank * (rating / 40.0 * 20.0), true) + 2.0 : func(attrrank * (rating / 40.0 * 20.0), true) + 3.0);
          break;
      }
    }
    else
    {
      switch (attrid)
      {
        case 0:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(34, age, 0.5);
          break;
        case 2:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 4);
          break;
        case 3:
          attributes[attrid] = num4 == 0 ? func((double) potential / 40.0 * (double) num3, true) : func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 6);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(29, age, 0.5);
          break;
        case 4:
          attributes[attrid] = func(num1 * (double) num2, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 4);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(age, 18, 0.3);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(29, age, 0.3);
          break;
        case 5:
          attributes[attrid] = func(num1 * (double) num2, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 4);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(age, 22, 0.3);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(34, age, 0.3);
          break;
        case 6:
          attributes[attrid] = func(num1 * (double) num2, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 8);
          break;
        case 7:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 10);
          break;
        case 8:
          if (num4 != 0)
          {
            attributes[attrid] = func(num1 * (double) num3, true);
            break;
          }
          int num7 = 0;
          if (age > 29)
            num7 = age - 29;
          attributes[attrid] = func(rating / 40.0 * 20.0 * 0.55 + (double) potential / 40.0 * 20.0 * 0.35 + (double) num7 * 0.75, true);
          break;
        case 9:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 6);
          break;
        case 13:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 10);
          break;
        case 23:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 10);
          break;
        case 24:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 10);
          break;
        case 25:
          attributes[attrid] = func(num1 * (double) num2, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 4);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(age, 18, 0.3);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(32 /*0x20*/, age, 0.3);
          break;
        case 26:
          attributes[attrid] = func(num1 * (double) num3, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 10);
          break;
        case 27:
          attributes[attrid] = func(num1 * (double) num2, true);
          attributes[attrid] -= Attribs.SkewAttributeOnRating(rating, 4);
          attributes[attrid] -= Attribs.SkewAttributeOnAge(30, age, 0.3);
          break;
        default:
          attributes[attrid] = num4 == 0 ? func(attrrank * (rating / 40.0 * 20.0), true) + 1.0 : (num4 > numberOfTopAttributes ? func(attrrank * (rating / 40.0 * 20.0), true) + 2.0 : func(attrrank * (rating / 40.0 * 20.0), true) + 3.0);
          break;
      }
    }
    if (attributes[attrid] > 20.0)
    {
      attributes[attrid] = 20.0;
    }
    else
    {
      if (attributes[attrid] >= 1.0)
        return;
      attributes[attrid] = 1.0;
    }
  }

  private static double SkewAttributeOnRating(double rating, int maxdeduction)
  {
    double start = 5.0;
    double end = 36.0;
    return Attribs.SkewAttributeOnRating(rating, maxdeduction, start, end);
  }

  private static double SkewAttributeOnRating(
    double rating,
    int maxdeduction,
    double start,
    double end)
  {
    if (rating <= start)
      return (double) maxdeduction;
    return rating > end ? 0.0 : (double) maxdeduction - (rating - start) / (end - start) * (double) maxdeduction;
  }

  private static double SkewAttributeOnAge(int start, int end, double detriment)
  {
    int num1 = end - start;
    double num2 = 0.0;
    if (num1 > 0)
      num2 = (double) num1 * detriment;
    return num2;
  }
}
