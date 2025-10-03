// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.SpotlightButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class SpotlightButton : PanelButton
{
  [SerializeField]
  [Range(2f, 10f)]
  private int displayInterval;
  [SerializeField]
  private CarouselController carousel;
  [SerializeField]
  private List<PlayerCard> playerCards;
  private List<int> cachedPlayerIDs = new List<int>();

  private void Awake()
  {
    this.PopulatePlayerCards();
    this.PopulateButton();
  }

  private void Start() => this.carousel.Populate(this.displayInterval);

  private void OnEnable()
  {
    SpotlightController.Instance.OnSpotlightSeedChanged += new System.Action(this.Validate);
    if (this.cachedPlayerIDs.Count <= 0)
      return;
    this.Validate();
  }

  private void OnDisable()
  {
    SpotlightController.Instance.OnSpotlightSeedChanged -= new System.Action(this.Validate);
  }

  private void Validate()
  {
    List<int> spotlightPlayerIds = SpotlightPlayers.GetCurrentSpotlightPlayerIDs();
    for (int index = 0; index < this.cachedPlayerIDs.Count; ++index)
    {
      if (this.cachedPlayerIDs[index] != spotlightPlayerIds[index])
      {
        this.PopulatePlayerCards();
        break;
      }
    }
  }

  private void PopulatePlayerCards()
  {
    SpotlightController.Instance.RefreshMainSpotlightIfNeeded();
    List<int> spotlightPlayerIds = SpotlightPlayers.GetCurrentSpotlightPlayerIDs();
    this.cachedPlayerIDs = spotlightPlayerIds;
    for (int index = 0; index < this.playerCards.Count; ++index)
      this.PopulatePlayerCard(this.playerCards[index], spotlightPlayerIds[index]);
  }

  private void PopulatePlayerCard(PlayerCard playerCard, int playerID)
  {
    PlayerData personData = Game.playerData(playerID);
    playerCard.Populate(personData);
  }

  protected override void OnClickButton()
  {
    ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Spotlight);
  }
}
