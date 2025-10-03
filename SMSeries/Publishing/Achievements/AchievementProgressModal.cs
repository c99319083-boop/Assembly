// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.Achievements.AchievementProgressModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.Publishing.Achievements;

public class AchievementProgressModal : MonoBehaviour
{
  [SerializeField]
  private AchievementProgressRow helperRow;
  private List<AchievementData> achievements;

  private void Awake()
  {
    this.achievements = AchievementData.GetAchievementsData();
    this.PopulateAchievements();
  }

  private void PopulateAchievements()
  {
    for (int index = 0; index < this.achievements.Count; ++index)
      Object.Instantiate<AchievementProgressRow>(this.helperRow, this.helperRow.transform.parent).Populate(this.achievements[index]);
    this.helperRow.gameObject.SetActive(false);
  }
}
