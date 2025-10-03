// Decompiled with JetBrains decompiler
// Type: PlayerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

#nullable enable
[DebuggerDisplay("{Name} ({Id}) | Club: {ClubName} (ClubId)")]
public class PlayerData : PlayerStaticData
{
  public const int YouthPlayerMaxAge = 22;
  private const byte PotentialAgeRating60To93 = 0;
  private const byte PotentialAgeRating94To99 = 1;
  public static 
  #nullable disable
  Dictionary<byte, byte[][,]> _potentialAgeData = new Dictionary<byte, byte[][,]>()
  {
    {
      (byte) 1,
      new byte[2][,]
      {
        new byte[9, 2]
        {
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 40
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[9, 2]
        {
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 1
          },
          {
            (byte) 26,
            (byte) 2
          },
          {
            (byte) 27,
            (byte) 5
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 40
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 2,
      new byte[2][,]
      {
        new byte[9, 2]
        {
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 40
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[9, 2]
        {
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 1
          },
          {
            (byte) 26,
            (byte) 2
          },
          {
            (byte) 27,
            (byte) 5
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 40
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 10,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 11,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 12,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 13,
      new byte[2][,]
      {
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 10
          },
          {
            (byte) 26,
            (byte) 20
          },
          {
            (byte) 27,
            (byte) 40
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        },
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 14,
      new byte[2][,]
      {
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 10
          },
          {
            (byte) 26,
            (byte) 20
          },
          {
            (byte) 27,
            (byte) 40
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        },
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 10
          },
          {
            (byte) 26,
            (byte) 20
          },
          {
            (byte) 27,
            (byte) 40
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 20,
      new byte[2][,]
      {
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 10
          },
          {
            (byte) 26,
            (byte) 20
          },
          {
            (byte) 27,
            (byte) 40
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        },
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 21,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 1
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 40
          },
          {
            (byte) 30,
            (byte) 20
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 10
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 5
          },
          {
            (byte) 33,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 1
          },
          {
            (byte) 26,
            (byte) 2
          },
          {
            (byte) 27,
            (byte) 5
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 40
          },
          {
            (byte) 30,
            (byte) 20
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 10
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 5
          },
          {
            (byte) 33,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 22,
      new byte[2][,]
      {
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 10
          },
          {
            (byte) 26,
            (byte) 20
          },
          {
            (byte) 27,
            (byte) 40
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        },
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 23,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 24,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 25,
      new byte[2][,]
      {
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 10
          },
          {
            (byte) 26,
            (byte) 20
          },
          {
            (byte) 27,
            (byte) 40
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        },
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 27,
      new byte[2][,]
      {
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 10
          },
          {
            (byte) 26,
            (byte) 20
          },
          {
            (byte) 27,
            (byte) 40
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        },
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 28,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 29,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 40,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 41,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 42,
      new byte[2][,]
      {
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 10
          },
          {
            (byte) 26,
            (byte) 20
          },
          {
            (byte) 27,
            (byte) 40
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        },
        new byte[9, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 20
          },
          {
            (byte) 29,
            (byte) 10
          },
          {
            (byte) 30,
            (byte) 5
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 43,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    },
    {
      (byte) 44,
      new byte[2][,]
      {
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 5
          },
          {
            (byte) 26,
            (byte) 10
          },
          {
            (byte) 27,
            (byte) 20
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        },
        new byte[10, 2]
        {
          {
            (byte) 23,
            (byte) 1
          },
          {
            (byte) 24,
            (byte) 1
          },
          {
            (byte) 25,
            (byte) 2
          },
          {
            (byte) 26,
            (byte) 5
          },
          {
            (byte) 27,
            (byte) 10
          },
          {
            (byte) 28,
            (byte) 40
          },
          {
            (byte) 29,
            (byte) 20
          },
          {
            (byte) 30,
            (byte) 10
          },
          {
            (byte) 31 /*0x1F*/,
            (byte) 5
          },
          {
            (byte) 32 /*0x20*/,
            (byte) 2
          }
        }
      }
    }
  };
  private static readonly byte[,] averageRetirementAge = new byte[8, 2]
  {
    {
      (byte) 32 /*0x20*/,
      (byte) 4
    },
    {
      (byte) 33,
      (byte) 32 /*0x20*/
    },
    {
      (byte) 34,
      (byte) 16 /*0x10*/
    },
    {
      (byte) 35,
      (byte) 8
    },
    {
      (byte) 36,
      (byte) 4
    },
    {
      (byte) 37,
      (byte) 2
    },
    {
      (byte) 38,
      (byte) 1
    },
    {
      (byte) 39,
      (byte) 1
    }
  };
  private static bool UseFixedWageCalculation = true;
  private const double AgentFeeAlgorithmPower = 0.20000000298023224;
  private const int NumPeakYears = 2;
  public const short NoPlayer = -1;
  private const byte LowMorale = 5;
  public static Action<int> OnPlayerBoosted;
  public static Action<PlayerData, bool> OnPlayerMovedToFirstTeam;
  public static Action<bool> OnPlayerMovedToReserves;
  public const int LackingMatchTimeFitnessCap = 90;
  public const byte FitnessLowWarningMessageAmount = 65;
  public const int FitnessBoostAmount = 10;
  private const byte IncreaseCap = 10;
  private const int MoraleStart = 5;
  private const int MoraleMin = 1;
  private const int MoraleMax = 10;
  public const int MinRating = 60;
  public const int MaxRating = 99;
  private const byte PlayerTalkToClubRequiredScore = 45;
  private static PlayerRatingCalculator ratingCalculator = new PlayerRatingCalculator();
  private int cacheDeclineAge;
  public const byte ReleaseOnFreeMaximumRating = 80 /*0x50*/;
  public const byte TransferListMaximumRating = 87;
  public const byte TransferListMaximumRatingForYoungPlayers = 81;
  public const byte BandingsPlayerYoungAge = 23;
  private const byte PlayerConsiderationAge = 33;
  private const byte PlayerAcceptLoanScore = 40;
  private const int MaxOverseasTransferAge = 34;
  private const int MinOverseasTransferAge = 17;
  public static Action<bool> OnPlayerAddedToTransferList;

  public bool IsYouthPlayer => this.Age <= 22;

  public static byte GetPotentialAgeRatingBracket(byte rating)
  {
    return rating < (byte) 94 ? (byte) 0 : (byte) 1;
  }

  public byte PotentialAge
  {
    get
    {
      int seed1 = Game.instance.Random.GetSeed();
      int seed2 = (Game.instance.Seed + this.Id) * 1234 % 32768 /*0x8000*/;
      if (seed2 == 0)
        seed2 = 1;
      Game.instance.Random.SetSeed(seed2);
      byte description = this.GetDescription();
      byte potentialAge = WeightedRand.GetValue(PlayerData._potentialAgeData[description][(int) PlayerData.GetPotentialAgeRatingBracket(this.SupposedPotential)]);
      if (description == (byte) 1)
      {
        if (this.SupposedPotential >= (byte) 95)
        {
          if (potentialAge < (byte) 25)
            potentialAge = (byte) 25;
        }
        else if (this.SupposedPotential >= (byte) 94 && potentialAge < (byte) 24)
          potentialAge = (byte) 24;
      }
      int num = (int) this.AgeAtDate(!(this.RespawnDate != DateTime.MinValue) ? Game.instance.StartDate : this.RespawnDate);
      if (num >= (int) potentialAge && (int) this.StartRating < (int) this.SupposedPotential && !this.StartInDecline)
      {
        potentialAge = (byte) (num + 1);
        if (potentialAge > (byte) 40)
          potentialAge = (byte) 40;
      }
      Game.instance.Random.SetSeed(seed1);
      return potentialAge;
    }
  }

  public int AttributeChangeAge()
  {
    int age = this.Age;
    int seed1 = Game.instance.Seed;
    RNG random = Game.instance.Random;
    int seed2 = random.GetSeed();
    int id = this.Id;
    int seed3 = (seed1 + id + age) % 32768 /*0x8000*/;
    random.SetSeed(seed3);
    int num1 = (Game.instance.Random.GetRand() % 365 + Game.instance.Random.GetRand() % 365) / 2;
    long num2 = this.DateOfBirth.GetEpochSecondsLong() + (long) (age * 31557600);
    if (Game.instance.CurrentDate.GetEpochSecondsLong() > num2 + (long) (num1 * 86400))
      ++age;
    random.SetSeed(seed2);
    return age;
  }

  public bool ReachedPotential => this.StartInDecline || this.Age >= (int) this.PotentialAge;

  public PlayerLongevity Longevity
  {
    get
    {
      byte description = this.GetDescription();
      return description != (byte) 1 ? PlayerData.GetLongevityFromDesc((int) description) : (this.SupposedPotential < (byte) 90 ? PlayerLongevity.Poor : PlayerLongevity.Good);
    }
  }

  public static PlayerLongevity GetLongevityFromDesc(int description)
  {
    PlayerLongevity longevityFromDesc = PlayerLongevity.Poor;
    switch (description)
    {
      case 10:
      case 12:
      case 21:
      case 24:
      case 28:
      case 40:
      case 41:
      case 43:
        longevityFromDesc = PlayerLongevity.Good;
        break;
      case 11:
      case 13:
      case 14:
      case 20:
      case 22:
      case 23:
      case 25:
      case 27:
      case 42:
      case 44:
        longevityFromDesc = PlayerLongevity.Poor;
        break;
    }
    return longevityFromDesc;
  }

  public byte RetirementAge
  {
    get
    {
      int seed = Game.instance.Random.GetSeed();
      Game.instance.Random.SetSeed(Game.instance.Seed + this.Id);
      byte retirementAge = WeightedRand.GetValue(PlayerData.averageRetirementAge);
      if (this.IsGoalKeeper)
        retirementAge += (byte) 2;
      if (this.Longevity == PlayerLongevity.Good)
        ++retirementAge;
      if (retirementAge < (byte) 38)
      {
        if (this.SupposedPotential >= (byte) 93)
          retirementAge += (byte) 2;
        else if (this.SupposedPotential >= (byte) 90)
          ++retirementAge;
      }
      Game.instance.Random.SetSeed(seed);
      UnlockedManagerTraitData trait;
      if (this.IsOwnedByManagedClub && ManagerTraitsController.Instance.TryGetTrait(TraitId.VeteranManagement, out trait))
        retirementAge += (byte) trait.CurrentLevelData.AffectAmount;
      return retirementAge;
    }
  }

  internal int RetirementCategory
  {
    get
    {
      int ratingQuick = (int) this.RatingQuick;
      if (this.Position == 1)
      {
        if (ratingQuick > 93)
          return 0;
        return ratingQuick > 89 ? 1 : 2;
      }
      if (this.Longevity == PlayerLongevity.Good)
      {
        if (ratingQuick > 93)
          return 3;
        return ratingQuick > 89 ? 4 : 5;
      }
      if (ratingQuick > 93)
        return 6;
      return ratingQuick > 89 ? 7 : 8;
    }
  }

  public int YearAge
  {
    get
    {
      DateTime dateTime = Game.instance.CurrentDate;
      int year1 = dateTime.Year;
      dateTime = this.DateOfBirth;
      int year2 = dateTime.Year;
      return year1 - year2;
    }
  }

  public bool ConsiderRetiring()
  {
    if (!this.IsTransferBanned && !this.IsOnLoan && !TransfersController.instance.HasPlayerTransfersInProgress(this.Id))
    {
      int age = this.Age;
      InternationalTeam internationalTeam;
      if (age >= (int) this.RetirementAge && (!Game.instance.g_InternationalTeam.TryGetValue(this.CountryDataId, out internationalTeam) || !internationalTeam.CurrentlyInComp() && age >= 32 /*0x20*/ || !internationalTeam.Squad.Players.Contains(this)))
      {
        this.Retire();
        this.Respawn();
        return true;
      }
    }
    return false;
  }

  public PlayerConcernSummary IsHappyWithClubStatus(short clubID)
  {
    float desiredClubRatingDiff = this.CompareActualToDesiredClubRatingDiff(clubID);
    if ((double) desiredClubRatingDiff >= 1.0)
      return PlayerConcernSummary.VeryHappy;
    if ((double) desiredClubRatingDiff >= 0.0)
      return PlayerConcernSummary.Happy;
    if ((double) desiredClubRatingDiff <= -3.0)
      return PlayerConcernSummary.VeryUnhappy;
    return (double) desiredClubRatingDiff <= -2.0 ? PlayerConcernSummary.Unhappy : PlayerConcernSummary.Indifferent;
  }

  public float CompareActualToDesiredClubRatingDiff(short clubID)
  {
    float val1 = (float) this.RatingQuick;
    float averageRatingPrecise = Game.clubData(clubID).AverageRatingPrecise;
    if (this.InDecline)
      val1 -= 3f;
    else if ((double) this.RatingQuick >= (double) averageRatingPrecise)
      val1 = (float) this.SupposedPotential;
    float num = Math.Min(val1, 93f);
    switch (this.Ambition)
    {
      case AttributeDiscreteValue.Low:
        num -= 3f;
        break;
      case AttributeDiscreteValue.Medium:
        --num;
        break;
      case AttributeDiscreteValue.High:
        ++num;
        break;
    }
    switch (this.Loyalty)
    {
      case AttributeDiscreteValue.Low:
        num -= 0.0f;
        break;
      case AttributeDiscreteValue.Medium:
        --num;
        break;
      case AttributeDiscreteValue.High:
        num -= 2f;
        break;
    }
    if ((double) averageRatingPrecise < (double) num && (double) averageRatingPrecise >= 93.0)
      num = averageRatingPrecise;
    return averageRatingPrecise - num;
  }

  public PlayerConcernsManager Concerns { get; set; }

  public PlayerConcernsManagedClub ConcernsManagedClub => this.StatusInfo.Concerns;

  public void AddManagerFallOutConcern()
  {
    this.ConcernsManagedClub.ManagerRelationship.IncreaseConcern(this);
  }

  public bool IsConcernPaused(ConcernType concernType)
  {
    return this.Concerns.IsConcernPaused(concernType, this);
  }

  public void PauseConcernUntil(ConcernType concernType, DateTime pauseUntil)
  {
    this.ConcernsManagedClub.PauseConcernUntil(concernType, pauseUntil);
  }

  public byte RatingForWageCalculation
  {
    get => !PlayerData.UseFixedWageCalculation ? this.StartRating : this.CacheRating;
  }

  public int MinimumContractOfferLength => this.Contract.MinimumContractOfferLength(this.Age);

  public int MaximumContractOfferLength => PlayerContract.MaximumOfferLength(this.Age);

  public bool CanExtendContract => this.Contract.CanExtend(this.Age);

  public bool IsContractExpired => this.HasClub && this.Contract.RemainingDays < 1.0;

  public static void SetUseFixedWageCalculation(bool useFixed)
  {
    PlayerData.UseFixedWageCalculation = useFixed;
  }

  public int GenerateNewContractWages(Club clubFrom, int contractLength)
  {
    return new PlayerContract(contractLength, this.WageModifierForClub(clubFrom)).Wage;
  }

  internal void AcceptContractOffer(TransferBid bid)
  {
    this.Contract.CreateNew(bid.ContractInfo);
    MessageManager.TransferRenewedContractAccepted(bid);
    PlayerConcernsScheduler.Instance.ForceConcernCheckForPlayer(ConcernType.ContractWage, bid.PlayerId);
    Game.instance.CurrentManagedClub.PayPlayerSigninFee(bid.ContractInfo.SigningFee);
    ObjectivesController.Instance.UpdateContractExtensionObjective(bid.playerData);
  }

  public float CalculatePlayerCompensationFee()
  {
    float num = 0.0f;
    if (this.IsFreeAgent && this.Age < 24)
      num = (float) this.Value * 0.2f;
    return (float) MonetaryHelpers.RoundMonetaryValue((double) num);
  }

  internal static double GetLeagueRatingMultiplier(float leagueRating)
  {
    return (double) leagueRating / 89.0;
  }

  public double GetPlayerSquadRoleMultiplier(byte playerRating, double teamRating)
  {
    return (double) playerRating / teamRating * 0.5 + 0.5;
  }

  public double PlayerSquadRoleMultiplier(byte teamAverageRating)
  {
    return this.GetPlayerSquadRoleMultiplier(this.RatingForWageCalculation, (double) teamAverageRating);
  }

  public static double GetTeamRatingMultiplier(int teamRating) => (double) teamRating / 94.0;

  internal bool WillManagedPlayerRenewContract()
  {
    PlayerConcernSquadStatusExtra squadStatusExtra = this.ConcernsManagedClub.ContractSquadStatusExtra;
    PlayerConcernGameTime playerGameTime = this.ConcernsManagedClub.PlayerGameTime;
    PlayerConcernClubStatus clubStatus = this.Concerns.ClubStatus;
    PlayerConcernManagerRelationship managerRelationship = this.ConcernsManagedClub.ManagerRelationship;
    return (!squadStatusExtra.IsConcerned || squadStatusExtra.ConcernReason == ConcernReasonType.GameTimeHighForSquadStatus) && !playerGameTime.IsConcerned && !clubStatus.IsConcerned && !managerRelationship.IsConcerned;
  }

  private bool WillUnmanagedPlayerRenewContract
  {
    get
    {
      if (this.ClubData.squad.IsSquadTooSmall)
        return true;
      return !this.Concerns.ContractSquadStatus.IsConcerned && !this.Concerns.ClubStatus.IsMaxLevelConcern;
    }
  }

  public bool WillPlayerRenewContract()
  {
    if (this.IsOnLoan)
      return true;
    return (int) this.ClubId == (int) Game.GetCurrentUserClubID() ? this.WillManagedPlayerRenewContract() : this.WillUnmanagedPlayerRenewContract;
  }

  internal bool IsNotNeededByClub
  {
    get
    {
      return this.SquadStatus == ePlayerSquadStatus.None || this.SquadStatus == ePlayerSquadStatus.NotNeeded;
    }
  }

  public ePlayerSquadStatus GetWantedSquadStatusForAge()
  {
    byte age = (byte) this.Age;
    ePlayerSquadStatus squadStatusForAge;
    if (age <= (byte) 22)
    {
      squadStatusForAge = ePlayerSquadStatus.Youngster;
    }
    else
    {
      byte potentialAge = this.PotentialAge;
      squadStatusForAge = (int) age >= (int) potentialAge || this.IsGoalKeeper ? ((int) age < (int) potentialAge || (int) age > (int) potentialAge + 2 ? ePlayerSquadStatus.Backup : ePlayerSquadStatus.FirstTeam) : ePlayerSquadStatus.Rotation;
    }
    return squadStatusForAge;
  }

  public bool IsPlayerHappyWithReducedSquadStatus()
  {
    return this.Ambition == AttributeDiscreteValue.Low || this.Loyalty != AttributeDiscreteValue.Low && this.HandlingPressure != AttributeDiscreteValue.Low && (this.Ambition != AttributeDiscreteValue.High || this.Loyalty == AttributeDiscreteValue.High);
  }

  public float CalculatePlayerSigningFee(short toClubId)
  {
    float num1 = (float) this.Value;
    float num2;
    if (this.IsFreeAgent)
      num2 = this.Age < 23 ? num1 * 0.1f : num1 * 0.25f;
    else if ((int) this.ClubId == (int) toClubId)
    {
      int seed = Game.instance.Random.GetSeed();
      Game.instance.Random.SetSeed(this.Id + Game.instance.Seed);
      float num3 = (int) this.Rating <= (int) Game.clubData(this.ClubId).AverageRating ? (float) Game.instance.Random.GetRand(0.025, 0.05) : (float) Game.instance.Random.GetRand(0.05, 0.1);
      Game.instance.Random.SetSeed(seed);
      num2 = num1 * num3;
    }
    else
      num2 = num1 * 0.1f;
    if ((int) toClubId == (int) Game.GetCurrentUserClubID())
      num2 = (float) ValueModifierController.ApplyModifier(ModifierType.TransferNegotiator, (double) num2);
    return (float) MonetaryHelpers.RoundMonetaryValue((double) num2);
  }

  internal ePlayerSquadStatus GetExpectedSquadStatusBySkill(short clubID)
  {
    PlayerData transferPlayerData = Game.playerData(this.Id);
    if ((int) this.ClubId == (int) clubID)
      return (int) clubID == (int) Game.GetCurrentUserClubID() ? transferPlayerData.StatusInfo.ExpectedSquadStatus : this.SquadStatus;
    PlayerSquad squad = Game.clubData(clubID).squad;
    return PlayerSquad.SquadStatusManager.GetProjectedSquadStatusForNewPlayer(squad, transferPlayerData);
  }

  public ePlayerSquadStatus GetExpectedSquadStatusForClub(short clubID)
  {
    ePlayerSquadStatus squadStatusBySkill = this.GetExpectedSquadStatusBySkill(clubID);
    ePlayerSquadStatus squadStatusForAge = this.GetWantedSquadStatusForAge();
    return PlayerSquadStatus.Compare(squadStatusForAge, squadStatusBySkill) > 0 ? squadStatusForAge : squadStatusBySkill;
  }

  public eContractRejectReason WillAcceptContractLength(int proposedContractLength)
  {
    if (proposedContractLength < this.MinimumContractOfferLength)
      return eContractRejectReason.ContractTooShort;
    return proposedContractLength > this.MaximumContractOfferLength ? eContractRejectReason.ContractTooLong : eContractRejectReason.Accepted;
  }

  public eContractRejectReason WillAcceptSquadStatus(ePlayerSquadStatus squadStatus, short clubID)
  {
    ePlayerSquadStatus squadStatusForClub = this.GetExpectedSquadStatusForClub(clubID);
    int num = PlayerSquadStatus.Compare(squadStatus, squadStatusForClub);
    return num >= 0 || num >= -1 && this.IsPlayerHappyWithReducedSquadStatus() ? eContractRejectReason.Accepted : eContractRejectReason.SquadStatus;
  }

  public bool WillAcceptSquadStatusOfferedBy(short newClubID)
  {
    return this.WillAcceptSquadStatus(this.GetExpectedSquadStatusBySkill(newClubID), newClubID) == eContractRejectReason.Accepted;
  }

  internal bool RunConcernChecks(short newClubID)
  {
    return !this.IsWillingToTransferToClub(newClubID) || !this.WillAcceptSquadStatusOfferedBy(newClubID);
  }

  private void ExtendNonUserManagedPlayerContract()
  {
    this.Contract.ExtendNonUserManagedPlayer(this.IsOnLoan, this.LoanParentClubId, this.ClubId, this);
  }

  public float CalculateExpectedNewContractLength(bool isContractRenewal = false)
  {
    return this.Contract.CalculateExpectedNewLength(this.Age, isContractRenewal);
  }

  private double GetRequestedWageMultiplier()
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed((int) this.ClubId + this.Id);
    double rand = Game.instance.Random.GetRand(1.0, 1.1);
    Game.instance.Random.SetSeed(seed);
    return rand;
  }

  public float CalculateTotalSigningFee(short toClubId)
  {
    float originalValue = this.CalculatePlayerSigningFee(toClubId) + this.CalculatePlayerCompensationFee();
    UnlockedManagerTraitData trait;
    if ((int) toClubId == (int) Game.instance.CurrentManagedClubId && ManagerTraitsController.Instance.TryGetTrait(TraitId.EagerToPlay, out trait))
      originalValue = Math.Max(0.0f, Helpers.ApplyPercentageModifier(originalValue, trait.CurrentLevelData.AffectAmount));
    return originalValue;
  }

  public int CalculateAgentFee()
  {
    if (TransfersController.instance.BypassAgentFee)
      return 0;
    int agentFee = Convert.ToInt32(Math.Round(Math.Pow((double) (this.Value / 2000000), 0.20000000298023224 * RemoteConfig.GetValue(RemoteKeys.AgentFeeMultiplier, 4.0)), 0));
    if (!this.WillTalkToClub(Game.instance.CurrentManagedClubId) && agentFee > 1)
      agentFee /= 2;
    if (agentFee <= 0)
      agentFee = 1;
    return agentFee;
  }

  internal void AgreeContractSquadStatus(ePlayerSquadStatus squadStatus)
  {
    this.SquadStatus = squadStatus;
    this.StatusInfo.ExpectedSquadStatus = squadStatus;
  }

  internal int GetAcceptableNewContractWage(short clubFromId, int contractLength)
  {
    PlayerContract playerContract = new PlayerContract();
    playerContract.Generate(this, Game.clubData(clubFromId), contractLength);
    int wage = playerContract.Wage;
    if (this.IsOwnedByManagedClub && !this.WillPlayerRenewContract())
      wage += wage / 2;
    return wage;
  }

  internal double GetRequestedNewContractWage(
    short clubFromId,
    int contractLength,
    bool considerConcerns = true)
  {
    return (double) MonetaryHelpers.RoundMonetaryValue((double) this.GetAcceptableNewContractWage(clubFromId, contractLength) * this.GetRequestedWageMultiplier());
  }

  public double GetPlayerBasicValue(byte playerRating, bool isPeaked, int playerPotential = 0)
  {
    return !GlobalCachedRemoteConfig.EconomyBTest ? (!isPeaked ? 600000.0 * (Math.Pow((double) playerRating, 21.0) / Math.Pow(99.0, 21.0)) * 0.9 + 600000.0 * (Math.Pow((double) playerPotential, 21.0) / Math.Pow(99.0, 21.0)) * 0.1 : 600000.0 * (Math.Pow((double) playerRating, 21.0) / Math.Pow(99.0, 21.0))) : (!isPeaked ? 750000.0 * (Math.Pow((double) playerRating, 20.0) / Math.Pow(99.0, 20.0)) * 0.9 + 750000.0 * (Math.Pow((double) playerPotential, 20.0) / Math.Pow(99.0, 20.0)) * 0.1 : 750000.0 * (Math.Pow((double) playerRating, 20.0) / Math.Pow(99.0, 20.0)));
  }

  private double BasicValue
  {
    get
    {
      return this.GetPlayerBasicValue(this.RatingForWageCalculation, this.StartInDecline, (int) this.SupposedPotential);
    }
  }

  public double ReleaseCompensationAmount => this.Contract.ReleaseCompensationAmount;

  internal void TryGiveUnmanagedClubPlayerNewContract(PlayerContractHelper helper)
  {
    this.Contract.TryGiveUnmanagedClubPlayerNewContract(helper, this);
  }

  public ContractInfo GenerateNewContractForUnmanagedClub(Club clubBidFromData)
  {
    return this.Contract.GenerateNewForUnmanagedClub(clubBidFromData, this);
  }

  public int GenerateNewContractWages(byte contractLength)
  {
    return new PlayerContract(this, Game.CurrentUserClubData, (int) contractLength).Wage;
  }

  internal double WageModifierForClub(Club club)
  {
    byte averageRating = club.AverageRating;
    return this.BasicValue * this.PlayerSquadRoleMultiplier(averageRating) * PlayerData.GetTeamRatingMultiplier((int) averageRating) * PlayerData.GetLeagueRatingMultiplier((float) LeagueData.GetRatingQuick(club.LeagueID));
  }

  internal double WageModifierForClub(PlayerContractHelper playerContractHelper)
  {
    return this.GetPlayerBasicValue(this.RatingForWageCalculation, this.StartInDecline, (int) this.SupposedPotential) * this.GetPlayerSquadRoleMultiplier(this.RatingForWageCalculation, (double) playerContractHelper.TeamAverageRating) * playerContractHelper.TeamRatingMultiplier * playerContractHelper.LeagueRatingMultiplier;
  }

  internal bool QualifiesForPreContractAgreement
  {
    get
    {
      return !this.IsRetiring && !this.IsOnLoan && this.Age >= 23 && this.Contract.RemainingDays <= 182.0 && !this.PendingTransferExists;
    }
  }

  internal void AcceptedPreContractAgreement(short ClubToId, ContractInfo newContractInfo)
  {
    this.PendingTransferExists = true;
    TransfersController.instance.PendingTransferList.list.Add(new PendingTransfer(new TransferBase()
    {
      Type = eType.PreContractAgreement,
      PlayerId = this.Id,
      ClubBidFromId = ClubToId,
      Date = this.Contract.ExpiryDate
    }, newContractInfo));
  }

  public short ClubId { get; set; } = -1;

  public bool HasClub => this.ClubId != (short) -1;

  public byte SquadNo { get; set; }

  public ePlayerSquadStatus SquadStatus { get; set; }

  public ePlayerStatus Status { get; set; }

  public PlayerCareerStats CareerStats { get; set; }

  public PlayerContract Contract { get; set; }

  public int DaysAtClub => (Game.instance.CurrentDate - this.LastTransferDate).Days;

  public DateTime LastTransferDate { get; set; }

  public DateTime RespawnDate { get; set; }

  public bool IsRespawned { get; set; }

  public short LoanParentClubId { get; set; } = -1;

  public bool PendingTransferExists { get; set; }

  public List<short> PreviousClubs { get; set; } = new List<short>();

  public TeamStatus GetTeamStatus(int clubID)
  {
    if (this.IsOnLoan && this.IsLoanedFromClub(clubID))
      return TeamStatus.LoanedOut;
    return this.GetFirstTeam() ? TeamStatus.FirstTeam : TeamStatus.Reserve;
  }

  public bool IsFirstTeam
  {
    get => this.StatusInfo != null && this.StatusInfo.firstTeam;
    set => this.StatusInfo.firstTeam = value;
  }

  public int LastMatchGameTime
  {
    get
    {
      Fixture fixture = Game.CurrentUserClubData.Schedule.LastOrDefault<FixtureScheduleInfo>((Func<FixtureScheduleInfo, bool>) (x =>
      {
        if (!x.Played)
          return false;
        return (int) x.HomeTeamID == (int) this.ClubId || (int) x.AwayTeamID == (int) this.ClubId;
      }))?.Fixture;
      return !(fixture != (Fixture) null) ? -1 : Game.instance.CurrentManagedClub.PerformanceManager.RecentMinutesPlayed(this.Id, fixture.Time, false);
    }
  }

  public int RecentAverageGameTime
  {
    get
    {
      List<FixtureScheduleInfo> ofPlayedFixtures = Game.CurrentUserClubData.GetLastNumberOfPlayedFixtures(5);
      return ofPlayedFixtures.Count > 0 ? Game.instance.CurrentManagedClub.PerformanceManager.RecentMinutesPlayed(this.Id, ofPlayedFixtures[0].Date, false) / 5 : 0;
    }
  }

  public int GoalsThisSeason => this.CareerStats.GetCurrentSeasonStatsForClub(this.ClubId).Stats[0];

  public int[] RecentForm => this.CareerStats.RecentForm;

  public PlayerData(bool isLoad = false)
  {
    this.StartInDecline = false;
    this.PendingTransferExists = false;
    this.AttributesRankVotes = (byte) 0;
    this.AttributesRank = "";
    if (isLoad)
      return;
    this.HiddenAttributes = new PlayerHiddenAttributes();
    this.Concerns = new PlayerConcernsManager();
    this.Contract = new PlayerContract();
    this.CareerStats = new PlayerCareerStats();
  }

  public PlayerData(BinaryReader reader)
  {
    this.Id = reader.ReadInt32();
    this.Forename = "";
    this.Surname = "";
    this.CountryDataId = (CountryAssociationID) reader.ReadInt32();
    this.PhotoFileName = "";
    this.Position = reader.ReadInt32();
    this.PreferredPosition = reader.ReadInt32();
    this.StartRating = reader.ReadByte();
    this.DateOfBirth = DateTime.FromBinary(reader.ReadInt64());
    this.Foot = reader.ReadByte();
    this.Height = reader.ReadByte();
    this.Weight = reader.ReadByte();
    this.SupposedPotential = reader.ReadByte();
    this.StartInDecline = reader.ReadBoolean();
    this.Description = reader.ReadByte();
    this.WikiId = reader.ReadInt32();
    this.HairColour = reader.ReadByte();
    this.HairStyle = reader.ReadByte();
    this.SkinColour = reader.ReadByte();
    this.FacialHair = reader.ReadByte();
    this.LastTransferDate = DateTime.FromBinary(reader.ReadInt64());
    this.PendingTransferExists = false;
    this.AttributesRankVotes = (byte) 0;
    this.AttributesRank = "";
    if (this.Height >= (byte) 50)
    {
      int weight = (int) this.Weight;
    }
    this.CacheRating = this.StartRating;
    this.HiddenAttributes = new PlayerHiddenAttributes()
    {
      rawLoyalty = reader.ReadByte()
    };
    this.Concerns = new PlayerConcernsManager();
    this.Contract = new PlayerContract();
    this.CareerStats = new PlayerCareerStats();
    this.GeneratedPotential = this.SupposedPotential;
    this.SquadNo = reader.ReadByte();
  }

  public Club ClubData => Game.clubData(this.ClubId);

  public Club LoanParentClubData => Game.clubData(this.LoanParentClubId);

  public bool IsOwnedByManagedClub => this.IsOwnedBy(Game.instance.CurrentManagedClub.ClubID);

  public bool IsOwnedBy(short clubId)
  {
    return this.IsOnLoan ? (int) this.LoanParentClubId == (int) clubId : (int) this.ClubId == (int) clubId;
  }

  public string ClubName
  {
    get => this.ClubId != (short) -1 ? this.ClubData.Name : Translation.GetText("free-agent");
  }

  public BasicPosition BasicPosition => Helpers.GetPlayerBasicPosition(this.PreferredPosition);

  public void LoadNamePack(string forenameString, string surNameString, string urlString)
  {
    this.Forename = forenameString;
    this.Surname = surNameString;
    this.PhotoFileName = urlString;
  }

  public void AddAward(
    AwardType type,
    eCompetitionType compType = eCompetitionType.None,
    CompetitionID compId = CompetitionID.None,
    int AvgRating = 0)
  {
    Game.instance.sqLiteService.playerAwardTbl.AddSeasonAward(this.Id, type, compType, compId, (float) AvgRating, (short) 0, (short) 0);
  }

  public List<PlayerAwardContainer> GetCurrentSeasonAwards(string seasonId)
  {
    List<PlayerAwardContainer> currentSeasonAwards = Game.instance.sqLiteService.playerAwardTbl.GetCurrentSeasonAwards(this.Id, seasonId);
    PlayerAwardContainerListHelper.RemoveUnannouncedAwards(currentSeasonAwards);
    return currentSeasonAwards;
  }

  public void AddToShortList() => Game.instance.CurrentManagedClub.AddToShortlist(this.Id);

  public bool SetFirstTeam()
  {
    int currentUserClubId = (int) Game.GetCurrentUserClubID();
    bool flag = Game.CurrentUserClubData.CheckMaxFirstTeam();
    if (flag)
    {
      this.IsFirstTeam = true;
      ObjectivesController.Instance.UpdateObjectivesPostYouthPromotion(this);
    }
    Action<PlayerData, bool> movedToFirstTeam = PlayerData.OnPlayerMovedToFirstTeam;
    if (movedToFirstTeam != null)
      movedToFirstTeam(this, flag);
    return flag;
  }

  public void SetSquadStatus(ePlayerSquadStatus squadStatus)
  {
    this.SquadStatus = squadStatus;
    PlayerConcernsScheduler.Instance.ForceConcernCheckForClub(ConcernType.SquadStatus, this.ClubId);
  }

  public bool NotPlayedInLastMonth
  {
    get
    {
      DateTime sinceDate = Game.instance.CurrentDate.AddMonths(-1);
      return Game.instance.CurrentManagedClub.PerformanceManager.RecentMinutesPlayed(this.Id, sinceDate, false) == 0;
    }
  }

  public bool NotPlayedInLastXMatches(int numberOfMatches)
  {
    List<FixtureScheduleInfo> ofPlayedFixtures = Game.CurrentUserClubData.GetLastNumberOfPlayedFixtures(numberOfMatches);
    bool flag = true;
    if (ofPlayedFixtures.Count < numberOfMatches)
      return false;
    FixtureScheduleInfo fixtureScheduleInfo = ofPlayedFixtures.FirstOrDefault<FixtureScheduleInfo>();
    if (fixtureScheduleInfo != null)
    {
      DateTime date = fixtureScheduleInfo.Date;
      flag = Game.instance.CurrentManagedClub.PerformanceManager.RecentMinutesPlayed(this.Id, date, false) == 0;
    }
    return flag;
  }

  public bool NotPlayedSinceDate(DateTime dateTime)
  {
    return Game.instance.CurrentManagedClub.PerformanceManager.RecentMinutesPlayed(this.Id, dateTime, false) == 0;
  }

  internal eLeagueDataId LeagueDataId => Club.GetLeagueDataId(this.ClubId);

  public PlayerTeamCohesion TeamCohesion => this.StatusInfo.Cohesion;

  public bool HasConcern
  {
    get
    {
      foreach (IMoraleHandler allConcern in PlayerConcernsManager.GetAllConcerns(this))
      {
        if (allConcern is PlayerConcern playerConcern && playerConcern.IsConcerned)
          return true;
      }
      return false;
    }
  }

  public bool HasNonWageConcern
  {
    get
    {
      foreach (IMoraleHandler allConcern in PlayerConcernsManager.GetAllConcerns(this))
      {
        if (allConcern is PlayerConcern playerConcern && !(playerConcern is PlayerConcernContractWage) && playerConcern.IsConcerned)
          return true;
      }
      return false;
    }
  }

  public void ResetConcerns()
  {
    foreach (PlayerConcern playerConcern in PlayerConcernsManager.GetAllConcerns(this).OfType<PlayerConcern>().ToList<PlayerConcern>())
      playerConcern.Reset();
  }

  public bool HasGameTimeConcerns
  {
    get
    {
      return (int) this.ClubId == (int) Game.GetCurrentUserClubID() && this.StatusInfo.Concerns.PlayerGameTime.GetConcern() > (sbyte) 0;
    }
  }

  public byte GetDescription()
  {
    byte description = this.Description;
    if (description == (byte) 0)
    {
      int position = this.PreferredPosition;
      if (position == 0)
        position = this.Position;
      description = this.GetPlayerDescriptionFromPosition(position);
    }
    return description;
  }

  public byte GetPlayerDescriptionFromPosition(int position)
  {
    byte descriptionFromPosition = 0;
    if ((position & 1) != 0)
      descriptionFromPosition = (byte) 1;
    else if ((position & 14) != 0)
      descriptionFromPosition = (position & 4) != 0 && (position & 2) != 0 || (position & 8) != 0 ? (byte) 11 : ((position & 4) != 0 && (position & 16 /*0x10*/) != 0 || (position & 64 /*0x40*/) != 0 ? (byte) 11 : ((position & 4) == 0 ? ((position & 16 /*0x10*/) != 0 || (position & 64 /*0x40*/) != 0 ? (byte) 14 : ((position & 2) != 0 || (position & 8) != 0 ? (byte) 13 : (byte) 11)) : (byte) 10));
    else if ((position & 112 /*0x70*/) != 0)
      descriptionFromPosition = (position & 32 /*0x20*/) == 0 ? ((position & 16 /*0x10*/) != 0 || (position & 64 /*0x40*/) != 0 ? (byte) 14 : (byte) 20) : (byte) 20;
    else if ((position & 7168) != 0)
      descriptionFromPosition = (position & 2048 /*0x0800*/) == 0 || (position & 57344 /*0xE000*/) == 0 ? ((position & 2048 /*0x0800*/) == 0 ? ((position & 1024 /*0x0400*/) != 0 || (position & 4096 /*0x1000*/) != 0 ? (byte) 27 : (byte) 28) : (byte) 28) : (byte) 43;
    else if ((position & 896) != 0)
      descriptionFromPosition = (position & 256 /*0x0100*/) == 0 ? ((position & 128 /*0x80*/) != 0 || (position & 512 /*0x0200*/) != 0 ? (byte) 25 : (byte) 23) : (byte) 23;
    else if ((position & 57344 /*0xE000*/) != 0)
      descriptionFromPosition = (position & 8192 /*0x2000*/) == 0 || (position & 16384 /*0x4000*/) == 0 ? ((position & 8192 /*0x2000*/) != 0 || (position & 32768 /*0x8000*/) != 0 ? (byte) 42 : ((position & 16384 /*0x4000*/) == 0 ? (byte) 44 : (byte) 40)) : (byte) 44;
    return descriptionFromPosition;
  }

  public bool GetFirstTeam()
  {
    bool firstTeam = false;
    if ((int) this.ClubId != (int) Game.instance.CurrentManagedClubId)
      return Game.instance.g_ClubData[(int) this.ClubId].squad.IsTop25Player(this.Id);
    if (this.StatusInfo != null)
      firstTeam = this.IsFirstTeam;
    return firstTeam;
  }

  public static string GetStatusName(eType transferType)
  {
    string text;
    switch (transferType)
    {
      case eType.Respawn:
        text = Translation.GetText("youth-academy");
        break;
      case eType.FreeAgent:
        text = Translation.GetText("free-agent");
        break;
      default:
        // ISSUE: reference to a compiler-generated method
        \u003CPrivateImplementationDetails\u003E.ThrowSwitchExpressionException((object) transferType);
        break;
    }
    return text;
  }

  public string GetSurname(bool checkDuplicate = false)
  {
    if (this.Id == -1)
      return "Broken Player";
    if (this.Surname == null || this.Surname.Length == 0)
      return this.Id.ToString() ?? "";
    if (checkDuplicate)
    {
      PlayerSquad playerSquad = (PlayerSquad) null;
      if (UI.Mode == GameMode.Club && !this.IsFreeAgent)
        playerSquad = Game.clubData(this.ClubId).squad;
      else if (this.IsInInternationalSquad)
        playerSquad = Game.GetInternationalTeam(this.CountryDataId).Squad;
      if (playerSquad != null)
      {
        foreach (PlayerData player in (ReadOnlyList<PlayerData>) playerSquad.Players)
        {
          if (player.GetSurname() == this.Surname && player.Id != this.Id)
            return this.ShortName;
        }
      }
    }
    return this.Surname;
  }

  public CountryAssociationID AssociationID => Club.GetAssociationID(this.ClubId);

  public int FavouredPosition()
  {
    return this.PreferredPosition != 0 ? this.PreferredPosition : this.Position;
  }

  public bool IsGoalKeeper => this.Position == 1;

  public bool IsRespawn => this.RespawnDate != DateTime.MinValue;

  public bool IsOnLoan => this.LoanParentClubId != (short) -1;

  public bool IsLoanedFromClub(int clubId)
  {
    return this.IsOnLoan && (int) this.LoanParentClubId == clubId;
  }

  public bool IsLoanedToClub(int clubId) => this.IsOnLoan && (int) this.ClubId == clubId;

  public int YearsToRetirement => (int) this.RetirementAge - this.YearAge;

  public void Retire()
  {
    TransfersController.instance.PlayerRetired(this.Id);
    if (this.IsFreeAgent)
    {
      TransfersController.instance.FreeAgentManager.Remove(this.Id);
    }
    else
    {
      if ((int) this.ClubId == (int) Game.GetCurrentUserClubID())
        Game.instance.g_trainingManager.RemovePlayer(this.Id);
      this.ClubData.RetirePlayer(this);
      this.SquadNo = (byte) 0;
      this.ClubId = (short) -1;
    }
    InternationalController.Instance.RetirePlayer(this);
    this.RemoveFromShortList();
    this.CareerStats = (PlayerCareerStats) null;
    this.Concerns = (PlayerConcernsManager) null;
    this.Contract = (PlayerContract) null;
    this.HiddenAttributes = (PlayerHiddenAttributes) null;
    this.Status = ePlayerStatus.RETIRED;
    this.CountryData().PlayerRetired(this);
  }

  private void Respawn()
  {
    if (this.IsRespawned)
      return;
    PlayerData player = PlayerRespawnController.RespawnRetiredPlayer(this);
    if (PlayerRespawnController.PickClubForRespawn(player))
      return;
    TransfersController.instance.FreeAgentManager.Add(Game.playerData(player.Id));
  }

  public void RemoveFromShortList()
  {
    Game.instance.CurrentManagedClub.RemoveFromShortlist(this.Id);
  }

  public bool SetReserveTeam()
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    bool flag = false;
    if ((int) this.ClubId == (int) currentUserClubId && Game.instance.g_ClubData[(int) currentUserClubId].CheckMinFirstTeam())
    {
      this.IsFirstTeam = false;
      flag = true;
    }
    Action<bool> playerMovedToReserves = PlayerData.OnPlayerMovedToReserves;
    if (playerMovedToReserves != null)
      playerMovedToReserves(flag);
    return flag;
  }

  public bool IsInjured
  {
    get
    {
      bool isInjured = false;
      InjuredPlayer injuredPlayer;
      if (Game.instance.g_injuredPlayers.Injuries.TryGetValue(this.Id, out injuredPlayer))
      {
        DateTime end = injuredPlayer.End;
        if (injuredPlayer.Start <= Game.instance.CurrentDate && end > Game.instance.CurrentDate)
        {
          if ((int) Game.GetCurrentUserClubID() == (int) this.ClubId)
          {
            if (end > Game.instance.CurrentDate)
              isInjured = true;
          }
          else
            isInjured = true;
        }
      }
      return isInjured;
    }
  }

  public bool IsAbsentFromSquad
  {
    get
    {
      PlayerStatusInfo statusInfo = this.StatusInfo;
      if (statusInfo == null)
        return false;
      if (statusInfo.AbsentFromSquad && !Game.instance.eventSystemController.PlayerHasActiveAbsenceEvent(this.Id))
        statusInfo.AbsentFromSquad = false;
      return statusInfo.AbsentFromSquad;
    }
  }

  public bool IsOnInternationalDuty
  {
    get
    {
      InternationalTeam internationalTeam;
      return Game.TryGetInternationalTeam(this.CountryDataId, out internationalTeam) && internationalTeam.IsOnInternationalDuty && internationalTeam.Squad.Players.Contains(this);
    }
  }

  public TimeSpan TimeSinceLastEvent
  {
    get
    {
      return this.StatusInfo != null ? Game.instance.CurrentDate - this.StatusInfo.LastEventDate : TimeSpan.MinValue;
    }
  }

  public bool NameContains(string searchString)
  {
    if (!this.IsRetired)
    {
      string lower1 = Helpers.RemoveDiacritics(this.Forename).ToLower();
      string lower2 = Helpers.RemoveDiacritics(this.Surname).ToLower();
      if (lower1.Contains(searchString) || lower2.Contains(searchString) || (lower1 + lower2).Contains(searchString))
        return true;
    }
    return false;
  }

  public bool IsSuitableForLoan
  {
    get
    {
      return !this.IsOnLoan && (int) this.SupposedPotential - (int) this.CacheRating >= 5 && !this.InDecline && (Game.instance.CurrentDate - this.LastTransferDate).TotalSeconds >= 15768000.0 && (int) this.RetirementAge - this.Age >= 2 && !this.IsInjured;
    }
  }

  public bool IsSuspended(
    CountryAssociationID assocID,
    eCompetitionType competitionType,
    CompetitionID competitionID)
  {
    bool flag = false;
    if (competitionType != eCompetitionType.None && competitionID != CompetitionID.None)
    {
      switch (competitionType)
      {
        case eCompetitionType.InternationalFriendly:
        case eCompetitionType.Friendly:
          break;
        case eCompetitionType.International:
          if (Game.instance.g_competitions[competitionID].Suspensions.IsPlayerSuspended(this.Id))
          {
            flag = true;
            break;
          }
          break;
        case eCompetitionType.Continental:
          Competition gCompetition = Game.instance.g_competitions[competitionID];
          if (gCompetition.MatchBan.ContainsKey(this.Id) && gCompetition.MatchBan[this.Id] > 0 && !this.IsFreeAgent)
          {
            flag = true;
            break;
          }
          break;
        default:
          if (assocID != CountryAssociationID.NoAssociation && Game.instance.g_association.ContainsKey(assocID))
          {
            Dictionary<int, int> matchBan = Game.instance.g_association[assocID].MatchBan;
            if (matchBan.ContainsKey(this.Id) && matchBan[this.Id] > 0 && !this.IsFreeAgent)
            {
              flag = true;
              break;
            }
            break;
          }
          break;
      }
    }
    return flag;
  }

  public bool IsInInternationalSquad
  {
    get
    {
      InternationalTeam internationalTeam;
      return Game.TryGetInternationalTeam(this.CountryDataId, out internationalTeam) && internationalTeam.Squad.Players.Contains(this);
    }
  }

  public bool IsSuspendedInternational(
    eCompetitionType competitionType,
    CompetitionID competitionID)
  {
    return this.IsSuspended(CountryAssociationID.NoAssociation, competitionType, competitionID);
  }

  public int SuspendedNumGames(
    CountryAssociationID assocID,
    eCompetitionType competitionType,
    CompetitionID competitionID)
  {
    int num = -1;
    if (!this.IsFreeAgent)
    {
      if (competitionType == eCompetitionType.Continental)
      {
        if (Game.instance.g_competitions[competitionID] != null && Game.instance.g_competitions[competitionID].MatchBan.ContainsKey(this.Id) && Game.instance.g_competitions[competitionID].MatchBan[this.Id] > 0)
          num = Game.instance.g_competitions[competitionID].MatchBan[this.Id];
      }
      else
      {
        Association association;
        if (Game.instance.g_association.TryGetValue(assocID, out association))
        {
          Dictionary<int, int> matchBan = association.MatchBan;
          if (matchBan.ContainsKey(this.Id) && matchBan[this.Id] > 0)
            num = matchBan[this.Id];
        }
      }
    }
    return num;
  }

  public float GetAttributeIncrease(int att, float attVal)
  {
    byte description = this.GetDescription();
    return Attribs.attributesByDescription[(int) description].Length > att ? attVal * (float) Attribs.attributesByDescription[(int) description][att] : attVal;
  }

  public double SeasonGameTimePercentage()
  {
    if (!this.HasClub)
      return 70.0;
    ePlayerSquadStatus squadStatus = this.SquadStatus;
    int num;
    switch (squadStatus)
    {
      case ePlayerSquadStatus.None:
        num = 70;
        break;
      case ePlayerSquadStatus.KeyPlayer:
        num = 70;
        break;
      case ePlayerSquadStatus.FirstTeam:
        num = 70;
        break;
      case ePlayerSquadStatus.Rotation:
        num = 70;
        break;
      case ePlayerSquadStatus.Backup:
        num = 70;
        break;
      case ePlayerSquadStatus.HotProspect:
        num = 70;
        break;
      case ePlayerSquadStatus.Youngster:
        num = 70;
        break;
      case ePlayerSquadStatus.NotNeeded:
        num = 70;
        break;
      default:
        // ISSUE: reference to a compiler-generated method
        \u003CPrivateImplementationDetails\u003E.ThrowSwitchExpressionException((object) squadStatus);
        break;
    }
    return (double) num;
  }

  public double SeasonForm
  {
    get
    {
      return this.HasClub && Game.clubData(this.ClubId).NumberOfLeagueGamesPlayed > (short) 0 ? (double) this.CareerStats.AveragePerformanceCurrentSeason() : 7.0;
    }
  }

  public void NotAvailableForMatch(
    CountryAssociationID assocID,
    eCompetitionType competitionType,
    CompetitionID competitionID)
  {
    if (competitionType == eCompetitionType.None || competitionID == CompetitionID.None || competitionType == eCompetitionType.Friendly || assocID == CountryAssociationID.NoAssociation)
      return;
    this.CareerStats.IncStat(this.ClubId, new CompetitionStatsInfo()
    {
      Id = competitionID,
      Type = competitionType
    }, StatType.NotAvail);
  }

  public void ReturnFromLoan(short clubId, bool assignSquadNumber = false)
  {
    this.ClubId = clubId;
    this.LastTransferDate = DateTime.MinValue;
    this.LoanParentClubId = (short) -1;
    this.SquadStatus = ePlayerSquadStatus.None;
    if (!assignSquadNumber)
      return;
    this.SquadNo = (byte) 0;
    if ((int) clubId == (int) Game.instance.CurrentManagedClubId)
      return;
    this.SquadNo = this.SetSquadNo();
  }

  public bool IsRetiring
  {
    get
    {
      bool isRetiring = false;
      PlayerStatusInfo statusInfo = this.StatusInfo;
      if (statusInfo != null)
        isRetiring = statusInfo.RetirementWarned;
      else if (this.YearsToRetirement <= 1)
      {
        isRetiring = true;
        if (!this.IsFreeAgent)
          this.ClubData.RemovePlayerFromClubTransferList(this.Id);
      }
      return isRetiring;
    }
  }

  public bool IsOnShortList
  {
    get => Game.instance.CurrentManagedClub.PlayerShortlist.ContainsKey(this.Id);
  }

  public bool IsFreeAgent => this.ClubId == (short) -1;

  public bool IsRetired => this.Status == ePlayerStatus.RETIRED;

  public bool IsOnLoanList => TransfersController.instance.LoanManager.IsPlayerOnLoanList(this);

  public int OptionToBuyFee
  {
    get
    {
      LoanReturn playersLoanEnd = TransfersController.instance.LoanManager.ReturnManager.GetPlayersLoanEnd(this.Id);
      return playersLoanEnd == null ? 0 : playersLoanEnd.Amount;
    }
  }

  public PlayerStatusInfo StatusInfo
  {
    get
    {
      ManagedClub currentUserClub = Game.CurrentUserClub;
      int clubId = (int) currentUserClub.ClubID;
      PlayerStatusInfo statusInfo = (PlayerStatusInfo) null;
      if ((int) this.ClubId == clubId)
      {
        if (!currentUserClub.PlayerStatus.ContainsKey(this.Id))
        {
          DebugSM.LogError("Player::GetStatus() - PlayerStatus was not found for playerid " + this.Id.ToString());
          PlayerStatusInfo.Init(currentUserClub.PlayerStatus, this, (byte) 0, true);
        }
        statusInfo = currentUserClub.PlayerStatus[this.Id];
      }
      else
      {
        PlayerStatusInfo playerStatusInfo;
        if (currentUserClub.PlayerStatus.TryGetValue(this.Id, out playerStatusInfo))
          statusInfo = playerStatusInfo;
      }
      return statusInfo;
    }
  }

  public byte SetSquadNo(List<byte> availableNo = null)
  {
    if (this.IsFreeAgent)
      return 0;
    Club club = Game.instance.g_ClubData[(int) this.ClubId];
    bool flag = false;
    if (availableNo == null)
    {
      availableNo = club.AvailableSquadNo;
      flag = true;
    }
    PlayerPosition playerPosition = (PlayerPosition) this.FavouredPosition();
    byte squadNo1 = 0;
    int num1 = club.squad.RankInSquad(this);
    if (num1 < 15)
    {
      try
      {
        byte num2;
        switch (playerPosition)
        {
          case PlayerPosition.GK:
            num2 = (byte) 1;
            break;
          case PlayerPosition.DL:
            num2 = (byte) 3;
            break;
          case PlayerPosition.DC:
            num2 = (byte) 4;
            break;
          case PlayerPosition.DR:
            num2 = (byte) 2;
            break;
          case PlayerPosition.DML:
            num2 = (byte) 3;
            break;
          case PlayerPosition.DMC:
            num2 = (byte) 6;
            break;
          case PlayerPosition.DMR:
            num2 = (byte) 2;
            break;
          case PlayerPosition.ML:
            num2 = (byte) 11;
            break;
          case PlayerPosition.MC:
            num2 = (byte) 6;
            break;
          case PlayerPosition.MR:
            num2 = (byte) 7;
            break;
          case PlayerPosition.AML:
            num2 = (byte) 11;
            break;
          case PlayerPosition.AMC:
            num2 = (byte) 8;
            break;
          case PlayerPosition.AMR:
            num2 = (byte) 7;
            break;
          case PlayerPosition.FC:
            num2 = (byte) 9;
            break;
          default:
            num2 = (byte) 0;
            break;
        }
        squadNo1 = num2;
      }
      catch (Exception ex)
      {
        System.Console.WriteLine($"{ex?.ToString()} {playerPosition.ToString()}");
        throw;
      }
      if (availableNo.Contains(squadNo1))
      {
        if (flag)
          club.SetSquadNoAvailability(squadNo1, false);
        return squadNo1;
      }
      byte num3;
      switch (playerPosition)
      {
        case PlayerPosition.DC:
          num3 = (byte) 5;
          break;
        case PlayerPosition.MC:
          num3 = (byte) 8;
          break;
        case PlayerPosition.AMC:
          num3 = (byte) 10;
          break;
        default:
          num3 = (byte) 0;
          break;
      }
      byte squadNo2 = num3;
      if (availableNo.Contains(squadNo2))
      {
        if (flag)
          club.SetSquadNoAvailability(squadNo2, false);
        return squadNo2;
      }
      int position = this.Position;
      if (((2 & position) != 0 || (16 /*0x10*/ & position) != 0) && availableNo.Contains((byte) 2))
      {
        byte squadNo3 = 2;
        if (flag)
          club.SetSquadNoAvailability(squadNo3, false);
        return squadNo3;
      }
      if (((8 & position) != 0 || (64 /*0x40*/ & position) != 0) && availableNo.Contains((byte) 3))
      {
        byte squadNo4 = 3;
        if (flag)
          club.SetSquadNoAvailability(squadNo4, false);
        return squadNo4;
      }
      if ((4 & position) != 0)
      {
        if (availableNo.Contains((byte) 4))
        {
          byte squadNo5 = 4;
          if (flag)
            club.SetSquadNoAvailability(squadNo5, false);
          return squadNo5;
        }
        if (availableNo.Contains((byte) 5))
        {
          byte squadNo6 = 5;
          if (flag)
            club.SetSquadNoAvailability(squadNo6, false);
          return squadNo6;
        }
      }
      if (((32 /*0x20*/ & position) != 0 || (256 /*0x0100*/ & position) != 0) && availableNo.Contains((byte) 6))
      {
        byte squadNo7 = 6;
        if (flag)
          club.SetSquadNoAvailability(squadNo7, false);
        return squadNo7;
      }
      if (((4096 /*0x1000*/ & position) != 0 || (512 /*0x0200*/ & position) != 0) && availableNo.Contains((byte) 7))
      {
        byte squadNo8 = 7;
        if (flag)
          club.SetSquadNoAvailability(squadNo8, false);
        return squadNo8;
      }
      if (((256 /*0x0100*/ & position) != 0 || (2048 /*0x0800*/ & position) != 0) && availableNo.Contains((byte) 8))
      {
        byte squadNo9 = 8;
        if (flag)
          club.SetSquadNoAvailability(squadNo9, false);
        return squadNo9;
      }
      if ((16384 /*0x4000*/ & position) != 0 && availableNo.Contains((byte) 9))
      {
        byte squadNo10 = 9;
        if (flag)
          club.SetSquadNoAvailability(squadNo10, false);
        return squadNo10;
      }
      if ((2048 /*0x0800*/ & position) != 0 && availableNo.Contains((byte) 10))
      {
        byte squadNo11 = 10;
        if (flag)
          club.SetSquadNoAvailability(squadNo11, false);
        return squadNo11;
      }
      if (((1024 /*0x0400*/ & position) != 0 || (128 /*0x80*/ & position) != 0) && availableNo.Contains((byte) 11))
      {
        byte squadNo12 = 11;
        if (flag)
          club.SetSquadNoAvailability(squadNo12, false);
        return squadNo12;
      }
      availableNo.Sort();
      for (int index = 0; index < availableNo.Count; ++index)
      {
        byte num4 = availableNo[index];
        if (num4 > (byte) 11 & num4 != (byte) 13)
        {
          byte squadNo13 = num4;
          if (flag)
            club.SetSquadNoAvailability(squadNo13, false);
          return squadNo13;
        }
      }
    }
    else
    {
      byte num5 = num1 >= 30 ? (byte) 29 : (byte) 11;
      availableNo.Sort();
      for (int index = 0; index < availableNo.Count; ++index)
      {
        byte num6 = availableNo[index];
        if (num6 == (byte) 13 && playerPosition == PlayerPosition.GK)
        {
          byte squadNo14 = num6;
          if (flag)
            club.SetSquadNoAvailability(squadNo14, false);
          return squadNo14;
        }
        if ((int) num6 > (int) num5 && num6 != (byte) 13)
        {
          byte squadNo15 = num6;
          if (flag)
            club.SetSquadNoAvailability(squadNo15, false);
          return squadNo15;
        }
      }
    }
    return squadNo1;
  }

  public void RemoveInvalidPlayersFromClubLineup()
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    int index = Array.IndexOf<int>(currentManagedClub.currentTactics.lineUp, this.Id);
    if (index == -1)
      return;
    currentManagedClub.currentTactics.lineUp[index] = 0;
    MessageManager.TransferCausedLineupChange(this.Id);
    bool isGoalKeeper1 = this.IsGoalKeeper;
    bool flag = false;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      bool isGoalKeeper2 = player.IsGoalKeeper;
      if (isGoalKeeper1 == isGoalKeeper2 && player.Id != this.Id && !((IEnumerable<int>) currentManagedClub.currentTactics.lineUp).Contains<int>(player.Id))
      {
        currentManagedClub.currentTactics.lineUp[index] = player.Id;
        flag = true;
      }
    }
    if (flag)
      return;
    Game.instance.g_tm[0].teamID = currentManagedClub.ClubID;
    Game.instance.g_tm[0].aim = 1;
    Game.instance.g_tm[0].PickClubTeam(currentManagedClub.Club, (int) currentManagedClub.currentTactics.inst.formationid);
    Team.PickClubTactics(Game.instance.g_tm[0], 0, false, 0);
  }

  internal PlayerPosition PositionMask
  {
    get
    {
      if ((this.Position & 1) != 0)
        return PlayerPosition.GK;
      if ((this.Position & 126) != 0)
        return PlayerPosition.AnyDef;
      return (this.Position & 8176) != 0 ? PlayerPosition.AnyMid : PlayerPosition.AnyFwd;
    }
  }

  internal List<CareerItemRec> SeasonCareerHistory(int seasonId)
  {
    return Game.instance.sqLiteService.careerTbl.SeasonCareersForPlayerId(this.Id, seasonId).ToList<CareerItemRec>();
  }

  internal List<CareerItemRec> CareerHistory()
  {
    return Game.instance.sqLiteService.careerTbl.CareersForPlayerId(this.Id).ToList<CareerItemRec>();
  }

  public float ValueForShop => (float) this.Value;

  public int Value
  {
    get
    {
      byte x = (byte) Math.Min(this.Age, 36);
      byte ratingQuick = this.RatingQuick;
      double num1 = !this.InDecline ? Math.Pow((double) ((int) ratingQuick - 55), 8.0) * 50.0 * ((Math.Pow(37.0, 2.0) - Math.Pow((double) x, 2.0)) / 18.0) / 150000000.0 * 0.8 + Math.Pow((double) ((int) Math.Max(this.SupposedPotential, ratingQuick) - 57), 8.0) * 50.0 * ((Math.Pow(37.0, 2.0) - Math.Pow((double) x, 2.0)) / 18.0 / 150000000.0) * 0.2 : Math.Pow((double) ((int) ratingQuick - 55), 8.0) * 50.0 * ((Math.Pow(37.0, 2.0) - Math.Pow((double) x, 2.0)) / 18.0) / 150000000.0;
      double num2 = this.SeasonGameTimePercentage();
      double num3 = (0.85 + (Math.Pow(num2 / 200.0, 2.0) - 1.0)) * num1;
      double num4 = Math.Pow(this.SeasonForm / 10.0, 2.0) * (0.2 * num1) * num2 / 100.0 - num1 * 0.1;
      return (int) Math.Max((num1 + num3 + num4) * ((double) this.Morale * 0.019999999552965164 + 0.800000011920929), 1000.0);
    }
  }

  public byte Fitness
  {
    get
    {
      if ((int) this.ClubId != (int) Game.GetCurrentUserClubID())
        return this.CalcFitness();
      PlayerStatusInfo statusInfo = this.StatusInfo;
      return statusInfo != null ? statusInfo.Fitness : (byte) 0;
    }
  }

  public bool IsNotMatchFit
  {
    get => this.Position != 1 && this.Fitness <= (byte) 90 && this.NotPlayedInLastMonth;
  }

  public void ProcessDailyFitnessIncrease()
  {
    int num = this.Age >= 32 /*0x20*/ ? 3 : 5;
    this.StatusInfo.Fitness = this.GetFitnessAfterTraining(Math.Min((int) ValueModifierController.ApplyModifier(ModifierType.Conditioning, (double) (Game.instance.Random.GetRand() % num + GlobalCachedRemoteConfig.FitnessMinDailyRecovery)), 10));
  }

  public void ProcessTrainingFitnessIncrease(int trainingIncrease)
  {
    trainingIncrease = Math.Min(trainingIncrease, 10);
    this.StatusInfo.Fitness = this.GetFitnessAfterTraining(trainingIncrease);
  }

  public byte GetProjectedFitnessIncrease()
  {
    return this.GetFitnessAfterTraining((int) Math.Min((byte) Game.instance.g_trainingManager.GetFitnessIncrease(), (byte) 10));
  }

  public byte GetFitnessAfterTraining(int change)
  {
    int fitnessAfterTraining = 0;
    PlayerStatusInfo statusInfo = this.StatusInfo;
    if (statusInfo != null)
    {
      int val2;
      if ((this.IsGoalKeeper ? 1 : (!this.NotPlayedInLastMonth ? 1 : 0)) != 0)
        val2 = (int) statusInfo.Fitness + change;
      else if (statusInfo.Fitness > (byte) 90)
      {
        val2 = Math.Max((int) statusInfo.Fitness - change, 90);
      }
      else
      {
        UnlockedManagerTraitData trait;
        if (ManagerTraitsController.Instance.TryGetTrait(TraitId.ProfessionalConditioning, out trait))
          change = (int) Math.Round((double) Helpers.ApplyPercentageModifier((float) change, trait.CurrentLevelData.AffectAmount));
        val2 = Math.Min((int) statusInfo.Fitness + change, 90);
      }
      fitnessAfterTraining = Math.Min(100, val2);
    }
    return (byte) fitnessAfterTraining;
  }

  public void ApplyFitnessBoost(int amount, PlayerStatusInfo status = null)
  {
    if (status == null)
      status = this.StatusInfo;
    if (status != null)
    {
      int num = (int) status.Fitness + amount;
      status.Fitness = (byte) MathSM.Clamp<int>(num, 0, 100);
    }
    Action<int> onPlayerBoosted = PlayerData.OnPlayerBoosted;
    if (onPlayerBoosted == null)
      return;
    onPlayerBoosted(this.Id);
  }

  public void SetFitness(int newFitness)
  {
    PlayerStatusInfo statusInfo = this.StatusInfo;
    if (statusInfo == null)
      return;
    statusInfo.Fitness = (byte) MathSM.Clamp<int>(newFitness, 0, 100);
  }

  public void ReduceFitnessForInjury(int injuryLength)
  {
    PlayerStatusInfo statusInfo = this.StatusInfo;
    if (statusInfo == null || statusInfo.Fitness <= (byte) 50)
      return;
    int num = (int) statusInfo.Fitness - (11 + injuryLength);
    if (num < 40)
      num = 40 + Game.instance.Random.GetRand() % 10;
    statusInfo.Fitness = (byte) num;
  }

  public byte CalcFitness()
  {
    int num1 = Game.instance.Seed + this.Id + Game.instance.CurrentDate.GetEpochSeconds();
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed(num1 % 32768 /*0x8000*/);
    int num2 = (int) (byte) (90 + Game.instance.Random.GetRand() % 11);
    Game.instance.Random.SetSeed(seed);
    return (byte) num2;
  }

  public PlayerHiddenAttributes HiddenAttributes { get; set; }

  public byte AmbitionValue => this.HiddenAttributes.AmbitionValue;

  public byte HandlingPressureValue => this.HiddenAttributes.HandlingPressureValue;

  public byte LoyaltyValue => this.HiddenAttributes.GetLoyaltyValue(this);

  public AttributeDiscreteValue Ambition => this.HiddenAttributes.GetAmbition();

  public AttributeDiscreteValue Loyalty => this.HiddenAttributes.GetLoyalty(this);

  public AttributeDiscreteValue HandlingPressure => this.HiddenAttributes.GetHandlingPressure();

  public RGYBCompatibility Compatibility
  {
    get => RGYBCodeHelpers.GetPlayerCompatibilityWithCurrentClub(this);
  }

  public bool WasInjured(DateTime date)
  {
    InjuredPlayers gInjuredPlayers = Game.instance.g_injuredPlayers;
    InjuredPlayer injuredPlayer1;
    if (gInjuredPlayers.Injuries.TryGetValue(this.Id, out injuredPlayer1) && date >= injuredPlayer1.Start && date <= injuredPlayer1.End)
      return true;
    if (gInjuredPlayers.InjuriesThisSeason.ContainsKey(this.Id))
    {
      foreach (InjuredPlayer injuredPlayer2 in gInjuredPlayers.InjuriesThisSeason[this.Id])
      {
        if (date >= injuredPlayer2.Start && date <= injuredPlayer2.End)
          return true;
      }
    }
    return false;
  }

  public string InjuryName
  {
    get
    {
      string injuryName = "UNKNOWN";
      InjuredPlayer injuredPlayer;
      if (Game.instance.g_injuredPlayers.Injuries.TryGetValue(this.Id, out injuredPlayer))
      {
        DateTime start = injuredPlayer.Start;
        DateTime end = injuredPlayer.End;
        int type = injuredPlayer.Type;
        DateTime currentDate = Game.instance.CurrentDate;
        if (start <= currentDate && end > Game.instance.CurrentDate)
          injuryName = Translation.GetText(InjuriesData.g_newInjuries[type][0]);
      }
      return injuryName;
    }
  }

  public DateTime InjuryReturnDate
  {
    get
    {
      DateTime injuryReturnDate = DateTime.MinValue;
      InjuredPlayer injuredPlayer;
      if (Game.instance.g_injuredPlayers.Injuries.TryGetValue(this.Id, out injuredPlayer) && injuredPlayer.Start <= Game.instance.CurrentDate && injuredPlayer.End > Game.instance.CurrentDate)
        injuryReturnDate = injuredPlayer.End;
      return injuryReturnDate;
    }
  }

  public double InjuryDaysLeft => (this.InjuryReturnDate - Game.instance.CurrentDate).TotalDays;

  public bool IsDaysInjuredGreaterThan(int injuryDays = 0)
  {
    return this.IsInjured && this.InjuryDaysLeft > (double) injuryDays;
  }

  public double HealCost => Math.Ceiling(this.InjuryDaysLeft / 7.0) * 25.0;

  public byte Morale
  {
    get
    {
      if (this.IsFreeAgent || !Game.instance.ChosenCountries.Contains(Game.clubData(this.ClubId).AssociationId))
        return this.CalcMorale();
      int val1 = this.CalcMoraleFromConcerns();
      if ((int) this.ClubId == (int) Game.GetCurrentUserClubID())
      {
        int moraleBoost = (int) Game.playerData(this.Id).StatusInfo.moraleBoost;
        int val2 = val1 + moraleBoost;
        val1 = Math.Min(10, Math.Max(moraleBoost, val2));
        UnlockedManagerTraitData trait;
        if (ManagerTraitsController.Instance.TryGetTrait(TraitId.ManManager, out trait))
          val1 = Math.Max(val1, (int) trait.CurrentLevelData.AffectAmount);
      }
      return (byte) val1;
    }
  }

  public byte CalcMorale()
  {
    int seed1 = Game.instance.Seed + this.Id;
    int seed2 = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed(seed1);
    int num = (int) (byte) (7 + Game.instance.Random.GetRand() % 4);
    Game.instance.Random.SetSeed(seed2);
    return (byte) num;
  }

  public int CalcMoraleFromConcerns()
  {
    int num = 5 + this.Concerns.CalculateMoraleEffect(this);
    if (Game.instance.CurrentManagedClub.PlayerStatus.ContainsKey(this.Id))
      num += this.ConcernsManagedClub.CalculateMoraleEffect(this);
    return MathSM.Clamp<int>(num, 1, 10);
  }

  public void ApplyMoraleBoost(int amount = 1, PlayerStatusInfo playerStatus = null)
  {
    if (playerStatus == null)
      playerStatus = Game.playerData(this.Id).StatusInfo;
    playerStatus.moraleBoost += (byte) amount;
    playerStatus.moraleBoostDate = Game.instance.CurrentDate;
    Action<int> onPlayerBoosted = PlayerData.OnPlayerBoosted;
    if (onPlayerBoosted == null)
      return;
    onPlayerBoosted(this.Id);
  }

  public float GetAveragePerformance(DateTime fromDate)
  {
    PlayerPerformanceManager performanceManager = Game.instance.CurrentManagedClub.PerformanceManager;
    return performanceManager.RecentMinutesPlayed(this.Id, fromDate, true) >= 180 ? performanceManager.RecentAveragePerformance(this.Id, fromDate, true) : 0.0f;
  }

  public float GetPerformanceExpectation()
  {
    if (this.Ambition == AttributeDiscreteValue.High || this.HandlingPressure == AttributeDiscreteValue.Low)
      return 6.5f;
    return this.Ambition == AttributeDiscreteValue.Medium || this.HandlingPressure == AttributeDiscreteValue.Medium ? 6.25f : 6f;
  }

  public bool CanPlayPosition(PlayerPosition position)
  {
    return ((PlayerPosition) this.Position & position) > PlayerPosition.None;
  }

  public byte Rating => this.GetRating();

  public byte RatingQuick => Math.Max((byte) 60, this.CacheRating);

  public byte CacheRating { get; set; }

  public byte GetRating(DateTime theDate) => (byte) this.GetRatingPrecise(theDate);

  public byte GetRating() => (byte) this.GetRatingPrecise(DateTime.MinValue);

  public double GetRatingPrecise(DateTime theDate, bool getTrainingIncrease = false)
  {
    return PlayerData.ratingCalculator.CalcRating(this, theDate, getTrainingIncrease);
  }

  public int DisplayRating => (int) this.DisplayRatingPrecise;

  public double DisplayRatingPrecise
  {
    get => this.MapRatingToDisplayRating(this.GetRatingPrecise(DateTime.MinValue));
  }

  public int DisplayStartRating => (int) this.MapRatingToDisplayRating((double) this.StartRating);

  public double MapRatingToDisplayRating(double wikiRating)
  {
    return PlayerData.MapRatingToDisplayRating(wikiRating, (int) this.GetDescription());
  }

  public static double MapRatingToDisplayRating(double wikiRating, int playerRole)
  {
    double num = (wikiRating - 60.0) / 39.0 * 63.0 + 36.0;
    if (playerRole == 1 || playerRole == 10 || playerRole == 11 || playerRole == 13 || playerRole == 20)
      --num;
    return MathSM.Clamp<double>(num, 35.0, 99.0);
  }

  public double DisplayRatingAfterTraining
  {
    get
    {
      return Math.Min(this.MapRatingToDisplayRating(this.GetRatingPrecise(Game.instance.CurrentDate, true)), 99.0);
    }
  }

  public bool WillLevelUpNextTraining
  {
    get
    {
      return !this.InDecline && this.DisplayRatingPrecise.FloorToDecimalPoint(0) != this.DisplayRatingAfterTraining.FloorToDecimalPoint(0);
    }
  }

  public bool HasPlayerRatingIncreasedRecently
  {
    get
    {
      return Game.instance.g_trainingManager.ImprovedPlayers.ContainsKey(this.Id) && Game.instance.g_trainingManager.ImprovedPlayers[this.Id] > Game.instance.CurrentDate.AddMonths(-1);
    }
  }

  public bool WillTalkToClub(short clubId) => this.RatingForClub(clubId) >= 45;

  public int RatingForClub(short biddingClubID, eType ratingType = eType.Transfer)
  {
    int currentManagedClubId = (int) Game.instance.CurrentManagedClubId;
    bool flag1 = (int) biddingClubID == currentManagedClubId;
    int ratingQuick = (int) this.RatingQuick;
    byte averageRating1 = Game.clubData(biddingClubID).AverageRating;
    short clubId = this.IsOnLoan ? this.ClubIDLoanParent : this.ClubId;
    if (this.IsFreeAgent)
    {
      int originalValue = ratingQuick - 5;
      UnlockedManagerTraitData trait;
      if (flag1 && ratingType == eType.Transfer && ManagerTraitsController.Instance.TryGetTrait(TraitId.EyeForADeal, out trait))
        originalValue = (int) Helpers.ApplyPercentageModifier((float) originalValue, -trait.CurrentLevelData.AffectAmount);
      return (int) averageRating1 > originalValue ? 45 : 0;
    }
    Club club = Game.clubData(clubId);
    byte averageRating2 = club.AverageRating;
    int transferTier1 = (int) Game.instance.g_ClubData[(int) biddingClubID].transferTier;
    int transferTier2 = (int) club.transferTier;
    if (transferTier1 <= transferTier2 || (int) averageRating1 >= (int) averageRating2)
      return 45;
    ePlayerSquadStatus squadStatus = this.SquadStatus;
    if (transferTier1 <= transferTier2 + 1 && (PlayerSquadStatus.Compare(ePlayerSquadStatus.FirstTeam, squadStatus) >= 0 || this.Age >= 30))
      return 45;
    int maximumSkill = TransfersController.instance.TransferTierList.Tier(transferTier1).MaximumSkill;
    if (flag1)
    {
      UnlockedManagerTraitData trait;
      if (ratingType == eType.Transfer && ManagerTraitsController.Instance.TryGetTrait(TraitId.WorldClassReputation, out trait))
        maximumSkill += (int) trait.CurrentLevelData.AffectAmount;
      if (ratingType == eType.Loan && ManagerTraitsController.Instance.TryGetTrait(TraitId.SteppingStone, out trait))
        maximumSkill += (int) trait.CurrentLevelData.AffectAmount;
    }
    if (ratingQuick <= maximumSkill)
      return 45;
    ePlayerWantsTransferReason transferWantedReason = this.TransferWantedReason;
    if ((int) averageRating1 > (int) averageRating2 - 3 && (transferWantedReason == ePlayerWantsTransferReason.MoreGameTime || transferWantedReason == ePlayerWantsTransferReason.MoreOpportunities || transferWantedReason == ePlayerWantsTransferReason.BetterContract || transferWantedReason == ePlayerWantsTransferReason.ManagerFallOut))
      return 45;
    bool flag2 = !this.ReachedPotential && (int) this.SupposedPotential >= (int) averageRating2 - 1 && this.Age <= 23;
    if ((int) averageRating1 >= (int) averageRating2 - 6 && PlayerSquadStatus.Compare(ePlayerSquadStatus.Rotation, squadStatus) >= 0 && !flag2 || (int) averageRating1 >= (int) averageRating2 - 9 && PlayerSquadStatus.Compare(ePlayerSquadStatus.Backup, squadStatus) >= 0 && !flag2 || (int) clubId == currentManagedClubId && ratingQuick <= (int) averageRating1)
      return 45;
    return (int) averageRating1 > (int) averageRating2 - 5 ? 40 : 0;
  }

  public ePlayerPosition PrimaryRole
  {
    get
    {
      ePlayerPosition primaryRole = ePlayerPosition.Midfielder;
      switch ((PlayerPosition) this.PreferredPosition)
      {
        case PlayerPosition.GK:
          primaryRole = ePlayerPosition.Goalkeeper;
          break;
        case PlayerPosition.DL:
        case PlayerPosition.DC:
        case PlayerPosition.DLC:
        case PlayerPosition.DR:
        case PlayerPosition.DRC:
        case PlayerPosition.Def:
        case PlayerPosition.DML:
        case PlayerPosition.DMC:
        case PlayerPosition.DMR:
        case PlayerPosition.DM:
        case PlayerPosition.AnyDef:
          primaryRole = ePlayerPosition.Defender;
          break;
        case PlayerPosition.ML:
        case PlayerPosition.MC:
        case PlayerPosition.MR:
        case PlayerPosition.Mid:
        case PlayerPosition.AML:
        case PlayerPosition.AMC:
        case PlayerPosition.AMR:
        case PlayerPosition.AM:
        case PlayerPosition.AnyMid:
          primaryRole = ePlayerPosition.Midfielder;
          break;
        case PlayerPosition.FL:
        case PlayerPosition.FC:
        case PlayerPosition.FR:
        case PlayerPosition.AnyFwd:
          primaryRole = ePlayerPosition.Attacker;
          break;
      }
      return primaryRole;
    }
  }

  public DateTime PotentialDate
  {
    get
    {
      DateTime theDate = !(this.RespawnDate != DateTime.MinValue) ? Game.instance.StartDate : this.RespawnDate;
      byte num1 = this.AgeAtDate(theDate);
      int num2 = (int) this.PotentialAge;
      if ((int) num1 >= num2 && (int) this.StartRating < (int) this.SupposedPotential)
        num2 = Math.Min(40, (int) num1 + 1);
      return new DateTime(theDate.Year + (num2 - (int) num1), theDate.Month, Math.Min(theDate.Day, 28));
    }
  }

  public int GetDeclineAge()
  {
    if (this.cacheDeclineAge != 0)
      return this.cacheDeclineAge;
    int seed1 = Game.instance.Random.GetSeed();
    int seed2 = Game.instance.Seed + this.Id;
    int potentialAge = (int) this.PotentialAge;
    Game.instance.Random.SetSeed(seed2);
    byte startAge = this.AgeAtDate(!(this.RespawnDate != DateTime.MinValue) ? Game.instance.StartDate : this.RespawnDate);
    int declineAge = this.GetDeclineAge(seed2, potentialAge, startAge);
    Game.instance.Random.SetSeed(seed1);
    this.cacheDeclineAge = declineAge;
    return declineAge;
  }

  public int GetDeclineAge(int seed, int potentialAge, byte startAge)
  {
    Game.instance.Random.SetSeed(seed);
    int declineAge = this.Longevity == PlayerLongevity.Good ? Game.instance.Random.GetRand(30, 33) : Game.instance.Random.GetRand(28, 31 /*0x1F*/);
    if (this.IsGoalKeeper)
      ++declineAge;
    if (declineAge < potentialAge + 2 && !this.StartInDecline)
      declineAge = potentialAge + 2;
    if (declineAge <= (int) startAge)
      declineAge = (int) startAge + 1;
    return declineAge;
  }

  public PlayerRatingState RatingState
  {
    get
    {
      if (this.InDecline)
        return PlayerRatingState.DECLINING;
      return (int) this.Rating == (int) this.GeneratedPotential || this.Age >= (int) this.PotentialAge ? PlayerRatingState.PEAK : PlayerRatingState.INCREASING;
    }
  }

  public bool InDecline
  {
    get
    {
      if (this.StartInDecline)
        return true;
      return this.Age >= this.GetDeclineAge() && (int) this.GetRating(Game.instance.CurrentDate) < (int) this.GeneratedPotential;
    }
  }

  public int TransferRating
  {
    get
    {
      return this.Age < 23 ? (int) this.RatingQuick + ((int) this.GeneratedPotential - (int) this.RatingQuick) / 2 : (int) this.RatingQuick;
    }
  }

  internal void RefreshCachedRating()
  {
    this.CacheRating = this.GetRating(Game.instance.CurrentDate);
  }

  internal void InitRespawn(int originalPlayerId)
  {
    this.StartRating = (byte) 60;
    if (this.SupposedPotential >= (byte) 85)
      this.StartRating = (byte) 75;
    else if (this.SupposedPotential >= (byte) 75)
      this.StartRating = (byte) 70;
    else if (this.SupposedPotential >= (byte) 70)
      this.StartRating = (byte) 65;
    this.InitAttributes(Game.instance.g_PlayerData[originalPlayerId]);
    this.CountryData().PlayerRespawned(this);
  }

  internal void InitRespawnForClubYouth(PlayerData originalPlayerData)
  {
    this.StartRating = PlayerRespawnController.GenerateYouthRating((int) this.SupposedPotential);
    this.InitAttributes(originalPlayerData);
  }

  private void InitAttributes(PlayerData originalPlayerData)
  {
    this.CacheRating = this.StartRating;
    if (!string.IsNullOrEmpty(originalPlayerData.AttributesRank))
    {
      this.AttributesRankVotes = originalPlayerData.AttributesRankVotes;
      this.AttributesRank = originalPlayerData.AttributesRank;
    }
    this.HiddenAttributes.InitRegen(this);
    this.PhotoFileName = "";
    this.Status = ePlayerStatus.RESPAWNED;
    this.RespawnDate = Game.instance.CurrentDate;
  }

  internal void GenerateRating(byte maxPotential)
  {
    this.SupposedPotential = maxPotential;
    this.GeneratedPotential = maxPotential;
    this.StartRating = Math.Max((byte) 60, Math.Min((byte) 75, (byte) ((uint) maxPotential - 10U)));
  }

  public bool AddToTransferList()
  {
    bool transferList = false;
    if (!this.IsRetiring)
    {
      EventSystemTriggers.TransferListedPlayer(this.Id);
      PlayerConcernsScheduler.Instance.ForceConcernCheckForClub(ConcernType.SquadStatus, this.ClubId);
      transferList = TransfersController.instance.TransferListManager.AddToTransferList(this.Id);
    }
    Action<bool> addedToTransferList = PlayerData.OnPlayerAddedToTransferList;
    if (addedToTransferList != null)
      addedToTransferList(transferList);
    return transferList;
  }

  public PredictedPotential ScoutsPotential
  {
    get
    {
      PredictedPotential predictedPotential;
      return Game.instance.g_youthManager.YouthPlayerPredictions.TryGetValue(this.Id, out predictedPotential) ? predictedPotential : Game.instance.g_scoutManager.GetScoutAtIndex(0).AnalysePlayer(this).predictedPotential;
    }
  }

  internal bool ShouldTransferList
  {
    get
    {
      return this.IsBidable && (this.SquadStatus == ePlayerSquadStatus.NotNeeded || this.IsTransferWanted);
    }
  }

  internal bool CanTransfer
  {
    get
    {
      return !this.IsRetiring && !this.IsOnLoan && (Game.instance.CurrentDate - this.LastTransferDate).TotalDays > 365.0;
    }
  }

  public bool IsTransferWanted => this.TransferWantedReason != 0;

  public ePlayerWantsTransferReason TransferWantedReason
  {
    get
    {
      return (int) this.ClubId == (int) Game.GetCurrentUserClubID() ? this.DoesManagedPlayerWantTransfer() : this.DoesUnmanagedPlayerWantTransfer();
    }
  }

  public bool WillOnlyConsiderTransferToBiggerClub
  {
    get
    {
      if (!this.InClubsPlans)
        return false;
      ePlayerWantsTransferReason transferWantedReason = this.TransferWantedReason;
      return transferWantedReason == ePlayerWantsTransferReason.Null || transferWantedReason == ePlayerWantsTransferReason.BiggerClub;
    }
  }

  private ePlayerWantsTransferReason DoesManagedPlayerWantTransfer()
  {
    PlayerConcernSquadStatusExtra squadStatusExtra = this.ConcernsManagedClub.ContractSquadStatusExtra;
    PlayerConcernGameTime playerGameTime = this.ConcernsManagedClub.PlayerGameTime;
    PlayerConcernClubStatus clubStatus = this.Concerns.ClubStatus;
    PlayerConcernContractWage contractWage = this.Concerns.ContractWage;
    PlayerConcernManagerRelationship managerRelationship = this.ConcernsManagedClub.ManagerRelationship;
    if ((int) managerRelationship.Concern == managerRelationship.MaxValue)
      return ePlayerWantsTransferReason.ManagerFallOut;
    if ((int) clubStatus.Concern == clubStatus.MaxValue)
      return ePlayerWantsTransferReason.BiggerClub;
    if ((int) squadStatusExtra.Concern == squadStatusExtra.MaxValue && (squadStatusExtra.ConcernReason == ConcernReasonType.SquadStatusBelowExpected || squadStatusExtra.ConcernReason == ConcernReasonType.SquadStatusLowForAge))
      return ePlayerWantsTransferReason.MoreOpportunities;
    if ((int) playerGameTime.Concern == playerGameTime.MaxValue)
      return ePlayerWantsTransferReason.MoreGameTime;
    return (int) contractWage.Concern == contractWage.MaxValue ? ePlayerWantsTransferReason.BetterContract : ePlayerWantsTransferReason.Null;
  }

  private ePlayerWantsTransferReason DoesUnmanagedPlayerWantTransfer()
  {
    PlayerConcernSquadStatus contractSquadStatus = this.Concerns.ContractSquadStatus;
    PlayerConcernClubStatus clubStatus = this.Concerns.ClubStatus;
    if ((int) clubStatus.Concern == clubStatus.MaxValue)
      return ePlayerWantsTransferReason.BiggerClub;
    return (int) contractSquadStatus.Concern == contractSquadStatus.MaxValue ? ePlayerWantsTransferReason.MoreOpportunities : ePlayerWantsTransferReason.Null;
  }

  public void setLastBidDate(DateTime theDate)
  {
    PlayerStatusInfo playerStatusInfo;
    if (!Game.instance.CurrentManagedClub.PlayerStatus.TryGetValue(this.Id, out playerStatusInfo))
      return;
    playerStatusInfo.lastBidDate = theDate;
  }

  public bool IsEligibleForTransferBids
  {
    get
    {
      return !this.IsFreeAgent && !this.IsOnLoan && !this.IsTransferBanned && !this.PendingTransferExists && TransfersController.instance.IsEligibleForTransferBids(this.Id);
    }
  }

  public bool IsTransferBanned
  {
    get
    {
      bool isTransferBanned = false;
      if (!this.IsOnLoan && Game.instance.CurrentDate - this.LastTransferDate < TimeSpan.FromSeconds(23673600.0))
        isTransferBanned = true;
      return isTransferBanned;
    }
  }

  public bool IsTooImportant => this.SquadStatus == ePlayerSquadStatus.KeyPlayer;

  public bool InClubsPlans
  {
    get
    {
      return this.Position == 1 ? this.SquadStatus == ePlayerSquadStatus.KeyPlayer || this.SquadStatus == ePlayerSquadStatus.FirstTeam || this.SquadStatus == ePlayerSquadStatus.Rotation || this.SquadStatus == ePlayerSquadStatus.HotProspect || this.SquadStatus == ePlayerSquadStatus.Youngster : this.SquadStatus == ePlayerSquadStatus.KeyPlayer || this.SquadStatus == ePlayerSquadStatus.FirstTeam || this.SquadStatus == ePlayerSquadStatus.Rotation || this.SquadStatus == ePlayerSquadStatus.Backup || this.SquadStatus == ePlayerSquadStatus.HotProspect || this.SquadStatus == ePlayerSquadStatus.Youngster;
    }
  }

  internal bool IsEligibleForLoanBidFromClub(Club clubBidFrom)
  {
    return !this.IsRetired && (double) this.Contract.RemainingYears > 1.0 && (!clubBidFrom.IsUserManaged || !clubBidFrom.IsLastDayOfTransferWindow) && TransfersController.instance.CanMakeBidOrLoanBidForPlayer(this.Id, clubBidFrom.ID);
  }

  public bool IsAIClubGoodEnoughForTransfer(Club biddingClub)
  {
    return !this.WillOnlyConsiderTransferToBiggerClub ? (int) biddingClub.transferTier <= (int) this.ClubData.transferTier + 2 | (int) biddingClub.AverageRating >= (int) this.Rating - 2 : (int) biddingClub.transferTier < (int) this.ClubData.transferTier;
  }

  public bool HasBeenTransferedRecently
  {
    get => (Game.instance.CurrentDate - this.LastTransferDate).TotalSeconds < 23673600.0;
  }

  public bool IsSuitableBigPlayer
  {
    get
    {
      return this.GeneratedPotential >= (byte) 90 || !this.IsFreeAgent && (int) this.ClubId != (int) Game.instance.CurrentManagedClubId && !this.IsTransferBanned && this.CacheRating > (byte) 90 && this.YearsToRetirement > 2 && this.Age < 32 /*0x20*/;
    }
  }

  public bool IsBidable
  {
    get
    {
      bool flag = this.IsRetiring;
      if (!flag)
        flag = this.IsInjured;
      if (!flag)
        flag = this.PendingTransferExists;
      if (!flag)
        flag = this.IsOnLoan;
      if (!flag)
        flag = this.IsOnLoanList;
      if (!flag)
        flag = this.IsTransferBanned;
      if (!flag && !this.IsFreeAgent)
        flag = this.ClubData.EnsureSquadAdequatePosition(this.FavouredPosition(), false);
      return !flag;
    }
  }

  private bool ReleaseBlocked()
  {
    bool flag = !Game.CurrentUserClubData.squad.HasEnoughPlayers(this);
    if (!flag)
    {
      if (this.PendingTransferExists || TransfersController.instance.TransferBidManager.UnprocessedBidCountForPlayer(this.Id) > 0)
        flag = true;
      if (this.RatingQuick > (byte) 80 /*0x50*/)
        flag = true;
    }
    return flag;
  }

  public bool CanReleasePlayer(bool forceRelease = false)
  {
    if (!forceRelease && this.ReleaseBlocked())
      return false;
    Game.CurrentUserClubData.squad.RemovePlayer(this, eSquadAction.FreeOut);
    this.ClubId = (short) -1;
    TransfersController instance = TransfersController.instance;
    Transfer transfer = new Transfer();
    transfer.Type = eType.FreeAgent;
    transfer.ClubBidFromId = (short) -1;
    transfer.ClubBidToId = Game.GetCurrentUserClubID();
    transfer.PlayerId = this.Id;
    transfer.Amount = 0;
    transfer.Date = Game.instance.CurrentDate;
    transfer.SeasonId = Season.GetCurrentSeasonID();
    instance.ReleasePlayer(transfer);
    TransferTrackingManager.PlayerReleased(this.Id);
    return true;
  }

  public void ClearPreviousClubs() => this.PreviousClubs.Clear();

  public bool IsWillingToTransferToClub(short clubID)
  {
    PlayerConcernSummary playerConcernSummary = this.IsHappyWithClubStatus(clubID);
    this.RatingForClub(clubID);
    return ((playerConcernSummary == PlayerConcernSummary.Unhappy ? 0 : (playerConcernSummary != PlayerConcernSummary.VeryUnhappy ? 1 : 0)) & (this.WillTalkToClub(clubID) ? 1 : 0)) != 0;
  }

  public bool CanGoToClub(short clubFromId)
  {
    return !this.IsOnLoan && !this.IsTransferBanned && this.IsWillingToTransferToClub(clubFromId);
  }

  public bool IsPlayerAvailable(short clubId)
  {
    if ((int) clubId == (int) Game.instance.CurrentManagedClubId)
      return TransfersController.instance.TransferListManager.IsOnTransferList(this);
    return Game.instance.g_ClubData[(int) clubId].TransferList.IndexOf(this.Id) != -1;
  }

  internal bool IsLoanCandidate
  {
    get
    {
      return this.IsOnLoanList || !this.IsOnLoan && (double) this.Contract.RemainingYears > 1.0 && !this.IsRetiring && !this.IsActuallyTransferListed && !(Game.instance.CurrentDate < this.LastBidDate.AddDays(7.0)) && !this.PendingTransferExists;
    }
  }

  internal bool IsLoanOptionToBuyCandidate
  {
    get
    {
      if (this.IsTransferListed)
        return true;
      if (this.IsOnLoan || (double) this.Contract.RemainingYears <= 1.0 || this.PendingTransferExists)
        return false;
      bool optionToBuyCandidate;
      switch (this.SquadStatus)
      {
        case ePlayerSquadStatus.None:
          optionToBuyCandidate = true;
          break;
        case ePlayerSquadStatus.KeyPlayer:
          optionToBuyCandidate = false;
          break;
        case ePlayerSquadStatus.FirstTeam:
          optionToBuyCandidate = false;
          break;
        case ePlayerSquadStatus.Rotation:
          optionToBuyCandidate = false;
          break;
        case ePlayerSquadStatus.Backup:
          optionToBuyCandidate = false;
          break;
        case ePlayerSquadStatus.HotProspect:
          optionToBuyCandidate = false;
          break;
        case ePlayerSquadStatus.Youngster:
          optionToBuyCandidate = true;
          break;
        case ePlayerSquadStatus.NotNeeded:
          optionToBuyCandidate = true;
          break;
        default:
          optionToBuyCandidate = true;
          break;
      }
      return optionToBuyCandidate;
    }
  }

  internal int LoanOptionToBuyFee
  {
    get
    {
      return this.IsLoanOptionToBuyCandidate ? MonetaryHelpers.RoundMonetaryValue((double) this.Value) : 0;
    }
  }

  public bool ClubIsNotFormerRival(short clubFromId)
  {
    Club club = Game.clubData(clubFromId);
    if (club.AreBitterRivals(this.ClubId))
      return false;
    bool flag = true;
    foreach (short previousClub in this.PreviousClubs)
    {
      if (club.AreBitterRivals(previousClub) && Game.instance.Random.GetRand(0, 10) > 8)
        flag = false;
    }
    return flag;
  }

  internal eBidStatus ConsiderContractFromUnmanagedClub(short clubToId)
  {
    eBidStatus eBidStatus = eBidStatus.Accepted;
    if ((int) this.ClubId == (int) Game.instance.CurrentManagedClubId)
      eBidStatus = this.ConsiderContractFromUnmanagedClubExtraReasons(clubToId);
    if (eBidStatus == eBidStatus.Accepted)
    {
      if (!this.IsWillingToTransferToClub(clubToId))
        eBidStatus = eBidStatus.RejectedClubRating;
      else if (!this.WillAcceptSquadStatusOfferedBy(clubToId))
        eBidStatus = eBidStatus.PlayerRejectedSquadStatus;
    }
    return eBidStatus;
  }

  internal eBidStatus ConsiderContractFromUnmanagedClubExtraReasons(short clubToId)
  {
    eBidStatus eBidStatus = eBidStatus.Accepted;
    int num = this.GetSeededRandomForCurrentYear() % 100;
    int averageRating1 = (int) Game.clubData(clubToId).AverageRating;
    int averageRating2 = (int) Game.clubData(Game.instance.CurrentManagedClubId).AverageRating;
    if (this.WillTalkToClub(clubToId))
      return eBidStatus.Accepted;
    if (!this.IsTransferWanted)
    {
      if (num <= 50 && !this.IsTransferListed && this.SquadStatus == ePlayerSquadStatus.HotProspect && averageRating1 < averageRating2)
        eBidStatus = eBidStatus.PlayerRejectedHotProspect;
      if (num <= 20 && this.Age >= 33)
        eBidStatus = eBidStatus.PlayerRejectedSeeingOutCareer;
      if (num <= 10 && this.Loyalty == AttributeDiscreteValue.High)
        eBidStatus = eBidStatus.PlayerRejectedLoyalToClub;
      if (num <= 10 && this.Age <= 23 && this.HandlingPressure == AttributeDiscreteValue.Low && averageRating1 > averageRating2)
        eBidStatus = eBidStatus.PlayerRejectedFeelsPressure;
    }
    if (this.IsRetiring)
      eBidStatus = eBidStatus.PlayerRejectedRetiringSoon;
    if (num <= 20 && this.Contract.RemainingDays < 365.0)
      eBidStatus = eBidStatus.PlayerRejectedLeavingAsFreeAgent;
    if (num <= 20 && !this.HasConcern && this.Contract.RemainingDays >= 1095.0)
      eBidStatus = eBidStatus.RejectedHappyAtClub;
    if (num <= 50 && this.Age <= 25 && this.Ambition == AttributeDiscreteValue.High && averageRating1 < averageRating2)
      eBidStatus = eBidStatus.PlayerRejectedAmbitious;
    return eBidStatus;
  }

  internal int GetSeededRandomForCurrentYear()
  {
    int seed = Game.instance.Random.GetSeed();
    Game.instance.Random.SetSeed(this.Id + Game.instance.CurrentDate.Year * 100);
    int rand = Game.instance.Random.GetRand();
    Game.instance.Random.SetSeed(seed);
    return rand;
  }

  internal bool WillConsiderLoanToDifferentCountry(short clubToId)
  {
    Club club = Game.clubData(clubToId);
    return Game.instance.g_LeagueData[club.LeagueID].IsTopDivision || this.ClubData.AssociationId == club.AssociationId;
  }

  internal eBidStatus ConsiderLoanBid(short clubToId)
  {
    if (!this.WillConsiderLoanToDifferentCountry(clubToId))
      return eBidStatus.RejectedMoveCountry;
    if (!this.ClubIsNotFormerRival(clubToId))
      return eBidStatus.LoanBidRejectedHappyAtClub;
    if (this.RatingForClub(clubToId, eType.Loan) < 40)
      return eBidStatus.LoanBidRejectedRatingForClub;
    if (this.Age < 33 && (int) this.RetirementAge - this.Age >= 2 && (TransfersController.instance.TransferListManager.IsOnTransferOrLoanList(this) || !this.GetFirstTeam()))
      return eBidStatus.LoanBidAccepted;
    return this.GetFirstTeam() ? eBidStatus.LoanBidRejectedPlayerSquadStatus : eBidStatus.LoanBidRejectedHappyAtClub;
  }

  internal void LeaveOnLoan(Club clubFrom)
  {
    this.LoanParentClubId = clubFrom.ID;
    if (this.ClubData.IsUserManaged || !this.Contract.IsLessThanDays(365))
      return;
    this.ExtendNonUserManagedPlayerContract();
  }

  internal bool AddToLoanList() => TransfersController.instance.LoanManager.AddToLoanList(this);

  private bool OverseasMoveAppropriate(Club clubData)
  {
    return clubData.transferTier <= (byte) 7 && TransfersController.instance.TransferTierList.RatingHighEnoughForOverseasBid(this.RatingQuick) && this.Age < 34 && this.Age > 17;
  }

  internal List<short> GetInterestedUnmanagedClubsLoanPlayer(
    short playerClubId,
    List<short> partnerClubs = null)
  {
    List<short> list = new List<short>();
    if (!this.IsRetiring && !this.IsOnLoan && (Game.instance.CurrentDate - this.LastTransferDate).TotalDays > 365.0)
    {
      Club clubData = Game.clubData(playerClubId);
      if (partnerClubs == null)
        partnerClubs = clubData.Association.GetClubIdList();
      int supposedPotential = (int) this.SupposedPotential;
      int age = this.Age;
      if (this.OverseasMoveAppropriate(clubData))
      {
        if (Game.instance.Random.GetRand(3) < 2)
          partnerClubs.Clear();
        partnerClubs.AddRange((IEnumerable<short>) Game.instance.g_ClubData.AllClubsTransferTier(7));
      }
      int num = this.Value;
      int transferTier1 = (int) clubData.transferTier;
      foreach (short partnerClub in partnerClubs)
      {
        Club club = Game.clubData(partnerClub);
        if ((int) partnerClub != (int) Game.instance.CurrentManagedClubId && club.transferTier > (byte) 0)
        {
          TransferTier transferTier2 = TransfersController.instance.TransferTierList.Tier((int) club.transferTier);
          if (supposedPotential >= transferTier2.MinimumPotential && (age >= 23 || supposedPotential >= transferTier2.MinimumPotential && num <= transferTier2.Under23Value) && (age <= 22 || age >= 30 || supposedPotential >= transferTier2.MaximumPotential - (transferTier2.MaximumPotential - transferTier2.MinimumPotential) / 2 && num <= transferTier2.Under30Value) && (age <= 29 || num <= transferTier2.Over29Value && transferTier2.Id >= transferTier1) && !TransfersController.instance.LoanManager.HasMadeLoanBid(this.Id, (int) partnerClub))
            list.Add(partnerClub);
        }
      }
    }
    list.Shuffle<short>();
    return list;
  }

  public short ClubIDLoanParent => this.IsOnLoan ? this.LoanParentClubId : (short) -1;

  internal bool WillMoveOverseas
  {
    get
    {
      Club club;
      return Game.instance.g_ClubData.TryGetValue((int) this.ClubId, out club) && (this.OverseasMoveAppropriate(club) || club.AssociationId != this.CountryDataId);
    }
  }

  internal void SendRejectTransferBidMessage(TransferBid bid)
  {
    if (this.IsOnShortList)
      TransferTrackingManager.TransferShortlistBidRejected(bid);
    if (this.RatingQuick < (byte) 90)
      return;
    TransferTrackingManager.UnmanagedTransferBidRejected(bid);
  }

  public DateTime LastBidDate
  {
    get
    {
      PlayerStatusInfo playerStatusInfo;
      return Game.instance.CurrentManagedClub.PlayerStatus.TryGetValue(this.Id, out playerStatusInfo) ? playerStatusInfo.lastBidDate : DateTime.MinValue;
    }
  }

  internal void TransferedToClub()
  {
    this.ResetConcerns();
    this.RemoveFromShortList();
    this.Status = ePlayerStatus.NORMAL;
    this.SquadNo = (byte) 0;
    if (this.IsFreeAgent || (int) this.ClubId == (int) Game.GetCurrentUserClubID())
      return;
    this.SquadNo = this.SetSquadNo();
  }

  public bool IsTransferListed
  {
    get
    {
      if ((int) this.ClubId == (int) Game.GetCurrentUserClubID())
        return this.IsOnTransferList;
      if (!this.IsActuallyTransferListed || this.RatingQuick >= (byte) 87)
        return false;
      return this.RatingQuick < (byte) 81 || this.Age > 23;
    }
  }

  public bool IsActuallyTransferListed
  {
    get
    {
      Club club;
      Game.instance.g_ClubData.TryGetValue((int) this.ClubId, out club);
      List<int> transferList = club?.TransferList;
      return transferList != null && transferList.IndexOf(this.Id) != -1;
    }
  }

  public bool IsOnTransferList
  {
    get => TransfersController.instance.TransferListManager.IsOnTransferList(this);
  }

  public DateTime LoanReturnDate
  {
    get
    {
      LoanReturn playersLoanEnd = TransfersController.instance.LoanManager.ReturnManager.GetPlayersLoanEnd(this.Id);
      return playersLoanEnd != null ? playersLoanEnd.ReturnDate : new DateTime();
    }
  }

  public short ParentClubId => this.IsOnLoan ? this.LoanParentClubId : this.ClubId;

  public int RequiredTransferBidAmount(bool fixSeed = true)
  {
    int seed = 0;
    if (fixSeed)
    {
      seed = Game.instance.Random.GetSeed();
      Game.instance.Random.SetSeed(Game.instance.Seed + this.Id);
    }
    int remainingDays = (int) this.Contract.RemainingDays;
    float num1;
    float num2;
    if (this.IsTransferBanned && !this.IsTransferListed)
    {
      num1 = 2.5f;
      num2 = 3f;
    }
    else if (remainingDays < 366)
    {
      num1 = 0.55f;
      num2 = 0.8f;
    }
    else if (this.ClubData.RatingInSquad(this) < 5)
    {
      if (this.IsTransferListed)
      {
        if (GlobalCachedRemoteConfig.EconomyBTest)
        {
          num1 = 1f;
          num2 = 1.2f;
        }
        else
        {
          num1 = 1.1f;
          num2 = 1.4f;
        }
      }
      else
      {
        num1 = 1.3f;
        num2 = 1.5f;
      }
    }
    else if (GlobalCachedRemoteConfig.EconomyBTest)
    {
      if (this.IsTransferListed)
      {
        num1 = 0.5f;
        num2 = 0.7f;
      }
      else
      {
        num1 = 1f;
        num2 = 1.2f;
      }
    }
    else if (this.IsTransferListed)
    {
      num1 = 0.65f;
      num2 = 0.85f;
    }
    else
    {
      num1 = 1.1f;
      num2 = 1.35f;
    }
    float num3 = (float) (((double) remainingDays / 365.0 - 1.0) / 4.0);
    if ((double) num3 != 3.0)
    {
      if ((double) num3 != 4.0)
      {
        if ((double) num3 == 5.0)
        {
          ++num1;
          ++num2;
        }
      }
      else
      {
        num1 += 0.5f;
        num2 += 0.5f;
      }
    }
    else
    {
      num1 += 0.1f;
      num2 += 0.1f;
    }
    float num4 = (float) Game.instance.Random.GetRand(1, 100) / 100f;
    float num5 = (num2 - num1) * num4 + num1;
    if (fixSeed)
      Game.instance.Random.SetSeed(seed);
    return MonetaryHelpers.RoundMonetaryValue((double) this.Value * (double) num5);
  }

  internal CanTransferBid CanMakeTransferBidFor
  {
    get
    {
      if (this.IsFreeAgent)
        return CanTransferBid.FreeAgent;
      byte retirementAge = this.RetirementAge;
      UnlockedManagerTraitData trait;
      if (ManagerTraitsController.Instance.TryGetTrait(TraitId.RetirementHome, out trait))
        retirementAge += (byte) trait.CurrentLevelData.AffectAmount;
      if (this.Age >= (int) retirementAge)
        return CanTransferBid.RetiringSoon;
      if (this.IsTransferBanned)
        return CanTransferBid.TransferBanned;
      if (!this.ClubData.squad.CheckCanSparePlayerFromPosition(this.PositionMask, (int) this.ClubData.Reputation))
        return CanTransferBid.CantSpare;
      return this.IsTooImportant ? CanTransferBid.TooImportant : CanTransferBid.Allowed;
    }
  }

  public void BidForManagedPlayerReceived(TransferBid bid)
  {
    this.setLastBidDate(Game.instance.CurrentDate);
    TransfersController.instance.PlayerAuction.CreateInterestedUnmanagedClubsForPlayer(this);
    TransfersController.instance.TransferBidManager.AddBids((IEnumerable<TransferBid>) TransfersController.instance.PlayerAuction.Bids);
    foreach (TransferBid bid1 in TransfersController.instance.PlayerAuction.Bids)
    {
      if (bid1.Amount >= bid.Amount)
        bid.Amount = bid1.Amount + TransfersController.instance.RoundedBidSteps((float) bid1.Amount);
    }
    TransferTrackingManager.TransferBidReceived(bid);
  }

  internal TransferBid GetPreferredBid(IEnumerable<TransferBid> bids)
  {
    TransferBid preferredBid = (TransferBid) null;
    foreach (TransferBid bid in bids)
    {
      if ((bid.playerData.Loyalty != AttributeDiscreteValue.High || !bid.ClubBidFromData.AreBitterRivals(bid.playerData.ClubId)) && bid.playerData.IsWillingToTransferToClub(bid.ClubBidFromId) && bid.playerData.WillAcceptSquadStatusOfferedBy(bid.ClubBidFromId) && (preferredBid == null || (int) bid.ClubBidFromData.AverageRating > (int) preferredBid.ClubBidFromData.AverageRating))
        preferredBid = bid;
    }
    return preferredBid;
  }

  internal int LoanWeeksRemaining => (this.LoanReturnDate - Game.instance.CurrentDate).Days / 7;

  internal int LoanTerminationCost => this.LoanWeeksRemaining * this.Contract.Wage / 2;

  public 
  #nullable enable
  Club? PreviousClub
  {
    get
    {
      if (this.PreviousClubs.Count <= 0)
        return (Club) null;
      List<short> previousClubs = this.PreviousClubs;
      return Game.clubData(previousClubs[previousClubs.Count - 1]);
    }
  }

  public bool HasPlayedForClub(short id) => this.PreviousClubs.Contains(id);

  public bool IsFromOrInSameCountryAs(
  #nullable disable
  Club club)
  {
    if (this.CountryDataId == club.CountryDataId || this.ClubId != (short) -1 && this.ClubData.AssociationId == club.AssociationId)
      return true;
    if (this.ClubId == (short) -1)
    {
      CountryAssociationID? associationId1 = this.PreviousClub?.AssociationId;
      CountryAssociationID associationId2 = club.AssociationId;
      if (associationId1.GetValueOrDefault() == associationId2 & associationId1.HasValue)
        return true;
    }
    return false;
  }

  public bool IsFromOrInSameContinent(Continent continentId)
  {
    if (this.CountryData().ContinentId == continentId || this.ClubId != (short) -1 && this.ClubData.Country.ContinentId == continentId)
      return true;
    if (this.ClubId == (short) -1)
    {
      Club previousClub = this.PreviousClub;
      if ((previousClub != null ? (previousClub.Country.ContinentId == continentId ? 1 : 0) : 0) != 0)
        return true;
    }
    return false;
  }

  public Color PositionColour
  {
    get
    {
      return this.PreferredPosition == 0 ? Helpers.GetPositionColour(this.Position) : Helpers.GetPositionColour(this.PreferredPosition);
    }
  }

  internal bool IsPlayerSuitableForSpotlight(int minRating)
  {
    return (int) this.CacheRating >= minRating && !this.IsTransferBanned && !this.IsOnLoan && !this.IsFreeAgent && (int) this.ClubId != (int) Game.instance.CurrentManagedClubId && !this.IsRetiring && !this.IsRetired;
  }

  public bool PlayerBidAllowed(bool ignoreTransferBan)
  {
    short currentUserClubId = Game.GetCurrentUserClubID();
    bool flag = true;
    if (currentUserClubId == (short) -1)
    {
      Helpers.ShowToast($"{Translation.GetText("transfer-bid-not-allowed")} {Translation.GetText("you-are-currently-unemployed")}");
      flag = false;
    }
    else
    {
      TransferBid transferBid = TransfersController.instance.TransferBidManager.UnprocessedBid(this.Id, currentUserClubId);
      if (transferBid != null && transferBid.Processed != eBidStatus.ClubRejectedBidTooLow)
      {
        Helpers.ShowToast($"{Translation.GetText("transfer-bid-not-allowed")} {Translation.GetText("transfer-bid-already-being-considered")}");
        flag = false;
      }
      if (!ignoreTransferBan && this.IsTransferBanned)
      {
        Helpers.ShowToast($"{Translation.GetText("transfer-bid-not-allowed")} {Translation.GetText("transfer-unmanaged-player-transfer-banned")}");
        flag = false;
      }
      if (TransfersController.instance.TransferBidManager.HasImminentTransferBid(this.Id))
      {
        Helpers.ShowToast($"{Translation.GetText("transfer-bid-not-allowed")} {Translation.GetText("player-in-talks-with-other-club")}");
        flag = false;
      }
      if (TransfersController.instance.ClubSquadCapReached(currentUserClubId))
      {
        Helpers.ShowToast($"{Translation.GetText("transfer-bid-not-allowed")} {Translation.GetText("squad-cap-reached")}");
        flag = false;
      }
    }
    return flag;
  }
}
