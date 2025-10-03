// Decompiled with JetBrains decompiler
// Type: GBug.StackTraceCopy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace GBug;

public class StackTraceCopy : MonoBehaviour
{
  [SerializeField]
  private Button copyButton;
  [SerializeField]
  private TMP_Text stackTrace;

  private void Awake()
  {
    this.copyButton.onClick.AddListener(new UnityAction(this.OnClickCopyToClipboard));
  }

  [DebugCommand("stacktrace-copy")]
  public void OnClickCopyToClipboard()
  {
    TextEditor textEditor = new TextEditor();
    textEditor.text = this.stackTrace.text;
    textEditor.SelectAll();
    textEditor.Copy();
  }

  [DebugCommand("stacktrace-clear")]
  public void ClearStackTrace() => this.stackTrace.SetText("");
}
