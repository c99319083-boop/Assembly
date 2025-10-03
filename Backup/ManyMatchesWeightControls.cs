// Decompiled with JetBrains decompiler
// Type: ManyMatchesWeightControls
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using TMPro;
using UnityEngine;

#nullable disable
public class ManyMatchesWeightControls : MonoBehaviour
{
  public TMP_InputField DribbleWeightInput;
  public TMP_InputField HOLDWeightInput;
  public TMP_InputField STANDOFFWeightInput;
  public TMP_InputField PASSWeightInput;
  public TMP_InputField BACKPASSWeightInput;
  public TMP_InputField SPACEBALLWeightInput;
  public TMP_InputField THROUGHWeightInput;
  public TMP_InputField SHOOTWeightInput;
  public TMP_InputField CROSSWeightInput;
  public TMP_InputField LONGBALLWeightInput;
  public TMP_InputField CLEARWeightInput;
  public TMP_InputField CLEAR_PANIC_CHANCEWeightInput;
  public TMP_InputField CLEAR_PANICWeightInput;
  public TMP_InputField CATCHWeightInput;
  public TMP_InputField PUNCHWeightInput;
  private System.Action OnUpdate;

  private void Awake()
  {
    this.InitUIElement(this.DribbleWeightInput, cMatchSetup.DRIBBLE_WEIGHT);
    this.InitUIElement(this.HOLDWeightInput, cMatchSetup.HOLD_WEIGHT);
    this.InitUIElement(this.STANDOFFWeightInput, cMatchSetup.STANDOFF_WEIGHT);
    this.InitUIElement(this.PASSWeightInput, cMatchSetup.PASS_WEIGHT);
    this.InitUIElement(this.BACKPASSWeightInput, cMatchSetup.BACKPASS_WEIGHT);
    this.InitUIElement(this.SPACEBALLWeightInput, cMatchSetup.SPACEBALL_WEIGHT);
    this.InitUIElement(this.THROUGHWeightInput, cMatchSetup.THROUGH_BALL_WEIGHT);
    this.InitUIElement(this.SHOOTWeightInput, cMatchSetup.SHOOT_WEIGHT);
    this.InitUIElement(this.CROSSWeightInput, cMatchSetup.CROSS_WEIGHT);
    this.InitUIElement(this.LONGBALLWeightInput, cMatchSetup.LONGBALL_WEIGHT);
    this.InitUIElement(this.CLEARWeightInput, cMatchSetup.CLEAR_WEIGHT);
    this.InitUIElement(this.CLEAR_PANICWeightInput, cMatchSetup.CLEAR_PANIC_CHANCE);
    this.InitUIElement(this.CATCHWeightInput, cMatchSetup.CATCH_WEIGHT);
    this.InitUIElement(this.PUNCHWeightInput, cMatchSetup.PUNCH_WEIGHT);
  }

  private void Update()
  {
    System.Action onUpdate = this.OnUpdate;
    if (onUpdate == null)
      return;
    onUpdate();
  }

  private void InitUIElement(TMP_InputField display, EditableFloat valueStore)
  {
    display.text = valueStore.Value.ToString();
    this.OnUpdate += (System.Action) (() => this.OnValueChanged(display, valueStore));
  }

  private void OnValueChanged(TMP_InputField display, EditableFloat valueStore)
  {
    string text = display.text;
    float val = -1f;
    ref float local = ref val;
    if (!float.TryParse(text, out local) || (double) val == (double) valueStore.Value)
      return;
    valueStore.OverrideBase(val);
  }
}
