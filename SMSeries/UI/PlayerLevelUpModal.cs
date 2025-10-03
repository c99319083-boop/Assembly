// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PlayerLevelUpModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class PlayerLevelUpModal : MonoBehaviour
{
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private RatingIcon oldRating;
  [SerializeField]
  private RatingIcon newRating;
  [SerializeField]
  private Button confirmButton;
  [SerializeField]
  private Animation levelUpAnimation;
  private List<PlayerData> levelledUpPlayers;

  private void Awake()
  {
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmButton));
  }

  public void Populate(List<PlayerData> levelledUpPlayers)
  {
    this.levelledUpPlayers = levelledUpPlayers;
    this.PopulateForPlayer(levelledUpPlayers[0]);
  }

  private void PopulateForPlayer(PlayerData playerData)
  {
    this.playerCard.Populate(playerData);
    this.oldRating.Populate((float) (playerData.DisplayRating - 1));
    this.newRating.Populate((float) playerData.DisplayRating);
    this.levelUpAnimation.Play();
    this.levelledUpPlayers.Remove(playerData);
  }

  private void OnClickConfirmButton()
  {
    if (this.levelledUpPlayers.Count > 0)
      this.PopulateForPlayer(this.levelledUpPlayers[0]);
    else
      ModalController.Instance().CloseModal();
  }
}
