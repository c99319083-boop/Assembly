// Decompiled with JetBrains decompiler
// Type: PlayerStaticData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public abstract class PlayerStaticData : PersonData
{
  public const int RightFoot = 0;
  public const int LeftFoot = 1;
  public const int BothFeet = 2;

  public int Position { get; set; }

  public int PreferredPosition { get; set; }

  public byte Description { get; set; }

  public byte Foot { get; set; }

  public byte Height { get; set; }

  public byte Weight { get; set; }

  public byte SupposedPotential { get; set; }

  public byte GeneratedPotential { get; set; }

  public RGYBCode RGYBCode { get; set; }

  public byte HairColour { get; set; }

  public byte HairStyle { get; set; }

  public byte SkinColour { get; set; }

  public byte FacialHair { get; set; }

  public byte AttributesRankVotes { get; set; }

  public string AttributesRank { get; set; }

  public int WikiId { get; set; }

  public byte StartRating { get; set; }

  public bool StartInDecline { get; set; }
}
