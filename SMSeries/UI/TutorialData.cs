// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TutorialData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class TutorialData : MonoBehaviour
{
  public const string ForceManagerTraitsTutorial = "Force_Traits_Tutorial";
  public static System.Action OnTutorialDisplayed;
  [SerializeField]
  private string title;
  [SerializeField]
  private bool isModal;
  [SerializeField]
  private List<TutorialDataEntry> dataEntries = new List<TutorialDataEntry>();
  private TutorialData previousTutorial;

  public static TutorialData Instance { get; private set; }

  public string Title => this.title;

  public bool IsModal => this.isModal;

  public List<TutorialDataEntry> DataEntries => this.dataEntries;

  private void OnEnable()
  {
    if (this.isModal)
      this.previousTutorial = TutorialData.Instance;
    TutorialData.Instance = this;
  }

  private void OnDisable()
  {
    if (!((UnityEngine.Object) TutorialData.Instance == (UnityEngine.Object) this))
      return;
    TutorialData.Instance = this.isModal ? this.previousTutorial : (TutorialData) null;
  }

  public void ShowTutorial()
  {
    ModalController.Instance().ShowTutorialModal(this);
    System.Action tutorialDisplayed = TutorialData.OnTutorialDisplayed;
    if (tutorialDisplayed == null)
      return;
    tutorialDisplayed();
  }

  public static bool ShouldShowScreenTutorialAutomatically(int screenID)
  {
    if (TutorialData.ScreenHasAutomaticTutorial(screenID))
    {
      if (screenID == 15 && !PlayerPrefs.HasKey("Force_Traits_Tutorial"))
      {
        PlayerPrefs.SetInt("Force_Traits_Tutorial", 1);
        PlayerPrefs.SetInt("TutorialShownForScreen" + screenID.ToString(), 1);
        return true;
      }
      string key = "TutorialShownForScreen" + screenID.ToString();
      if (!PlayerPrefs.HasKey(key))
      {
        PlayerPrefs.SetInt(key, 1);
        return true;
      }
    }
    return false;
  }

  private static bool ScreenHasAutomaticTutorial(int screenID)
  {
    bool flag;
    switch (screenID)
    {
      case 4:
      case 9:
      case 13:
      case 14:
      case 15:
      case 20:
      case 26:
      case 41:
      case 43:
      case 45:
      case 71:
      case 77:
      case 95:
      case 102:
        flag = true;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }
}
