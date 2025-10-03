// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerCreation.ItemRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ManagerCreation;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerCreation;

public class ItemRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private Image image;
  [SerializeField]
  private Toggle toggle;

  public void SetAccessoryToggleGroup(ToggleGroup group) => this.toggle.group = group;

  public void Populate(CreationAssetData asset)
  {
    this.image.sprite = asset.assetImage;
    this.title.text = Translation.GetText(asset.translationID);
    this.toggle.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (enabled)
        asset.OnSelectProduct();
      else
        asset.OnDeselectProduct();
    }));
    this.gameObject.SetActive(true);
  }

  public void Select()
  {
    this.toggle.isOn = true;
    this.toggle.onValueChanged?.Invoke(true);
  }
}
