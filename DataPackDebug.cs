// Decompiled with JetBrains decompiler
// Type: DataPackDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class DataPackDebug : MonoBehaviour
{
  [SerializeField]
  private Button closeBtn;
  [SerializeField]
  private TMP_Text selectedPackText;
  [SerializeField]
  private Button resetSelectPackBtn;
  [SerializeField]
  private TMP_Text isPackCachedText;
  [SerializeField]
  private Button clearCachedPackBtn;
  [SerializeField]
  private TMP_Text downloadingEnabledText;
  [SerializeField]
  private Button toggleDownloadingEnabledBtn;
  private DataPackController dataPackController;

  private void Start()
  {
    this.dataPackController = DataPackController.instance;
    this.RefreshUI();
  }

  public void UnsetSelectedPackOnClick()
  {
    this.dataPackController.UnsetSelectedPack();
    this.RefreshUI();
  }

  public void CloseOnClick() => Object.Destroy((Object) this.gameObject);

  public void ClearPackCacheOnClick()
  {
    this.dataPackController.DataPackDownloader.ClearDataPacksCache();
    this.RefreshUI();
  }

  public void ToggleDownloadingEnabledOnClick()
  {
    this.dataPackController.DataPackDownloader.ToggleDisable();
    this.RefreshUI();
  }

  private void RefreshUI()
  {
    this.SetSelectedPackText();
    this.SetIsPackCachedText();
    this.SetDownloadingEnabledText();
  }

  private void SetSelectedPackText()
  {
    this.selectedPackText.text = $"{this.dataPackController.GetSelectedDataPackName()} ({this.dataPackController.GetSelectedDataPackId()})";
  }

  private void SetIsPackCachedText()
  {
    this.isPackCachedText.text = this.dataPackController.DataPackDownloader.IsPackCached(this.dataPackController.GetSelectedDataPackId()) ? "Yes" : "No";
  }

  private void SetDownloadingEnabledText()
  {
    this.downloadingEnabledText.text = this.dataPackController.DataPackDownloader.IsDisabled ? "Disabled" : "Enabled";
  }
}
