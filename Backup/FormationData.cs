// Decompiled with JetBrains decompiler
// Type: FormationData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class FormationData
{
  public static List<Formation> Formations;
  private const byte NumPositions = 16 /*0x10*/;
  public const byte GridNumRows = 9;
  public const byte GridNumCols = 7;
  private static readonly int[] AllPositions = new int[16 /*0x10*/]
  {
    1,
    2,
    4,
    8,
    16 /*0x10*/,
    32 /*0x20*/,
    64 /*0x40*/,
    128 /*0x80*/,
    256 /*0x0100*/,
    512 /*0x0200*/,
    1024 /*0x0400*/,
    2048 /*0x0800*/,
    4096 /*0x1000*/,
    8192 /*0x2000*/,
    16384 /*0x4000*/,
    32768 /*0x8000*/
  };
  public static readonly byte[] FormationDisplayOrder = new byte[28]
  {
    (byte) 0,
    (byte) 9,
    (byte) 26,
    (byte) 14,
    (byte) 15,
    (byte) 19,
    (byte) 20,
    (byte) 22,
    (byte) 2,
    (byte) 11,
    (byte) 12,
    (byte) 24,
    (byte) 1,
    (byte) 10,
    (byte) 27,
    (byte) 13,
    (byte) 4,
    (byte) 7,
    (byte) 17,
    (byte) 18,
    (byte) 3,
    (byte) 16 /*0x10*/,
    (byte) 21,
    (byte) 23,
    (byte) 6,
    (byte) 25,
    (byte) 8,
    (byte) 5
  };
  public static int[,] g_black_gridpos = new int[9, 7];
  public static int[,] g_orange_gridpos = new int[9, 7];
  public static FormationPositionGrid g_formation_grid_position_3_at_the_back = new FormationPositionGrid(new int[9, 7]
  {
    {
      1,
      1,
      1,
      1,
      1,
      1,
      1
    },
    {
      72,
      4,
      4,
      4,
      4,
      4,
      18
    },
    {
      72,
      4,
      4,
      4,
      4,
      4,
      18
    },
    {
      64 /*0x40*/,
      32 /*0x20*/,
      32 /*0x20*/,
      32 /*0x20*/,
      32 /*0x20*/,
      32 /*0x20*/,
      16 /*0x10*/
    },
    {
      64 /*0x40*/,
      288,
      288,
      288,
      288,
      288,
      16 /*0x10*/
    },
    {
      576,
      288,
      288,
      288,
      288,
      288,
      144 /*0x90*/
    },
    {
      4096 /*0x1000*/,
      6144,
      2048 /*0x0800*/,
      2048 /*0x0800*/,
      2048 /*0x0800*/,
      3072 /*0x0C00*/,
      1024 /*0x0400*/
    },
    {
      36864 /*0x9000*/,
      38912,
      18432,
      18432,
      18432,
      11264,
      9216
    },
    {
      32768 /*0x8000*/,
      49152 /*0xC000*/,
      16384 /*0x4000*/,
      16384 /*0x4000*/,
      16384 /*0x4000*/,
      24576 /*0x6000*/,
      8192 /*0x2000*/
    }
  });
  public static FormationPositionGrid g_formation_grid_position_4_at_the_back = new FormationPositionGrid(new int[9, 7]
  {
    {
      1,
      1,
      1,
      1,
      1,
      1,
      1
    },
    {
      72,
      4,
      4,
      4,
      4,
      4,
      18
    },
    {
      72,
      4,
      4,
      4,
      4,
      4,
      18
    },
    {
      64 /*0x40*/,
      32 /*0x20*/,
      32 /*0x20*/,
      32 /*0x20*/,
      32 /*0x20*/,
      32 /*0x20*/,
      16 /*0x10*/
    },
    {
      64 /*0x40*/,
      288,
      288,
      288,
      288,
      288,
      16 /*0x10*/
    },
    {
      4672,
      288,
      288,
      288,
      288,
      288,
      1168
    },
    {
      4096 /*0x1000*/,
      6144,
      2048 /*0x0800*/,
      2048 /*0x0800*/,
      2048 /*0x0800*/,
      3072 /*0x0C00*/,
      1024 /*0x0400*/
    },
    {
      36864 /*0x9000*/,
      38912,
      18432,
      18432,
      18432,
      11264,
      9216
    },
    {
      32768 /*0x8000*/,
      49152 /*0xC000*/,
      16384 /*0x4000*/,
      16384 /*0x4000*/,
      16384 /*0x4000*/,
      24576 /*0x6000*/,
      8192 /*0x2000*/
    }
  });
  public static Dictionary<byte, byte> formation_num_defenders = new Dictionary<byte, byte>()
  {
    {
      (byte) 3,
      (byte) 3
    },
    {
      (byte) 4,
      (byte) 3
    },
    {
      (byte) 5,
      (byte) 3
    },
    {
      (byte) 6,
      (byte) 3
    },
    {
      (byte) 7,
      (byte) 3
    },
    {
      (byte) 8,
      (byte) 3
    },
    {
      (byte) 16 /*0x10*/,
      (byte) 3
    },
    {
      (byte) 17,
      (byte) 3
    },
    {
      (byte) 18,
      (byte) 3
    },
    {
      (byte) 21,
      (byte) 3
    },
    {
      (byte) 23,
      (byte) 3
    },
    {
      (byte) 25,
      (byte) 3
    },
    {
      (byte) 27,
      (byte) 3
    },
    {
      (byte) 0,
      (byte) 4
    },
    {
      (byte) 1,
      (byte) 4
    },
    {
      (byte) 2,
      (byte) 4
    },
    {
      (byte) 9,
      (byte) 4
    },
    {
      (byte) 10,
      (byte) 4
    },
    {
      (byte) 11,
      (byte) 4
    },
    {
      (byte) 12,
      (byte) 4
    },
    {
      (byte) 13,
      (byte) 4
    },
    {
      (byte) 14,
      (byte) 4
    },
    {
      (byte) 15,
      (byte) 4
    },
    {
      (byte) 19,
      (byte) 4
    },
    {
      (byte) 20,
      (byte) 4
    },
    {
      (byte) 22,
      (byte) 4
    },
    {
      (byte) 24,
      (byte) 4
    },
    {
      (byte) 26,
      (byte) 4
    }
  };
  public static byte[,,] Grid_outtapos_multi = new byte[16 /*0x10*/, 9, 7]
  {
    {
      {
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0
      },
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 2,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 2,
        (byte) 0
      },
      {
        (byte) 2,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 2,
        (byte) 0
      },
      {
        (byte) 2,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 2,
        (byte) 0
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 2,
        (byte) 0
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 3,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 3
      },
      {
        (byte) 3,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 3
      },
      {
        (byte) 3,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 3
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 0,
        (byte) 2,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 2
      },
      {
        (byte) 0,
        (byte) 2,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 2
      },
      {
        (byte) 0,
        (byte) 2,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 4,
        (byte) 2
      },
      {
        (byte) 0,
        (byte) 2,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 1,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 0
      },
      {
        (byte) 1,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 0
      },
      {
        (byte) 1,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 0
      },
      {
        (byte) 15,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 15
      },
      {
        (byte) 25,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 25
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 3,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 3
      },
      {
        (byte) 3,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 3
      },
      {
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3
      },
      {
        (byte) 15,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 15
      },
      {
        (byte) 25,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 25
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 0,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 1
      },
      {
        (byte) 0,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 1
      },
      {
        (byte) 0,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 1
      },
      {
        (byte) 15,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 15
      },
      {
        (byte) 25,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 25
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 2
      },
      {
        (byte) 1,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 0
      },
      {
        (byte) 1,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 0
      },
      {
        (byte) 15,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 3,
        (byte) 1,
        (byte) 1,
        (byte) 1,
        (byte) 1,
        (byte) 1,
        (byte) 3
      },
      {
        (byte) 3,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 3
      },
      {
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3
      },
      {
        (byte) 15,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 15
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 2,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3
      },
      {
        (byte) 0,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 1
      },
      {
        (byte) 0,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 1
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 15
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 35,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      },
      {
        (byte) 5,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 5
      },
      {
        (byte) 4,
        (byte) 4,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 2,
        (byte) 1
      },
      {
        (byte) 1,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 1,
        (byte) 0
      },
      {
        (byte) 1,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 0,
        (byte) 0
      },
      {
        (byte) 1,
        (byte) 3,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 2,
        (byte) 0
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 3,
        (byte) 2,
        (byte) 2,
        (byte) 2,
        (byte) 2,
        (byte) 2,
        (byte) 3
      },
      {
        (byte) 3,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 3
      },
      {
        (byte) 5,
        (byte) 1,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 1,
        (byte) 5
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 35,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      },
      {
        (byte) 5,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 5
      },
      {
        (byte) 1,
        (byte) 2,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 4,
        (byte) 4
      },
      {
        (byte) 0,
        (byte) 1,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 1
      },
      {
        (byte) 0,
        (byte) 0,
        (byte) 3,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 1
      },
      {
        (byte) 0,
        (byte) 2,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 3,
        (byte) 1
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 1,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 0,
        (byte) 0
      },
      {
        (byte) 1,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 0,
        (byte) 0
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 3,
        (byte) 1,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 1,
        (byte) 3
      },
      {
        (byte) 3,
        (byte) 1,
        (byte) 0,
        (byte) 0,
        (byte) 0,
        (byte) 1,
        (byte) 3
      }
    },
    {
      {
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40,
        (byte) 40
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35,
        (byte) 35
      },
      {
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25,
        (byte) 25
      },
      {
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15,
        (byte) 15
      },
      {
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5,
        (byte) 5
      },
      {
        (byte) 0,
        (byte) 0,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 1
      },
      {
        (byte) 0,
        (byte) 0,
        (byte) 2,
        (byte) 3,
        (byte) 3,
        (byte) 2,
        (byte) 1
      }
    }
  };
  public static List<byte> invalidFormationIds = new List<byte>()
  {
    (byte) 5,
    (byte) 7,
    (byte) 18,
    (byte) 21,
    (byte) 25
  };
  public static List<byte> UserFormations = new List<byte>()
  {
    (byte) 0,
    (byte) 26,
    (byte) 12,
    (byte) 20,
    (byte) 1,
    (byte) 3,
    (byte) 4,
    (byte) 5,
    (byte) 28
  };
  public static List<byte> OppositeFormations = new List<byte>()
  {
    (byte) 20,
    (byte) 12,
    (byte) 3,
    (byte) 12,
    (byte) 12,
    (byte) 3,
    (byte) 5,
    (byte) 26,
    (byte) 28
  };
  public static byte CustomFormationCounter = 12;

  public static void Initialise()
  {
    FormationData.Formations = new List<Formation>();
    FormationData.LoadBasicFormationData();
    FormationData.CreateCustomFormations();
    FormationData.LoadFormationPositionData();
    FormationData.LoadFormationSquadData();
  }

  private static void LoadBasicFormationData()
  {
    foreach (FormationDataRec formationDataRec in Game.instance.sqLiteDataService.formationDataTbl.GetItems())
      FormationData.Formations.Add(new Formation()
      {
        Id = formationDataRec.Id,
        Name = formationDataRec.Name
      });
  }

  private static void CreateCustomFormations()
  {
    for (int index = 0; index < CustomFormationController.CustomFormationIDs.Count; ++index)
      FormationData.Formations.Add(new Formation()
      {
        Id = CustomFormationController.CustomFormationIDs[index]
      });
    FormationData.Formations.Add(new Formation()
    {
      Id = 32 /*0x20*/
    });
  }

  private static void LoadFormationPositionData()
  {
    foreach (FormationPositionDataRec positionDataRec in Game.instance.sqLiteDataService.formationPositionDataTbl.GetItems())
    {
      if (positionDataRec.FormationId < FormationData.Formations.Count)
        FormationData.Formations[positionDataRec.FormationId].SetFormationPositions(positionDataRec);
    }
  }

  private static void LoadFormationSquadData()
  {
    foreach (FormationSquadPositionDataRec formationSquadPositionDataRec in Game.instance.sqLiteDataService.formationSquadPositionDataTbl.GetItems())
      FormationData.Formations[formationSquadPositionDataRec.FormationId].SetRequiredSquadPositions(formationSquadPositionDataRec);
  }

  public static ME.Data.FormationData.FormationDataFor2DPitch GetFormation(int formationId)
  {
    return new ME.Data.FormationData.FormationDataFor2DPitch()
    {
      numrows = 9,
      numcols = 7,
      positions = FormationData.Formations[formationId].PosData
    };
  }

  public static void MakeGridPos()
  {
    for (int index1 = 0; index1 < FormationData.AllPositions.Length; ++index1)
    {
      for (int index2 = 0; index2 < 9; ++index2)
      {
        for (int index3 = 0; index3 < 7; ++index3)
        {
          if (FormationData.Grid_outtapos_multi[index1, index2, index3] == (byte) 0)
            FormationData.g_black_gridpos[index2, index3] |= FormationData.AllPositions[index1];
          else if (FormationData.Grid_outtapos_multi[index1, index2, index3] < (byte) 15)
            FormationData.g_orange_gridpos[index2, index3] |= FormationData.AllPositions[index1];
        }
      }
    }
  }

  public static FormationPositionGrid GetFormationPositionGrid(byte formationId)
  {
    return FormationData.formation_num_defenders.ContainsKey(formationId) && FormationData.formation_num_defenders[formationId] == (byte) 3 ? FormationData.g_formation_grid_position_3_at_the_back : FormationData.g_formation_grid_position_4_at_the_back;
  }

  public static byte GetFormationToCounter(byte formationID)
  {
    return FormationData.UserFormations.Contains(formationID) ? FormationData.OppositeFormations[FormationData.UserFormations.IndexOf(formationID)] : FormationData.CustomFormationCounter;
  }

  public class FormationDataFor2DPitch
  {
    public int numrows;
    public int numcols;
    public FormationPosData[] positions;
  }
}
