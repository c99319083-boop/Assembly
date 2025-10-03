// Decompiled with JetBrains decompiler
// Type: GBug.SettingsMenu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace GBug;

public class SettingsMenu : MonoBehaviour
{
  [SerializeField]
  private Toggle debugLogToggle;

  private void Awake()
  {
    this.debugLogToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleUnityLogging));
  }

  private void OnToggleUnityLogging(bool enable) => Debug.unityLogger.logEnabled = enable;
}
