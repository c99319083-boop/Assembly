// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.EventTypeID
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

[Flags]
public enum EventTypeID
{
  None = 0,
  All = -1, // 0xFFFFFFFF
  GoalsScoredRewards = 1,
  MatchWinRewards = 2,
  DoubleTraining = 4,
  PreReg = 8,
}
