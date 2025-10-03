// Decompiled with JetBrains decompiler
// Type: SpotlightRefreshModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class SpotlightRefreshModal : MonoBehaviour
{
  public static bool modalActive;
  [SerializeField]
  private Button shopButton;
  [SerializeField]
  private TMP_Text hint;
  [SerializeField]
  private List<PlayerCard> playerCards;

  public static bool ShouldModalTrigger() => SpotlightController.Instance.showSpotlightRefreshModal;

  private void OnEnable()
  {
    this.Populate();
    SpotlightController.Instance.OnSpotlightSeedChanged += new System.Action(this.PopulatePlayerCards);
    SpotlightController.Instance.showSpotlightRefreshModal = false;
  }

  private void OnDisable()
  {
    SpotlightController.Instance.OnSpotlightSeedChanged -= new System.Action(this.PopulatePlayerCards);
    SpotlightRefreshModal.modalActive = false;
  }

  private void Populate()
  {
    this.hint.SetText(Translation.GetText("tut-definition-O4-a").Replace("{SM Credits}", Translation.GetText("upgrades-sm-credits")));
    this.PopulatePlayerCards();
    this.shopButton.onClick.AddListener(new UnityAction(this.OnClickShopButton));
  }

  private void PopulatePlayerCards()
  {
    List<int> spotlightPlayerIds = SpotlightPlayers.GetCurrentSpotlightPlayerIDs();
    for (int index = 0; index < this.playerCards.Count; ++index)
    {
      PlayerData personData = Game.playerData(spotlightPlayerIds[index]);
      this.playerCards[index].Populate(personData);
    }
  }

  private void OnClickShopButton()
  {
    ModalController.Instance().CloseModal();
    ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Spotlight);
  }
}
