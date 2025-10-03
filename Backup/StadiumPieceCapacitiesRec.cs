// Decompiled with JetBrains decompiler
// Type: StadiumPieceCapacitiesRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class StadiumPieceCapacitiesRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public short pieceId { get; set; }

  public int cornerAmount { get; set; }

  public int goalAmount { get; set; }

  public int standAmount { get; set; }

  public void Add(short PieceId, StadiumCapacities stadiumCapacities)
  {
    this.pieceId = PieceId;
    this.cornerAmount = stadiumCapacities.cornerAmount;
    this.goalAmount = stadiumCapacities.goalAmount;
    this.standAmount = stadiumCapacities.standAmount;
  }
}
