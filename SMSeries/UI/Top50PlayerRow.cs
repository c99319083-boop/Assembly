// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Top50PlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class Top50PlayerRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text number;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private Image playerImage;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private Button viewButton;
  private AwardsContainer award;

  public void Populate(int counter, AwardsContainer award)
  {
    this.award = award;
    PlayerData playerData = Game.playerData(award.playerid);
    this.number.SetText("#{0}", (float) counter);
    this.playerName.SetText(playerData.FullName);
    ImageController.GetInstance().LoadImage(award.playerid, this.playerImage, ImageType.Player);
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(playerData.CountryData().Code);
    this.PopulateTeam();
    this.viewButton.onClick.AddListener(new UnityAction(this.OnClickViewButton));
    this.gameObject.SetActive(true);
  }

  private void PopulateTeam()
  {
    if (this.award.clubid != (short) -1)
    {
      this.teamName.SetText(Club.GetName(this.award.clubid));
      ImageController.GetInstance().LoadImage((int) this.award.clubid, this.teamImage, ImageType.Club);
    }
    else
      this.teamName.SetText(Translation.GetText("free-agent"));
  }

  private void OnClickViewButton()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.award.playerid);
  }
}
