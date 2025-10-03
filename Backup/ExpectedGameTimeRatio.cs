// Decompiled with JetBrains decompiler
// Type: ExpectedGameTimeRatio
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public abstract class ExpectedGameTimeRatio
{
  private PlayerData _playerData;

  protected abstract float GetMinExpectedGameTimeRatio(ePlayerSquadStatus status);

  protected abstract float GetMaxExpectedGameTimeRatio(ePlayerSquadStatus status);

  public ExpectedGameTimeRatio(PlayerData playerData) => this._playerData = playerData;

  public float CalculateMinExpectedGameTimeRatio(ePlayerSquadStatus status, bool useHiddenAttrs = true)
  {
    float expectedGameTimeRatio = this.GetMinExpectedGameTimeRatio(status);
    if (useHiddenAttrs)
      expectedGameTimeRatio -= this.GetGameTimeRatioLeeway();
    return Math.Max(expectedGameTimeRatio, 0.0f);
  }

  public float CalculateMaxExpectedGameTimeRatio(ePlayerSquadStatus status, bool useHiddenAttrs = true)
  {
    float expectedGameTimeRatio = this.GetMaxExpectedGameTimeRatio(status);
    if (useHiddenAttrs)
      expectedGameTimeRatio += this.GetGameTimeRatioLeeway();
    return expectedGameTimeRatio;
  }

  private float GetGameTimeRatioLeeway()
  {
    return (float) ((double) (10 - (int) this._playerData.AmbitionValue + (int) this._playerData.LoyaltyValue) / 2.0 / 100.0);
  }
}
