// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScheduleScreen.CancelFriendlyCell
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ScheduleScreen;

public class CancelFriendlyCell : FixtureCell
{
  [SerializeField]
  private Image opponentImage;
  [SerializeField]
  private TMP_Text opponentName;
  [SerializeField]
  private Button button;
  private Fixture fixture;
  private string cellId;
  private short teamID;

  private void OnEnable()
  {
    EventManager.Instance.Subscribe<OnFriendlyCancelledEvent>(new Action<OnFriendlyCancelledEvent>(this.OnCancelFriendly));
  }

  private void OnDisable()
  {
    EventManager.Instance.Unsubscribe<OnFriendlyCancelledEvent>(new Action<OnFriendlyCancelledEvent>(this.OnCancelFriendly));
  }

  public void Populate(string cellId, short teamID, Fixture fixture)
  {
    this.cellId = cellId;
    this.teamID = teamID;
    this.fixture = fixture;
    this.PopulateOppponent();
    this.button.onClick.AddListener(new UnityAction(this.OnClickCancelFriendly));
  }

  private void PopulateOppponent()
  {
    if (this.fixture.IsInternationalMode)
      this.PopulateInternational();
    else
      this.PopulateClub();
  }

  private void PopulateInternational()
  {
    CountryAssociationID key = (CountryAssociationID) this.fixture.OpponentId(this.teamID);
    InternationalTeam internationalTeam = Game.instance.g_InternationalTeam[key];
    this.opponentName.text = internationalTeam.ShortName;
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.opponentImage);
  }

  private void PopulateClub()
  {
    short num = this.fixture.OpponentId(this.teamID);
    this.opponentName.text = Club.GetShortName(num);
    ImageController.GetInstance().LoadImage((int) num, this.opponentImage, ImageType.Club);
  }

  private void OnClickCancelFriendly()
  {
    string text1 = Translation.GetText("cancel");
    string text2 = Translation.GetText("are-you-sure");
    ModalController.Instance().ShowConfirmModal(text1, text2, new System.Action(this.OnClickConfirm));
  }

  private void OnClickConfirm()
  {
    ModalController.Instance().CloseAllModals();
    if (!PreSeason.CancelFixture(this.fixture))
      return;
    EventManager.Instance.Trigger<OnFriendlyCancelledEvent>(new OnFriendlyCancelledEvent(this.fixture));
  }

  public void ManyMatch_ForceCancel()
  {
    EventManager.Instance.Trigger<OnFriendlyCancelledEvent>(new OnFriendlyCancelledEvent(this.fixture));
  }

  private void OnCancelFriendly(OnFriendlyCancelledEvent eventArgs)
  {
    if (!(eventArgs.Fixture.Time.ToString("dd-MM-yyyy") == this.cellId))
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }
}
