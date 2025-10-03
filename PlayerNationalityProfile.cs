// Decompiled with JetBrains decompiler
// Type: PlayerNationalityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class PlayerNationalityProfile
{
  public Dictionary<CountryAssociationID, int> nationalityCount { get; set; } = new Dictionary<CountryAssociationID, int>();

  public List<CountryAssociationID> nationalityList { get; set; } = new List<CountryAssociationID>();

  public void IncrementNationalityCount(CountryAssociationID nationality)
  {
    if (this.nationalityCount.ContainsKey(nationality))
    {
      this.nationalityCount[nationality]++;
    }
    else
    {
      this.nationalityCount[nationality] = 1;
      this.nationalityList.Add(nationality);
    }
  }

  public void DecrementNationalityCount(CountryAssociationID nationality)
  {
    this.nationalityCount[nationality]--;
    if (this.nationalityCount[nationality] >= 0)
      return;
    this.nationalityCount[nationality] = 0;
  }
}
