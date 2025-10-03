// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.ManagerScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen;

public class ManagerScreen : ScreenBase
{
  [SerializeField]
  private Toggle managerToggle;
  [SerializeField]
  private Toggle boardToggle;
  [SerializeField]
  private Toggle financeToggle;
  [SerializeField]
  private Toggle recordsToggle;
  [SerializeField]
  private Toggle jobVacanciesToggle;

  private void Awake()
  {
    this.jobVacanciesToggle.gameObject.SetActive(!App.instance.IsCreateClubSave);
    this.boardToggle.gameObject.SetActive(App.instance.IsCreateClubSave);
  }

  protected override void OnScreenChange(int screenID, object optionalScreenData = null)
  {
    switch (screenID)
    {
      case 15:
        this.SelectToggle(this.managerToggle);
        break;
      case 23:
        this.SelectToggle(this.managerToggle);
        break;
      case 53:
        if (App.instance.IsCreateClubSave)
        {
          this.SelectToggle(this.boardToggle);
          break;
        }
        this.SelectToggle(this.managerToggle);
        break;
      case 54:
        this.SelectToggle(this.recordsToggle);
        break;
      case 56:
        this.SelectToggle(this.jobVacanciesToggle);
        break;
      case 96 /*0x60*/:
        this.SelectToggle(this.financeToggle);
        break;
    }
  }
}
