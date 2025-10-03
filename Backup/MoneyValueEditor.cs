// Decompiled with JetBrains decompiler
// Type: MoneyValueEditor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class MoneyValueEditor : MonoBehaviour
{
  private Color showInputField = new Color((float) byte.MaxValue, (float) byte.MaxValue, (float) byte.MaxValue, (float) byte.MaxValue);
  private Color hideInputField = new Color((float) byte.MaxValue, (float) byte.MaxValue, (float) byte.MaxValue, 0.0f);
  private MoneyValueEditor.ValueInputFields focusedInputField;
  private InputField millionsInput;
  private InputField thousandsInput;
  private InputField hundredsInput;
  private GameObject hundredMillions;
  private GameObject tensMillions;
  private GameObject millions;
  private GameObject hundredThousands;
  private GameObject tensThousands;
  private GameObject thousands;
  private GameObject hundreds;
  private GameObject tens;
  private GameObject ones;
  private GameObject[] wheels;
  private double totalValue;
  private int millionsVal;
  private double maxAmount;

  public OnAmountChanged Callback { get; set; }

  private void Update()
  {
    MoneyValueEditor.ValueInputFields valueInputFields = MoneyValueEditor.ValueInputFields.None;
    if ((Object) this.millionsInput != (Object) null && this.millionsInput.isFocused)
      valueInputFields = MoneyValueEditor.ValueInputFields.Millions;
    if ((Object) this.thousandsInput != (Object) null && this.thousandsInput.isFocused)
      valueInputFields = MoneyValueEditor.ValueInputFields.Thousands;
    if ((Object) this.hundredsInput != (Object) null && this.hundredsInput.isFocused)
      valueInputFields = MoneyValueEditor.ValueInputFields.Hundreds;
    if (valueInputFields != this.focusedInputField)
    {
      switch (valueInputFields)
      {
        case MoneyValueEditor.ValueInputFields.Millions:
          this.millionsInput.GetComponent<Image>().color = this.showInputField;
          this.millionsInput.text = "";
          break;
        case MoneyValueEditor.ValueInputFields.Thousands:
          this.thousandsInput.GetComponent<Image>().color = this.showInputField;
          this.thousandsInput.text = "";
          break;
        case MoneyValueEditor.ValueInputFields.Hundreds:
          this.hundredsInput.GetComponent<Image>().color = this.showInputField;
          this.hundredsInput.text = "";
          break;
      }
      switch (this.focusedInputField)
      {
        case MoneyValueEditor.ValueInputFields.Millions:
          this.millionsInput.GetComponent<Image>().color = this.hideInputField;
          this.millionsInput.text = "";
          break;
        case MoneyValueEditor.ValueInputFields.Thousands:
          this.thousandsInput.GetComponent<Image>().color = this.hideInputField;
          this.thousandsInput.text = "";
          break;
        case MoneyValueEditor.ValueInputFields.Hundreds:
          this.hundredsInput.GetComponent<Image>().color = this.hideInputField;
          this.hundredsInput.text = "";
          break;
      }
    }
    this.focusedInputField = valueInputFields;
  }

  public void Init()
  {
    this.millionsInput = this.transform.Find("MillionsInput").GetComponent<InputField>();
    this.millionsInput.onEndEdit.AddListener((UnityAction<string>) (_param1 => this.SetMillions(this.millionsInput)));
    this.thousandsInput = this.transform.Find("ThousandsInput").GetComponent<InputField>();
    this.thousandsInput.onEndEdit.AddListener((UnityAction<string>) (_param1 => this.SetThousands(this.thousandsInput)));
    this.hundredsInput = this.transform.Find("HundredsInput").GetComponent<InputField>();
    this.hundredsInput.onEndEdit.AddListener((UnityAction<string>) (_param1 => this.SetHundreds(this.hundredsInput)));
    this.hundredMillions = this.transform.Find("HundMill").gameObject;
    this.tensMillions = this.transform.Find("TensMill").gameObject;
    this.millions = this.transform.Find("Millions").gameObject;
    this.hundredThousands = this.transform.Find("HundThou").gameObject;
    this.tensThousands = this.transform.Find("TensThou").gameObject;
    this.thousands = this.transform.Find("Thou").gameObject;
    this.hundreds = this.transform.Find("Hund").gameObject;
    this.tens = this.transform.Find("Tens").gameObject;
    this.ones = this.transform.Find("Ones").gameObject;
    this.wheels = new GameObject[6]
    {
      this.hundredThousands,
      this.tensThousands,
      this.thousands,
      this.hundreds,
      this.tens,
      this.ones
    };
    for (int index = 0; index < this.wheels.Length; ++index)
    {
      int num = index;
      this.wheels[index].transform.Find("Inc").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.IncWheel(num)));
      this.wheels[index].transform.Find("Dec").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.DecWheel(num)));
    }
    this.millions.transform.Find("Inc").GetComponent<Button>().onClick.AddListener(new UnityAction(this.IncMillions));
    this.millions.transform.Find("Dec").GetComponent<Button>().onClick.AddListener(new UnityAction(this.DecMillions));
  }

  public void SetValue(double transferOffer, double clubBalance)
  {
    char[] charArray = transferOffer.ToString().ToCharArray();
    int length = charArray.Length;
    this.hundredMillions.GetComponentInChildren<Text>().text = length >= 9 ? charArray[length - 9].ToString() : "";
    this.tensMillions.GetComponentInChildren<Text>().text = length >= 8 ? charArray[length - 8].ToString() : "";
    this.millions.GetComponentInChildren<Text>().text = length >= 7 ? charArray[length - 7].ToString() : "0";
    this.millionsVal = int.Parse($"0{this.hundredMillions.GetComponentInChildren<Text>().text}{this.tensMillions.GetComponentInChildren<Text>().text}{this.millions.GetComponentInChildren<Text>().text}");
    this.hundredThousands.GetComponentInChildren<Text>().text = length >= 6 ? charArray[length - 6].ToString() : "0";
    this.tensThousands.GetComponentInChildren<Text>().text = length >= 5 ? charArray[length - 5].ToString() : "0";
    this.thousands.GetComponentInChildren<Text>().text = length >= 4 ? charArray[length - 4].ToString() : "0";
    this.hundreds.GetComponentInChildren<Text>().text = length >= 3 ? charArray[length - 3].ToString() : "0";
    this.tens.GetComponentInChildren<Text>().text = length >= 2 ? charArray[length - 2].ToString() : "0";
    this.ones.GetComponentInChildren<Text>().text = length >= 1 ? charArray[length - 1].ToString() : "0";
    this.maxAmount = clubBalance;
    this.SetTextColour();
  }

  public double GetNewValue()
  {
    string s = "";
    for (int index = 0; index < this.wheels.Length; ++index)
      s += this.wheels[index].GetComponentInChildren<Text>().text;
    return double.Parse(s) + (double) (this.millionsVal * 1000000);
  }

  private void SetMillions(InputField input)
  {
    if (input.text.Length > 0)
    {
      this.millionsVal = int.Parse(input.text);
      this.UpdateMillions();
    }
    input.text = "";
  }

  private void IncMillions()
  {
    if (this.millionsVal >= 999)
      return;
    ++this.millionsVal;
    this.UpdateMillions();
  }

  private void DecMillions()
  {
    if (this.millionsVal <= 0)
      return;
    --this.millionsVal;
    this.UpdateMillions();
  }

  private void UpdateMillions()
  {
    char[] charArray = this.millionsVal.ToString().ToCharArray();
    int length = charArray.Length;
    this.hundredMillions.GetComponentInChildren<Text>().text = length >= 3 ? charArray[length - 3].ToString() : "";
    this.tensMillions.GetComponentInChildren<Text>().text = length >= 2 ? charArray[length - 2].ToString() : "";
    this.millions.GetComponentInChildren<Text>().text = length >= 1 ? charArray[length - 1].ToString() : "";
    this.UpdateValue();
  }

  private void SetThousands(InputField input)
  {
    if (input.text.Length > 0)
    {
      char[] charArray = input.text.ToCharArray();
      int length = charArray.Length;
      this.hundredThousands.GetComponentInChildren<Text>().text = length >= 3 ? charArray[length - 3].ToString() : "0";
      this.tensThousands.GetComponentInChildren<Text>().text = length >= 2 ? charArray[length - 2].ToString() : "0";
      this.thousands.GetComponentInChildren<Text>().text = length >= 1 ? charArray[length - 1].ToString() : "0";
      this.UpdateValue();
    }
    input.text = "";
  }

  private void SetHundreds(InputField input)
  {
    if (input.text.Length > 0)
    {
      char[] charArray = input.text.ToCharArray();
      int length = charArray.Length;
      this.hundreds.GetComponentInChildren<Text>().text = length >= 3 ? charArray[length - 3].ToString() : "0";
      this.tens.GetComponentInChildren<Text>().text = length >= 2 ? charArray[length - 2].ToString() : "0";
      this.ones.GetComponentInChildren<Text>().text = length >= 1 ? charArray[length - 1].ToString() : "0";
      this.UpdateValue();
    }
    input.text = "";
  }

  private void IncWheel(int index)
  {
    int num = this.wheels[index].GetComponentInChildren<Text>().text != "" ? int.Parse(this.wheels[index].GetComponentInChildren<Text>().text) : 0;
    if (num >= 9)
      return;
    this.wheels[index].GetComponentInChildren<Text>().text = (num + 1).ToString();
    this.UpdateValue();
  }

  private void DecWheel(int index)
  {
    int num = this.wheels[index].GetComponentInChildren<Text>().text != "" ? int.Parse(this.wheels[index].GetComponentInChildren<Text>().text) : 0;
    if (num <= 0)
      return;
    string str = (num - 1).ToString();
    this.wheels[index].GetComponentInChildren<Text>().text = str;
    this.UpdateValue();
  }

  private void SetTextColour()
  {
    if (this.GetNewValue() > this.maxAmount)
    {
      this.hundredMillions.GetComponentInChildren<Text>().color = Color.red;
      this.tensMillions.GetComponentInChildren<Text>().color = Color.red;
      this.millions.GetComponentInChildren<Text>().color = Color.red;
      this.hundredThousands.GetComponentInChildren<Text>().color = Color.red;
      this.tensThousands.GetComponentInChildren<Text>().color = Color.red;
      this.thousands.GetComponentInChildren<Text>().color = Color.red;
      this.hundreds.GetComponentInChildren<Text>().color = Color.red;
      this.tens.GetComponentInChildren<Text>().color = Color.red;
      this.ones.GetComponentInChildren<Text>().color = Color.red;
    }
    else
    {
      this.hundredMillions.GetComponentInChildren<Text>().color = Color.black;
      this.tensMillions.GetComponentInChildren<Text>().color = Color.black;
      this.millions.GetComponentInChildren<Text>().color = Color.black;
      this.hundredThousands.GetComponentInChildren<Text>().color = Color.black;
      this.tensThousands.GetComponentInChildren<Text>().color = Color.black;
      this.thousands.GetComponentInChildren<Text>().color = Color.black;
      this.hundreds.GetComponentInChildren<Text>().color = Color.black;
      this.tens.GetComponentInChildren<Text>().color = Color.black;
      this.ones.GetComponentInChildren<Text>().color = Color.black;
    }
  }

  private void UpdateValue()
  {
    this.totalValue = this.GetNewValue();
    this.SetTextColour();
    if (this.Callback == null)
      return;
    this.Callback(this.totalValue);
  }

  private enum ValueInputFields
  {
    Millions,
    Thousands,
    Hundreds,
    None,
  }
}
