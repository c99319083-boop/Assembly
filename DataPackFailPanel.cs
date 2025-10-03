// Decompiled with JetBrains decompiler
// Type: DataPackFailPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class DataPackFailPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text loadFailPanelText;
  [SerializeField]
  private Button loadFailPanelButton;

  public void SetActive(bool enable) => this.gameObject.SetActive(enable);

  public void ShowPackListRetryPanel(UnityAction retryOnClick)
  {
    this.loadFailPanelText.SetText($"{Translation.GetText("namepack-failedfetch")} {Translation.GetText("error-server")}");
    this.loadFailPanelButton.onClick.RemoveAllListeners();
    this.loadFailPanelButton.onClick.AddListener(retryOnClick);
    this.loadFailPanelButton.GetComponentInChildren<TMP_Text>().SetText(Translation.GetText("endgame-popup-button"));
  }

  public void ShowDefaultPackFallbackPanel()
  {
    this.loadFailPanelText.SetText(Translation.GetText("namepack-default-selection"));
    this.loadFailPanelButton.onClick.RemoveAllListeners();
    this.loadFailPanelButton.onClick.AddListener(new UnityAction(DataPackController.instance.SetPackToDefaultPack));
    this.loadFailPanelButton.GetComponentInChildren<TMP_Text>().SetText(Translation.GetText("defaultpack"));
  }
}
