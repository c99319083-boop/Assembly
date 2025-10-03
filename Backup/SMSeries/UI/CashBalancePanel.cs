// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CashBalancePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Text;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class CashBalancePanel : BalancePanel
{
  private StringBuilder stringBuilder = new StringBuilder();

  protected override void OnEnable()
  {
    base.OnEnable();
    ManagedClub.OnCashBalanceChanged += new System.Action(((BalancePanel) this).OnBalanceChanged);
    this.OnBalanceChanged();
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    ManagedClub.OnCashBalanceChanged -= new System.Action(((BalancePanel) this).OnBalanceChanged);
  }

  protected override void Update()
  {
    if (!this.isAnimating)
      return;
    this.animationTimer += Time.deltaTime;
    float t = Mathf.Clamp01(this.animationTimer / this.animationDuration);
    int amount = Mathf.RoundToInt(Mathf.Lerp(this.cachedBalance, this.targetBalance, t));
    this.SetTextSimple(amount);
    if ((double) t < 1.0)
      return;
    this.cachedBalance = this.targetBalance;
    this.SetTextFormatted(amount);
    this.isAnimating = false;
  }

  protected override void OnClickPanel()
  {
    if (CustomerDataController.Instance.CashTokenBalance > 0)
      ModalController.Instance().ShowConsumeCashTokenModal();
    else
      ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Cash);
  }

  protected override void OnBalanceChanged()
  {
    this.SetText(MonetaryHelpers.GetValueTextPrecise(Game.instance.CurrentManagedClub.Balance));
  }

  protected override void SetTextFormatted(int value)
  {
    this.SetText(MonetaryHelpers.GetValueTextPrecise((double) value));
  }

  private void SetTextSimple(int amount)
  {
    this.stringBuilder.Clear();
    if (amount >= 1000000)
      this.stringBuilder.AppendFormat("{0:0.#}M", (object) (float) ((double) amount / 1000000.0));
    else if (amount >= 1000)
      this.stringBuilder.AppendFormat("{0:0.#}K", (object) (float) ((double) amount / 1000.0));
    else
      this.stringBuilder.Append(amount);
    this.SetText(this.stringBuilder.ToString());
  }
}
