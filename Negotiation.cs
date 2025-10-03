// Decompiled with JetBrains decompiler
// Type: Negotiation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class Negotiation
{
  public int PlayerID { get; set; }

  public ePlayerSquadStatus SquadStatus { get; set; }

  public int WagesPerWeek { get; set; }

  public int SigningFee { get; set; }

  public int ContractLength { get; set; }

  public DateTime ContractExpiry { get; set; }

  public Negotiation(PlayerData playerData, ContractInfo contractInfo, double offeredWage)
  {
    double num = offeredWage / App.CurrencyConversionRate;
    this.PlayerID = playerData.Id;
    this.SquadStatus = contractInfo.SquadStatus;
    this.WagesPerWeek = (int) num;
    this.SigningFee = contractInfo.SigningFee;
    this.ContractLength = (int) contractInfo.ContractLength;
    this.ContractExpiry = PlayerContract.ConvertContractYearsToDate((int) contractInfo.ContractLength);
  }
}
