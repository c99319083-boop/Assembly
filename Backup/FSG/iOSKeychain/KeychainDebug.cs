// Decompiled with JetBrains decompiler
// Type: FSG.iOSKeychain.KeychainDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FSG.iOSKeychain;

public class KeychainDebug : MonoBehaviour
{
  private string key = "yourKeyHere";
  private string value = string.Empty;

  private void OnGUI()
  {
    GUILayout.BeginArea(new Rect(0.0f, 0.0f, (float) Screen.width, (float) Screen.height));
    GUILayout.Label("Key:");
    this.key = GUILayout.TextField(this.key);
    GUILayout.Label("Value:");
    this.value = GUILayout.TextField(this.value);
    if (GUILayout.Button($"Set Value For {this.key}", GUILayout.MinHeight(150f)))
      Keychain.SetValue(this.key, this.value);
    if (GUILayout.Button($"Get Value For {this.key}", GUILayout.MinHeight(150f)))
      this.value = Keychain.GetValue(this.key);
    if (GUILayout.Button($"Delete Value For {this.key}", GUILayout.MinHeight(150f)))
      Keychain.DeleteValue(this.key);
    GUILayout.EndArea();
  }
}
