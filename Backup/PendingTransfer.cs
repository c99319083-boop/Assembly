// Decompiled with JetBrains decompiler
// Type: PendingTransfer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PendingTransfer : TransferBase
{
  public ContractInfo contractInfo { get; set; } = new ContractInfo();

  public PendingTransfer()
  {
  }

  public PendingTransfer(TransferBase transferBase, ContractInfo contract)
  {
    this.Copy(transferBase);
    this.contractInfo = contract;
    this.playerData.Contract.EnsureNotExpireBefore(this.Date);
  }

  internal bool Process()
  {
    if (this.Date > Game.instance.CurrentDate)
      return false;
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    if ((int) this.ClubBidFromId == (int) currentManagedClub.ClubID)
      this.TransferToManagedClub();
    else if (this.Type != eType.Loan)
    {
      TransferPlayer transferPlayer = new TransferPlayer((TransferBase) this, this.contractInfo);
      transferPlayer.CompleteDeal();
      TransfersController.instance.PendingTransferList.AddToRefreshList(this.ClubBidFromId);
      TransfersController.instance.PendingTransferList.AddToRefreshList(this.ClubBidToId);
      this.playerData.LoanParentClubId = (short) -1;
      if ((int) currentManagedClub.ClubID == (int) this.ClubBidToId)
        currentManagedClub.SoldPlayer(this.playerData, transferPlayer.Amount);
    }
    return true;
  }

  private void TransferToManagedClub()
  {
    int amount = this.Amount;
    int signingFee = 0;
    if (this.contractInfo != null)
    {
      signingFee = this.contractInfo.SigningFee;
      amount += signingFee;
    }
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    if (currentManagedClub.Balance - (double) amount > 0.0)
    {
      currentManagedClub.BoughtPlayer(this.Amount, signingFee);
      MessageManager.PendingTransferCompleted(this);
      new TransferPlayer((TransferBase) this, this.contractInfo).CompleteDeal();
    }
    else
      MessageManager.PendingTransferFallenThrough(this);
  }
}
