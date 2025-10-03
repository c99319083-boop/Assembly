// Decompiled with JetBrains decompiler
// Type: NewUserSaleData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[Serializable]
public class NewUserSaleData
{
  public bool IsActive;
  public int MaxRetentionDay;

  public static bool ShouldModalTrigger() => ShopController.EligibleForNewUserSale();

  public DateTime GetLastEligibleDate()
  {
    return CustomerDataController.Instance.CustomerDataHolder.Userdata.GetRegistrationDate().AddDays((double) this.MaxRetentionDay);
  }
}
