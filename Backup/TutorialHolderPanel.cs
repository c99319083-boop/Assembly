// Decompiled with JetBrains decompiler
// Type: TutorialHolderPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class TutorialHolderPanel : MonoBehaviour
{
  private Transform activePanel;
  private List<TutorialHolderPanel.HighlightableObject> highlightedObjects;
  private List<TutorialDataEntry> dataEntries;
  private string titleText;
  private int currentStep;

  public static bool TutorialPanelActive { get; private set; }

  private void OnDestroy() => this.DeactivateHighlightedObjects();

  public void Populate(TutorialData data)
  {
    this.dataEntries = data.DataEntries;
    this.titleText = Translation.GetText(data.Title);
    this.highlightedObjects = new List<TutorialHolderPanel.HighlightableObject>();
    TutorialHolderPanel.TutorialPanelActive = true;
    if (!data.IsModal)
      this.transform.Find("Background").GetComponent<Image>().color = Color.clear;
    TutorialController.TutorialOpen();
    this.ShowStep();
  }

  private void ShowStep(int index = 0)
  {
    this.DeactivateHighlightedObjects();
    if (index < 0)
      index = 0;
    this.currentStep = index;
    if (this.dataEntries.Count > index)
    {
      TutorialDataEntry dataEntry = this.dataEntries[index];
      if (dataEntry == null)
        return;
      if (dataEntry.ScreenId > 0 && global::UI.GetInstance().g_currentscreen != dataEntry.ScreenId)
        global::UI.GetInstance().ChangeScreen(dataEntry.ScreenId);
      this.activePanel = this.transform.Find(Enum.GetName(dataEntry.Position.GetType(), (object) dataEntry.Position));
      this.ShowCorrectPositionPanel(this.activePanel);
      this.activePanel.Find("TopPanel/Text").GetComponent<TextMeshProUGUI>().text = this.titleText;
      Button component1 = this.activePanel.Find("TopPanel/CloseBtn").GetComponent<Button>();
      component1.onClick.RemoveAllListeners();
      component1.onClick.AddListener(new UnityAction(this.Close));
      string str1 = $"{index + 1}/{this.dataEntries.Count}";
      this.activePanel.Find("TopPanel/ScreenNumber").GetComponent<TextMeshProUGUI>().text = str1;
      this.activePanel.Find("BottomPanel/Content/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText(dataEntry.Translation);
      string str2 = this.dataEntries.Count == index + 1 ? Translation.GetText("finish") : Translation.GetText("next");
      Button component2 = this.activePanel.Find("BottomPanel/Panel/SkipButton").GetComponent<Button>();
      component2.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = str2;
      component2.onClick.RemoveAllListeners();
      component2.onClick.AddListener((UnityAction) (() => this.ShowStep(index + 1)));
      Button component3 = this.activePanel.Find("BottomPanel/Panel/PreviousButton").GetComponent<Button>();
      component3.interactable = index > 0;
      component3.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("previous");
      component3.onClick.RemoveAllListeners();
      component3.onClick.AddListener((UnityAction) (() => this.ShowStep(index - 1)));
      this.HighlightObjects(dataEntry);
    }
    else
      this.Close();
  }

  private void Close()
  {
    TutorialHolderPanel.TutorialPanelActive = false;
    this.DeactivateHighlightedObjects();
    global::UI.UpdateContinueButton();
    ModalController.Instance().CloseModal();
    TutorialController.TutorialClose();
  }

  private void HighlightObjects(TutorialDataEntry datum)
  {
    this.highlightedObjects.Clear();
    for (int index = 0; index < datum.HighlightedObjects.Count; ++index)
    {
      if ((UnityEngine.Object) datum.HighlightedObjects[index] == (UnityEngine.Object) null)
      {
        UnityEngine.Debug.LogError((object) ($"Tutorials - (ScreenId: {global::UI.GetInstance().g_currentscreen}) | " + $"Null or Invalid HighlightObject for Step {this.currentStep + 1}/{this.dataEntries.Count}. Translation for step: {datum.Translation}"));
        break;
      }
      GameObject gameObject = datum.HighlightedObjects[index].gameObject;
      TutorialHolderPanel.HighlightableObject highlightableObject = new TutorialHolderPanel.HighlightableObject(gameObject);
      this.highlightedObjects.Add(highlightableObject);
      if (gameObject.CompareTag("TutorialAutoClickable") && gameObject.TryGetComponent<Selectable>(out Selectable _))
        ExecuteEvents.Execute<ISubmitHandler>(gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
      highlightableObject.HighlightObject();
      gameObject.SetActive(false);
      gameObject.SetActive(true);
    }
  }

  private void DeactivateHighlightedObjects()
  {
    for (int index = 0; index < this.highlightedObjects.Count; ++index)
      this.highlightedObjects[index].ResetObject();
    this.highlightedObjects.Clear();
  }

  private void ShowCorrectPositionPanel(Transform activePanel)
  {
    for (int index = 1; index < this.transform.childCount; ++index)
    {
      Transform child = this.transform.GetChild(index);
      child.gameObject.SetActive((UnityEngine.Object) activePanel == (UnityEngine.Object) child);
    }
  }

  private class HighlightableObject
  {
    private GameObject highlightedObject;
    private bool raycastTarget;
    private bool canvasAdded;

    public HighlightableObject(GameObject gameObject)
    {
      this.highlightedObject = gameObject;
      this.raycastTarget = true;
      this.canvasAdded = false;
      Image component;
      if (!this.highlightedObject.TryGetComponent<Image>(out component))
        return;
      this.raycastTarget = component.raycastTarget;
    }

    public void HighlightObject()
    {
      this.AddCanvas();
      this.DisableRaycast();
    }

    private void AddCanvas()
    {
      if (this.highlightedObject.TryGetComponent<Canvas>(out Canvas _))
        return;
      Canvas canvas = this.highlightedObject.AddComponent<Canvas>();
      canvas.overrideSorting = true;
      canvas.sortingOrder = 100;
      canvas.sortingLayerName = "Modal";
      this.canvasAdded = true;
    }

    private void DisableRaycast()
    {
      Image component;
      if (this.highlightedObject.TryGetComponent<Image>(out component))
        component.raycastTarget = false;
      this.ToggleRaycastBlocker(true);
    }

    public void ResetObject()
    {
      this.DisableTutorialUI();
      this.ToggleRaycastBlocker(false);
      Image component;
      if (this.highlightedObject.TryGetComponent<Image>(out component))
        component.raycastTarget = this.raycastTarget;
      if (!this.canvasAdded)
        return;
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.highlightedObject.GetComponent<Canvas>());
    }

    private void DisableTutorialUI()
    {
      Transform transform = this.highlightedObject.transform.Find("Tutorial");
      if (!((UnityEngine.Object) transform != (UnityEngine.Object) null))
        return;
      transform.gameObject.SetActive(false);
    }

    private void ToggleRaycastBlocker(bool enable)
    {
      Transform transform = this.highlightedObject.transform.Find("RaycastBlocker");
      if (!((UnityEngine.Object) transform != (UnityEngine.Object) null))
        return;
      transform.gameObject.SetActive(enable);
    }
  }
}
