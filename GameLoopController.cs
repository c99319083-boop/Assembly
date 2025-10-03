// Decompiled with JetBrains decompiler
// Type: GameLoopController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class GameLoopController
{
  public static System.Action OnGameLoopPaused;
  private bool stopLooping;
  private bool delayLooping;
  private ChangeScreenCommand changeScreenCommand;
  private ChangeScreenCommand delayScreenCommand;
  private DateTime lastMessageDate;
  public float DelayInSecs = 5f;

  public static GameLoopController Instance { get; private set; }

  static GameLoopController() => GameLoopController.Instance = new GameLoopController();

  public bool IsPaused => this.stopLooping;

  public bool IsDelayed => this.delayLooping;

  public void SetIsDelayed(bool set) => this.delayLooping = set;

  private void DelayGameLoop(ChangeScreenCommand changeScreenCommand)
  {
    this.delayLooping = true;
    this.delayScreenCommand = changeScreenCommand;
  }

  internal void PauseMatchDay(bool fixtureNow)
  {
    if (fixtureNow)
      this.PauseGameLoop();
    else
      this.DelayGameLoopForMatchdayFixturesScreen();
  }

  private void PauseGameLoop(ChangeScreenCommand changeScreenCommand)
  {
    System.Action onGameLoopPaused = GameLoopController.OnGameLoopPaused;
    if (onGameLoopPaused != null)
      onGameLoopPaused();
    this.stopLooping = true;
    this.OverrideNextScreenIfHigherPriority(changeScreenCommand);
  }

  public void PauseGameLoop(int screenID = -1)
  {
    if (screenID == -1)
      screenID = UI.Mode == GameMode.Club ? 4 : 106;
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenGenericCommand(screenID));
  }

  public void PauseGameLoopForInternationalMatchDay()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ManagedInternationalMatchDayCommand());
  }

  public void PauseGameLoopForResponseMessage(int messageID)
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenInboxResponseCommand(messageID));
  }

  public void PauseGameLoopForContinentalDraw(Competition continentalComp)
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenContinentalDrawCommand(continentalComp));
  }

  public void PauseGameLoopForSacking()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenSackingModalCommand());
  }

  public void PauseGameLoopForInternationalSquadConfirmation()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenInternationalSquadSelectionCommand());
  }

  public void PauseGameLoopForPreseasonComp()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenPreseasonCompModalCommand());
  }

  public void PauseGameLoopForInvestorObjectives()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenInvestorObjectiveModalCommand());
  }

  public void PauseGameLoopForCupDraw(Cup cup)
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenCupDrawCommand(cup));
  }

  public void PauseGameLoopForMatchdayFixturesScreen()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenFixturesCommand());
  }

  public void DelayGameLoopForMatchdayFixturesScreen()
  {
    this.DelayGameLoop((ChangeScreenCommand) new ChangeScreenFixturesCommand_Delay());
    this.DelayInSecs = 1f;
  }

  public void PauseGameLoopForMatchdayPreviewScreen()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenMatchPreviewCommand());
  }

  public void PauseGameLoopForMatchdayResultsScreen()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenResultsCommand());
  }

  public void DelayGameLoopForMatchdayResultsScreen()
  {
    this.DelayGameLoop((ChangeScreenCommand) new ChangeScreenResultsCommand_Delay());
    this.DelayInSecs = 2f;
  }

  public void PauseGameLoopForMatchdaySquadNumberModal()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenSquadNumbersCommand());
  }

  public void PauseGameLoopForPreMatchBoostModal()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenPreMatchBoostCommand());
  }

  public void PauseGameLoopEndOfSeason()
  {
    this.PauseGameLoop((ChangeScreenCommand) new ChangeScreenEndSeasonCommand());
  }

  private void OverrideNextScreenIfHigherPriority(ChangeScreenCommand nextScreenCommand)
  {
    if (this.changeScreenCommand != null && this.GetScreenPriority(nextScreenCommand.ScreenID) <= this.GetScreenPriority(this.changeScreenCommand.ScreenID))
      return;
    this.changeScreenCommand = nextScreenCommand;
  }

  private int GetScreenPriority(int screenID)
  {
    int screenPriority;
    switch (screenID)
    {
      case -1:
        screenPriority = 0;
        break;
      case 4:
        screenPriority = 1;
        break;
      case 19:
        screenPriority = 4;
        break;
      case 26:
        screenPriority = 3;
        break;
      case 34:
        screenPriority = 5;
        break;
      case 36:
        screenPriority = 6;
        break;
      case 97:
        screenPriority = 7;
        break;
      case 98:
        screenPriority = 10;
        break;
      case 200:
        screenPriority = 8;
        break;
      case 202:
        screenPriority = 9;
        break;
      default:
        screenPriority = 2;
        break;
    }
    return screenPriority;
  }

  public void ShowInboxIfApplicable()
  {
    if (this.changeScreenCommand == null || this.GetScreenPriority(this.changeScreenCommand.ScreenID) >= this.GetScreenPriority(26) || !this.NewUnreadMessageAvailable())
      return;
    this.changeScreenCommand = (ChangeScreenCommand) new ChangeScreenGenericCommand(UI.Mode == GameMode.Club ? 4 : 106);
  }

  public void ShowNextScreen()
  {
    if (this.changeScreenCommand == null || App.instance.ReturningFromMatchday)
      return;
    this.changeScreenCommand.Execute();
  }

  public void ShowDelayScreen()
  {
    if (this.delayScreenCommand == null || App.instance.ReturningFromMatchday)
      return;
    this.delayScreenCommand.Execute();
  }

  private bool NewUnreadMessageAvailable()
  {
    Message newestMessage = Messages.GetNewestMessage();
    return newestMessage != null && newestMessage.Date > this.lastMessageDate;
  }

  public void Reset()
  {
    this.stopLooping = false;
    this.changeScreenCommand = (ChangeScreenCommand) null;
    Message newestMessage = Messages.GetNewestMessage();
    if (newestMessage != null)
      this.lastMessageDate = newestMessage.Date;
    else
      this.lastMessageDate = DateTime.MinValue;
  }
}
