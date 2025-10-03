// Decompiled with JetBrains decompiler
// Type: ApplicationEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
public class ApplicationEventHandler : DontDestroySingleton<ApplicationEventHandler>
{
  private bool isPaused;

  private void OnApplicationFocus(bool hasFocus) => this.ChangePauseStatus(!hasFocus);

  private void OnApplicationPause(bool pauseStatus) => this.ChangePauseStatus(pauseStatus);

  private void OnApplicationQuit() => Game.instance.sqLiteService.CloseConnection();

  private void ChangePauseStatus(bool pauseStatus)
  {
    if (this.isPaused == pauseStatus)
      return;
    this.isPaused = pauseStatus;
    if (!this.isPaused)
      this.ResumeAfterPause();
    else
      this.OnPause();
  }

  private void ResumeAfterPause()
  {
    Save.ReopenDatabaseConnection();
    this.PauseMatchIfMatchScene();
  }

  private void OnPause() => this.PauseMatchIfMatchScene();

  private void PauseMatchIfMatchScene()
  {
    if (!(SceneManager.GetActiveScene().name == "Match") || !((Object) SeController.instance != (Object) null))
      return;
    SeController.instance.PauseGame();
  }
}
