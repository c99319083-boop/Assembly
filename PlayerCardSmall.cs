// Decompiled with JetBrains decompiler
// Type: PlayerCardSmall
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class PlayerCardSmall : PlayerCard
{
  [Header("Name & Image")]
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private Image playerImage;
  [Header("Team & Nationality")]
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamLogo;
  [SerializeField]
  private Image nationalityLogo;
  [Header("Age")]
  [SerializeField]
  private TMP_Text playerAge;
  [Header("Rating")]
  [SerializeField]
  private RatingIcon playerRating;
  [Header("Value")]
  [SerializeField]
  private TMP_Text playerValue;
  [Header("Position")]
  [SerializeField]
  private Image playerPositionImage;
  [SerializeField]
  private TMP_Text playerPosition;
  private int playerID;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickPlayerCard));
  }

  private void OnClickPlayerCard()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.playerID);
  }

  public override void Populate(PlayerData playerData)
  {
    this.playerID = playerData.Id;
    this.PopulateBasicInfo(playerData);
    this.PopulateClub(playerData.ClubId);
  }

  public override void Populate(YouthPlayer youthPlayer)
  {
    this.playerID = youthPlayer.PlayerData.Id;
    this.PopulateBasicInfo(youthPlayer.PlayerData);
    this.PopulateClub(Game.instance.CurrentManagedClubId);
    this.teamName.SetTextTranslated("youth-academy");
    this.GetComponent<Button>().interactable = false;
  }

  private void PopulateBasicInfo(PlayerData playerData)
  {
    this.playerName.SetText(playerData.ShortName);
    ImageController.GetInstance().LoadImage(playerData.Id, this.playerImage, ImageType.Player);
    string code = playerData.CountryData().Code;
    this.nationalityLogo.sprite = CountryFlagImageController.GetInstance().GetFlagImage(code);
    this.playerAge.SetText("{0}", (float) playerData.Age);
    this.playerRating.Populate((float) playerData.DisplayRating);
    this.playerValue.SetText(MonetaryHelpers.GetValueText((double) playerData.Value));
    this.PopulatePosition(playerData.FavouredPosition());
  }

  private void PopulatePosition(int position)
  {
    this.playerPosition.SetText(Helpers.GetPlayerPositionString(position));
    this.playerPositionImage.color = Helpers.GetPositionColour(position);
  }

  private void PopulateClub(short clubID)
  {
    if (clubID != (short) -1)
    {
      this.teamLogo.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
      {
        ModalController.Instance().CloseAllModals();
        global::UI.GetInstance().DrawClubScreen(clubID);
      }));
      ImageController.GetInstance().LoadImage((int) clubID, this.teamLogo, ImageType.Club);
      this.teamLogo.enabled = true;
    }
    if (clubID != (short) -1)
    {
      this.teamName.SetText(Club.GetShortName(clubID));
      Button component;
      if (!this.teamName.TryGetComponent<Button>(out component))
        return;
      component.onClick.AddListener((UnityAction) (() =>
      {
        ModalController.Instance().CloseAllModals();
        global::UI.GetInstance().DrawClubScreen(clubID);
      }));
    }
    else
      this.teamName.SetText(Translation.GetText("free-agent"));
  }
}
