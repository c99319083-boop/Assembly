// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.Achievements.AchievementController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace SMSeries.Publishing.Achievements;

public abstract class AchievementController : MonoBehaviour
{
  private Array achievementIds;

  public Array AchievementIds
  {
    get
    {
      if (this.achievementIds == null)
        this.achievementIds = Enum.GetValues(typeof (AchievementId));
      return this.achievementIds;
    }
  }

  protected virtual void Awake()
  {
    EventManager.Instance.Subscribe<OnUnlockAchievementEvent>(new Action<OnUnlockAchievementEvent>(this.OnUnlockAchievement));
  }

  protected virtual void OnDestroy()
  {
    EventManager.Instance.Unsubscribe<OnUnlockAchievementEvent>(new Action<OnUnlockAchievementEvent>(this.OnUnlockAchievement));
  }

  private void OnUnlockAchievement(OnUnlockAchievementEvent eventArgs)
  {
    this.UnlockAchievement(eventArgs.AchievementId);
  }

  protected abstract void UnlockAchievement(AchievementId achievementId);
}
