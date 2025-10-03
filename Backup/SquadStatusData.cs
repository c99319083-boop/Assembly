// Decompiled with JetBrains decompiler
// Type: SquadStatusData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class SquadStatusData
{
  public List<SquadStatusData.SquadStatusEntry> Data { get; set; }

  public double GetModifier(
    ePlayerSquadStatus expectedSquadStatus,
    ePlayerSquadStatus offeredSquadStatus)
  {
    UnityEngine.Debug.Log((object) $"SM24-1960 - Expected Squad Status: {expectedSquadStatus} Offered Squad Status: {offeredSquadStatus}");
    return this.Data.Where<SquadStatusData.SquadStatusEntry>((Func<SquadStatusData.SquadStatusEntry, bool>) (x => x.ID == expectedSquadStatus.ToString())).FirstOrDefault<SquadStatusData.SquadStatusEntry>().Table.GetModifier(offeredSquadStatus);
  }

  public class SquadStatusEntry
  {
    public string ID { get; set; }

    public SquadStatusData.SquadStatusTable Table { get; set; }
  }

  public class SquadStatusTable
  {
    public double KeyPlayer { get; set; }

    public double FirstTeam { get; set; }

    public double Rotation { get; set; }

    public double Backup { get; set; }

    public double HotProspect { get; set; }

    public double Youngster { get; set; }

    public double GetModifier(ePlayerSquadStatus squadStatus)
    {
      switch (squadStatus)
      {
        case ePlayerSquadStatus.KeyPlayer:
          return this.KeyPlayer;
        case ePlayerSquadStatus.FirstTeam:
          return this.FirstTeam;
        case ePlayerSquadStatus.Rotation:
          return this.Rotation;
        case ePlayerSquadStatus.Backup:
          return this.Backup;
        case ePlayerSquadStatus.HotProspect:
          return this.HotProspect;
        case ePlayerSquadStatus.Youngster:
          return this.Youngster;
        default:
          return 0.0;
      }
    }
  }
}
