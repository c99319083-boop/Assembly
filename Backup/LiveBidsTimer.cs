// Decompiled with JetBrains decompiler
// Type: LiveBidsTimer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class LiveBidsTimer : MonoBehaviour
{
  [SerializeField]
  private Transform LiveBidsModal;
  private ProgressBar timer;
  private float startingTime = 15f;
  private float timeRemaining = 15f;
  private bool timerUpdating = true;
  private float halfTime;
  private float threeQuatersTime;
  private int roundTimeReduction;
  public Image barFill;
  private bool stopHalfCheck = true;

  private void Start()
  {
    this.timer = this.GetComponent<ProgressBar>();
    this.ResetTimer();
  }

  private void Update()
  {
    if (!this.timerUpdating)
      return;
    if ((double) this.timeRemaining > 0.0)
      this.timeRemaining -= Time.deltaTime;
    else
      this.LiveBidsModal.GetComponent<LiveBidsReceivedController>().ToggleDemandMoreButton(false);
    this.UpdateProgressBar();
  }

  public void ResetTimer(int round = 0)
  {
    this.roundTimeReduction = (int) this.startingTime / 3 * round;
    this.timeRemaining = 15f - (float) this.roundTimeReduction;
    this.halfTime = this.timeRemaining / 1.5f;
    this.threeQuatersTime = this.timeRemaining / 3f;
    this.timer.maxAmount = this.timeRemaining;
  }

  private void UpdateProgressBar()
  {
    this.timer.targetAmount = this.timeRemaining;
    this.UpdateProgressBarColour();
  }

  private void UpdateProgressBarColour()
  {
    if ((double) this.timeRemaining < (double) this.threeQuatersTime)
    {
      this.stopHalfCheck = false;
      this.barFill.color = Helpers.HexToColour("FF141B");
    }
    else if ((double) this.timeRemaining < (double) this.halfTime && this.stopHalfCheck)
      this.barFill.color = Helpers.HexToColour("FF9A1B");
    else
      this.barFill.color = Helpers.HexToColour("43E500");
  }

  public void StopTimerUpdating() => this.timerUpdating = false;

  public void ResumeTimer() => this.timerUpdating = true;
}
