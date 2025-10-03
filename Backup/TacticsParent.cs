// Decompiled with JetBrains decompiler
// Type: TacticsParent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class TacticsParent : MonoBehaviour
{
  private static TacticsParent instance;
  public GameObject controlsPanel;
  public GameObject modalConfirm;
  public GameObject modalCancel;
  public GameObject instructionsPanel;

  public static TacticsParent Instance
  {
    get
    {
      if ((Object) TacticsParent.instance == (Object) null)
        TacticsParent.instance = Object.FindObjectOfType<TacticsParent>(true);
      return TacticsParent.instance;
    }
  }

  private void Awake()
  {
    Physics2D.autoSyncTransforms = true;
    Physics.autoSyncTransforms = true;
  }

  public void OnSelectToggleTab() => UI.GetInstance().SetScreenId(14);
}
