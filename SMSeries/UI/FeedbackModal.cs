// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FeedbackModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMBotPlayer;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class FeedbackModal : MonoBehaviour
{
  private const int MinimumFeedbackCharacterCount = 5;
  [SerializeField]
  private TMP_InputField inputField;
  [SerializeField]
  private Button submitButton;
  private bool inputLegthOverMin;

  private void Awake()
  {
    this.PopulateInputField();
    this.submitButton.onClick.AddListener(new UnityAction(this.OnClickSubmitButton));
  }

  private void PopulateInputField()
  {
    this.inputField.onValidateInput += new TMP_InputField.OnValidateInput(this.OnValidateFeedbackInput);
    this.inputField.onValueChanged.AddListener(new UnityAction<string>(this.OnFeedbackInputChanged));
  }

  private char OnValidateFeedbackInput(string input, int charIndex, char addedChar)
  {
    return addedChar.CheckForEmoji();
  }

  private void OnFeedbackInputChanged(string value) => this.inputLegthOverMin = value.Length >= 5;

  private void OnClickSubmitButton()
  {
    if (this.IsCheatCode(this.inputField.text))
      return;
    if (!this.inputLegthOverMin)
      Helpers.ShowToast(Translation.GetText("feedback-modal-not-enough-text"));
    else
      ReviewController.Instance.SendUpFeedback(this.inputField.text);
  }

  private bool IsCheatCode(string text)
  {
    if (this.IsSMBotCheatCode(text))
    {
      this.StartCoroutine(SMBot.CreateSMBot());
      return true;
    }
    if (!this.IsProfilingToolCheatCode(text))
      return false;
    this.CreateProfilingTool();
    return true;
  }

  private bool IsSMBotCheatCode(string text)
  {
    return string.Equals(text, Translation.GetText("playerdesc-deepLyingPlaymaker"), StringComparison.CurrentCultureIgnoreCase);
  }

  private bool IsProfilingToolCheatCode(string text)
  {
    return string.Equals(text, Translation.GetText("playerdesc-ballWinningMid"), StringComparison.CurrentCultureIgnoreCase);
  }

  private void CreateProfilingTool()
  {
    UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("Profiler"));
  }
}
