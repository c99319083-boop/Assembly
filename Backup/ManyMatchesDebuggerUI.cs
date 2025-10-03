// Decompiled with JetBrains decompiler
// Type: ManyMatchesDebuggerUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ManyMatchesDebuggerUI : MonoBehaviour
{
  private static ManyMatchesDebuggerUI instance;
  public TextMeshProUGUI TitleDisp;
  public TextMeshProUGUI TextDisp;
  public TextMeshProUGUI DebugDisp;
  public TextMeshProUGUI EventCounter;
  public TextMeshProUGUI InstanceCounter;
  public TextMeshProUGUI ShouldCheckForEventText;
  public TextMeshProUGUI TimeCaught;
  public Button NextType;
  public Button PrevType;
  public Button PrevInstance;
  public Button NextInstance;
  public Button ShouldCheckForEvent;
  public Button ResumeHyperspeed;
  public Button RewindButton;
  private int typeIndex;
  private int messageIndex;

  public static ManyMatchesDebuggerUI Instance
  {
    get
    {
      if ((Object) ManyMatchesDebuggerUI.instance == (Object) null)
        ManyMatchesDebuggerUI.instance = Object.FindObjectOfType<ManyMatchesDebuggerUI>(true);
      return ManyMatchesDebuggerUI.instance;
    }
  }

  private void Awake()
  {
  }

  private void Start() => this.OnChangeType();

  private void OnNextType()
  {
    ++this.typeIndex;
    this.OnChangeType();
  }

  private void OnPrevType()
  {
    --this.typeIndex;
    this.OnChangeType();
  }

  private void OnNextInstance()
  {
    ++this.messageIndex;
    this.OnChangeInstance();
  }

  private void OnPrevInstance()
  {
    --this.messageIndex;
    this.OnChangeInstance();
  }

  private void OnSwitchUseEvent()
  {
  }

  private void OnChangeType()
  {
  }

  public void OnChangeInstance()
  {
  }

  private void RewindButtonClick()
  {
  }

  private bool CanRewind() => false;

  private void UpdateCounters()
  {
  }

  private void UpdateShouldDisplay()
  {
  }
}
