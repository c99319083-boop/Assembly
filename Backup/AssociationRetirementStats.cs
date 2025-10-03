// Decompiled with JetBrains decompiler
// Type: AssociationRetirementStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public struct AssociationRetirementStats
{
  internal int Count;
  internal int TotalPlayers;
  internal int TotalAge;

  public int AverageAge => this.TotalPlayers > 0 ? this.TotalAge / this.TotalPlayers : 0;
}
