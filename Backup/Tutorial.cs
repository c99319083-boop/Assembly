// Decompiled with JetBrains decompiler
// Type: Tutorial
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class Tutorial : MonoBehaviour
{
  public void InitTutorialModal(List<string> toolTipLines, bool firstTime = true)
  {
    int gCurrentscreen = global::UI.GetInstance().g_currentscreen;
    this.transform.Find("BottomPanel/Panel/ConfirmBtn/Text").GetComponent<Text>().text = Translation.GetText("confirm");
    this.transform.Find("BottomPanel/Panel/ConfirmBtn").GetComponent<Button>().onClick.RemoveAllListeners();
    this.transform.Find("BottomPanel/Panel/ConfirmBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().CloseModal()));
    if (firstTime)
      this.transform.Find("BottomPanel/Panel/ConfirmBtn").GetComponent<Button>().interactable = false;
    else
      this.transform.Find("BottomPanel/Panel/ConfirmBtn").GetComponent<Button>().interactable = true;
    this.transform.Find("BottomPanel/Panel/SkipButton/Text").GetComponent<Text>().text = Translation.GetText("manager-handbook");
    this.transform.Find("BottomPanel/Panel/SkipButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      ModalController.Instance().CloseModal();
      ModalController.Instance().ShowHelpModal();
    }));
    if (toolTipLines[0] != "")
      this.transform.Find("TopPanel/Text").GetComponent<Text>().text = toolTipLines[0];
    List<GameObject> textObjs = new List<GameObject>();
    GameObject gameObject1 = this.transform.Find("BottomPanel/ScrollView/Viewport/Content/ItemHelper").gameObject;
    gameObject1.SetActive(false);
    for (int index = 1; index < toolTipLines.Count; ++index)
    {
      if (toolTipLines[index] != "")
      {
        GameObject gameObject2 = Object.Instantiate<GameObject>(gameObject1, this.transform.Find("BottomPanel/ScrollView/Viewport/Content").transform);
        gameObject2.transform.Find("Text").GetComponent<Text>().text = toolTipLines[index];
        gameObject2.SetActive(false);
        textObjs.Add(gameObject2);
      }
    }
    this.StartCoroutine(this.DisplayText(textObjs, firstTime));
  }

  private IEnumerator DisplayText(List<GameObject> textObjs, bool firstTime)
  {
    Tutorial tutorial = this;
    for (int i = 0; i < textObjs.Count; ++i)
    {
      if ((Object) textObjs[i] != (Object) null)
      {
        textObjs[i].SetActive(true);
        if (firstTime)
          yield return (object) new WaitForSeconds(1f);
        else
          yield return (object) new WaitForSeconds(0.0f);
      }
    }
    tutorial.transform.Find("BottomPanel/Panel/ConfirmBtn").GetComponent<Button>().interactable = true;
  }
}
