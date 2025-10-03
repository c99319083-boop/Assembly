// Decompiled with JetBrains decompiler
// Type: SquadActivity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Diagnostics;

#nullable disable
internal class SquadActivity
{
  internal int LoanedIn { get; set; }

  internal int LoanedOut { get; set; }

  internal int LoanComplete { get; set; }

  internal int Retired { get; set; }

  internal int Respawned { get; set; }

  internal int Bought { get; set; }

  internal int Sold { get; set; }

  internal int FreeOut { get; set; }

  internal int FreeIn { get; set; }

  internal int Emergency { get; set; }

  internal long Income { get; set; }

  internal long Expend { get; set; }

  [Conditional("LOG_SEASON")]
  internal void Clear()
  {
    this.LoanedIn = this.LoanedOut = this.LoanComplete = 0;
    this.Retired = this.Respawned = 0;
    this.Bought = this.Sold = 0;
    this.FreeOut = this.FreeIn = 0;
    this.Emergency = 0;
    this.Income = this.Expend = 0L;
  }

  [Conditional("LOG_SEASON")]
  internal void Add(eSquadAction action)
  {
    switch (action)
    {
      case eSquadAction.LoanedIn:
        ++this.LoanedIn;
        break;
      case eSquadAction.LoanedOut:
        ++this.LoanedOut;
        break;
      case eSquadAction.LoanComplete:
        ++this.LoanComplete;
        break;
      case eSquadAction.Retired:
        ++this.Retired;
        break;
      case eSquadAction.Respawned:
        ++this.Respawned;
        break;
      case eSquadAction.Bought:
        ++this.Bought;
        break;
      case eSquadAction.Sold:
        ++this.Sold;
        break;
      case eSquadAction.FreeOut:
        ++this.FreeOut;
        break;
      case eSquadAction.FreeIn:
        ++this.FreeIn;
        break;
      case eSquadAction.Emergency:
        ++this.Emergency;
        break;
    }
  }
}
