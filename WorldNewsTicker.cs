// Decompiled with JetBrains decompiler
// Type: WorldNewsTicker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class WorldNewsTicker : Ticker
{
  public const string PromoEventColour = "<color=#FFB500>";
  public const string StoryDivider = "<color=#ACD2F8>    |    </color>";
  public const int MinWorldNewsMessages = 5;
  public const int MaxWorldNewsMessages = 10;

  protected override void Awake()
  {
    base.Awake();
    this.PopulateOnClick();
  }

  private void PopulateOnClick()
  {
    Button component = this.transform.GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowWorldNewsModal()));
  }

  private void OnEnable()
  {
    this.GetNewsStories();
    this.AssignStartPositions();
  }

  private void GetNewsStories()
  {
    if (Game.instance.managedClub[Game.instance.g_currUser].newsMessages == null)
      return;
    List<Message> newsMessages = Game.instance.managedClub[Game.instance.g_currUser].newsMessages;
    int num = newsMessages.Count <= 0 ? 1 : 0;
    string str = "";
    if (num == 0)
    {
      List<Message> source = new List<Message>();
      for (int index = newsMessages.Count - 1; index >= 0; --index)
      {
        if (newsMessages[index].MessageWithinLastMonth || source.Count < 5)
        {
          source.Add(newsMessages[index]);
          if (source.Count > 10)
            break;
        }
      }
      for (int index = 0; index < 10; ++index)
      {
        if (source.ElementAtOrDefault<Message>(index - 1) != null)
        {
          Message message = source[index - 1];
          str = $"{str}<color=#ACD2F8>    |    </color>{message.title}";
        }
      }
    }
    else
      str = $"{$"{Translation.GetText("NoInboxMessages")}<color=#ACD2F8>    |    </color>{Translation.GetText("NoInboxMessages")}"}<color=#ACD2F8>    |    </color>{Translation.GetText("NoInboxMessages")}";
    this.rectOne.GetComponent<TMP_Text>().text = str;
    this.rectTwo.GetComponent<TMP_Text>().text = str;
  }
}
