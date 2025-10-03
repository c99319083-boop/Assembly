// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.InboxPreviewRow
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

public class InboxPreviewRow : MonoBehaviour
{
  [SerializeField]
  private Sprite unreadSprite;
  [SerializeField]
  private Sprite readSprite;
  [SerializeField]
  private Image readIcon;
  [SerializeField]
  private TMP_Text previewText;
  private int messageID;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OpenMessage));
  }

  private void OnEnable() => InboxScreen.OnMessageRead += new Action<int>(this.OnMessageRead);

  private void OnDisable() => InboxScreen.OnMessageRead -= new Action<int>(this.OnMessageRead);

  private void OnMessageRead(int messageID)
  {
    if (this.messageID != messageID)
      return;
    this.readIcon.sprite = this.readSprite;
  }

  public void Populate(Message message)
  {
    this.messageID = message.MessageId;
    this.readIcon.sprite = message.Read ? this.readSprite : this.unreadSprite;
    this.previewText.text = message.title;
    this.gameObject.SetActive(true);
  }

  private void OpenMessage() => global::UI.GetInstance().ChangeScreen(26, (object) this.messageID);
}
