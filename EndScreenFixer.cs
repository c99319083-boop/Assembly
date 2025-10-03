// Decompiled with JetBrains decompiler
// Type: EndScreenFixer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class EndScreenFixer : MonoBehaviour
{
  private static EndScreenFixer instance;
  private int trophyCutscene = -1;
  private bool ShouldEndHaveStarted;
  private bool startedCheck;
  private bool shouldStartChecking;
  private int attempts;
  private GameObject endContButton;

  public static EndScreenFixer Instance
  {
    get
    {
      if ((Object) EndScreenFixer.instance == (Object) null)
        EndScreenFixer.instance = new GameObject().AddComponent<EndScreenFixer>();
      return EndScreenFixer.instance;
    }
  }

  public void Init() => this.StartCoroutine(this.SetStartChecking());

  private IEnumerator SetStartChecking()
  {
    yield return (object) new WaitForSeconds(2f);
    this.shouldStartChecking = true;
  }

  private void Update()
  {
    if (!this.shouldStartChecking)
      return;
    if (!this.ShouldEndHaveStarted)
    {
      if (!((Object) SeController.instance != (Object) null) || !SeController.instance.HasFinishedMatch)
        return;
      this.ShouldEndHaveStarted = true;
    }
    else
    {
      if ((Object) this.EndContiueButton() == (Object) null || this.startedCheck || !((Object) SeController.instance != (Object) null))
        return;
      this.trophyCutscene = SeController.instance.GetTrophyCutSceneTeam();
      if (this.trophyCutscene >= 0)
        this.StartCoroutine(this.StartCheck(8f));
      else
        this.StartCoroutine(this.StartCheck(1f));
      this.startedCheck = true;
    }
  }

  private IEnumerator StartCheck(float waitVal)
  {
    EndScreenFixer endScreenFixer = this;
    yield return (object) new WaitForSeconds(waitVal);
    if ((double) endScreenFixer.EndContiueButton().GetComponent<CanvasGroup>().alpha == 0.0)
    {
      if (endScreenFixer.attempts < 3)
      {
        GameObject.Find("MatchOverlay").GetComponent<Animator>().Play("MatchUIFadeOut");
        MatchOverlay.Instance.OverlayOutroDone();
      }
      else
      {
        GameObject.Find("MatchOverlay").GetComponent<Animator>().enabled = false;
        MatchOverlay.Instance.OverlayOutroDone();
        endScreenFixer.EndContiueButton().GetComponent<CanvasGroup>().alpha = 1f;
        endScreenFixer.EndContiueButton().GetComponent<CanvasGroup>().interactable = true;
        endScreenFixer.EndContiueButton().GetComponent<CanvasGroup>().blocksRaycasts = true;
      }
      ++endScreenFixer.attempts;
      endScreenFixer.StartCoroutine(endScreenFixer.StartCheck(1f));
    }
  }

  private GameObject EndContiueButton()
  {
    if ((Object) this.endContButton == (Object) null)
    {
      this.endContButton = GameObject.Find("EndContinueButton");
      this.endContButton.GetComponent<Button>().onClick.AddListener(new UnityAction(KitTextCreator.CleanupGeneratedTextures));
    }
    return this.endContButton;
  }
}
