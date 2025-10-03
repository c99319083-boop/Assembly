// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SeasonAwardPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class SeasonAwardPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private Image playerImage;
  [SerializeField]
  private Image playerNationality;
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private TMP_Text awardName;
  private int playerId;

  public void Populate(AwardType awardType, string seasonId)
  {
    eLeagueDataId leagueDataId = Club.GetLeagueDataId(Game.instance.CurrentManagedClubId);
    AwardsContainer leagueSeasonAward = App.instance.GetLeagueSeasonAward(awardType, seasonId, leagueDataId);
    bool flag = leagueSeasonAward != null;
    this.gameObject.SetActive(true);
    if (flag)
    {
      this.playerId = leagueSeasonAward.playerid;
      PlayerData playerData = Game.playerData(leagueSeasonAward.playerid);
      this.playerName.SetText(playerData.ShortName);
      ImageController.GetInstance().LoadImage(playerData.Id, this.playerImage, ImageType.Player);
      this.playerNationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(playerData.CountryData().Code);
      ImageController.GetInstance().LoadImage((int) playerData.ClubId, this.teamImage, ImageType.Club);
      this.GetComponent<Button>().onClick.RemoveAllListeners();
      this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickAward));
    }
    else
      this.playerName.SetText(Translation.GetText("tba"));
    this.awardName.SetText(Awards.GetAwardName(awardType));
    this.playerNationality.enabled = flag;
    this.teamImage.enabled = flag;
  }

  private void OnClickAward() => ModalController.Instance().ShowPlayerProfileModal(this.playerId);
}
