// Decompiled with JetBrains decompiler
// Type: CupData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
public class CupData
{
  public short CupDataID { get; set; }

  public string Name { get; set; }

  public string LogoFilename { get; set; }

  public List<int> stadiumID { get; set; }

  public CountryAssociationID CountryID { get; set; }

  public CupTypeID SubType { get; set; }

  public int CupOrderIndex { get; set; }

  public short LastSeasonsWinner { get; set; }

  public Dictionary<short, short> Honours { get; set; } = new Dictionary<short, short>();

  public List<short> Entrants { get; set; } = new List<short>();

  public string CountryCode => this.CountryData.Code;

  public CountryData CountryData => Game.instance.g_CountryData[(int) this.CountryID];

  public void LoadNamePack(string nameString, string logoFileUrl)
  {
    this.Name = nameString;
    this.LogoFilename = logoFileUrl;
  }

  public void SetDefaultClubCupNamePack()
  {
    string nationality = this.CountryData.Nationality;
    switch (this.CupOrderIndex)
    {
      case 1:
        this.Name = $"{nationality} {Translation.GetText("cup")}";
        break;
      case 2:
        this.Name = $"{nationality} {Translation.GetText("shield")}";
        break;
      case 3:
        this.Name = $"{nationality} {Translation.GetText("super-cup")}";
        break;
    }
    this.LogoFilename = "";
  }

  public void SetDefaultInternationalCupNamePack()
  {
    string str1;
    switch ((CupID) this.CupDataID)
    {
      case CupID.FifaWorldCup:
        str1 = Translation.GetText("world");
        break;
      case CupID.Euros:
        str1 = Translation.GetText("european");
        break;
      case CupID.AfcAsianCup:
        str1 = Translation.GetText("asian");
        break;
      case CupID.CopaAmerica:
        str1 = Translation.GetText("south-american");
        break;
      case CupID.AfricaCupOfNations:
        str1 = Translation.GetText("african");
        break;
      default:
        str1 = "";
        break;
    }
    string str2 = str1;
    this.Name = Translation.TemplateReplace(Translation.GetText("international-trophy"), new Dictionary<string, string>()
    {
      {
        "Region",
        str2
      }
    });
    this.LogoFilename = "";
  }

  public void LoadCupHonors(List<short> honours)
  {
    if (honours.Count % 2 != 0)
      return;
    for (int index = honours.Count - 1; index > 0; index -= 2)
    {
      int year = Game.GameStartDate.Year;
      if ((int) honours[index] <= year)
      {
        if (!this.Honours.ContainsKey(honours[index]))
          this.Honours.Add(honours[index], honours[index - 1]);
        else
          DebugSM.LogError($"Duplicate Cup Honours - ID:{this.CupDataID} Year:{honours[index]}");
      }
    }
  }

  public static short GetFirstCupIDForCountry(CountryAssociationID associd)
  {
    short firstCupIdForCountry = 0;
    CountryAssociationID id = Game.instance.g_CountryData[(int) associd].ID;
    foreach (CupData cupData in Game.instance.g_CupData.Values)
    {
      if (cupData.CountryID == id && cupData.CupOrderIndex == 1)
      {
        firstCupIdForCountry = cupData.CupDataID;
        break;
      }
    }
    return firstCupIdForCountry;
  }

  public static string GetName(int cupDataID)
  {
    return Game.instance.g_CupData.ContainsKey(cupDataID) ? Game.instance.g_CupData[cupDataID].Name : "UNKNOWN";
  }

  public static string GetCupLogoFilename(int cupDataID)
  {
    return Game.instance.g_CupData.ContainsKey(cupDataID) ? Game.instance.g_CupData[cupDataID].LogoFilename : "";
  }

  public static CupData GetCupData(int cupDataID)
  {
    return Game.instance.g_CupData.ContainsKey(cupDataID) ? Game.instance.g_CupData[cupDataID] : (CupData) null;
  }

  public static string GetLastWinnerClubName(int cupDataID)
  {
    return Club.GetName(Game.instance.g_CupData[cupDataID].Honours.Last<KeyValuePair<short, short>>().Value);
  }

  public static short GetLastWinnerClubID(int cupDataID)
  {
    return Game.instance.g_CupData[cupDataID].Honours.Last<KeyValuePair<short, short>>().Value;
  }
}
