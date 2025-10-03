// Decompiled with JetBrains decompiler
// Type: PlayerPatience
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using UnityEngine;

#nullable disable
public class PlayerPatience
{
  public const int DefaultPlayerPatience = 5;
  public const int ConcernedPlayerPatience = 2;
  public const int TransferWantedPlayerPatience = 0;
  public const int SubmitOfferPatienceModifier = 1;
  private SquadStatusData squadStatusData;
  private ContractLengthData contractLengthData;
  private double squadStatusPatienceModifier;
  private int desiredContractLength;
  private double contractLengthPatienceModifier;
  private int desiredWages;
  private double wagePatienceModifier;

  public double CurrentPatience { get; private set; }

  public bool PatienceHasRunOut => this.CurrentPatience <= 0.0;

  public ePlayerSquadStatus DesiredSquadStatus { get; private set; }

  public double SquadStatusPatience => 5.0 - this.squadStatusPatienceModifier;

  public double ContractLengthPatience => 5.0 - this.contractLengthPatienceModifier;

  public double WagePatience => 5.0 - this.wagePatienceModifier;

  public PlayerPatience(ContractInfo contractInfo, bool hasConcerns = false, bool isTransferWanted = false)
  {
    this.CurrentPatience = (double) this.SetStartingPatience(hasConcerns, isTransferWanted);
    this.DesiredSquadStatus = contractInfo.SquadStatus;
    this.desiredContractLength = (int) contractInfo.ContractLength;
    this.desiredWages = contractInfo.DemandedWages;
    this.squadStatusData = JsonConvert.DeserializeObject<SquadStatusData>(Resources.Load<TextAsset>("SquadStatusData").text);
    this.contractLengthData = JsonConvert.DeserializeObject<ContractLengthData>(Resources.Load<TextAsset>("ContractLengthData").text);
    this.OnWageOfferChanged(0.0);
  }

  private int SetStartingPatience(bool hasConcern, bool isTransferWanted)
  {
    if (!hasConcern)
      return 5;
    return isTransferWanted ? 0 : 2;
  }

  public void OnSquadStatusChanged(ePlayerSquadStatus newStatus)
  {
    this.squadStatusPatienceModifier = this.squadStatusData.GetModifier(this.DesiredSquadStatus, newStatus);
  }

  public void OnContractLengthChanged(float contractLength)
  {
    this.contractLengthPatienceModifier = this.contractLengthData.GetModifier(this.desiredContractLength, (int) contractLength);
  }

  public void OnWageOfferChanged(double offeredWage)
  {
    if (offeredWage >= (double) this.desiredWages)
      this.wagePatienceModifier = 0.0;
    else if (offeredWage >= (double) this.desiredWages * 0.75)
      this.wagePatienceModifier = 1.0;
    else if (offeredWage >= (double) this.desiredWages * 0.5)
      this.wagePatienceModifier = 1.5;
    else
      this.wagePatienceModifier = 3.0;
  }

  public void CalculatePatience()
  {
    --this.CurrentPatience;
    this.CurrentPatience -= this.squadStatusPatienceModifier;
    this.CurrentPatience -= this.contractLengthPatienceModifier;
    this.CurrentPatience -= this.wagePatienceModifier;
  }

  public double GetProjectedPatience()
  {
    return this.CurrentPatience - 1.0 - this.squadStatusPatienceModifier - this.contractLengthPatienceModifier - this.wagePatienceModifier;
  }
}
