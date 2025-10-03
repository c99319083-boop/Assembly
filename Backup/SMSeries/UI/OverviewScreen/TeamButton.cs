// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.TeamButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class TeamButton : PanelButton
{
  [SerializeField]
  private Image teamLogo;
  private Club club;
  [Header("Desktop")]
  [SerializeField]
  private PlayerCard topRatedPlayer;
  [SerializeField]
  private RecentFormBar recentForm;

  private void Awake() => this.PopulateButton();

  private void OnEnable()
  {
    CreateClubScreen.OnConfirmChanges += new System.Action(this.PopulateImage);
    this.Populate();
  }

  private void OnDisable() => CreateClubScreen.OnConfirmChanges -= new System.Action(this.PopulateImage);

  private void Populate()
  {
    this.club = Game.clubData(Game.GetCurrentUserClubID());
    this.PopulateImage();
    this.PopulateTopRatedPlayer();
    this.PopulateForm();
  }

  private void PopulateImage()
  {
    ImageController.GetInstance().LoadImage((int) this.club.ID, this.teamLogo, ImageType.Club);
  }

  protected override void OnClickButton() => global::UI.GetInstance().ChangeScreen(9);

  private void PopulateTopRatedPlayer()
  {
    this.topRatedPlayer.Populate(this.club.squad.BestPlayer());
  }

  private void PopulateForm() => this.recentForm.Populate(this.club);
}
