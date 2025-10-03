// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.GameModeButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class GameModeButton : PanelButton
{
  [SerializeField]
  private GameMode modeToSwitchTo;
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private Sprite noTeamSprite;

  private void Awake() => this.PopulateButton();

  private void OnEnable() => this.PopulateTeamImage();

  private void PopulateTeamImage()
  {
    if (this.modeToSwitchTo == GameMode.International)
    {
      if (Game.instance.ManagesInternationalTeam)
        ImageController.GetInstance().LoadInternationalTeamImage(Game.instance.CurrentManagedInternationalTeam, this.teamImage);
      else
        this.teamImage.sprite = this.noTeamSprite;
    }
    else
      ImageController.GetInstance().LoadImage((int) Game.instance.CurrentManagedClubId, this.teamImage, ImageType.Club);
  }

  protected override void OnClickButton()
  {
    if (this.modeToSwitchTo == GameMode.International && !Game.instance.ManagesInternationalTeam)
    {
      if (CustomerDataController.Instance.IsVIPUser)
        ModalController.Instance().ShowInternationalTeamSelectModal();
      else
        ModalController.Instance().ShowInternationalJobOffersModal();
    }
    else
      global::UI.SwitchMode(this.modeToSwitchTo);
  }
}
