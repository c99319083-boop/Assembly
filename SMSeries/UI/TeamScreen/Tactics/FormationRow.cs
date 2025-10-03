// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.FormationRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class FormationRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private Image image;
  [SerializeField]
  private Toggle toggle;

  public void PopulateCustom(byte formationID, Sprite sprite)
  {
    this.SetTitle(Helpers.GetFormationButtonText((int) formationID));
    this.image.sprite = sprite;
    this.toggle.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      this.LoadCustomFormation((int) formationID);
    }));
    this.toggle.interactable = !global::UI.GetInstance().instantMatchMode && Game.instance.ManagedClubProfile.CustomFormations.ContainsKey((int) formationID);
    this.gameObject.SetActive(true);
  }

  private void LoadCustomFormation(int formationID)
  {
    TacticsController.GetInstance().GetTacticsReference().inst.copy(Game.instance.ManagedClubProfile.CustomFormations[formationID].Instructions);
    TacticsController.GetInstance().SetFormationID(formationID);
  }

  public void PopulatePreset(int formationID, Sprite sprite)
  {
    this.SetTitle(FormationData.Formations[formationID].Name);
    this.image.sprite = sprite;
    this.toggle.onValueChanged.AddListener((UnityAction<bool>) (enabled =>
    {
      if (!enabled)
        return;
      TacticsController.GetInstance().SetFormationID(formationID);
      ModalController.Instance().CloseModal();
    }));
    this.gameObject.SetActive(true);
  }

  public void Select() => this.toggle.SetIsOnWithoutNotify(true);

  private void SetTitle(string formationName)
  {
    this.transform.name = formationName;
    this.title.text = formationName;
  }
}
