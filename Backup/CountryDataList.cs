// Decompiled with JetBrains decompiler
// Type: CountryDataList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class CountryDataList
{
  public const int StartingID = 4;

  public CountryData[] Values { get; set; }

  public CountryData this[int id] => this.Values[id];

  internal void SetSize(int count) => this.Values = new CountryData[count + 4];

  internal void Add(CountryData countryData) => this.Values[(int) countryData.ID] = countryData;

  internal int Count() => this.Values.Length;
}
