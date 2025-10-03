// Decompiled with JetBrains decompiler
// Type: CrossPromoModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class CrossPromoModal : InternalAdModal
{
  [SerializeField]
  private Image promoBackground;
  [SerializeField]
  private Image appStoreIcon;
  private PromotionData promotionData;

  public static bool ShouldModalTrigger()
  {
    PromotionData instance = PromotionData.Instance;
    return (instance == null ? 0 : (instance.ModalActive ? 1 : 0)) != 0;
  }

  private void OnEnable()
  {
    this.promotionData = PromotionData.Instance;
    if (this.promotionData == null)
      return;
    this.PopulatePromoModal();
  }

  private void PopulatePromoModal()
  {
    this.promoBackground.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickModal));
    this.promoBackground.sprite = PromotionData.ModalSprite;
    this.appStoreIcon.sprite = this.promotionData.GetAppStoreIcon();
  }

  private void OnClickModal() => Application.OpenURL(this.promotionData.ModalExternalLink);
}
