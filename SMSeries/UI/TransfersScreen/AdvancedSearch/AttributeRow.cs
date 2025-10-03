// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.AttributeRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class AttributeRow : MonoBehaviour
{
  private const int MinValue = 50;
  private const int MaxValue = 100;
  private const int IncrementValue = 5;
  public Action<int> OnClickClear;
  [SerializeField]
  private TMP_Text attributeName;
  [SerializeField]
  private Button clearButton;
  [Header("Minimum Value")]
  [SerializeField]
  private Button decreaseMinValue;
  [SerializeField]
  private Button increaseMinValue;
  [SerializeField]
  private RatingIcon minValue;
  [Header("Maximum Value")]
  [SerializeField]
  private Button decreaseMaxValue;
  [SerializeField]
  private Button increaseMaxValue;
  [SerializeField]
  private RatingIcon maxValue;
  private AttributeSearch attributeSearch;

  public int AttributeID => this.attributeSearch.attributeID;

  public void Populate(AttributeSearch attribute)
  {
    this.attributeSearch = attribute;
    this.attributeName.SetText(AttributesFunctions.GetAttributeName(attribute.attributeID, false));
    this.decreaseMinValue.onClick.AddListener(new UnityAction(this.OnClickDecreaseMinValue));
    this.increaseMinValue.onClick.AddListener(new UnityAction(this.OnClickIncreaseMinValue));
    this.minValue.Populate((float) attribute.minimumValue);
    this.decreaseMaxValue.onClick.AddListener(new UnityAction(this.OnClickDecreaseMaxValue));
    this.increaseMaxValue.onClick.AddListener(new UnityAction(this.OnClickIncreaseMaxValue));
    this.maxValue.Populate((float) attribute.maximumValue);
    this.clearButton.onClick.AddListener(new UnityAction(this.OnClickClearButton));
    this.gameObject.SetActive(true);
  }

  private void OnClickDecreaseMinValue()
  {
    if (this.attributeSearch.minimumValue < 55)
      return;
    this.attributeSearch.minimumValue -= 5;
    this.minValue.Populate((float) this.attributeSearch.minimumValue);
    this.maxValue.Populate((float) this.attributeSearch.maximumValue);
  }

  private void OnClickIncreaseMinValue()
  {
    if (this.attributeSearch.minimumValue > 95)
      return;
    this.attributeSearch.minimumValue += 5;
    this.attributeSearch.maximumValue = this.attributeSearch.maximumValue < this.attributeSearch.minimumValue ? this.attributeSearch.minimumValue : this.attributeSearch.maximumValue;
    this.minValue.Populate((float) this.attributeSearch.minimumValue);
    this.maxValue.Populate((float) this.attributeSearch.maximumValue);
  }

  private void OnClickDecreaseMaxValue()
  {
    if (this.attributeSearch.maximumValue < 55)
      return;
    this.attributeSearch.maximumValue -= 5;
    this.attributeSearch.minimumValue = this.attributeSearch.minimumValue > this.attributeSearch.maximumValue ? this.attributeSearch.maximumValue : this.attributeSearch.minimumValue;
    this.minValue.Populate((float) this.attributeSearch.minimumValue);
    this.maxValue.Populate((float) this.attributeSearch.maximumValue);
  }

  private void OnClickIncreaseMaxValue()
  {
    if (this.attributeSearch.maximumValue > 95)
      return;
    this.attributeSearch.maximumValue += 5;
    this.minValue.Populate((float) this.attributeSearch.minimumValue);
    this.maxValue.Populate((float) this.attributeSearch.maximumValue);
  }

  private void OnClickClearButton()
  {
    Action<int> onClickClear = this.OnClickClear;
    if (onClickClear == null)
      return;
    onClickClear(this.attributeSearch.attributeID);
  }
}
