// Decompiled with JetBrains decompiler
// Type: DataPackSection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[Flags]
public enum DataPackSection
{
  None = 0,
  Players = 1,
  Clubs = 2,
  Leagues = 4,
  Stadiums = 8,
  Managers = 16, // 0x00000010
  Cups = 32, // 0x00000020
  InternationalTeams = 64, // 0x00000040
  InternationalCups = 128, // 0x00000080
}
