// Decompiled with JetBrains decompiler
// Type: SaveToast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class SaveToast : MonoBehaviour
{
  private float autoHideTimer;

  private void Update()
  {
    if ((double) this.autoHideTimer <= 0.0)
      return;
    this.autoHideTimer -= Time.unscaledDeltaTime;
    if ((double) this.autoHideTimer < 0.0)
      this.autoHideTimer = 0.0f;
    if ((double) this.autoHideTimer != 0.0)
      return;
    this.ShowSaveToastFailed();
  }

  public void ShowSaveToast(string translationKey)
  {
    this.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText(translationKey);
    this.transform.Find("SaveSpinner").GetComponent<Image>().fillAmount = 1f;
    this.transform.Find("SaveSpinner").GetComponent<Animator>().enabled = true;
    this.transform.Find("SaveTick").GetComponent<Image>().fillAmount = 0.0f;
    this.transform.Find("SaveCross").GetComponent<Image>().fillAmount = 0.0f;
    this.GetComponent<CanvasGroup>().alpha = 1f;
    this.autoHideTimer = 10f;
  }

  public void ShowSaveToastDone() => this.ShowDoneSaving(true);

  public void ShowSaveToastFailed() => this.ShowDoneSaving(false);

  public void ShowDoneSaving(bool success)
  {
    if ((double) this.autoHideTimer <= 0.0)
      return;
    this.StartCoroutine(this.TransitionSaveIcons(success));
  }

  public IEnumerator TransitionSaveIcons(bool tick = true)
  {
    SaveToast saveToast = this;
    saveToast.autoHideTimer = 0.0f;
    float time = 0.0f;
    bool hidingTimer = true;
    bool delayTick = true;
    yield return (object) new WaitForSeconds(1f);
    while ((double) time < 1.0)
    {
      if (hidingTimer)
      {
        time += Time.deltaTime / 0.3f;
        if ((double) time > 1.0)
        {
          saveToast.transform.Find("SaveSpinner").GetComponent<Image>().fillAmount = 0.0f;
          saveToast.transform.Find("SaveSpinner").GetComponent<Animator>().enabled = false;
          hidingTimer = false;
          time = 0.0f;
        }
        else
          saveToast.transform.Find("SaveSpinner").GetComponent<Image>().fillAmount = 1f - time;
      }
      else if (delayTick)
      {
        time += Time.deltaTime / 0.25f;
        if ((double) time > 1.0)
        {
          saveToast.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = tick ? Translation.GetText("msg-save-successful") : Translation.GetText("msg-save-failed");
          delayTick = false;
          time = 0.0f;
        }
      }
      else
      {
        time += Time.deltaTime / 0.5f;
        if ((double) time > 1.0)
          time = 1f;
        else
          saveToast.transform.Find(tick ? "SaveTick" : "SaveCross").GetComponent<Image>().fillAmount = time;
      }
      yield return (object) new WaitForEndOfFrame();
    }
    saveToast.StartCoroutine(saveToast.HideSaveToast());
  }

  public IEnumerator HideSaveToast()
  {
    SaveToast saveToast = this;
    yield return (object) new WaitForSeconds(2f);
    float num = 0.0f;
    while ((double) num < 1.0)
    {
      num += Time.deltaTime / 2f;
      if ((double) num > 1.0)
        num = 1f;
      saveToast.GetComponent<CanvasGroup>().alpha = 1f - num;
    }
    SocialChannelAdModal.canTransition = true;
  }
}
