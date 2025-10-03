// Decompiled with JetBrains decompiler
// Type: GBug.CustomPanelLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace GBug;

public class CustomPanelLoader : MonoBehaviour
{
  [SerializeField]
  private SettingsData settingsData;
  [SerializeField]
  private Toggle tabHelper;
  [SerializeField]
  private Transform contentParent;

  private void Awake()
  {
    foreach (Object original in UnityEngine.Resources.LoadAll(this.settingsData.CustomPanelResourcesPath, typeof (Object)))
    {
      if (original is GameObject)
      {
        GameObject content = (GameObject) Object.Instantiate(original, this.contentParent);
        content.SetActive(false);
        Toggle toggle = Object.Instantiate<Toggle>(this.tabHelper, this.tabHelper.transform.parent);
        toggle.gameObject.SetActive(true);
        toggle.GetComponentInChildren<TMP_Text>().SetText(original.name);
        toggle.onValueChanged.AddListener((UnityAction<bool>) (enable => content.SetActive(enable)));
      }
    }
  }
}
