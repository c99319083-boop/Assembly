// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.ShopButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class ShopButton : PanelButton
{
  private void Awake() => this.PopulateButton();

  protected override void OnClickButton()
  {
    ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Front);
  }
}
