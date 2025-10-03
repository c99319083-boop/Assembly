// Decompiled with JetBrains decompiler
// Type: ExpectationPercentiles
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ExpectationPercentiles
{
  public double WinPercRating;
  public double FinalsPercRating;
  public double SFPercRating;
  public double QFPercRating;
  public double R16PercRating;
  private float WinPercentile;
  private float FinalsPercentile;
  private float SFPercentile;
  private float QFPercentile;
  private float R16Percentile;

  public ExpectationPercentiles(
    float winPercentile,
    float finalPercentile,
    float sfPercentile,
    float qfPercentile,
    float r16Percentile)
  {
    this.WinPercentile = winPercentile;
    this.FinalsPercentile = finalPercentile;
    this.SFPercentile = sfPercentile;
    this.QFPercentile = qfPercentile;
    this.R16Percentile = r16Percentile;
  }

  public void SetPercentiles(List<int> ratings)
  {
    this.WinPercRating = this.Percentile(ratings, (double) this.WinPercentile);
    this.FinalsPercRating = this.Percentile(ratings, (double) this.FinalsPercentile);
    this.SFPercRating = this.Percentile(ratings, (double) this.SFPercentile);
    this.QFPercRating = this.Percentile(ratings, (double) this.QFPercentile);
    this.R16PercRating = this.Percentile(ratings, (double) this.R16Percentile);
  }

  public double Percentile(List<int> sequence, double percentile)
  {
    int count = sequence.Count;
    double num1 = (double) (count - 1) * percentile + 1.0;
    if (num1 == 1.0)
      return (double) sequence[0];
    if (num1 == (double) count)
      return (double) sequence[count - 1];
    int index = (int) num1;
    double num2 = num1 - (double) index;
    return (double) sequence[index - 1] + num2 * (double) (sequence[index] - sequence[index - 1]);
  }
}
