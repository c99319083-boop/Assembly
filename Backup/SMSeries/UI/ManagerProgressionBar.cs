// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerProgressionBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class ManagerProgressionBar : MonoBehaviour
{
  [SerializeField]
  private TMP_Text managerLevelText;
  [SerializeField]
  private ProgressionBar progressionBar;

  public void Populate(UserManagerLevel managerLevel)
  {
    this.managerLevelText.SetText("{0}", (float) managerLevel.LevelID);
    if (managerLevel.LevelID < 500)
      this.progressionBar.Populate(0.0f, (float) (UserManagerProfileController.GetUserManagerProfileCurrent().ManagerXP % 1000), 1000f);
    else
      this.progressionBar.Populate(0.0f, 500f, 500f);
  }

  private void ManagerProfileUpdated()
  {
    this.Populate(UserManagerProfileController.GetLevel(CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel));
  }

  private void OnEnable()
  {
    UserManagerProfileController.OnManagerProfileUpdated += new System.Action(this.ManagerProfileUpdated);
  }

  private void OnDisable()
  {
    UserManagerProfileController.OnManagerProfileUpdated -= new System.Action(this.ManagerProfileUpdated);
  }
}
