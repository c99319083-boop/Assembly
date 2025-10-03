// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Training.DrillDropdownSelectRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Training;

public class DrillDropdownSelectRow : MonoBehaviour
{
  private const int ManagerSlotIndex = 7;
  public static System.Action OnDrillOptionSelected;
  [SerializeField]
  private TMP_Dropdown dropdown;
  [SerializeField]
  private TMP_Text drillValueText;
  [SerializeField]
  private GameObject lockedBlocker;
  [SerializeField]
  private TMP_Text lockedText;
  [SerializeField]
  private Image dropdownIcon;
  [SerializeField]
  private Image lockIcon;
  [SerializeField]
  private TrainingSpriteData spriteData;
  private int drillIndex;
  private bool sessionLocked;
  private int managerTraitMultiplierLevel = 1;

  private bool IsManagerSlot => this.drillIndex == 7;

  private global::Training.TrainingSession TrainingSession
  {
    get
    {
      return this.drillIndex == 7 ? Game.instance.g_trainingManager.ManagerTraitSession : Game.instance.g_trainingManager.Sessions[this.drillIndex];
    }
    set
    {
      if (this.drillIndex == 7)
        Game.instance.g_trainingManager.ManagerTraitSession = value;
      else
        Game.instance.g_trainingManager.Sessions[this.drillIndex] = value;
    }
  }

  private int UnlockLevel
  {
    get
    {
      int unlockLevel;
      switch (this.drillIndex)
      {
        case 2:
          unlockLevel = 2;
          break;
        case 3:
          unlockLevel = 4;
          break;
        case 4:
          unlockLevel = 6;
          break;
        case 5:
          unlockLevel = 8;
          break;
        case 6:
          unlockLevel = 10;
          break;
        default:
          unlockLevel = 0;
          break;
      }
      return unlockLevel;
    }
  }

  private void Awake()
  {
    this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnDropdownValueChanged));
    DrillDropdownSelectRow.OnDrillOptionSelected += new System.Action(this.DrillOptionSelected);
  }

  private void OnDestroy()
  {
    DrillDropdownSelectRow.OnDrillOptionSelected -= new System.Action(this.DrillOptionSelected);
  }

  public void Populate(int drillIndex)
  {
    this.drillIndex = drillIndex;
    if (this.IsManagerSlot && !ManagerTraitsController.Instance.UserHasTrait(TraitId.EfficientTraining))
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      this.sessionLocked = this.TrainingSession == global::Training.TrainingSession.LOCKED;
      this.PopulateDropdownOptions();
      if (this.sessionLocked)
      {
        this.DisableDropdown();
        this.transform.SetAsLastSibling();
      }
      else
      {
        UnlockedManagerTraitData trait;
        if (ManagerTraitsController.Instance.TryGetTrait(TraitId.EfficientTraining, out trait))
          this.managerTraitMultiplierLevel = trait.currentTraitLevel;
        this.SetInteractableStateUI();
        this.SetInitialSelectedValue(this.sessionLocked);
      }
    }
  }

  private void DisableDropdown()
  {
    this.dropdown.SetValueWithoutNotify(1);
    this.dropdown.interactable = false;
    if (this.drillIndex != 7)
      this.lockedText.SetText($"{Translation.GetText("facility-level")} {this.UnlockLevel}");
    else
      this.lockedText.SetText(Translation.GetText("unlock-with-manager-trait"));
    this.SetInteractableStateUI();
  }

  private void PopulateDropdownOptions()
  {
    foreach (global::Training.TrainingSession trainingSession in Enum.GetValues(typeof (global::Training.TrainingSession)))
    {
      if (trainingSession != global::Training.TrainingSession.LOCKED || this.sessionLocked)
        this.dropdown.options.Add(new TMP_Dropdown.OptionData(trainingSession.GetTranslation(), this.spriteData.GetSprite(trainingSession)));
    }
  }

  private void SetInteractableStateUI()
  {
    this.lockedBlocker.SetActive(!this.dropdown.interactable);
    this.lockIcon.enabled = !this.dropdown.interactable;
    this.dropdownIcon.enabled = this.dropdown.interactable;
  }

  private void SetInitialSelectedValue(bool sessionLocked)
  {
    int trainingSession = (int) this.TrainingSession;
    global::Training.TrainingSession input = this.TrainingSession;
    if (!sessionLocked && trainingSession > 1)
      input = (global::Training.TrainingSession) (trainingSession - 1);
    this.dropdown.SetValueWithoutNotify((int) input);
    this.SetIncreaseText(this.TrainingSession);
  }

  private void OnDropdownValueChanged(int index)
  {
    global::Training.TrainingSession selectedSession = index > 0 ? (global::Training.TrainingSession) (index + 1) : (global::Training.TrainingSession) index;
    if (this.IsManagerSlot)
      this.SetManagerDrillSession(selectedSession);
    else if (selectedSession == global::Training.TrainingSession.AVAILABLE)
    {
      --Game.instance.g_trainingManager.SessionCount;
      this.SetTrainingSession(selectedSession);
    }
    else if (Game.instance.g_trainingManager.SessionAtLimit(selectedSession))
    {
      if (this.TrainingSession != global::Training.TrainingSession.AVAILABLE)
        --Game.instance.g_trainingManager.SessionCount;
      this.SetTrainingSession(global::Training.TrainingSession.AVAILABLE);
      Helpers.ShowToast(Translation.SingularReplace("at-session-limit", "2"));
      this.dropdown.SetValueWithoutNotify(0);
    }
    else if (this.TrainingSession == global::Training.TrainingSession.AVAILABLE && Game.instance.g_trainingManager.AtSessionCap)
    {
      Helpers.ShowToast(Translation.GetText("at-session-cap"));
      this.dropdown.SetValueWithoutNotify(0);
    }
    else
    {
      if (this.TrainingSession == global::Training.TrainingSession.AVAILABLE)
        ++Game.instance.g_trainingManager.SessionCount;
      this.SetTrainingSession(selectedSession);
    }
  }

  private void SetManagerDrillSession(global::Training.TrainingSession selectedSession)
  {
    if (Game.instance.g_trainingManager.SessionAtLimit(selectedSession))
    {
      this.TrainingSession = global::Training.TrainingSession.AVAILABLE;
      Helpers.ShowToast(Translation.SingularReplace("at-session-limit", "2"));
      this.dropdown.SetValueWithoutNotify(0);
    }
    else
      this.SetTrainingSession(selectedSession);
  }

  private void SetTrainingSession(global::Training.TrainingSession selectedSession)
  {
    this.TrainingSession = selectedSession;
    System.Action drillOptionSelected = DrillDropdownSelectRow.OnDrillOptionSelected;
    if (drillOptionSelected == null)
      return;
    drillOptionSelected();
  }

  private void DrillOptionSelected() => this.SetIncreaseText(this.TrainingSession);

  private void SetIncreaseText(global::Training.TrainingSession trainingSession)
  {
    if (trainingSession == global::Training.TrainingSession.AVAILABLE || trainingSession == global::Training.TrainingSession.LOCKED)
    {
      this.drillValueText.SetText("");
    }
    else
    {
      float increaseForSession = global::Training.GetDrillIncreaseForSession(trainingSession);
      if (this.IsManagerSlot)
        this.drillValueText.SetText("+{0}%", (float) this.managerTraitMultiplierLevel * increaseForSession);
      else
        this.drillValueText.SetText("+{0}%", increaseForSession);
    }
  }
}
