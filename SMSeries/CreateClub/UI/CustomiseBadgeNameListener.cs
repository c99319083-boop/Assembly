// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.CustomiseBadgeNameListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

public class CustomiseBadgeNameListener : MonoBehaviour
{
  private TMP_Text nameText;

  private void OnEnable()
  {
    this.nameText = this.GetComponent<TMP_Text>();
    CustomiseBadgeModal.OnTeamNameColourSelected += new Action<Color>(this.SetColor);
    CustomiseBadgeModal.OnTeamNameChanged += new Action<string>(this.SetText);
  }

  private void OnDisable()
  {
    CustomiseBadgeModal.OnTeamNameColourSelected -= new Action<Color>(this.SetColor);
    CustomiseBadgeModal.OnTeamNameChanged -= new Action<string>(this.SetText);
  }

  private void SetColor(Color color) => this.nameText.color = color;

  private void SetText(string inputText) => this.nameText.text = inputText;
}
