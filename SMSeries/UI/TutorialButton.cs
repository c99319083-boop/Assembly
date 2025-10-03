// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TutorialButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class TutorialButton : MonoBehaviour
{
  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickTutorialButton));
  }

  private void OnClickTutorialButton()
  {
    if (!((Object) TutorialData.Instance != (Object) null))
      return;
    TutorialData.Instance.ShowTutorial();
  }
}
