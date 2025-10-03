// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.LeagueModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class LeagueModal : MonoBehaviour
{
  public Action<LeagueData> OnLeagueSelected;
  [SerializeField]
  private Toggle helperRow;
  [SerializeField]
  private Button confirmButton;
  private LeagueData chosenLeague;
  private eLeagueDataId selectedLeagueID;

  public void Populate(List<LeagueData> leagues, eLeagueDataId selectedLeague = eLeagueDataId.NoLeague)
  {
    this.selectedLeagueID = selectedLeague;
    this.PopulateAnyOption();
    for (int index = 0; index < leagues.Count; ++index)
    {
      Toggle toggle = this.PopulateOption(leagues[index]);
      if (leagues[index].Id == this.selectedLeagueID)
      {
        toggle.isOn = true;
        toggle.onValueChanged?.Invoke(true);
      }
    }
    this.helperRow.gameObject.SetActive(false);
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnConfirm));
  }

  private void PopulateAnyOption()
  {
    Toggle toggle = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle.GetComponentInChildren<TMP_Text>().text = Translation.GetText("any");
    toggle.transform.Find("Image").GetComponent<Image>().sprite = ImageController.GetInstance().LoadDefaultImage(ImageType.League);
    toggle.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.chosenLeague = (LeagueData) null;
    }));
    if (this.selectedLeagueID != eLeagueDataId.NoLeague)
      return;
    toggle.isOn = true;
    toggle.onValueChanged?.Invoke(true);
  }

  private Toggle PopulateOption(LeagueData leagueData)
  {
    Toggle toggle = UnityEngine.Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
    toggle.GetComponentInChildren<TMP_Text>().SetText(leagueData.Name);
    Image component = toggle.transform.Find("Image").GetComponent<Image>();
    Helpers.LoadCompetitionImage(eCompetitionType.League, (CompetitionID) leagueData.Id, component);
    toggle.onValueChanged.AddListener((UnityAction<bool>) (enable =>
    {
      if (!enable)
        return;
      this.chosenLeague = leagueData;
    }));
    return toggle;
  }

  private void OnConfirm()
  {
    Action<LeagueData> onLeagueSelected = this.OnLeagueSelected;
    if (onLeagueSelected != null)
      onLeagueSelected(this.chosenLeague);
    ModalController.Instance().CloseModal();
  }
}
