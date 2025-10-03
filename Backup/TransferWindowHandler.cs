// Decompiled with JetBrains decompiler
// Type: TransferWindowHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class TransferWindowHandler
{
  private bool SendTransferWindowClosedMessage { get; set; }

  private bool SendTransferWindowOpenMessage { get; set; }

  public List<CountryAssociationID> InternationalTransferAssociations { get; } = new List<CountryAssociationID>();

  internal void Initialise()
  {
    this.SendTransferWindowClosedMessage = false;
    this.SendTransferWindowOpenMessage = false;
    this.SetupAssociationTransferWindows();
    this.InitialisePreProcessingTransfers();
  }

  private void SetupAssociationTransferWindows()
  {
    this.InitialiseInternationalTransferAssociations();
    IOrderedEnumerable<TransferWindowRec> orderedEnumerable = Game.instance.sqLiteDataService.transferWindowTbl.GetItems().OrderBy<TransferWindowRec, int>((Func<TransferWindowRec, int>) (x => x.AssociationId));
    CountryAssociationID key = ~CountryAssociationID.Undefined;
    AssociationTransferWindow associationTransferWindow = (AssociationTransferWindow) null;
    foreach (TransferWindowRec transferWindowRec in (IEnumerable<TransferWindowRec>) orderedEnumerable)
    {
      if ((CountryAssociationID) transferWindowRec.AssociationId != key)
      {
        associationTransferWindow?.SortWindowsOrder();
        key = (CountryAssociationID) transferWindowRec.AssociationId;
        associationTransferWindow = Game.instance.g_association[key].TransferWindowDates;
      }
      associationTransferWindow?.TransferWindows.Add(new TransferWindow(transferWindowRec));
    }
  }

  private void InitialiseInternationalTransferAssociations()
  {
    this.InternationalTransferAssociations.Clear();
    foreach (CountryData countryData in Game.instance.g_CountryData.Values)
    {
      if (countryData != null && countryData.Popular)
        this.InternationalTransferAssociations.Add(countryData.ID);
    }
  }

  public void InitialisePreProcessingTransfers()
  {
    for (int index = 0; index < this.InternationalTransferAssociations.Count; ++index)
      Game.instance.g_association[this.InternationalTransferAssociations[index]].SetIsTransferWindowOpen();
    this.UpdateTransferWindows();
  }

  private void UpdateTransferWindows()
  {
    foreach (Association association in Game.instance.g_association.Values)
      association.TransferWindowDates.Update(association.ID, association.ID == Game.CurrentUserClubAssociation.ID);
  }

  public void SendTransferWindowInfoMessages()
  {
    Association userClubAssociation = Game.CurrentUserClubAssociation;
    Game.instance.CurrentManagedClub.BudgetAllocated(userClubAssociation.IsOutsideOfTransferWindow, userClubAssociation.CurrentTransferWindowEndDate);
  }

  private void CheckIfWindowClosingSoon()
  {
    DateTime transferWindowEndDate = Game.CurrentUserClubAssociation.CurrentTransferWindowEndDate;
    int totalDays = (int) (transferWindowEndDate - Game.instance.CurrentDate).TotalDays;
    switch (totalDays)
    {
      case 1:
      case 3:
        MessageManager.TransferWindowClosingSoon(transferWindowEndDate, totalDays == 3 ? 1 : 2);
        break;
      case 7:
        if (Game.CurrentUserClubAssociation.MidSeasonTransferWindowDate < Game.instance.CurrentDate)
          AnalyticsController.LogEvent(eNotifyableEvent.eTransferDeadlineApproaching);
        MessageManager.TransferWindowClosingSoon(transferWindowEndDate);
        break;
    }
  }

  private void CheckIfWindowOpeningSoon()
  {
    DateTime transferWindowStartDate = Game.CurrentUserClubAssociation.NextTransferWindowStartDate;
    int totalDays = (int) (transferWindowStartDate - Game.instance.CurrentDate).TotalDays;
    switch (totalDays)
    {
      case 1:
      case 7:
        MessageManager.TransferWindowOpenSoon(transferWindowStartDate, totalDays == 7 ? 0 : 1);
        break;
      case 14:
        MessageManager.ScoutNetworkReminder();
        break;
    }
  }

  public void CheckIfWindowChangingSoon(bool managedClubInsideTransferWindow)
  {
    if (managedClubInsideTransferWindow)
      this.CheckIfWindowClosingSoon();
    else
      this.CheckIfWindowOpeningSoon();
  }

  internal List<CountryAssociationID> CreateShuffledAssociationList()
  {
    this.InitialisePreProcessingTransfers();
    List<CountryAssociationID> list = new List<CountryAssociationID>((IEnumerable<CountryAssociationID>) this.InternationalTransferAssociations);
    list.Shuffle<CountryAssociationID>();
    return list;
  }
}
