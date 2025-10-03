// Decompiled with JetBrains decompiler
// Type: PersonData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class PersonData
{
  public int Id { get; set; }

  internal string Forename { get; set; } = "";

  internal string Surname { get; set; } = "";

  public CountryAssociationID CountryDataId { get; set; }

  public global::CountryData CountryData() => Game.instance.g_CountryData[(int) this.CountryDataId];

  internal PhotoFileURL photoFileName { get; set; } = new PhotoFileURL();

  public string PhotoFileName
  {
    get => this.photoFileName.PhotoFileName;
    set => this.photoFileName.PhotoFileName = value;
  }

  public DateTime DateOfBirth { get; set; }

  public PersonData()
  {
    this.Forename = "";
    this.Surname = "";
    this.CountryDataId = ~CountryAssociationID.Undefined;
    this.PhotoFileName = "";
  }

  public string Name => $"{this.Forename} {this.Surname}";

  public string FullName
  {
    get
    {
      return this.Forename == null || this.Surname == null || this.Forename.Length == 0 || this.Surname.Length == 0 ? this.Id.ToString() ?? "" : $"{this.Forename} {this.Surname}";
    }
  }

  public string ShortName
  {
    get
    {
      return string.IsNullOrEmpty(this.Forename) ? this.Surname : $"{this.Forename.Substring(0, 1)}. {this.Surname}";
    }
  }

  public int Age
  {
    get
    {
      DateTime dateTime = Game.instance.CurrentDate;
      if (dateTime.Year < Game.GameStartDate.Year)
        dateTime = Game.GameStartDate;
      int age = dateTime.Year - this.DateOfBirth.Year;
      int num = dateTime.Month - this.DateOfBirth.Month;
      if (num < 0 || num == 0 && dateTime.Day < this.DateOfBirth.Day)
        --age;
      return age;
    }
  }

  public byte AgeAtDate(DateTime theDate)
  {
    if (theDate == DateTime.MinValue)
      return (byte) this.Age;
    int num1 = theDate.Year - this.DateOfBirth.Year;
    int num2 = theDate.Month - this.DateOfBirth.Month;
    if (num2 < 0 || num2 == 0 && theDate.Day < this.DateOfBirth.Day)
      --num1;
    return (byte) num1;
  }
}
