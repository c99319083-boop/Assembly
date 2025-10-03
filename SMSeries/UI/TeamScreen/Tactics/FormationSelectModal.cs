// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.FormationSelectModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class FormationSelectModal : MonoBehaviour
{
  [SerializeField]
  private FormationSpriteData spriteData;
  [SerializeField]
  private FormationRow helperRow;

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    this.helperRow.transform.parent.DisableAllChildren();
    this.PopulatePresetFormations();
    this.PopulateCustomFormations();
    this.helperRow.gameObject.SetActive(false);
  }

  private void PopulateCustomFormations()
  {
    byte formationid = TacticsController.GetInstance().GetTacticsReference().inst.formationid;
    List<int> customFormationIds = CustomFormationController.CustomFormationIDs;
    for (int index = 0; index < customFormationIds.Count; ++index)
    {
      byte formationID = (byte) customFormationIds[index];
      FormationRow formationRow = Object.Instantiate<FormationRow>(this.helperRow, this.helperRow.transform.parent);
      Sprite formationSprite = this.spriteData.GetFormationSprite((int) formationID);
      formationRow.PopulateCustom(formationID, formationSprite);
      if ((int) formationid == (int) formationID)
        formationRow.Select();
    }
  }

  private void PopulatePresetFormations()
  {
    byte formationid = TacticsController.GetInstance().GetTacticsReference().inst.formationid;
    List<byte> userFormations = FormationData.UserFormations;
    for (int index = 0; index < userFormations.Count; ++index)
    {
      Formation formation = FormationData.Formations[(int) userFormations[index]];
      if (formation.PosData.Length != 0)
      {
        FormationRow formationRow = Object.Instantiate<FormationRow>(this.helperRow, this.helperRow.transform.parent);
        Sprite formationSprite = this.spriteData.GetFormationSprite(formation.Id);
        formationRow.PopulatePreset(formation.Id, formationSprite);
        if ((int) formationid == formation.Id)
          formationRow.Select();
      }
    }
  }
}
