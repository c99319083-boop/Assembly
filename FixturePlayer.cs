// Decompiled with JetBrains decompiler
// Type: FixturePlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class FixturePlayer
{
  public int Id;
  public short timeStarted;
  public short timeFinished;
  public byte performance;

  public short GoalsScored { get; set; }

  public short TimePlayed => (short) ((int) this.timeFinished - (int) this.timeStarted);

  public void CopyFrom(FixturePlayer _Player)
  {
    this.Id = _Player.Id;
    this.timeStarted = _Player.timeStarted;
    this.timeFinished = _Player.timeFinished;
    this.performance = _Player.performance;
  }

  public void Update(int _PlayerId, short _timeStarted, short _timeFinished, byte _performance)
  {
    this.Id = _PlayerId;
    this.timeStarted = _timeStarted;
    this.timeFinished = _timeFinished;
    this.performance = _performance;
  }
}
