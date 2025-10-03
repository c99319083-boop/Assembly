// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.NewsFeedRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.Publishing.NewsFeed;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class NewsFeedRow : MonoBehaviour
{
  public System.Action onClickRow;
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private TMP_Text date;
  [SerializeField]
  private Image image;
  [SerializeField]
  private Button button;
  [SerializeField]
  private bool isDetailModal;
  [SerializeField]
  private GameObject newsFeedStoryModal;
  private NewsFeedDataEntry entry;

  private void Awake() => this.button.onClick.AddListener(new UnityAction(this.OnClickRow));

  public async Task Populate(NewsFeedDataEntry entry)
  {
    NewsFeedRow newsFeedRow = this;
    newsFeedRow.entry = entry;
    newsFeedRow.title.SetText(entry.Category);
    newsFeedRow.description.SetText(entry.Title);
    DateTime dateTime = Constants.UnixEpochTime.AddMilliseconds((double) entry.Date);
    newsFeedRow.date.SetText(dateTime.NumericDate());
    Sprite spriteFromFilePath = await RemoteTexture.CreateSpriteFromFilePath(entry.ImageURL, "image_" + entry.Category.ToLower());
    if ((UnityEngine.Object) newsFeedRow == (UnityEngine.Object) null || (UnityEngine.Object) newsFeedRow.gameObject == (UnityEngine.Object) null)
      global::UI.GetInstance().HideGenericLoading();
    else
      newsFeedRow.image.sprite = spriteFromFilePath;
  }

  private void OnClickRow()
  {
    if (this.isDetailModal)
      Application.OpenURL(this.entry.LinkURL);
    else
      ModalController.Instance().DisplayModal(this.newsFeedStoryModal).GetComponent<NewsFeedRow>().Populate(this.entry);
  }
}
