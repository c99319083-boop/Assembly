// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.VIPPurchaseModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Shop;

public class VIPPurchaseModal : MonoBehaviour
{
  [SerializeField]
  private VIPProductPanel vipProduct;
  [SerializeField]
  private Button continueBtn;

  private void Awake()
  {
    this.vipProduct.PopulateProduct();
    this.continueBtn.onClick.AddListener(new UnityAction(this.OnClickContinueButton));
    AudioController.Instance.PlayBigPurchaseSFX();
  }

  private void OnClickContinueButton() => ModalController.Instance().CloseAllModals();
}
