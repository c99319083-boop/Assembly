// Decompiled with JetBrains decompiler
// Type: ME.AssistantManagerUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace ME;

public class AssistantManagerUI : MonoBehaviour
{
  private static AssistantManagerUI instance;
  [SerializeField]
  private Button Message1Button;
  [SerializeField]
  private Button Message2Button;
  [SerializeField]
  private Button Message3Button;
  [SerializeField]
  private TextMeshProUGUI Message1Text;
  [SerializeField]
  private TextMeshProUGUI Message2Text;
  [SerializeField]
  private TextMeshProUGUI Message3Text;
  private List<AssistantManagerAction> actionsDisplaying;

  public static AssistantManagerUI Instance
  {
    get
    {
      if ((Object) AssistantManagerUI.instance == (Object) null)
        AssistantManagerUI.instance = Object.FindObjectOfType<AssistantManagerUI>(true);
      return AssistantManagerUI.instance;
    }
  }

  private void Start() => this.RenderActions();

  public void AddActionToDisplay(AssistantManagerAction action)
  {
    if (this.actionsDisplaying == null)
      this.actionsDisplaying = new List<AssistantManagerAction>();
    this.actionsDisplaying.Add(action);
    if (this.actionsDisplaying.Count > 2)
      this.actionsDisplaying.RemoveAt(0);
    this.RenderActions();
  }

  private void RenderActions()
  {
    if (this.actionsDisplaying == null)
      return;
    if (this.actionsDisplaying.Count >= 1)
    {
      this.Message1Button.transform.parent.gameObject.SetActive(true);
      this.Message1Text.text = this.actionsDisplaying[0].GetMessageToDisplay();
      this.Message1Button.onClick.RemoveAllListeners();
      this.Message1Button.GetComponentInChildren<Text>().text = this.actionsDisplaying[0].GetConfirmButtonText();
    }
    else
    {
      this.Message1Button.transform.parent.gameObject.SetActive(false);
      this.Message1Text.text = "";
    }
    if (this.actionsDisplaying.Count >= 2)
    {
      this.Message2Button.transform.parent.gameObject.SetActive(true);
      this.Message2Text.text = this.actionsDisplaying[1].GetMessageToDisplay();
      this.Message2Button.onClick.RemoveAllListeners();
      this.Message2Button.GetComponentInChildren<Text>().text = this.actionsDisplaying[1].GetConfirmButtonText();
    }
    else
    {
      this.Message2Button.transform.parent.gameObject.SetActive(false);
      this.Message2Text.text = "";
    }
  }

  public void DismissAdvice(AssistantManagerAction toDismiss)
  {
    if (!this.actionsDisplaying.Contains(toDismiss))
      return;
    this.actionsDisplaying.Remove(toDismiss);
    this.RenderActions();
  }

  private string FormatTime(float val)
  {
    double f1 = (double) val / 60.0;
    float f2 = (float) ((f1 - (double) Mathf.Floor((float) f1)) * 60.0);
    string str;
    int num;
    if ((double) f2 < 10.0)
    {
      str = "0" + Mathf.RoundToInt(f2).ToString();
    }
    else
    {
      num = Mathf.RoundToInt(f2);
      str = num.ToString();
    }
    num = Mathf.RoundToInt((float) f1);
    return $"{num.ToString()}:{str} - ";
  }
}
