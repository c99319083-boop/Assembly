// Decompiled with JetBrains decompiler
// Type: InternationalResignButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class InternationalResignButton : MonoBehaviour
{
  private InternationalTeam UserTeam => Game.instance.CurrentManagedInternationalTeam;

  private void Awake() => this.AssignOnClick();

  private void AssignOnClick()
  {
    Button component = this.transform.GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() =>
    {
      if (!this.UserTeam.CurrentlyInComp())
        this.ShowConfirmResignModal();
      else
        Helpers.ShowToast(Translation.GetText("int-noresign-tournament"));
    }));
  }

  private void ShowConfirmResignModal()
  {
    ModalController.Instance().ShowConfirmModal(Translation.GetText("int-resign-title"), Translation.TemplateReplace(Translation.GetText("int-resign-confirm"), new Dictionary<string, string>()
    {
      {
        "Teamname",
        this.UserTeam.Name
      }
    }), (System.Action) (() =>
    {
      this.UserTeam.Manager.LeaveTeam();
      ModalController.Instance().CloseModal();
    }));
  }
}
