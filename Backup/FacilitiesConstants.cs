// Decompiled with JetBrains decompiler
// Type: FacilitiesConstants
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public static class FacilitiesConstants
{
  public const byte TRAINING_DRILLS = 0;
  public const byte TRAINING_CAPACITY = 1;
  public const byte TRAINING_GOALKEEPING = 2;
  public const byte TRAINING_DEFENDING = 3;
  public const byte TRAINING_ATTACKING = 4;
  public const byte TRAINING_TECHNICAL = 5;
  public const byte TRAINING_TACTICAL = 6;
  public const byte TRAINING_PHYSICAL = 7;
  public const byte YOUTH_INTAKE_SIZE = 10;
  public const byte YOUTH_INTAKE_FREQ = 11;
  public const byte YOUTH_RATING = 12;
  public const byte YOUTH_PER_INTAKE = 14;
  public const byte YOUTH_CAPACITY = 15;
  public const byte YOUTH_COMPATIBILITY = 16 /*0x10*/;
  public const byte YOUTH_POTENTIAL_REPORT = 18;
  public const byte YOUTH_TRAINING = 19;
  public const byte SCOUTING_NO_OF_SCOUTS = 20;
  public const byte SCOUTING_REPORT_RETURN_TIME = 21;
  public const byte SCOUTING_NATIONS = 22;
  public const byte SCOUTING_POSITION = 23;
  public const byte SCOUTING_RESULTS = 24;
  public const byte SCOUTING_OVERALL = 25;
  public const byte SCOUTING_POTENTIAL = 26;
  public const byte SCOUTING_COMPATIBILITY = 27;
  public const byte SCOUTING_COACH_REPORTS = 36;
  public const byte CLUB_TICKET_PRICE = 28;
  public const byte CLUB_TV_REVENUE = 29;
  public const byte CLUB_MERCHANDISE = 30;
  public const byte CLUB_HOSPITALITY = 32 /*0x20*/;
  public const byte CLUB_INJURY_PREVENTION = 34;
  public const byte CLUB_INJURY_RECOVERY = 35;
  public static Dictionary<Facility, FacilityTree> CONST_FACILITY_TECH_TREES = new Dictionary<Facility, FacilityTree>()
  {
    {
      Facility.YouthAcademy,
      new FacilityTree(new List<FacilityLevel>()
      {
        new FacilityLevel((byte) 1, 10000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 14,
            1f
          },
          {
            (byte) 11,
            2f
          },
          {
            (byte) 15,
            2f
          },
          {
            (byte) 12,
            1f
          },
          {
            (byte) 19,
            1f
          }
        }),
        new FacilityLevel((byte) 2, 10000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 10,
            1f
          },
          {
            (byte) 11,
            2f
          },
          {
            (byte) 12,
            1f
          },
          {
            (byte) 18,
            1f
          },
          {
            (byte) 16 /*0x10*/,
            1f
          }
        }),
        new FacilityLevel((byte) 3, 20000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 14,
            2f
          },
          {
            (byte) 11,
            2f
          },
          {
            (byte) 15,
            4f
          },
          {
            (byte) 12,
            1f
          },
          {
            (byte) 19,
            1f
          }
        }),
        new FacilityLevel((byte) 4, 20000, 7, 2, new Dictionary<byte, float>()
        {
          {
            (byte) 10,
            2f
          },
          {
            (byte) 11,
            2f
          },
          {
            (byte) 12,
            1f
          },
          {
            (byte) 18,
            1f
          },
          {
            (byte) 16 /*0x10*/,
            1f
          }
        }),
        new FacilityLevel((byte) 5, 30000, 14, 3, new Dictionary<byte, float>()
        {
          {
            (byte) 14,
            3f
          },
          {
            (byte) 11,
            2f
          },
          {
            (byte) 15,
            6f
          },
          {
            (byte) 12,
            1f
          },
          {
            (byte) 19,
            1f
          }
        }),
        new FacilityLevel((byte) 6, 30000, 14, 3, new Dictionary<byte, float>()
        {
          {
            (byte) 10,
            3f
          },
          {
            (byte) 11,
            2f
          },
          {
            (byte) 12,
            1f
          },
          {
            (byte) 18,
            1f
          },
          {
            (byte) 16 /*0x10*/,
            1f
          }
        }),
        new FacilityLevel((byte) 7, 40000, 14, 4, new Dictionary<byte, float>()
        {
          {
            (byte) 14,
            4f
          },
          {
            (byte) 11,
            2f
          },
          {
            (byte) 15,
            8f
          },
          {
            (byte) 12,
            1f
          },
          {
            (byte) 19,
            1f
          }
        }),
        new FacilityLevel((byte) 8, 40000, 21, 5, new Dictionary<byte, float>()
        {
          {
            (byte) 10,
            4f
          },
          {
            (byte) 11,
            2f
          },
          {
            (byte) 12,
            1f
          },
          {
            (byte) 18,
            1f
          },
          {
            (byte) 16 /*0x10*/,
            1f
          }
        }),
        new FacilityLevel((byte) 9, 50000, 21, 6, new Dictionary<byte, float>()
        {
          {
            (byte) 15,
            10f
          },
          {
            (byte) 11,
            2f
          },
          {
            (byte) 12,
            1f
          },
          {
            (byte) 19,
            1f
          }
        }),
        new FacilityLevel((byte) 10, 60000, 28, 7, new Dictionary<byte, float>()
        {
          {
            (byte) 14,
            5f
          },
          {
            (byte) 11,
            2f
          },
          {
            (byte) 10,
            5f
          },
          {
            (byte) 12,
            1f
          },
          {
            (byte) 18,
            1f
          },
          {
            (byte) 16 /*0x10*/,
            1f
          }
        })
      })
    },
    {
      Facility.Training,
      new FacilityTree(new List<FacilityLevel>()
      {
        new FacilityLevel((byte) 1, 10000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 1,
            2f
          },
          {
            (byte) 2,
            1f
          },
          {
            (byte) 4,
            1f
          },
          {
            (byte) 6,
            1f
          }
        }),
        new FacilityLevel((byte) 2, 10000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 1,
            4f
          },
          {
            (byte) 0,
            3f
          },
          {
            (byte) 3,
            1f
          },
          {
            (byte) 5,
            1f
          },
          {
            (byte) 7,
            1f
          }
        }),
        new FacilityLevel((byte) 3, 20000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 1,
            6f
          },
          {
            (byte) 2,
            1f
          },
          {
            (byte) 4,
            1f
          },
          {
            (byte) 6,
            1f
          }
        }),
        new FacilityLevel((byte) 4, 20000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 1,
            8f
          },
          {
            (byte) 0,
            4f
          },
          {
            (byte) 3,
            1f
          },
          {
            (byte) 5,
            1f
          },
          {
            (byte) 7,
            1f
          }
        }),
        new FacilityLevel((byte) 5, 30000, 14, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 1,
            10f
          },
          {
            (byte) 2,
            1f
          },
          {
            (byte) 4,
            1f
          },
          {
            (byte) 6,
            1f
          }
        }),
        new FacilityLevel((byte) 6, 30000, 14, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 1,
            12f
          },
          {
            (byte) 0,
            5f
          },
          {
            (byte) 3,
            1f
          },
          {
            (byte) 5,
            1f
          },
          {
            (byte) 7,
            1f
          }
        }),
        new FacilityLevel((byte) 7, 40000, 14, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 1,
            14f
          },
          {
            (byte) 2,
            1f
          },
          {
            (byte) 4,
            1f
          },
          {
            (byte) 6,
            1f
          }
        }),
        new FacilityLevel((byte) 8, 40000, 21, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 1,
            16f
          },
          {
            (byte) 0,
            6f
          },
          {
            (byte) 3,
            1f
          },
          {
            (byte) 5,
            1f
          },
          {
            (byte) 7,
            1f
          }
        }),
        new FacilityLevel((byte) 9, 50000, 21, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 1,
            18f
          },
          {
            (byte) 2,
            1f
          },
          {
            (byte) 4,
            1f
          },
          {
            (byte) 6,
            1f
          }
        }),
        new FacilityLevel((byte) 10, 60000, 28, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 0,
            7f
          },
          {
            (byte) 1,
            20f
          },
          {
            (byte) 3,
            1f
          },
          {
            (byte) 5,
            1f
          },
          {
            (byte) 7,
            1f
          }
        })
      })
    },
    {
      Facility.ClubZone,
      new FacilityTree(new List<FacilityLevel>()
      {
        new FacilityLevel((byte) 1, 10000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 28,
            1f
          },
          {
            (byte) 32 /*0x20*/,
            1f
          },
          {
            (byte) 30,
            1f
          },
          {
            (byte) 29,
            1f
          },
          {
            (byte) 34,
            1f
          },
          {
            (byte) 35,
            1f
          }
        }),
        new FacilityLevel((byte) 2, 10000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 28,
            1f
          },
          {
            (byte) 32 /*0x20*/,
            1f
          },
          {
            (byte) 30,
            1f
          },
          {
            (byte) 29,
            1f
          },
          {
            (byte) 34,
            1f
          },
          {
            (byte) 35,
            1f
          }
        }),
        new FacilityLevel((byte) 3, 20000, 7, 2, new Dictionary<byte, float>()
        {
          {
            (byte) 28,
            1f
          },
          {
            (byte) 32 /*0x20*/,
            1f
          },
          {
            (byte) 30,
            1f
          },
          {
            (byte) 29,
            1f
          },
          {
            (byte) 34,
            1f
          },
          {
            (byte) 35,
            1f
          }
        }),
        new FacilityLevel((byte) 4, 20000, 7, 2, new Dictionary<byte, float>()
        {
          {
            (byte) 28,
            1f
          },
          {
            (byte) 32 /*0x20*/,
            1f
          },
          {
            (byte) 30,
            1f
          },
          {
            (byte) 29,
            1f
          },
          {
            (byte) 34,
            1f
          },
          {
            (byte) 35,
            1f
          }
        }),
        new FacilityLevel((byte) 5, 30000, 14, 3, new Dictionary<byte, float>()
        {
          {
            (byte) 28,
            1f
          },
          {
            (byte) 32 /*0x20*/,
            1f
          },
          {
            (byte) 30,
            1f
          },
          {
            (byte) 29,
            1f
          },
          {
            (byte) 34,
            1f
          },
          {
            (byte) 35,
            1f
          }
        }),
        new FacilityLevel((byte) 6, 30000, 14, 3, new Dictionary<byte, float>()
        {
          {
            (byte) 28,
            1f
          },
          {
            (byte) 32 /*0x20*/,
            1f
          },
          {
            (byte) 30,
            1f
          },
          {
            (byte) 29,
            1f
          },
          {
            (byte) 34,
            1f
          },
          {
            (byte) 35,
            1f
          }
        }),
        new FacilityLevel((byte) 7, 40000, 14, 4, new Dictionary<byte, float>()
        {
          {
            (byte) 28,
            1f
          },
          {
            (byte) 32 /*0x20*/,
            1f
          },
          {
            (byte) 30,
            1f
          },
          {
            (byte) 29,
            1f
          },
          {
            (byte) 34,
            1f
          },
          {
            (byte) 35,
            1f
          }
        }),
        new FacilityLevel((byte) 8, 40000, 21, 5, new Dictionary<byte, float>()
        {
          {
            (byte) 28,
            1f
          },
          {
            (byte) 32 /*0x20*/,
            1f
          },
          {
            (byte) 30,
            1f
          },
          {
            (byte) 29,
            1f
          },
          {
            (byte) 34,
            1f
          },
          {
            (byte) 35,
            1f
          }
        }),
        new FacilityLevel((byte) 9, 50000, 21, 6, new Dictionary<byte, float>()
        {
          {
            (byte) 28,
            1f
          },
          {
            (byte) 32 /*0x20*/,
            1f
          },
          {
            (byte) 30,
            1f
          },
          {
            (byte) 29,
            1f
          },
          {
            (byte) 34,
            1f
          },
          {
            (byte) 35,
            1f
          }
        }),
        new FacilityLevel((byte) 10, 60000, 28, 7, new Dictionary<byte, float>()
        {
          {
            (byte) 28,
            1f
          },
          {
            (byte) 32 /*0x20*/,
            1f
          },
          {
            (byte) 30,
            1f
          },
          {
            (byte) 29,
            1f
          },
          {
            (byte) 34,
            1f
          },
          {
            (byte) 35,
            1f
          }
        })
      })
    },
    {
      Facility.Scouting,
      new FacilityTree(new List<FacilityLevel>()
      {
        new FacilityLevel((byte) 1, 10000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 21,
            1f
          },
          {
            (byte) 20,
            1f
          },
          {
            (byte) 27,
            1f
          }
        }),
        new FacilityLevel((byte) 2, 10000, 7, 1, new Dictionary<byte, float>()
        {
          {
            (byte) 21,
            2f
          },
          {
            (byte) 22,
            1f
          },
          {
            (byte) 24,
            1f
          },
          {
            (byte) 26,
            1f
          }
        }),
        new FacilityLevel((byte) 3, 20000, 7, 2, new Dictionary<byte, float>()
        {
          {
            (byte) 21,
            3f
          },
          {
            (byte) 23,
            1f
          },
          {
            (byte) 27,
            1f
          }
        }),
        new FacilityLevel((byte) 4, 20000, 7, 2, new Dictionary<byte, float>()
        {
          {
            (byte) 21,
            4f
          },
          {
            (byte) 20,
            2f
          },
          {
            (byte) 22,
            2f
          },
          {
            (byte) 26,
            1f
          },
          {
            (byte) 24,
            2f
          }
        }),
        new FacilityLevel((byte) 5, 30000, 14, 3, new Dictionary<byte, float>()
        {
          {
            (byte) 21,
            5f
          },
          {
            (byte) 23,
            2f
          },
          {
            (byte) 27,
            1f
          }
        }),
        new FacilityLevel((byte) 6, 30000, 14, 3, new Dictionary<byte, float>()
        {
          {
            (byte) 21,
            6f
          },
          {
            (byte) 20,
            3f
          },
          {
            (byte) 22,
            3f
          },
          {
            (byte) 26,
            1f
          },
          {
            (byte) 24,
            3f
          }
        }),
        new FacilityLevel((byte) 7, 40000, 14, 4, new Dictionary<byte, float>()
        {
          {
            (byte) 21,
            7f
          },
          {
            (byte) 23,
            3f
          },
          {
            (byte) 27,
            1f
          }
        }),
        new FacilityLevel((byte) 8, 40000, 21, 5, new Dictionary<byte, float>()
        {
          {
            (byte) 21,
            8f
          },
          {
            (byte) 20,
            4f
          },
          {
            (byte) 22,
            4f
          },
          {
            (byte) 26,
            1f
          },
          {
            (byte) 24,
            4f
          }
        }),
        new FacilityLevel((byte) 9, 50000, 21, 6, new Dictionary<byte, float>()
        {
          {
            (byte) 21,
            9f
          },
          {
            (byte) 23,
            4f
          },
          {
            (byte) 27,
            1f
          }
        }),
        new FacilityLevel((byte) 10, 60000, 28, 7, new Dictionary<byte, float>()
        {
          {
            (byte) 21,
            10f
          },
          {
            (byte) 20,
            5f
          },
          {
            (byte) 26,
            1f
          },
          {
            (byte) 24,
            5f
          }
        })
      })
    }
  };
}
