// Decompiled with JetBrains decompiler
// Type: HelpSubmitBugView
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class HelpSubmitBugView : MonoBehaviour
{
  private Text bugInput;

  private void Awake()
  {
    this.bugInput = this.transform.Find("InfoPanel/InputField/BugInput").GetComponent<Text>();
    this.PopulateSubmitButton();
  }

  private void PopulateSubmitButton()
  {
    this.transform.Find("InfoPanel/InputField/SubmitBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() => Help.Instance.SubmitBug(this.bugInput.text)));
  }
}
