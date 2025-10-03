// Decompiled with JetBrains decompiler
// Type: InternationalExpectationManValues
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class InternationalExpectationManValues
{
  public static Dictionary<InternationalTeam.CompetitionResult, byte[]> ExpectationManagerRatings = new Dictionary<InternationalTeam.CompetitionResult, byte[]>()
  {
    {
      InternationalTeam.CompetitionResult.NONE,
      new byte[3]{ (byte) 0, (byte) 1, (byte) 2 }
    },
    {
      InternationalTeam.CompetitionResult.GROUP,
      new byte[3]{ (byte) 2, (byte) 3, (byte) 4 }
    },
    {
      InternationalTeam.CompetitionResult.R16,
      new byte[3]{ (byte) 3, (byte) 4, (byte) 5 }
    },
    {
      InternationalTeam.CompetitionResult.QUARTER,
      new byte[3]{ (byte) 4, (byte) 5, (byte) 6 }
    },
    {
      InternationalTeam.CompetitionResult.SEMI,
      new byte[3]{ (byte) 6, (byte) 7, (byte) 8 }
    },
    {
      InternationalTeam.CompetitionResult.FINAL,
      new byte[3]{ (byte) 7, (byte) 8, (byte) 9 }
    },
    {
      InternationalTeam.CompetitionResult.WIN,
      new byte[3]{ (byte) 8, (byte) 9, (byte) 10 }
    }
  };
}
