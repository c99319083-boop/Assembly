// Decompiled with JetBrains decompiler
// Type: BackButtonAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using UnityEngine;

#nullable disable
public class BackButtonAction : MonoBehaviour
{
  private static System.Action CurAction;

  public static void ButtonPressed()
  {
    if (!UI.GetInstance().backButtonEnabled)
      return;
    CrashReportLogging.Log("Back button pressed");
    try
    {
      if (BackButtonAction.CurAction == null)
      {
        BackButtonAction.BackButtonPressed();
      }
      else
      {
        BackButtonAction.CurAction();
        BackButtonAction.ResetBackBtnFunction();
      }
    }
    catch
    {
      BackButtonAction.ResetBackBtnFunction();
    }
  }

  public static void SetBackBtnFunction(System.Action action)
  {
    BackButtonAction.CurAction = action;
  }

  public static void ResetBackBtnFunction() => BackButtonAction.CurAction = (System.Action) null;

  public static void BackButtonPressed()
  {
    if (!UI.GetInstance().backButtonEnabled)
      return;
    if ((UnityEngine.Object) SeController.instance != (UnityEngine.Object) null)
      SeController.instance.BackButton();
    else
      BackButtonAction.BackButtonMainScene();
  }

  public static void BackButtonMainScene()
  {
    if (DataPackController.GetInstance().ShouldForceDataPackSelection() && UI.GetInstance().g_currentscreen == 0)
    {
      ModalController.Instance().ConfirmCloseApp();
    }
    else
    {
      if (ModalController.Instance().IsModalActive("GameOverModal(Clone)"))
        return;
      if (App.instance.screenStack.Count > 1)
        BackButtonAction.BackButtonMultipleScreensInStack();
      else
        BackButtonAction.BackButtonSingleScreenInStack();
    }
  }

  private static void BackButtonMultipleScreensInStack()
  {
    if (UI.GetInstance().IsFacilityScreen(UI.GetInstance().g_currentscreen) && (UnityEngine.Object) UI.GetInstance().Facilities3D != (UnityEngine.Object) null)
    {
      Facilities3D.ScreenActive = false;
      UI.GetInstance().Facilities3D.ResetCamera();
    }
    UI.GetInstance().backBtnPressed = true;
    int index = App.instance.screenStack.Count - 2;
    if (ModalController.Instance().IsModalDisplayed)
    {
      ModalController.Instance().CloseModal();
    }
    else
    {
      UI.GetInstance().ChangeScreen(App.instance.screenStack[index], App.instance.screenStackOpts[index]);
      if (App.instance.screenStack.Count <= 0)
        return;
      UI.GetInstance().g_currentscreen = App.instance.screenStack[index];
      UI.GetInstance().RemoveFromStack(index + 1);
    }
  }

  private static void BackButtonSingleScreenInStack()
  {
    if (ModalController.Instance().IsModalDisplayed)
      ModalController.Instance().CloseModal();
    else if (UI.GetInstance().g_currentscreen != 0)
      ModalController.Instance().ConfirmBackToMainMenu();
    else
      ModalController.Instance().ConfirmCloseApp();
  }
}
