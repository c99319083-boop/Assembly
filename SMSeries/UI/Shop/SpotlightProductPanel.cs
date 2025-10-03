// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.SpotlightProductPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Shop;

public class SpotlightProductPanel : ProductPanel
{
  [SerializeField]
  private TMP_Text countdownText;
  [SerializeField]
  private List<PlayerCard> playerCards;

  private void OnEnable()
  {
    SpotlightController.Instance.OnSpotlightSeedChanged += new System.Action(this.PopulatePlayers);
  }

  private void OnDisable()
  {
    SpotlightController.Instance.OnSpotlightSeedChanged -= new System.Action(this.PopulatePlayers);
  }

  public override void PopulateProduct(FirebaseProduct product)
  {
    this.PopulateProductImage(product.Image);
    this.PopulateBackgroundImage(product.Style);
    this.PopulatePlayers();
    this.PopulateInfoBanner(product.InfoBanner);
  }

  private void Update()
  {
    TMP_Text countdownText = this.countdownText;
    TimeSpan timeUntilRefresh = SpotlightController.TimeUntilRefresh;
    double minutes = (double) timeUntilRefresh.Minutes;
    timeUntilRefresh = SpotlightController.TimeUntilRefresh;
    double seconds = (double) timeUntilRefresh.Seconds;
    countdownText.SetText("{0:00}:{1:00}", (float) minutes, (float) seconds);
  }

  private void PopulatePlayers()
  {
    SpotlightController.Instance.RefreshMainSpotlightIfNeeded();
    List<int> spotlightPlayerIds = SpotlightPlayers.GetCurrentSpotlightPlayerIDs();
    for (int index = 0; index < this.playerCards.Count; ++index)
    {
      PlayerData personData = Game.playerData(spotlightPlayerIds[index]);
      this.playerCards[index].Populate(personData);
    }
  }

  protected override void OnClickProduct()
  {
    ShopModalController.Instance.DrawShopScreen(ShopModalController.ScreenTypes.Spotlight);
  }
}
