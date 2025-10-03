// Decompiled with JetBrains decompiler
// Type: ProgressionBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class ProgressionBar : MonoBehaviour
{
  [Header("Image Fill & Speed Options")]
  [SerializeField]
  [Range(1f, 5f)]
  private float updateSpeed = 1.5f;
  [SerializeField]
  private AnimationCurve fillCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  [SerializeField]
  private Image valueImage;
  [Header("Colour Options")]
  [SerializeField]
  private bool useFillGradient;
  [SerializeField]
  private Gradient fillGradient;
  [Header("Text Options")]
  [SerializeField]
  private TMP_Text valueText;
  [Tooltip("Decimal formatting required for text. Accepts 0 only. '0' = whole numbers. '0.0'  = 1 decimal place. '0.00' etc.")]
  [SerializeField]
  private string decimalFormat = "0";
  [SerializeField]
  private bool showAsPercentage;
  [SerializeField]
  private bool showMaxValue;
  [SerializeField]
  private bool showMaxValueDecimal;
  [Header("Events")]
  [SerializeField]
  private UnityEvent OnMaxValueAchieved;
  private float t;
  private float maxValue;
  private float initialValue;
  private float targetValue;
  private float currentFillValue;
  private bool updateProgress;

  public float CurrentValue { get; private set; }

  public void Populate(float targetValue, float maxValue)
  {
    this.Populate(this.CurrentValue, targetValue, maxValue);
  }

  public void Populate(float initialValue, float targetValue, float maxValue)
  {
    if ((Object) this.valueText != (Object) null)
    {
      string text = 0.ToString(this.decimalFormat);
      if (this.showMaxValue)
        text = $"{text}/{maxValue.ToString(this.decimalFormat)}";
      this.SetText(text);
    }
    if (this.useFillGradient)
      this.valueImage.color = this.fillGradient.Evaluate(0.0f);
    this.valueImage.fillAmount = 0.0f;
    this.currentFillValue = Mathf.InverseLerp(0.0f, maxValue, initialValue);
    this.initialValue = initialValue;
    this.targetValue = targetValue;
    this.maxValue = maxValue;
    this.t = 0.0f;
    this.CurrentValue = 0.0f;
    this.currentFillValue = 0.0f;
    this.updateProgress = true;
  }

  public void PopulateInstant(float targetValue, float maxValue)
  {
    this.CurrentValue = targetValue;
    this.currentFillValue = Mathf.InverseLerp(0.0f, maxValue, targetValue);
    this.valueImage.fillAmount = this.currentFillValue;
    if (this.useFillGradient)
      this.valueImage.color = this.fillGradient.Evaluate(this.currentFillValue);
    if (!((Object) this.valueText != (Object) null))
      return;
    this.UpdateText(targetValue);
  }

  public void SetNewValue(float targetValue)
  {
    this.initialValue = this.CurrentValue;
    this.targetValue = targetValue;
    this.t = 0.0f;
    this.updateProgress = true;
  }

  public void SetMaxValue() => this.SetNewValue(this.maxValue);

  private void Update()
  {
    if (!this.updateProgress)
      return;
    if ((double) this.CurrentValue != (double) this.targetValue)
      this.UpdateProgress();
    else
      this.ProgressCompleted();
  }

  private void UpdateProgress()
  {
    this.t += Mathf.Max(Time.deltaTime, 0.01f) / this.updateSpeed;
    this.CurrentValue = Mathf.Lerp(this.initialValue, this.targetValue, this.fillCurve.Evaluate(this.t));
    this.currentFillValue = Mathf.InverseLerp(0.0f, this.maxValue, this.CurrentValue);
    this.valueImage.fillAmount = this.currentFillValue;
    if (this.useFillGradient)
      this.valueImage.color = this.fillGradient.Evaluate(this.currentFillValue);
    if (!((Object) this.valueText != (Object) null))
      return;
    this.UpdateText(this.CurrentValue);
  }

  private void UpdateText(float value)
  {
    float currentValue = Mathf.Clamp(value, 0.0f, this.maxValue);
    this.decimalFormat = this.ValidateDecimalFormat(this.decimalFormat);
    this.SetText(!this.showAsPercentage ? this.UpdateTextDecimal(currentValue) : this.UpdateTextPercentage(currentValue));
  }

  private string UpdateTextPercentage(float currentValue)
  {
    currentValue = (float) ((double) currentValue / (double) this.maxValue * 100.0);
    string str = currentValue.ToString(this.decimalFormat) + "%";
    if (this.showMaxValue)
      str = $"{str}/{100.ToString()}%";
    return str;
  }

  private string UpdateTextDecimal(float currentValue)
  {
    string str = currentValue.ToString(this.decimalFormat);
    if (this.showMaxValue)
    {
      string format = "0";
      if (this.showMaxValueDecimal)
        format = this.decimalFormat;
      str = $"{str}/{this.maxValue.ToString(format)}";
    }
    return str;
  }

  private string ValidateDecimalFormat(string decimalFormat)
  {
    int num;
    if (!string.IsNullOrEmpty(decimalFormat))
      num = string.IsNullOrWhiteSpace(decimalFormat.Trim('0', '.')) ? 1 : 0;
    else
      num = 0;
    return num == 0 ? "0" : decimalFormat;
  }

  private void SetText(string text)
  {
    if (!((Object) this.valueText != (Object) null))
      return;
    this.valueText.SetText(text);
  }

  private void ProgressCompleted()
  {
    this.t = 0.0f;
    this.updateProgress = false;
    if ((double) this.CurrentValue < (double) this.maxValue)
      return;
    this.MaxValueAchieved();
  }

  private void MaxValueAchieved() => this.OnMaxValueAchieved?.Invoke();

  public void SetBarColour(Color color)
  {
    if (this.useFillGradient)
      return;
    this.valueImage.color = color;
  }
}
