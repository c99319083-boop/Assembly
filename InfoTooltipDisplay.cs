// Decompiled with JetBrains decompiler
// Type: InfoTooltipDisplay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class InfoTooltipDisplay : MonoBehaviour
{
  private const string TOOLTIP_NAME = "Modals/InstructionsToolTipHolder";
  private static InfoTooltipDisplay instance;
  public Button closeButton;
  public TextMeshProUGUI titleText;
  public TextMeshProUGUI mainText;

  public static InfoTooltipDisplay Instance
  {
    get
    {
      if ((Object) InfoTooltipDisplay.instance == (Object) null)
        InfoTooltipDisplay.instance = Object.FindObjectOfType<InfoTooltipDisplay>(true);
      return InfoTooltipDisplay.instance;
    }
  }

  private void Awake() => this.closeButton.onClick.AddListener(new UnityAction(this.CloseTooltip));

  private void CloseTooltip() => this.gameObject.SetActive(false);

  public void OpenTooltip(string titleTextKey, string mainTextKey)
  {
    this.gameObject.SetActive(true);
    this.titleText.text = titleTextKey;
    this.mainText.text = mainTextKey;
  }
}
