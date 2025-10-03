// Decompiled with JetBrains decompiler
// Type: RatingBanding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class RatingBanding
{
  public byte numKeepers { get; set; }

  public byte numDefenders { get; set; }

  public byte numMidfielders { get; set; }

  public byte numForwards { get; set; }

  public short averageAge { get; set; }

  public RatingBanding() => this.Reset();

  public void Reset()
  {
    this.numKeepers = (byte) 0;
    this.numDefenders = (byte) 0;
    this.numMidfielders = (byte) 0;
    this.numForwards = (byte) 0;
    this.averageAge = (short) 0;
  }

  public void addPlayer(ePlayerPosition playerPos, short age)
  {
    switch (playerPos)
    {
      case ePlayerPosition.Goalkeeper:
        ++this.numKeepers;
        break;
      case ePlayerPosition.Defender:
        ++this.numDefenders;
        break;
      case ePlayerPosition.Midfielder:
        ++this.numMidfielders;
        break;
      case ePlayerPosition.Attacker:
        ++this.numForwards;
        break;
    }
    this.averageAge += age;
  }

  public void removePlayer(ePlayerPosition playerPos, short age)
  {
    switch (playerPos)
    {
      case ePlayerPosition.Goalkeeper:
        --this.numKeepers;
        break;
      case ePlayerPosition.Defender:
        --this.numDefenders;
        break;
      case ePlayerPosition.Midfielder:
        --this.numMidfielders;
        break;
      case ePlayerPosition.Attacker:
        --this.numForwards;
        break;
    }
    this.averageAge -= age;
  }

  public int NumberAllPosition
  {
    get
    {
      return (int) this.numKeepers + (int) this.numDefenders + (int) this.numMidfielders + (int) this.numForwards;
    }
  }

  public bool NeedsPosition(ePlayerPosition primaryPosition)
  {
    switch (primaryPosition)
    {
      case ePlayerPosition.Goalkeeper:
        return this.numKeepers > (byte) 0;
      case ePlayerPosition.Defender:
        return this.numDefenders > (byte) 0;
      case ePlayerPosition.Midfielder:
        return this.numMidfielders > (byte) 0;
      case ePlayerPosition.Attacker:
        return this.numForwards > (byte) 0;
      default:
        throw new Exception("Invalid position");
    }
  }

  public void CopyBand(RatingBanding read)
  {
    this.numKeepers = read.numKeepers;
    this.numDefenders = read.numDefenders;
    this.numMidfielders = read.numMidfielders;
    this.numForwards = read.numForwards;
    this.averageAge = read.averageAge;
  }
}
