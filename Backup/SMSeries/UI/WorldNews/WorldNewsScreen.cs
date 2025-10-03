// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.WorldNews.WorldNewsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.WorldNews;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.WorldNews;

public class WorldNewsScreen : MonoBehaviour
{
  private const int MaxWorldNewsMessages = 35;
  [SerializeField]
  private Transform newsParentPanel;
  [SerializeField]
  private GameObject noData;
  [Header("Prefabs")]
  [SerializeField]
  private GameObject transferStoryPrefab;
  [SerializeField]
  private GameObject competitionStoryPrefab;
  [SerializeField]
  private GameObject awardStoryPrefab;

  private void Awake()
  {
    this.DrawNewsScreen();
    this.TrackScreenViewEvent();
  }

  public void DrawNewsScreen()
  {
    bool flag = Game.instance.managedClub[Game.instance.g_currUser].newsMessages.Count <= 0;
    this.noData.SetActive(flag);
    if (flag)
      return;
    this.DrawMessages(Game.instance.managedClub[Game.instance.g_currUser].newsMessages);
  }

  private void DrawMessages(List<Message> messages)
  {
    for (int index = messages.Count - 1; index >= 0 && messages.Count - index <= 35; --index)
      this.DisplayMessage(messages[index]);
  }

  private void DisplayMessage(Message msg)
  {
    if (msg.SubType == MessageSubType.Player)
      this.DrawPlayerHeadline(msg);
    else if (Messages.CheckIfAwardMessage(msg.TemplateID))
      this.DrawAwardHeadline(msg);
    else
      this.DrawCompetitionHeadline(msg);
    msg.Read = true;
  }

  private void DrawPlayerHeadline(Message message)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.transferStoryPrefab, this.newsParentPanel);
    gameObject.GetComponent<WorldTransferStory>().Draw(message);
    gameObject.SetActive(true);
  }

  private void DrawCompetitionHeadline(Message message)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.competitionStoryPrefab, this.newsParentPanel);
    gameObject.GetComponent<WorldCompetitionStory>().Draw(message);
    gameObject.SetActive(true);
  }

  private void DrawAwardHeadline(Message message)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.awardStoryPrefab, this.newsParentPanel);
    gameObject.GetComponent<WorldAwardStory>().Draw(message);
    gameObject.SetActive(true);
  }

  private void TrackScreenViewEvent()
  {
    if (global::UI.Mode == GameMode.Club)
      AnalyticsController.LogEvent("visitWorldNews");
    else
      AnalyticsController.LogEvent("visitIntWorldNews");
  }
}
