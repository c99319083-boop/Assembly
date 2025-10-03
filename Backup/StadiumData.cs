// Decompiled with JetBrains decompiler
// Type: StadiumData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class StadiumData
{
  public const int ClubWorldCupStadiumOne = 15;
  public const int ClubWorldCupStadiumTwo = 651;
  public string Name;
  public int Size;
  public CountryAssociationID CountryDataID;
  public int StadiumID;
  public int StadiumDataID;

  public StadiumData()
  {
    this.Name = "";
    this.StadiumDataID = 0;
    this.Size = 0;
    this.CountryDataID = ~CountryAssociationID.Undefined;
  }

  public void LoadNamePack(string nameString) => this.Name = nameString;

  public void LoadNamePack(string[] fields)
  {
    this.Name = fields[1].Replace('ş', 's').Replace("&#39;", "'");
  }

  public static CountryAssociationID GetCountryDataID(int ID)
  {
    return Game.instance.g_StadiumData.ContainsKey(ID) ? Game.instance.g_StadiumData[ID].CountryDataID : ~CountryAssociationID.Undefined;
  }

  public static int GetPseudoStadiumIdentifierUsingWikiIdentifier(int wikiStadiumID)
  {
    int usingWikiIdentifier = 0;
    if (Game.instance.g_StadiumDataIDLookup.ContainsKey(wikiStadiumID))
      usingWikiIdentifier = Game.instance.g_StadiumDataIDLookup[wikiStadiumID];
    return usingWikiIdentifier;
  }

  public static StadiumData GetStadium(int stadiumID)
  {
    StadiumData stadiumData;
    return Game.instance.g_StadiumData.TryGetValue(stadiumID, out stadiumData) ? stadiumData : (StadiumData) null;
  }

  public static string GetName(int ID)
  {
    if (Game.instance.g_StadiumData.ContainsKey(ID))
      return Game.instance.g_StadiumData[ID].Name;
    if (ID == 15)
      return "Al Wakrah Stadium";
    return ID == 651 ? "Khalifa International Stadium" : "UNKNOWN STADIUM NAME";
  }

  public static int GetSizeOrig(int ID)
  {
    if (Game.instance.g_StadiumData.ContainsKey(ID))
      return Game.instance.g_StadiumData[ID].Size;
    return ID == 15 || ID == 651 ? 40000 : 0;
  }

  public static int GetSize(int ID)
  {
    return Game.instance.g_StadiumData.ContainsKey(ID) ? (Game.instance.managedClub == null || ID != Club.GetStadiumDataID(Game.GetCurrentUserClubID()) ? Game.instance.g_StadiumData[ID].Size : Game.instance.g_StadiumData[ID].Size + Game.instance.CurrentFacilities.AddedStadiumSeats) : (ID == 15 || ID == 651 ? 40000 : 0);
  }
}
