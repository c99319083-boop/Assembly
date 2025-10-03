// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.Achievements.AchievementProgressRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.Publishing.Achievements;

public class AchievementProgressRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private Image icon;
  [Header("Unlocked")]
  [SerializeField]
  private GameObject completeIndicator;
  [SerializeField]
  private TMP_Text unlockTime;

  public void Populate(AchievementData achievementData)
  {
    this.title.SetText(achievementData.Title);
    this.description.SetText(achievementData.Description);
    this.completeIndicator.SetActive(achievementData.IsUnlocked);
    if (!achievementData.IsUnlocked)
      return;
    this.unlockTime.SetText(achievementData.UnlockTime.AbbrvDateTimeOfDay());
  }
}
