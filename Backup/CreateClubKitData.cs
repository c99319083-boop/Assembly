// Decompiled with JetBrains decompiler
// Type: CreateClubKitData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CreateClubKitData
{
  public const string DefaultHomeColour = "4589DD";
  public const string DefaultAwayColour = "F27F2A";
  public string PrimColour;
  public string SecColour;
  public byte Style;
  public string ShortsColour;
  public string SocksColour;
  public bool IsPreOrder;
  public string CustomKitID = "";

  public CreateClubKitData()
  {
    this.PrimColour = Color.white.ToHex();
    this.SecColour = Color.white.ToHex();
    this.Style = (byte) 0;
    this.ShortsColour = Color.white.ToHex();
    this.SocksColour = Color.white.ToHex();
    this.IsPreOrder = false;
    this.CustomKitID = "";
  }

  public CreateClubKitData(bool isHomeKit)
  {
    this.PrimColour = isHomeKit ? "4589DD" : "F27F2A";
    this.SecColour = isHomeKit ? "4589DD" : "F27F2A";
    this.Style = (byte) 0;
    this.ShortsColour = isHomeKit ? "4589DD" : "F27F2A";
    this.SocksColour = isHomeKit ? "4589DD" : "F27F2A";
    this.IsPreOrder = false;
    this.CustomKitID = "";
  }

  public CreateClubKitData(CreateClubKitData data)
  {
    this.PrimColour = data.PrimColour;
    this.SecColour = data.SecColour;
    this.Style = data.Style;
    this.ShortsColour = data.ShortsColour;
    this.SocksColour = data.SocksColour;
    this.IsPreOrder = data.IsPreOrder;
    this.CustomKitID = data.CustomKitID;
  }

  public void SetData(
    string primaryColour,
    string secondaryColour,
    byte style,
    string shortColour,
    string sockColour)
  {
    this.PrimColour = primaryColour;
    this.SecColour = secondaryColour;
    this.Style = style;
    this.ShortsColour = shortColour;
    this.SocksColour = sockColour;
  }

  public void SetKitPreorder(bool isPreorder) => this.IsPreOrder = isPreorder;
}
