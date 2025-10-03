// Decompiled with JetBrains decompiler
// Type: EngineQuick_TmStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class EngineQuick_TmStats
{
  public int[] performance = new int[18];
  public int[] goal = new int[18];
  public int[] assist = new int[18];
  public int[] owngoal = new int[18];
  public int[] red = new int[18];
  public int[] yellow = new int[18];
  public int[] injury = new int[18];
  public int[] ismon = new int[18];
  public short[] timestart = new short[18];
  public short[] timefinish = new short[18];

  public EngineQuick_TmStats()
  {
  }

  public EngineQuick_TmStats(int squadSize)
  {
    this.performance = new int[squadSize];
    this.goal = new int[squadSize];
    this.assist = new int[squadSize];
    this.owngoal = new int[squadSize];
    this.red = new int[squadSize];
    this.yellow = new int[squadSize];
    this.injury = new int[squadSize];
    this.ismon = new int[squadSize];
    this.timestart = new short[squadSize];
    this.timefinish = new short[squadSize];
  }

  public void Initialise()
  {
    for (int index = 0; index < this.performance.Length; ++index)
    {
      this.assist[index] = 0;
      this.goal[index] = 0;
      this.owngoal[index] = 0;
      this.red[index] = 0;
      this.yellow[index] = 0;
      this.injury[index] = 0;
      this.ismon[index] = 0;
      this.performance[index] = 0;
      if (index < 11)
      {
        this.timestart[index] = (short) 0;
        this.timefinish[index] = (short) 90;
      }
      else
      {
        this.timestart[index] = (short) -1;
        this.timefinish[index] = (short) -1;
      }
    }
  }
}
