// Decompiled with JetBrains decompiler
// Type: DataPackSelectController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class DataPackSelectController : MonoBehaviour
{
  private const int MaxFetchFails = 3;
  [SerializeField]
  private DataPackFailPanel failPanel;
  [SerializeField]
  private DataPackListPanel dataPackListPanel;
  private int numChangePackFails;

  private void OnEnable()
  {
    DataPackController.instance.OnNamePackChangeError += new System.Action(this.OnPackChangeError);
  }

  private void OnDisable()
  {
    DataPackController.instance.OnNamePackChangeError -= new System.Action(this.OnPackChangeError);
  }

  private void OnPackChangeError()
  {
    if (Application.internetReachability != NetworkReachability.NotReachable || this.numChangePackFails++ < 3)
      return;
    this.dataPackListPanel.gameObject.SetActive(false);
    this.failPanel.gameObject.SetActive(true);
    this.failPanel.ShowDefaultPackFallbackPanel();
  }
}
