// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SearchBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class SearchBar : MonoBehaviour, IKeyboardInteractable
{
  [SerializeField]
  private TMP_InputField inputField;
  [SerializeField]
  private Button searchButton;

  private void Awake()
  {
    this.PopulateInputField();
    this.searchButton.onClick.AddListener(new UnityAction(this.Search));
  }

  public void OnPressEnter()
  {
    if (this.inputField.text.Length <= 0)
      return;
    this.Search();
  }

  private void PopulateInputField()
  {
    this.inputField.onValidateInput += (TMP_InputField.OnValidateInput) ((input, chardIndex, addedChar) => addedChar.CheckForEmoji());
    this.inputField.onValueChanged.AddListener((UnityAction<string>) (input => this.searchButton.interactable = input.Length > 0));
  }

  private async void Search()
  {
    global::UI.GetInstance().ShowGenericLoading();
    global::UI.GetInstance().ChangeScreen(92);
    PlayerSearch playerSearch = new PlayerSearch();
    playerSearch.SearchTask = playerSearch.QuickSearch(this.inputField.text);
    await playerSearch.SearchTask;
    this.inputField.text = "";
    global::UI.GetInstance().HideGenericLoading();
  }
}
