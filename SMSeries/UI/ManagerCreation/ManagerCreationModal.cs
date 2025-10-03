// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerCreation.ManagerCreationModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerCreation;

public class ManagerCreationModal : MonoBehaviour
{
  public static System.Action OnConfirmManager;
  public static System.Action OnConfirmEditSelection;
  [SerializeField]
  private OptionsPanel optionsPanel;
  [SerializeField]
  private EditPanel editPanel;
  [Header("Confirm Button")]
  [SerializeField]
  private Button confirmButton;
  [SerializeField]
  private TMP_Text confirmText;

  private void Awake()
  {
    this.Populate();
    this.TrackScreenViewEvent();
  }

  private void OnDisable()
  {
    SceneManager.UnloadSceneAsync("ManagerCreation", UnloadSceneOptions.UnloadAllEmbeddedSceneObjects).completed += new Action<AsyncOperation>(this.UnloadScene);
  }

  private void UnloadScene(AsyncOperation asyncOperation)
  {
    CharacterSkinnedMeshFactory.ClearResourceCache();
    UnityEngine.Resources.UnloadUnusedAssets();
  }

  private void Populate()
  {
    this.optionsPanel.Populate();
    this.PopulateConfirmButton();
  }

  private void PopulateConfirmButton()
  {
    this.confirmButton.onClick.AddListener((UnityAction) (() =>
    {
      if (this.editPanel.gameObject.activeInHierarchy)
      {
        this.ConfirmEditChoice();
      }
      else
      {
        System.Action onConfirmManager = ManagerCreationModal.OnConfirmManager;
        if (onConfirmManager != null)
          onConfirmManager();
        ModalController.Instance().CloseModal();
      }
    }));
  }

  public void ConfirmEditChoice()
  {
    this.optionsPanel.ToggleCanvasGroup(true);
    this.editPanel.gameObject.SetActive(false);
    System.Action confirmEditSelection = ManagerCreationModal.OnConfirmEditSelection;
    if (confirmEditSelection != null)
      confirmEditSelection();
    this.confirmText.text = Translation.GetText("confirm");
  }

  private void TrackScreenViewEvent()
  {
    if (CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.BaseManagerType != ManagerType.Unselected)
      return;
    AnalyticsController.LogEvent("visitOnboardingManagerCustomise");
  }
}
