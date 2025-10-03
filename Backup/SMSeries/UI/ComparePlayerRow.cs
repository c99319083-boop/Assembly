// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ComparePlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class ComparePlayerRow : MonoBehaviour
{
  public static Action<PlayerData> OnClickComparePlayer;
  [SerializeField]
  private PlayerPosition playerPosition;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private RatingIcon ratingIcon;
  [SerializeField]
  private TMP_Text age;
  [SerializeField]
  private TMP_Text value;
  [SerializeField]
  private Button compareButton;
  private PlayerData playerData;

  private void Awake()
  {
    this.compareButton.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickCompareButton));
  }

  public void Populate(PlayerData playerData)
  {
    this.playerData = playerData;
    this.playerPosition.Populate(playerData.FavouredPosition());
    this.playerName.SetText(playerData.Name);
    this.age.SetText("{0}", (float) playerData.Age);
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(playerData.CountryData().Code);
    this.value.text = MonetaryHelpers.GetValueText((double) playerData.Value);
    this.ratingIcon.Populate((float) playerData.DisplayRating);
  }

  private void OnClickCompareButton()
  {
    Action<PlayerData> clickComparePlayer = ComparePlayerRow.OnClickComparePlayer;
    if (clickComparePlayer == null)
      return;
    clickComparePlayer(this.playerData);
  }
}
