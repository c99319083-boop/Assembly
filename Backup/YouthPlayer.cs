// Decompiled with JetBrains decompiler
// Type: YouthPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Diagnostics;

#nullable disable
[DebuggerDisplay("{PlayerData.Name} ({PlayerId}) - AvailableToSign: {IsAvailableToSign}")]
public class YouthPlayer
{
  public int PlayerId => this.PlayerData.Id;

  public PlayerData PlayerData { get; set; }

  public DateTime AvailableToSignDate { get; set; }

  public bool IsAvailableToSign => Game.instance.CurrentDate >= this.AvailableToSignDate.Date;

  public YouthPlayer(PlayerData playerData, DateTime availableToSignDate)
  {
    this.PlayerData = playerData;
    this.AvailableToSignDate = availableToSignDate;
  }

  public YouthPlayer()
  {
  }
}
