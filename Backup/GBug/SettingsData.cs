// Decompiled with JetBrains decompiler
// Type: GBug.SettingsData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace GBug;

[CreateAssetMenu(fileName = "G-Bug Settings", menuName = "G-Bug/Create Settings Data")]
public class SettingsData : ScriptableObject
{
  [SerializeField]
  private string customPanelResourcesPath;

  public string CustomPanelResourcesPath => this.customPanelResourcesPath;
}
