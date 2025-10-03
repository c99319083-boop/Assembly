// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.Achievements.AchievementData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Steamworks.Data;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.Publishing.Achievements;

public class AchievementData
{
  public string Title { get; }

  public string Description { get; }

  public Sprite Icon { get; }

  public bool IsUnlocked { get; }

  public DateTime UnlockTime { get; }

  public float GlobalUnlockPercentage { get; }

  public AchievementData(Achievement achievement)
  {
    this.Title = achievement.Name;
    this.Description = achievement.Description;
    this.IsUnlocked = achievement.State;
    if (this.IsUnlocked)
      this.UnlockTime = achievement.UnlockTime.Value;
    this.GlobalUnlockPercentage = achievement.GlobalUnlocked;
  }

  public static List<AchievementData> GetAchievementsData()
  {
    Array values = Enum.GetValues(typeof (AchievementId));
    List<AchievementData> achievementsData = new List<AchievementData>(values.Length);
    foreach (AchievementId achievementId in values)
    {
      AchievementData achievementData = new AchievementData(new Achievement("Achievement_" + achievementId.ToString()));
      achievementsData.Add(achievementData);
    }
    achievementsData.Sort((Comparison<AchievementData>) ((a, b) => a.IsUnlocked.CompareTo(b.IsUnlocked)));
    return achievementsData;
  }
}
