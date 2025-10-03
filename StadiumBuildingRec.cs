// Decompiled with JetBrains decompiler
// Type: StadiumBuildingRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class StadiumBuildingRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public short clubId { get; set; }

  public byte stand1 { get; set; }

  public byte stand2 { get; set; }

  public byte stand3 { get; set; }

  public byte stand4 { get; set; }

  public byte stand5 { get; set; }

  public byte stand6 { get; set; }

  public byte stand7 { get; set; }

  public byte stand8 { get; set; }

  public byte roof1 { get; set; }

  public byte roof2 { get; set; }

  public byte roof3 { get; set; }

  public byte roof4 { get; set; }

  public byte roof5 { get; set; }

  public byte roof6 { get; set; }

  public byte roof7 { get; set; }

  public byte roof8 { get; set; }

  public byte[] BuildRoofList()
  {
    return new byte[8]
    {
      this.roof1,
      this.roof2,
      this.roof3,
      this.roof4,
      this.roof5,
      this.roof6,
      this.roof7,
      this.roof8
    };
  }

  public byte[] BuildStandList()
  {
    return new byte[8]
    {
      this.stand1,
      this.stand2,
      this.stand3,
      this.stand4,
      this.stand5,
      this.stand6,
      this.stand7,
      this.stand8
    };
  }

  public void Add(short id, StadiumStaticData.StadiumBuilding stadiumBuilding)
  {
    this.clubId = id;
    this.stand1 = stadiumBuilding.stands[0];
    this.stand2 = stadiumBuilding.stands[1];
    this.stand3 = stadiumBuilding.stands[2];
    this.stand4 = stadiumBuilding.stands[3];
    this.stand5 = stadiumBuilding.stands[4];
    this.stand6 = stadiumBuilding.stands[5];
    this.stand7 = stadiumBuilding.stands[6];
    this.stand8 = stadiumBuilding.stands[7];
    this.roof1 = stadiumBuilding.roof[0];
    this.roof2 = stadiumBuilding.roof[1];
    this.roof3 = stadiumBuilding.roof[2];
    this.roof4 = stadiumBuilding.roof[3];
    this.roof5 = stadiumBuilding.roof[4];
    this.roof6 = stadiumBuilding.roof[5];
    this.roof7 = stadiumBuilding.roof[6];
    this.roof8 = stadiumBuilding.roof[7];
  }
}
