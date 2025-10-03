// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.EditClubButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class EditClubButton : PanelButton
{
  private void Awake()
  {
    if (App.instance.IsCreateClubSave)
      this.PopulateButton();
    this.gameObject.SetActive(App.instance.IsCreateClubSave);
  }

  protected override void OnClickButton()
  {
    if (global::UI.Mode == GameMode.International)
      global::UI.SwitchMode(GameMode.Club);
    ModalController.Instance().ShowEditClubModal();
  }
}
