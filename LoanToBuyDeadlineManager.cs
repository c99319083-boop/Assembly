// Decompiled with JetBrains decompiler
// Type: LoanToBuyDeadlineManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class LoanToBuyDeadlineManager
{
  public List<LoanReturn> DealsForDeadline { get; set; } = new List<LoanReturn>();

  public bool IsUserLoanToBuyDeadline() => this.DealsForDeadline.Count > 0;

  public void Add(LoanReturn loanBid) => this.DealsForDeadline.Add(loanBid);

  public void Remove(PlayerData playerData)
  {
    for (int index = this.DealsForDeadline.Count - 1; index >= 0; --index)
    {
      if (this.DealsForDeadline[index].PlayerId == playerData.Id)
        this.DealsForDeadline.RemoveAt(index);
    }
  }

  public List<LoanReturn> GetBids() => this.DealsForDeadline;

  public void Reset() => this.DealsForDeadline.Clear();
}
