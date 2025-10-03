// Decompiled with JetBrains decompiler
// Type: LoanReport
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class LoanReport
{
  public int PlayerID;
  public double StartRating;

  public LoanReport()
  {
  }

  public LoanReport(int playerID, double rating)
  {
    this.PlayerID = playerID;
    this.StartRating = rating;
  }
}
