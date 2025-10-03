// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.PromoInfoButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class PromoInfoButton : MonoBehaviour
{
  [SerializeField]
  private TMP_Text eventTitle;

  private void Awake() => this.Populate();

  private async void Populate()
  {
    PromoInfoButton promoInfoButton = this;
    AsyncResult<PromoEvent> eventData = await PromoEventConfig.GetEventData();
    if ((Object) promoInfoButton == (Object) null || (Object) promoInfoButton.gameObject == (Object) null)
      return;
    if (eventData.IsSuccess)
    {
      promoInfoButton.SetTitle(Translation.GetText(eventData.Result.Title));
      promoInfoButton.GetComponent<Button>().onClick.AddListener(new UnityAction(promoInfoButton.OnClickPromoButton));
    }
    promoInfoButton.gameObject.SetActive(eventData.IsSuccess);
  }

  private void SetTitle(string title)
  {
    if (!((Object) this.eventTitle != (Object) null))
      return;
    this.eventTitle.SetText(title);
  }

  public void OnClickPromoButton() => ModalController.Instance().ShowPromoEventModal();
}
