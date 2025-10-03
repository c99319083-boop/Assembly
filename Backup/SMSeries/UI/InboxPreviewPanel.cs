// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.InboxPreviewPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class InboxPreviewPanel : MonoBehaviour
{
  [SerializeField]
  [Range(3f, 10f)]
  private int messageCount = 5;
  [SerializeField]
  private InboxPreviewRow helperRow;
  [SerializeField]
  private NotificationCountIcon notificationCountIcon;
  private Transform parent;
  private int firstMessageId = -1;

  private void Awake()
  {
    this.parent = this.helperRow.transform.parent;
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickPanel));
  }

  private void OnEnable()
  {
    Messages.OnDeleteMessage += new System.Action(this.Populate);
    this.Populate();
  }

  private void OnDisable() => Messages.OnDeleteMessage -= new System.Action(this.Populate);

  private void Populate()
  {
    this.PopulateMessages(Game.instance.CurrentManagedClub.GetRecentMessages(this.messageCount));
    this.notificationCountIcon.Populate(Messages.UnreadMessageCount);
  }

  private void PopulateMessages(List<Message> messages)
  {
    int childCount = this.parent.childCount;
    for (int index = 0; index < messages.Count; ++index)
    {
      (index >= childCount ? UnityEngine.Object.Instantiate<InboxPreviewRow>(this.helperRow, this.parent) : this.parent.GetChild(index).GetComponent<InboxPreviewRow>()).Populate(messages[index]);
      if (index == 0)
        this.firstMessageId = messages[index].MessageId;
    }
    this.DisableUnusedRows(messages.Count, childCount);
  }

  private void DisableUnusedRows(int messageCount, int childCount)
  {
    if (messageCount >= childCount)
      return;
    for (int index = messageCount; index < childCount; ++index)
      this.parent.GetChild(index).gameObject.SetActive(false);
  }

  private void OnClickPanel() => global::UI.GetInstance().ChangeScreen(26, (object) this.firstMessageId);
}
