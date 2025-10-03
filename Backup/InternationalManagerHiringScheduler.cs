// Decompiled with JetBrains decompiler
// Type: InternationalManagerHiringScheduler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class InternationalManagerHiringScheduler
{
  public List<InternationalHiring> CountriesLookingForManager = new List<InternationalHiring>();

  public void Run()
  {
    for (int index = 0; index < this.CountriesLookingForManager.Count; ++index)
      this.CountriesLookingForManager[index].ProcessSearch();
  }

  public void AddCountryLookingForManager(CountryAssociationID countryID)
  {
    this.CountriesLookingForManager.Add(new InternationalHiring(countryID));
  }

  public void RemoveCountryLookingForManager(CountryAssociationID teamID)
  {
    InternationalHiring countryHiring = this.GetCountryHiring(teamID);
    if (countryHiring == null)
      return;
    this.CountriesLookingForManager.Remove(countryHiring);
  }

  public InternationalHiring GetCountryHiring(CountryAssociationID teamID)
  {
    return this.CountriesLookingForManager.Where<InternationalHiring>((Func<InternationalHiring, bool>) (x => x.CountryID == teamID)).FirstOrDefault<InternationalHiring>();
  }
}
