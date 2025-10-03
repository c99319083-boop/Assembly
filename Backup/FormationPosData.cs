// Decompiled with JetBrains decompiler
// Type: FormationPosData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class FormationPosData
{
  public int[] pos = new int[2];

  public int X => this.pos[0];

  public int Y => this.pos[1];

  public FormationPosData()
  {
  }

  public FormationPosData(int x, int y)
  {
    this.pos[0] = x;
    this.pos[1] = y;
  }

  public FormationPosData ConvertRightToLeft() => new FormationPosData(6 - this.X, 8 - this.Y);
}
