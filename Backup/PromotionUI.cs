// Decompiled with JetBrains decompiler
// Type: PromotionUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class PromotionUI : MonoBehaviour
{
  private void Start()
  {
    this.transform.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickPromoButton));
    this.Populate();
  }

  private async void Populate()
  {
    PromotionUI promotionUi = this;
    PromotionData promotionData = PromotionData.Instance;
    if (promotionData.MainMenuActive)
    {
      promotionUi.transform.Find("AppStoreIcon").GetComponent<Image>().sprite = promotionData.GetAppStoreIcon();
      await PromotionData.CachePromotionAssets();
      promotionUi.transform.Find("GameIcon").GetComponent<Image>().sprite = PromotionData.MainMenuSprite;
    }
    promotionUi.gameObject.SetActive(promotionData.MainMenuActive);
    promotionData = (PromotionData) null;
  }

  private void OnClickPromoButton()
  {
    Application.OpenURL(PromotionData.Instance.MainMenuExternalLink);
  }
}
