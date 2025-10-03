// Decompiled with JetBrains decompiler
// Type: CreateClubBadgeData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CreateClubBadgeData
{
  public const string DefaultName = "SM FC";
  public const string DefaultNameColor = "1F1F1F";
  public byte BadgeStyle;
  public string BadgePrimCol;
  public string BadgeSecCol;
  public byte Motif;
  public string MotifCol;
  public string TeamNameCol;
  public bool IsPreorder;
  public string TeamName = "";

  public CreateClubBadgeData()
  {
    this.BadgeStyle = (byte) 0;
    this.BadgePrimCol = Color.white.ToHex();
    this.BadgeSecCol = Color.white.ToHex();
    this.Motif = (byte) 0;
    this.MotifCol = Color.white.ToHex();
    this.TeamName = "SM FC";
    this.TeamNameCol = "1F1F1F";
  }

  public CreateClubBadgeData(CreateClubBadgeData data)
  {
    this.BadgeStyle = data.BadgeStyle;
    this.BadgePrimCol = data.BadgePrimCol;
    this.BadgeSecCol = data.BadgeSecCol;
    this.Motif = data.Motif;
    this.MotifCol = data.MotifCol;
    this.TeamNameCol = data.TeamNameCol;
    this.IsPreorder = data.IsPreorder;
    this.TeamName = data.TeamName;
  }
}
