// Decompiled with JetBrains decompiler
// Type: PromotionLog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PromotionLog
{
  public short[] PromotedClubIds { get; set; } = new short[8]
  {
    (short) -1,
    (short) -1,
    (short) -1,
    (short) -1,
    (short) -1,
    (short) -1,
    (short) -1,
    (short) -1
  };

  public short[] RelegatedClubIds { get; set; } = new short[4]
  {
    (short) -1,
    (short) -1,
    (short) -1,
    (short) -1
  };

  public List<short> AllLeaguePositions { get; set; } = new List<short>();

  public bool IsPromoted(short clubId) => Array.IndexOf<short>(this.PromotedClubIds, clubId) > -1;

  public bool IsRelegated(short clubId) => Array.IndexOf<short>(this.RelegatedClubIds, clubId) > -1;
}
