// Decompiled with JetBrains decompiler
// Type: CreateClubGameOverManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class CreateClubGameOverManager
{
  public const int MonthsToImprove = 6;
  private const int WarningBalance = 0;

  public DateTime StartDate { get; set; }

  public DateTime Deadline { get; set; }

  public bool InWarningState { get; set; }

  private bool IsGameOver
  {
    get
    {
      return this.InWarningState && Game.instance.CurrentDate >= this.Deadline && this.BalanceBelowWarningThreshold;
    }
  }

  private bool BalanceBelowWarningThreshold => Game.instance.CurrentManagedClub.Balance < 0.0;

  public void CheckState()
  {
    bool flag = App.instance.DEBUG_TOOLS_PROCESSING || ClubSacking.DisableUserSacking;
    if (!App.instance.IsCreateClubSave || flag)
      return;
    if (!this.InWarningState)
    {
      if (!this.BalanceBelowWarningThreshold)
        return;
      this.SetGameOverDeadline();
    }
    else if (!this.BalanceBelowWarningThreshold)
      this.Reset();
    else if (Game.instance.CurrentDate >= this.Deadline)
      this.GameOver();
    else
      this.SendWarningMessage();
  }

  private void SetGameOverDeadline()
  {
    this.StartDate = Game.instance.CurrentDate;
    this.Deadline = this.StartDate.AddMonths(6);
    this.InWarningState = true;
    MessageManager.CACFinancialDeadline();
  }

  public bool CheckGameOver()
  {
    if (this.IsGameOver)
      this.GameOver();
    return this.IsGameOver;
  }

  private void GameOver()
  {
    AnalyticsController.LogEvent("gameOver");
    ModalController.Instance().ShowGameOverModal();
  }

  private void SendWarningMessage() => MessageManager.CACFinancialWarning();

  public void Reset()
  {
    this.StartDate = new DateTime();
    this.Deadline = new DateTime();
    this.InWarningState = false;
    MessageManager.CACFinancialLifted();
  }
}
