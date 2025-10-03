// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.GoldBalancePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.UI;

public class GoldBalancePanel : BalancePanel
{
  protected override void OnEnable()
  {
    base.OnEnable();
    CustomerDataController.OnCreditBalanceChanged += new System.Action(((BalancePanel) this).OnBalanceChanged);
    this.OnBalanceChanged();
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    CustomerDataController.OnCreditBalanceChanged -= new System.Action(((BalancePanel) this).OnBalanceChanged);
  }

  protected override void OnClickPanel()
  {
    ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Gold);
  }

  protected override void OnBalanceChanged()
  {
    this.SetValues((float) CustomerDataController.Instance.GoldBalance);
  }

  protected override void SetTextFormatted(int value)
  {
    this.SetText(MonetaryHelpers.GetValueString((double) value));
  }
}
