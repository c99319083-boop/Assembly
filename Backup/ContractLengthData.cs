// Decompiled with JetBrains decompiler
// Type: ContractLengthData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ContractLengthData
{
  public List<ContractLengthData.ContractLengthEntry> Data { get; set; }

  public double GetModifier(int desiredContractLength, int offeredContractLength)
  {
    return this.Data.Where<ContractLengthData.ContractLengthEntry>((Func<ContractLengthData.ContractLengthEntry, bool>) (x => x.ID == desiredContractLength)).FirstOrDefault<ContractLengthData.ContractLengthEntry>().Table.GetModifier(offeredContractLength);
  }

  public class ContractLengthEntry
  {
    public int ID { get; set; }

    public ContractLengthData.ContractLengthTable Table { get; set; }
  }

  public class ContractLengthTable
  {
    public double OneYear { get; set; }

    public double TwoYears { get; set; }

    public double ThreeYears { get; set; }

    public double FourYears { get; set; }

    public double FiveYears { get; set; }

    public double GetModifier(int contractLength)
    {
      switch (contractLength)
      {
        case 1:
          return this.OneYear;
        case 2:
          return this.TwoYears;
        case 3:
          return this.ThreeYears;
        case 4:
          return this.FourYears;
        case 5:
          return this.FiveYears;
        default:
          return 0.0;
      }
    }
  }
}
