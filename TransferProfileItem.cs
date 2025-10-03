// Decompiled with JetBrains decompiler
// Type: TransferProfileItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TransferProfileItem
{
  public AverageValue AverageTotalRating { get; set; } = new AverageValue();

  public AverageValue AverageTotalPotential { get; set; } = new AverageValue();

  public AverageValue AverageTotalAge { get; set; } = new AverageValue();

  public int AverageAge => (int) this.AverageTotalAge.Calculate;

  public float AveragePotential => this.AverageTotalPotential.Calculate;

  public float AverageRating => this.AverageTotalRating.Calculate;

  public void Reset()
  {
    this.AverageTotalAge.Reset();
    this.AverageTotalPotential.Reset();
    this.AverageTotalRating.Reset();
  }

  public void Add(PlayerData playerData)
  {
    this.AverageTotalAge.Add(playerData.Age);
    this.AverageTotalPotential.Add((int) playerData.GeneratedPotential);
    this.AverageTotalRating.Add((int) playerData.CacheRating);
  }
}
