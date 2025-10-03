// Decompiled with JetBrains decompiler
// Type: TransferTransactions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TransferTransactions
{
  internal int Sold { get; set; }

  internal int Value { get; set; }

  internal int LoanedOut { get; set; }

  internal int LoanEnd { get; set; }

  internal int Respawn { get; set; }

  internal int FreeAgentSigned { get; set; }

  internal int ToFreeAgent { get; set; }

  internal int FreeAgentListCount { get; set; }

  internal int AssociationCount { get; set; }

  internal int AssociationCountUnder75Rated { get; set; }

  internal int LeagueCount { get; set; }

  internal void Reset()
  {
    this.Sold = this.Value = this.LoanedOut = this.LoanEnd = this.Respawn = this.FreeAgentSigned = 0;
    this.LeagueCount = this.AssociationCount = this.AssociationCountUnder75Rated = 0;
  }

  internal void PlayerMoved(TransferBase deal)
  {
    switch (deal.Type)
    {
      case eType.Transfer:
        ++this.Sold;
        this.Value += deal.Amount;
        if (deal.MovingLeagues)
          ++this.LeagueCount;
        if (!deal.MovingAssociations)
          break;
        ++this.AssociationCount;
        if (deal.playerData.CacheRating >= (byte) 75)
          break;
        ++this.AssociationCountUnder75Rated;
        break;
      case eType.Loan:
        ++this.LoanedOut;
        break;
      case eType.Respawn:
        ++this.Respawn;
        break;
      case eType.FreeAgent:
        ++this.FreeAgentSigned;
        break;
    }
  }

  internal void Update()
  {
    this.FreeAgentListCount = TransfersController.instance.FreeAgentManager.allFreeAgentsList.Count;
    this.Reset();
  }
}
