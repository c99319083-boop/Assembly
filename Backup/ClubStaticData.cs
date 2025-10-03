// Decompiled with JetBrains decompiler
// Type: ClubStaticData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ClubStaticData
{
  public short ID { get; set; }

  public short WikiId { get; set; }

  public string Name { get; set; } = "";

  public CountryAssociationID CountryDataId { get; set; }

  public CountryAssociationID AssociationId { get; set; }

  public short StadiumDataId { get; set; }

  public short YearFounded { get; set; }

  internal PhotoFileURL photoFile { get; set; } = new PhotoFileURL();

  public string LogoFilename
  {
    get => this.photoFile.PhotoFileName;
    set => this.photoFile.PhotoFileName = value;
  }

  public string ShortName { get; set; } = "";

  public string MediumName { get; set; } = "";

  public int OrigFanbase { get; set; }

  public byte OrigAverageRating { get; set; }

  private Kit HomeKit { get; } = new Kit();

  private Kit AwayKit { get; } = new Kit();

  public string HomeColour1
  {
    get => this.HomeKit.Colour1;
    set => this.HomeKit.Colour1 = value;
  }

  public string HomeColour2
  {
    get => this.HomeKit.Colour2;
    set => this.HomeKit.Colour2 = value;
  }

  public string AwayColour1
  {
    get => this.AwayKit.Colour1;
    set => this.AwayKit.Colour1 = value;
  }

  public string AwayColour2
  {
    get => this.AwayKit.Colour2;
    set => this.AwayKit.Colour2 = value;
  }

  public short KitID
  {
    get => this.HomeKit.KitID;
    set => this.HomeKit.KitID = value;
  }

  public short AwayKitID
  {
    get => this.AwayKit.KitID;
    set => this.AwayKit.KitID = value;
  }

  public string HomeShortsColour1
  {
    get => this.HomeKit.ShortsColour1;
    set => this.HomeKit.ShortsColour1 = value;
  }

  public string HomeShortsColour2
  {
    get => this.HomeKit.ShortsColour2;
    set => this.HomeKit.ShortsColour2 = value;
  }

  public string AwayShortsColour1
  {
    get => this.AwayKit.ShortsColour1;
    set => this.AwayKit.ShortsColour1 = value;
  }

  public string AwayShortsColour2
  {
    get => this.AwayKit.ShortsColour2;
    set => this.AwayKit.ShortsColour2 = value;
  }
}
