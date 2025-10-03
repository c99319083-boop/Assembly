// Decompiled with JetBrains decompiler
// Type: Tactics
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class Tactics
{
  public const byte TacklingStyleNormal = 3;
  public const byte TacklingStyleHard = 4;
  public const byte TacklingStyleAggressive = 5;
  public const byte WidthNarrow = 1;
  public const byte WidthNormal = 2;
  public const byte WidthWide = 3;
  public const byte MentalityVeryDef = 1;
  public const byte MentalityDef = 2;
  public const byte MentalityNormal = 3;
  public const byte MentalityAtt = 4;
  public const byte MentalityVeryAtt = 5;
  public const byte PassingStyleShort = 1;
  public const byte PassingStyleMixed = 2;
  public const byte PassingStyleDirect = 3;
  public const byte PassingStyleLongBall = 4;
  public const byte AttackingStyleMixed = 1;
  public const byte AttackingStyleBothFlanks = 2;
  public const byte AttackingStyleLeftFlank = 3;
  public const byte AttackingStyleRightFlank = 4;
  public const byte AttackingStyleMiddle = 5;
  public const byte TempoSlow = 1;
  public const byte TempoNormal = 2;
  public const byte TempoFast = 3;
  public const byte WorkrateLow = 1;
  public const byte WorkrateNormal = 2;
  public const byte WorkrateHigh = 3;
  public const byte FormationFluidityLow = 1;
  public const byte FormationFluidityNormal = 2;
  public const byte FormationFluidityHigh = 3;
  public const byte PressingOwnArea = 1;
  public const byte PressingOwnHalf = 2;
  public const byte PressingAllOver = 3;
  public const byte ForwardsMixed = 1;
  public const byte ForwardsWorkIntoBox = 2;
  public const byte ForwardsShootOnSight = 3;
  public const byte MidfieldersMixed = 1;
  public const byte MidfieldersThroughBalls = 2;
  public const byte MidfieldersRunAtDefence = 3;
  public const byte BuildUpPlaySlow = 1;
  public const byte BuildUpPlayNormal = 2;
  public const byte BuildUpPlayFast = 3;
  public const byte CounterAttackOn = 2;
  public const byte CounterAttackOff = 3;
  public const byte WingersMixed = 1;
  public const byte WingersOverlappingRuns = 2;
  public const byte WingersEarlyCrosses = 3;
  public const byte WingersWorkIntoBox = 4;
  public const byte BacklineDeep = 1;
  public const byte BacklineNormal = 2;
  public const byte BacklineVeryHigh = 3;
  public const byte CreativityDisciplined = 1;
  public const byte CreativityNormal = 2;
  public const byte CreativityAdventurous = 3;
  public const byte SweeperKeeperOn = 1;
  public const byte SweeperKeeperOff = 2;
  public const byte TimeWastingLow = 1;
  public const byte TimeWastingMedium = 2;
  public const byte TimeWastingHigh = 3;
  public static Dictionary<byte, string> tacklingStyles = new Dictionary<byte, string>()
  {
    {
      (byte) 3,
      "inst-tacklingstyle-3"
    },
    {
      (byte) 4,
      "inst-tacklingstyle-4"
    },
    {
      (byte) 5,
      "inst-tacklingstyle-5"
    }
  };
  public static Dictionary<byte, string> passingStyles = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-passingstyleid-1"
    },
    {
      (byte) 2,
      "inst-passingstyleid-2"
    },
    {
      (byte) 3,
      "inst-passingstyleid-3"
    },
    {
      (byte) 4,
      "inst-passingstyleid-4"
    }
  };
  public static Dictionary<byte, string> tempoStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-tempoid-1"
    },
    {
      (byte) 2,
      "inst-tempoid-2"
    },
    {
      (byte) 3,
      "inst-tempoid-3"
    }
  };
  public static Dictionary<byte, string> workrateStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-tempoid-1"
    },
    {
      (byte) 2,
      "inst-tempoid-2"
    },
    {
      (byte) 3,
      "inst-tempoid-3"
    }
  };
  public static Dictionary<byte, string> formationFluidityStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-creativity-1"
    },
    {
      (byte) 2,
      "inst-creativity-2"
    },
    {
      (byte) 3,
      "inst-creativity-3"
    }
  };
  public static Dictionary<byte, string> BuildUpPlayStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-tempoid-1"
    },
    {
      (byte) 2,
      "inst-tempoid-2"
    },
    {
      (byte) 3,
      "inst-tempoid-3"
    }
  };
  public static Dictionary<byte, string> CounterAttackStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 2,
      "yes"
    },
    {
      (byte) 3,
      "no"
    }
  };
  public static Dictionary<byte, string> TimeWasting = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "tactical-option-low"
    },
    {
      (byte) 2,
      "inst-tempoid-2"
    },
    {
      (byte) 3,
      "intensity-high"
    }
  };
  public static Dictionary<byte, string> SweeperKeeper = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "yes"
    },
    {
      (byte) 2,
      "no"
    }
  };
  public static Dictionary<byte, string> widthStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-width-1"
    },
    {
      (byte) 2,
      "inst-width-3"
    },
    {
      (byte) 3,
      "inst-width-5"
    }
  };
  public static Dictionary<byte, string> mentalityStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-mentality-1"
    },
    {
      (byte) 2,
      "inst-mentality-2"
    },
    {
      (byte) 3,
      "inst-mentality-3"
    },
    {
      (byte) 4,
      "inst-mentality-4"
    },
    {
      (byte) 5,
      "inst-mentality-5"
    }
  };
  public static Dictionary<byte, string> attackingStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-attackingstyle-1"
    },
    {
      (byte) 2,
      "inst-attackingstyle-2"
    },
    {
      (byte) 3,
      "inst-attackingstyle-3"
    },
    {
      (byte) 4,
      "inst-attackingstyle-4"
    },
    {
      (byte) 5,
      "inst-attackingstyle-5"
    }
  };
  public static Dictionary<byte, string> pressingStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-pressingid-1"
    },
    {
      (byte) 2,
      "inst-pressingid-2"
    },
    {
      (byte) 3,
      "inst-pressingid-3"
    }
  };
  public static Dictionary<byte, string> creativeStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "tactical-option-cautious"
    },
    {
      (byte) 2,
      "tactical-option-balanced"
    },
    {
      (byte) 3,
      "tactical-option-bold"
    }
  };
  public static Dictionary<byte, string> forwardsInstruction = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-attackingstyle-1"
    },
    {
      (byte) 2,
      "inst-att-forwards-2"
    },
    {
      (byte) 3,
      "inst-att-forwards-1"
    }
  };
  public static Dictionary<byte, string> midfieldersInstruction = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-attackingstyle-1"
    },
    {
      (byte) 2,
      "inst-att-midfielders-2"
    },
    {
      (byte) 3,
      "inst-att-midfielders-1"
    }
  };
  public static Dictionary<byte, string> wingersInstruction = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "inst-attackingstyle-1"
    },
    {
      (byte) 2,
      "inst-att-wingers-3"
    },
    {
      (byte) 3,
      "inst-att-wingers-1"
    },
    {
      (byte) 4,
      "inst-att-forwards-2"
    }
  };
  public static Dictionary<byte, string> backLineStyle = new Dictionary<byte, string>()
  {
    {
      (byte) 1,
      "intensity-low"
    },
    {
      (byte) 2,
      "inst-backline-3"
    },
    {
      (byte) 3,
      "intensity-high"
    }
  };
  public static string[,] formationPositionNames = new string[10, 7]
  {
    {
      Helpers.GetPlayerPositionString(1),
      Helpers.GetPlayerPositionString(1),
      Helpers.GetPlayerPositionString(1),
      Helpers.GetPlayerPositionString(1),
      Helpers.GetPlayerPositionString(1),
      Helpers.GetPlayerPositionString(1),
      Helpers.GetPlayerPositionString(1)
    },
    {
      Helpers.GetPlayerPositionString(8),
      Helpers.GetPlayerPositionString(4),
      Helpers.GetPlayerPositionString(4),
      Helpers.GetPlayerPositionString(4),
      Helpers.GetPlayerPositionString(4),
      Helpers.GetPlayerPositionString(4),
      Helpers.GetPlayerPositionString(2)
    },
    {
      Helpers.GetPlayerPositionString(8),
      Helpers.GetPlayerPositionString(4),
      Helpers.GetPlayerPositionString(4),
      Helpers.GetPlayerPositionString(4),
      Helpers.GetPlayerPositionString(4),
      Helpers.GetPlayerPositionString(4),
      Helpers.GetPlayerPositionString(2)
    },
    {
      Helpers.GetPlayerPositionString(64 /*0x40*/),
      Helpers.GetPlayerPositionString(32 /*0x20*/),
      Helpers.GetPlayerPositionString(32 /*0x20*/),
      Helpers.GetPlayerPositionString(32 /*0x20*/),
      Helpers.GetPlayerPositionString(32 /*0x20*/),
      Helpers.GetPlayerPositionString(32 /*0x20*/),
      Helpers.GetPlayerPositionString(16 /*0x10*/)
    },
    {
      Helpers.GetPlayerPositionString(64 /*0x40*/),
      Helpers.GetPlayerPositionString(32 /*0x20*/),
      Helpers.GetPlayerPositionString(32 /*0x20*/),
      Helpers.GetPlayerPositionString(32 /*0x20*/),
      Helpers.GetPlayerPositionString(32 /*0x20*/),
      Helpers.GetPlayerPositionString(32 /*0x20*/),
      Helpers.GetPlayerPositionString(16 /*0x10*/)
    },
    {
      Helpers.GetPlayerPositionString(512 /*0x0200*/),
      Helpers.GetPlayerPositionString(256 /*0x0100*/),
      Helpers.GetPlayerPositionString(256 /*0x0100*/),
      Helpers.GetPlayerPositionString(256 /*0x0100*/),
      Helpers.GetPlayerPositionString(256 /*0x0100*/),
      Helpers.GetPlayerPositionString(256 /*0x0100*/),
      Helpers.GetPlayerPositionString(128 /*0x80*/)
    },
    {
      Helpers.GetPlayerPositionString(4096 /*0x1000*/),
      Helpers.GetPlayerPositionString(2048 /*0x0800*/),
      Helpers.GetPlayerPositionString(2048 /*0x0800*/),
      Helpers.GetPlayerPositionString(2048 /*0x0800*/),
      Helpers.GetPlayerPositionString(2048 /*0x0800*/),
      Helpers.GetPlayerPositionString(2048 /*0x0800*/),
      Helpers.GetPlayerPositionString(1024 /*0x0400*/)
    },
    {
      Helpers.GetPlayerPositionString(4096 /*0x1000*/),
      Helpers.GetPlayerPositionString(4096 /*0x1000*/),
      Helpers.GetPlayerPositionString(2048 /*0x0800*/),
      Helpers.GetPlayerPositionString(2048 /*0x0800*/),
      Helpers.GetPlayerPositionString(2048 /*0x0800*/),
      Helpers.GetPlayerPositionString(1024 /*0x0400*/),
      Helpers.GetPlayerPositionString(1024 /*0x0400*/)
    },
    {
      Helpers.GetPlayerPositionString(32768 /*0x8000*/),
      Helpers.GetPlayerPositionString(32768 /*0x8000*/),
      Helpers.GetPlayerPositionString(16384 /*0x4000*/),
      Helpers.GetPlayerPositionString(16384 /*0x4000*/),
      Helpers.GetPlayerPositionString(16384 /*0x4000*/),
      Helpers.GetPlayerPositionString(8192 /*0x2000*/),
      Helpers.GetPlayerPositionString(8192 /*0x2000*/)
    },
    {
      Helpers.GetPlayerPositionString(32768 /*0x8000*/),
      Helpers.GetPlayerPositionString(32768 /*0x8000*/),
      Helpers.GetPlayerPositionString(16384 /*0x4000*/),
      Helpers.GetPlayerPositionString(16384 /*0x4000*/),
      Helpers.GetPlayerPositionString(16384 /*0x4000*/),
      Helpers.GetPlayerPositionString(8192 /*0x2000*/),
      Helpers.GetPlayerPositionString(8192 /*0x2000*/)
    }
  };
  public static PlayerPosition[,] formationPositions = new PlayerPosition[10, 7]
  {
    {
      PlayerPosition.GK,
      PlayerPosition.GK,
      PlayerPosition.GK,
      PlayerPosition.GK,
      PlayerPosition.GK,
      PlayerPosition.GK,
      PlayerPosition.GK
    },
    {
      PlayerPosition.DR,
      PlayerPosition.DC,
      PlayerPosition.DC,
      PlayerPosition.DC,
      PlayerPosition.DC,
      PlayerPosition.DC,
      PlayerPosition.DL
    },
    {
      PlayerPosition.DR,
      PlayerPosition.DC,
      PlayerPosition.DC,
      PlayerPosition.DC,
      PlayerPosition.DC,
      PlayerPosition.DC,
      PlayerPosition.DL
    },
    {
      PlayerPosition.DMR,
      PlayerPosition.DMC,
      PlayerPosition.DMC,
      PlayerPosition.DMC,
      PlayerPosition.DMC,
      PlayerPosition.DMC,
      PlayerPosition.DML
    },
    {
      PlayerPosition.DMR,
      PlayerPosition.DMC,
      PlayerPosition.DMC,
      PlayerPosition.DMC,
      PlayerPosition.DMC,
      PlayerPosition.DMC,
      PlayerPosition.DML
    },
    {
      PlayerPosition.MR,
      PlayerPosition.MC,
      PlayerPosition.MC,
      PlayerPosition.MC,
      PlayerPosition.MC,
      PlayerPosition.MC,
      PlayerPosition.ML
    },
    {
      PlayerPosition.AMR,
      PlayerPosition.AMC,
      PlayerPosition.AMC,
      PlayerPosition.AMC,
      PlayerPosition.AMC,
      PlayerPosition.AMC,
      PlayerPosition.AML
    },
    {
      PlayerPosition.AMR,
      PlayerPosition.AMR,
      PlayerPosition.AMC,
      PlayerPosition.AMC,
      PlayerPosition.AMC,
      PlayerPosition.AML,
      PlayerPosition.AML
    },
    {
      PlayerPosition.FR,
      PlayerPosition.FR,
      PlayerPosition.FC,
      PlayerPosition.FC,
      PlayerPosition.FC,
      PlayerPosition.FL,
      PlayerPosition.FL
    },
    {
      PlayerPosition.FR,
      PlayerPosition.FR,
      PlayerPosition.FC,
      PlayerPosition.FC,
      PlayerPosition.FC,
      PlayerPosition.FL,
      PlayerPosition.FL
    }
  };
  public static Dictionary<Tactics.TacticalPos, Tactics.PlayerRoles[]> AvailableRoles = new Dictionary<Tactics.TacticalPos, Tactics.PlayerRoles[]>()
  {
    {
      Tactics.TacticalPos.UNKNOWN,
      new Tactics.PlayerRoles[1]
    },
    {
      Tactics.TacticalPos.ALL_ROLES,
      new Tactics.PlayerRoles[1]
    },
    {
      Tactics.TacticalPos.GK,
      new Tactics.PlayerRoles[2]
      {
        Tactics.PlayerRoles.KEEPER,
        Tactics.PlayerRoles.MODERN_KEEPER
      }
    },
    {
      Tactics.TacticalPos.DC,
      new Tactics.PlayerRoles[3]
      {
        Tactics.PlayerRoles.GENERAL_DEF,
        Tactics.PlayerRoles.STOPPER,
        Tactics.PlayerRoles.BALL_PLAYING_DEF
      }
    },
    {
      Tactics.TacticalPos.DLR,
      new Tactics.PlayerRoles[2]
      {
        Tactics.PlayerRoles.FULL_BACK,
        Tactics.PlayerRoles.WING_BACK
      }
    },
    {
      Tactics.TacticalPos.DM,
      new Tactics.PlayerRoles[3]
      {
        Tactics.PlayerRoles.BALL_WINNING_MID,
        Tactics.PlayerRoles.DEEP_LYING_PLAYMAKER,
        Tactics.PlayerRoles.BOX_TO_BOX
      }
    },
    {
      Tactics.TacticalPos.DMLR,
      new Tactics.PlayerRoles[3]
      {
        Tactics.PlayerRoles.FULL_BACK,
        Tactics.PlayerRoles.WING_BACK,
        Tactics.PlayerRoles.WIDE_MID
      }
    },
    {
      Tactics.TacticalPos.MC,
      new Tactics.PlayerRoles[5]
      {
        Tactics.PlayerRoles.GENERAL_MID,
        Tactics.PlayerRoles.BALL_WINNING_MID,
        Tactics.PlayerRoles.BOX_TO_BOX,
        Tactics.PlayerRoles.PLAYMAKER,
        Tactics.PlayerRoles.ADV_PLAYMAKER
      }
    },
    {
      Tactics.TacticalPos.MLR,
      new Tactics.PlayerRoles[4]
      {
        Tactics.PlayerRoles.WIDE_MID,
        Tactics.PlayerRoles.WINGER,
        Tactics.PlayerRoles.WING_BACK,
        Tactics.PlayerRoles.PLAYMAKER
      }
    },
    {
      Tactics.TacticalPos.AM,
      new Tactics.PlayerRoles[2]
      {
        Tactics.PlayerRoles.ADV_PLAYMAKER,
        Tactics.PlayerRoles.SUPPORT_STRIKER
      }
    },
    {
      Tactics.TacticalPos.AMLR,
      new Tactics.PlayerRoles[3]
      {
        Tactics.PlayerRoles.WINGER,
        Tactics.PlayerRoles.ADV_PLAYMAKER,
        Tactics.PlayerRoles.WIDE_FORWARD
      }
    },
    {
      Tactics.TacticalPos.FC,
      new Tactics.PlayerRoles[4]
      {
        Tactics.PlayerRoles.GENERAL_FORWARD,
        Tactics.PlayerRoles.TARGET_MAN,
        Tactics.PlayerRoles.FINISHER,
        Tactics.PlayerRoles.DEEP_LYING_FORWARD
      }
    },
    {
      Tactics.TacticalPos.FLR,
      new Tactics.PlayerRoles[3]
      {
        Tactics.PlayerRoles.WIDE_FORWARD,
        Tactics.PlayerRoles.GENERAL_FORWARD,
        Tactics.PlayerRoles.WINGER
      }
    }
  };

  public static void RefreshFormationPositionNames()
  {
    Tactics.formationPositionNames = new string[10, 7]
    {
      {
        Helpers.GetPlayerPositionString(1),
        Helpers.GetPlayerPositionString(1),
        Helpers.GetPlayerPositionString(1),
        Helpers.GetPlayerPositionString(1),
        Helpers.GetPlayerPositionString(1),
        Helpers.GetPlayerPositionString(1),
        Helpers.GetPlayerPositionString(1)
      },
      {
        Helpers.GetPlayerPositionString(8),
        Helpers.GetPlayerPositionString(4),
        Helpers.GetPlayerPositionString(4),
        Helpers.GetPlayerPositionString(4),
        Helpers.GetPlayerPositionString(4),
        Helpers.GetPlayerPositionString(4),
        Helpers.GetPlayerPositionString(2)
      },
      {
        Helpers.GetPlayerPositionString(8),
        Helpers.GetPlayerPositionString(4),
        Helpers.GetPlayerPositionString(4),
        Helpers.GetPlayerPositionString(4),
        Helpers.GetPlayerPositionString(4),
        Helpers.GetPlayerPositionString(4),
        Helpers.GetPlayerPositionString(2)
      },
      {
        Helpers.GetPlayerPositionString(64 /*0x40*/),
        Helpers.GetPlayerPositionString(32 /*0x20*/),
        Helpers.GetPlayerPositionString(32 /*0x20*/),
        Helpers.GetPlayerPositionString(32 /*0x20*/),
        Helpers.GetPlayerPositionString(32 /*0x20*/),
        Helpers.GetPlayerPositionString(32 /*0x20*/),
        Helpers.GetPlayerPositionString(16 /*0x10*/)
      },
      {
        Helpers.GetPlayerPositionString(64 /*0x40*/),
        Helpers.GetPlayerPositionString(32 /*0x20*/),
        Helpers.GetPlayerPositionString(32 /*0x20*/),
        Helpers.GetPlayerPositionString(32 /*0x20*/),
        Helpers.GetPlayerPositionString(32 /*0x20*/),
        Helpers.GetPlayerPositionString(32 /*0x20*/),
        Helpers.GetPlayerPositionString(16 /*0x10*/)
      },
      {
        Helpers.GetPlayerPositionString(512 /*0x0200*/),
        Helpers.GetPlayerPositionString(256 /*0x0100*/),
        Helpers.GetPlayerPositionString(256 /*0x0100*/),
        Helpers.GetPlayerPositionString(256 /*0x0100*/),
        Helpers.GetPlayerPositionString(256 /*0x0100*/),
        Helpers.GetPlayerPositionString(256 /*0x0100*/),
        Helpers.GetPlayerPositionString(128 /*0x80*/)
      },
      {
        Helpers.GetPlayerPositionString(4096 /*0x1000*/),
        Helpers.GetPlayerPositionString(2048 /*0x0800*/),
        Helpers.GetPlayerPositionString(2048 /*0x0800*/),
        Helpers.GetPlayerPositionString(2048 /*0x0800*/),
        Helpers.GetPlayerPositionString(2048 /*0x0800*/),
        Helpers.GetPlayerPositionString(2048 /*0x0800*/),
        Helpers.GetPlayerPositionString(1024 /*0x0400*/)
      },
      {
        Helpers.GetPlayerPositionString(4096 /*0x1000*/),
        Helpers.GetPlayerPositionString(4096 /*0x1000*/),
        Helpers.GetPlayerPositionString(2048 /*0x0800*/),
        Helpers.GetPlayerPositionString(2048 /*0x0800*/),
        Helpers.GetPlayerPositionString(2048 /*0x0800*/),
        Helpers.GetPlayerPositionString(1024 /*0x0400*/),
        Helpers.GetPlayerPositionString(1024 /*0x0400*/)
      },
      {
        Helpers.GetPlayerPositionString(32768 /*0x8000*/),
        Helpers.GetPlayerPositionString(32768 /*0x8000*/),
        Helpers.GetPlayerPositionString(16384 /*0x4000*/),
        Helpers.GetPlayerPositionString(16384 /*0x4000*/),
        Helpers.GetPlayerPositionString(16384 /*0x4000*/),
        Helpers.GetPlayerPositionString(8192 /*0x2000*/),
        Helpers.GetPlayerPositionString(8192 /*0x2000*/)
      },
      {
        Helpers.GetPlayerPositionString(32768 /*0x8000*/),
        Helpers.GetPlayerPositionString(32768 /*0x8000*/),
        Helpers.GetPlayerPositionString(16384 /*0x4000*/),
        Helpers.GetPlayerPositionString(16384 /*0x4000*/),
        Helpers.GetPlayerPositionString(16384 /*0x4000*/),
        Helpers.GetPlayerPositionString(8192 /*0x2000*/),
        Helpers.GetPlayerPositionString(8192 /*0x2000*/)
      }
    };
  }

  public static PlayerPosition GetFormationPosition(int[] formationValues)
  {
    return Tactics.formationPositions[formationValues[1], formationValues[0]];
  }

  public static Tactics.TacticalPos GetTacticalPosFromPosition(int[] formationValues)
  {
    switch (Tactics.GetFormationPosition(formationValues))
    {
      case PlayerPosition.GK:
        return Tactics.TacticalPos.GK;
      case PlayerPosition.DL:
      case PlayerPosition.DR:
        return Tactics.TacticalPos.DLR;
      case PlayerPosition.DC:
      case PlayerPosition.Def:
        return Tactics.TacticalPos.DC;
      case PlayerPosition.DML:
      case PlayerPosition.DMR:
        return Tactics.TacticalPos.DMLR;
      case PlayerPosition.DMC:
      case PlayerPosition.DM:
        return Tactics.TacticalPos.DM;
      case PlayerPosition.ML:
      case PlayerPosition.MR:
        return Tactics.TacticalPos.MLR;
      case PlayerPosition.MC:
      case PlayerPosition.Mid:
        return Tactics.TacticalPos.MC;
      case PlayerPosition.AML:
      case PlayerPosition.AMR:
        return Tactics.TacticalPos.AMLR;
      case PlayerPosition.AMC:
      case PlayerPosition.AM:
        return Tactics.TacticalPos.AM;
      case PlayerPosition.FL:
      case PlayerPosition.FR:
        return Tactics.TacticalPos.FLR;
      case PlayerPosition.FC:
        return Tactics.TacticalPos.FC;
      default:
        return Tactics.TacticalPos.UNKNOWN;
    }
  }

  public static string GetRoleName(Tactics.PlayerRoles instruction)
  {
    if (instruction == Tactics.PlayerRoles.EMPTY)
      return "Empty";
    string descriptionString = Helpers.GetPlayerDescriptionString((int) instruction);
    return !string.IsNullOrEmpty(descriptionString) ? descriptionString : "Missing";
  }

  public enum TacticalPos
  {
    UNKNOWN = -1, // 0xFFFFFFFF
    ALL_ROLES = 0,
    GK = 1,
    DC = 2,
    DLR = 3,
    DM = 4,
    DMLR = 5,
    MC = 6,
    MLR = 7,
    AM = 8,
    AMLR = 9,
    FC = 10, // 0x0000000A
    FLR = 11, // 0x0000000B
  }

  public enum PlayerRoles
  {
    EMPTY = 0,
    KEEPER = 1,
    MODERN_KEEPER = 2,
    STOPPER = 10, // 0x0000000A
    GENERAL_DEF = 11, // 0x0000000B
    BALL_PLAYING_DEF = 12, // 0x0000000C
    FULL_BACK = 13, // 0x0000000D
    WING_BACK = 14, // 0x0000000E
    BALL_WINNING_MID = 20, // 0x00000014
    DEEP_LYING_PLAYMAKER = 21, // 0x00000015
    BOX_TO_BOX = 22, // 0x00000016
    GENERAL_MID = 23, // 0x00000017
    PLAYMAKER = 24, // 0x00000018
    WIDE_MID = 25, // 0x00000019
    WINGER = 27, // 0x0000001B
    ADV_PLAYMAKER = 28, // 0x0000001C
    SUPPORT_STRIKER = 29, // 0x0000001D
    TARGET_MAN = 40, // 0x00000028
    FINISHER = 41, // 0x00000029
    WIDE_FORWARD = 42, // 0x0000002A
    DEEP_LYING_FORWARD = 43, // 0x0000002B
    GENERAL_FORWARD = 44, // 0x0000002C
  }

  public enum PosPriority
  {
    NONE,
    VERY_LOW,
    LOW,
    AVERAGE,
    HIGH,
    EXTREME,
    TOP,
  }
}
