// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerBanner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class ManagerBanner : MonoBehaviour
{
  [SerializeField]
  private Image levelImage;
  [SerializeField]
  private TMP_Text managerName;
  [SerializeField]
  private TMP_Text managerLevel;

  public void Populate(int managerId)
  {
    this.managerName.SetText(ManagerList.GetName(managerId));
    ManagerBadge managerBadge = ManagerList.GetManagerBadge(managerId);
    this.managerLevel.SetText(managerId != -1 ? managerBadge.GetTranslation() : "");
    this.levelImage.sprite = managerBadge.GetSprite();
  }
}
