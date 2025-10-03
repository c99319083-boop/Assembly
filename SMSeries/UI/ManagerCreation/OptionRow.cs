// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerCreation.OptionRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerCreation;

public class OptionRow : MonoBehaviour
{
  [SerializeField]
  private Image imagePreview;
  [SerializeField]
  private TMP_Text currentSelection;
  [SerializeField]
  private Button editButton;

  public void Populate(string previewTitle, Action onClickAction)
  {
    this.currentSelection.text = previewTitle;
    this.editButton.onClick.AddListener(new UnityAction(onClickAction.Invoke));
  }

  public void Populate(string previewTitle, Color previewColor, Action onClickAction)
  {
    this.currentSelection.text = previewTitle;
    this.UpdatePreviewColour(previewColor);
    this.editButton.onClick.AddListener(new UnityAction(onClickAction.Invoke));
  }

  public void Populate(string previewTitle, Sprite previewSprite, Action onClickAction)
  {
    this.currentSelection.text = previewTitle;
    this.UpdatePreviewImage(previewSprite);
    this.editButton.onClick.AddListener(new UnityAction(onClickAction.Invoke));
  }

  public void ToggleEditButton(bool enable) => this.editButton.interactable = enable;

  public void UpdatePreviewText(string title) => this.currentSelection.text = title;

  public void UpdatePreviewColour(Color color) => this.imagePreview.color = color;

  public void UpdatePreviewImage(Sprite sprite) => this.imagePreview.sprite = sprite;
}
