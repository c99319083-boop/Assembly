// Decompiled with JetBrains decompiler
// Type: FixtureClubRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class FixtureClubRec
{
  public int FixtureId { get; set; }

  public int CompetitionId { get; set; }

  public short ClubId { get; set; }

  public int pId00 { get; set; }

  public short tS00 { get; set; }

  public short tF00 { get; set; }

  public byte pf00 { get; set; }

  public int pId01 { get; set; }

  public short tS01 { get; set; }

  public short tF01 { get; set; }

  public byte pf01 { get; set; }

  public int pId02 { get; set; }

  public short tS02 { get; set; }

  public short tF02 { get; set; }

  public byte pf02 { get; set; }

  public int pId03 { get; set; }

  public short tS03 { get; set; }

  public short tF03 { get; set; }

  public byte pf03 { get; set; }

  public int pId04 { get; set; }

  public short tS04 { get; set; }

  public short tF04 { get; set; }

  public byte pf04 { get; set; }

  public int pId05 { get; set; }

  public short tS05 { get; set; }

  public short tF05 { get; set; }

  public byte pf05 { get; set; }

  public int pId06 { get; set; }

  public short tS06 { get; set; }

  public short tF06 { get; set; }

  public byte pf06 { get; set; }

  public int pId07 { get; set; }

  public short tS07 { get; set; }

  public short tF07 { get; set; }

  public byte pf07 { get; set; }

  public int pId08 { get; set; }

  public short tS08 { get; set; }

  public short tF08 { get; set; }

  public byte pf08 { get; set; }

  public int pId09 { get; set; }

  public short tS09 { get; set; }

  public short tF09 { get; set; }

  public byte pf09 { get; set; }

  public int pId10 { get; set; }

  public short tS10 { get; set; }

  public short tF10 { get; set; }

  public byte pf10 { get; set; }

  public int pId11 { get; set; }

  public short tS11 { get; set; }

  public short tF11 { get; set; }

  public byte pf11 { get; set; }

  public int pId12 { get; set; }

  public short tS12 { get; set; }

  public short tF12 { get; set; }

  public byte pf12 { get; set; }

  public int pId13 { get; set; }

  public short tS13 { get; set; }

  public short tF13 { get; set; }

  public byte pf13 { get; set; }

  public int pId14 { get; set; }

  public short tS14 { get; set; }

  public short tF14 { get; set; }

  public byte pf14 { get; set; }

  public int pId15 { get; set; }

  public short tS15 { get; set; }

  public short tF15 { get; set; }

  public byte pf15 { get; set; }

  public int pId16 { get; set; }

  public short tS16 { get; set; }

  public short tF16 { get; set; }

  public byte pf16 { get; set; }

  public int pId17 { get; set; }

  public short tS17 { get; set; }

  public short tF17 { get; set; }

  public byte pf17 { get; set; }

  internal void CopyTo(FixturePlayer[] playerData)
  {
    playerData[0].Id = this.pId00;
    playerData[0].timeStarted = this.tS00;
    playerData[0].timeFinished = this.tF00;
    playerData[0].performance = this.pf00;
    playerData[1].Id = this.pId01;
    playerData[1].timeStarted = this.tS01;
    playerData[1].timeFinished = this.tF01;
    playerData[1].performance = this.pf01;
    playerData[2].Id = this.pId02;
    playerData[2].timeStarted = this.tS02;
    playerData[2].timeFinished = this.tF02;
    playerData[2].performance = this.pf02;
    playerData[3].Id = this.pId03;
    playerData[3].timeStarted = this.tS03;
    playerData[3].timeFinished = this.tF03;
    playerData[3].performance = this.pf03;
    playerData[4].Id = this.pId04;
    playerData[4].timeStarted = this.tS04;
    playerData[4].timeFinished = this.tF04;
    playerData[4].performance = this.pf04;
    playerData[5].Id = this.pId05;
    playerData[5].timeStarted = this.tS05;
    playerData[5].timeFinished = this.tF05;
    playerData[5].performance = this.pf05;
    playerData[6].Id = this.pId06;
    playerData[6].timeStarted = this.tS06;
    playerData[6].timeFinished = this.tF06;
    playerData[6].performance = this.pf06;
    playerData[7].Id = this.pId07;
    playerData[7].timeStarted = this.tS07;
    playerData[7].timeFinished = this.tF07;
    playerData[7].performance = this.pf07;
    playerData[8].Id = this.pId08;
    playerData[8].timeStarted = this.tS08;
    playerData[8].timeFinished = this.tF08;
    playerData[8].performance = this.pf08;
    playerData[9].Id = this.pId09;
    playerData[9].timeStarted = this.tS09;
    playerData[9].timeFinished = this.tF09;
    playerData[9].performance = this.pf09;
    playerData[10].Id = this.pId10;
    playerData[10].timeStarted = this.tS10;
    playerData[10].timeFinished = this.tF10;
    playerData[10].performance = this.pf10;
    playerData[11].Id = this.pId11;
    playerData[11].timeStarted = this.tS11;
    playerData[11].timeFinished = this.tF11;
    playerData[11].performance = this.pf11;
    playerData[12].Id = this.pId12;
    playerData[12].timeStarted = this.tS12;
    playerData[12].timeFinished = this.tF12;
    playerData[12].performance = this.pf12;
    playerData[13].Id = this.pId13;
    playerData[13].timeStarted = this.tS13;
    playerData[13].timeFinished = this.tF13;
    playerData[13].performance = this.pf13;
    playerData[14].Id = this.pId14;
    playerData[14].timeStarted = this.tS14;
    playerData[14].timeFinished = this.tF14;
    playerData[14].performance = this.pf14;
    playerData[15].Id = this.pId15;
    playerData[15].timeStarted = this.tS15;
    playerData[15].timeFinished = this.tF15;
    playerData[15].performance = this.pf15;
    playerData[16 /*0x10*/].Id = this.pId16;
    playerData[16 /*0x10*/].timeStarted = this.tS16;
    playerData[16 /*0x10*/].timeFinished = this.tF16;
    playerData[16 /*0x10*/].performance = this.pf16;
    playerData[17].Id = this.pId17;
    playerData[17].timeStarted = this.tS17;
    playerData[17].timeFinished = this.tF17;
    playerData[17].performance = this.pf17;
  }
}
