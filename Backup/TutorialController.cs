// Decompiled with JetBrains decompiler
// Type: TutorialController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class TutorialController : MonoBehaviour
{
  public const string PrefLookupPrependKey = "TutorialShownForScreen";
  public static System.Action OnTutorialOpen;
  public static System.Action OnTutorialClose;
  public static bool DevelopmentTesting;

  public static void TutorialOpen()
  {
    System.Action onTutorialOpen = TutorialController.OnTutorialOpen;
    if (onTutorialOpen == null)
      return;
    onTutorialOpen();
  }

  public static void TutorialClose()
  {
    System.Action onTutorialClose = TutorialController.OnTutorialClose;
    if (onTutorialClose == null)
      return;
    onTutorialClose();
  }

  public static void ClearTutorialHistoryForScreen(int screenID)
  {
    PlayerPrefs.DeleteKey("TutorialShownForScreen" + screenID.ToString());
  }
}
