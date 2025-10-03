// Decompiled with JetBrains decompiler
// Type: PlayerRespawnProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayerRespawnProfile
{
  public const byte AgeCategoryU18 = 0;
  public const byte AgeCategoryU21 = 1;
  public const byte AgeCategoryAll = 2;
  public const byte NumAgeCategories = 3;
  public const byte NumYouthAgeCategories = 2;
  public const byte NumRatingBandings = 6;
  public const byte RatingBanding60_69 = 0;
  public const byte RatingBanding70_79 = 1;
  public const byte RatingBanding80_84 = 2;
  public const byte RatingBanding85_89 = 3;
  public const byte RatingBanding90_94 = 4;
  public const byte RatingBanding95_99 = 5;

  private bool isInitialised { get; set; }

  public DateTime lastupdate { get; set; }

  public int[,] origsummary { get; set; }

  public int[,] currsummary { get; set; }

  public int[,] diffsummary { get; set; }

  public PlayerNationalityProfile[,,] origprofile { get; set; }

  public PlayerNationalityProfile[,,] currprofile { get; set; }

  public List<int> orderedAssociationIds { get; set; }

  public int lastassocrespawn { get; set; }

  public PlayerNationalityChance[,] nationalitychance { get; set; }

  public int firstRespawnPlayerId { get; set; }

  public PlayerRespawnProfile()
  {
    this.lastupdate = DateTime.MinValue;
    this.origprofile = new PlayerNationalityProfile[4, 3, 6];
    this.currprofile = new PlayerNationalityProfile[4, 3, 6];
    for (int index1 = 0; index1 < 4; ++index1)
    {
      for (int index2 = 0; index2 < 3; ++index2)
      {
        for (int index3 = 0; index3 < 6; ++index3)
        {
          this.origprofile[index1, index2, index3] = new PlayerNationalityProfile();
          this.currprofile[index1, index2, index3] = new PlayerNationalityProfile();
        }
      }
    }
    this.origsummary = new int[6, 2];
    this.currsummary = new int[6, 2];
    this.diffsummary = new int[6, 2];
    this.orderedAssociationIds = new List<int>();
    this.lastassocrespawn = -1;
    this.nationalitychance = Helpers.Initialize2DArray<PlayerNationalityChance>(4, 6);
  }

  public void Init()
  {
    this.firstRespawnPlayerId = Game.instance.g_PlayerData.Count;
    List<int[]> associationsPlayerCount = PlayerRespawnProfile.GetAssociationsPlayerCount();
    associationsPlayerCount.Sort((Comparison<int[]>) ((a, b) => b[1] - a[1]));
    this.orderedAssociationIds = new List<int>();
    for (int index = 0; index < associationsPlayerCount.Count; ++index)
      this.orderedAssociationIds.Add(associationsPlayerCount[index][0]);
    this.FillRespawnProfile(true);
    this.RespawnProfileOrderNationalitiesByQuantity();
    this.RespawnProfileSetNationalityChance();
    this.isInitialised = true;
  }

  public void ReInit()
  {
    this.RespawnProfileSetNationalityChance();
    this.isInitialised = true;
  }

  internal void FillRespawnProfile(bool setOriginalRatings = false)
  {
    if (!this.isInitialised && !setOriginalRatings)
      this.ReInit();
    this.ResetRespawnProfile();
    this.lastupdate = Game.instance.CurrentDate;
    foreach (PlayerData playerData in Game.instance.g_PlayerData.Values)
    {
      if (!playerData.IsRetired)
      {
        byte age = (byte) playerData.Age;
        CountryAssociationID countryDataId = playerData.CountryDataId;
        byte supposedPotential = playerData.SupposedPotential;
        int basicPosition = (int) playerData.BasicPosition;
        if (setOriginalRatings)
        {
          this.RespawnProfileAddPlayer(this.origprofile, basicPosition, age, supposedPotential, countryDataId);
          this.RespawnProfileAddPlayerSummary(this.origsummary, age, supposedPotential);
        }
        this.RespawnProfileAddPlayer(this.currprofile, basicPosition, age, supposedPotential, countryDataId);
        this.RespawnProfileAddPlayerSummary(this.currsummary, age, supposedPotential);
      }
    }
  }

  public void ResetRespawnProfile()
  {
    for (int index1 = 0; index1 < 4; ++index1)
    {
      for (int index2 = 0; index2 < 3; ++index2)
      {
        for (int index3 = 0; index3 < 6; ++index3)
        {
          PlayerNationalityProfile nationalityProfile = this.currprofile[index1, index2, index3];
          nationalityProfile.nationalityCount.Clear();
          nationalityProfile.nationalityList.Clear();
        }
      }
    }
    for (int index = 0; index < 6; ++index)
    {
      this.currsummary[index, 0] = 0;
      this.currsummary[index, 1] = 0;
    }
  }

  public void RespawnProfileSetNationalityChance()
  {
    PlayerNationalityProfile[,,] origprofile = this.origprofile;
    PlayerNationalityChance[,] nationalitychance = this.nationalitychance;
    for (int index1 = 0; index1 < 4; ++index1)
    {
      for (int index2 = 0; index2 < 6; ++index2)
      {
        int count = origprofile[index1, 2, index2].nationalityList.Count;
        for (int index3 = 0; index3 < count; ++index3)
        {
          CountryAssociationID nationality = origprofile[index1, 2, index2].nationalityList[index3];
          int num = origprofile[index1, 2, index2].nationalityCount[nationality];
          nationalitychance[index1, index2].Add(new int[2]
          {
            (int) nationality,
            num
          });
        }
      }
    }
  }

  public void RespawnProfileOrderNationalitiesByQuantity()
  {
    PlayerNationalityProfile[,,] origprofile = this.origprofile;
    for (int index1 = 0; index1 < 4; ++index1)
    {
      for (int index2 = 0; index2 < 3; ++index2)
      {
        for (int index3 = 0; index3 < 6; ++index3)
        {
          List<int[]> numArrayList = new List<int[]>();
          Dictionary<CountryAssociationID, int> nationalityCount = origprofile[index1, index2, index3].nationalityCount;
          List<CountryAssociationID> nationalityList = origprofile[index1, index2, index3].nationalityList;
          foreach (KeyValuePair<CountryAssociationID, int> keyValuePair in nationalityCount)
            numArrayList.Add(new int[2]
            {
              (int) keyValuePair.Key,
              keyValuePair.Value
            });
          numArrayList.Sort((Comparison<int[]>) ((a, b) => b[1] - a[1]));
          for (int index4 = 0; index4 < numArrayList.Count; ++index4)
            nationalityList.Add((CountryAssociationID) numArrayList[index4][0]);
        }
      }
    }
  }

  public void RespawnProfileAddPlayer(
    PlayerNationalityProfile[,,] profile,
    int position,
    byte age,
    byte rating,
    CountryAssociationID countrydataid)
  {
    int profileAgeCategory = PlayerRespawnProfile.GetRespawnProfileAgeCategory((int) age);
    byte index = (byte) RatingBand.Calculate((int) rating);
    if (profileAgeCategory != -1)
    {
      Dictionary<CountryAssociationID, int> nationalityCount = profile[position, profileAgeCategory, (int) index].nationalityCount;
      if (!nationalityCount.ContainsKey(countrydataid))
        nationalityCount[countrydataid] = 1;
      else
        nationalityCount[countrydataid]++;
    }
    Dictionary<CountryAssociationID, int> nationalityCount1 = profile[position, 2, (int) index].nationalityCount;
    if (!nationalityCount1.ContainsKey(countrydataid))
      nationalityCount1[countrydataid] = 1;
    else
      nationalityCount1[countrydataid]++;
  }

  public void RespawnProfileAddPlayerSummary(int[,] profile, byte age, byte rating)
  {
    int profileAgeCategory = PlayerRespawnProfile.GetRespawnProfileAgeCategory((int) age);
    int index = (int) RatingBand.Calculate((int) rating);
    if (profileAgeCategory == -1)
      return;
    ++profile[index, profileAgeCategory];
  }

  public bool FillSummaryForRequiredRespawns()
  {
    bool flag = false;
    for (int index = 0; index < 6; ++index)
    {
      if (this.origsummary[index, 0] > 0 && (double) this.currsummary[index, 0] / (double) this.origsummary[index, 0] <= 0.8)
      {
        this.diffsummary[index, 0] = this.origsummary[index, 0] - this.currsummary[index, 0];
        flag = true;
      }
      else
        this.diffsummary[index, 0] = 0;
      if (this.origsummary[index, 1] > 0 && (double) this.currsummary[index, 1] / (double) this.origsummary[index, 1] <= 0.8)
      {
        this.diffsummary[index, 1] = this.origsummary[index, 1] - this.currsummary[index, 1];
        flag = true;
      }
      else
        this.diffsummary[index, 1] = 0;
    }
    return flag;
  }

  public static int GetRespawnProfileAgeCategory(int age)
  {
    if (age <= 18)
      return 0;
    return age <= 21 ? 1 : -1;
  }

  public static List<int[]> GetAssociationsPlayerCount()
  {
    List<int[]> associationsPlayerCount = new List<int[]>();
    foreach (CountryData countryData in Game.instance.g_CountryData.Values)
    {
      if (countryData != null && (countryData == null || countryData.Popular))
      {
        Association association = Game.instance.g_association[countryData.ID];
        associationsPlayerCount.Add(new int[2]
        {
          (int) association.ID,
          association.GetPlayerCount()
        });
      }
    }
    associationsPlayerCount.Add(new int[2]
    {
      2,
      TransfersController.instance.FreeAgents.Count
    });
    return associationsPlayerCount;
  }

  public CountryAssociationID PickNationalityForRespawn(PlayerData retiredPlayer)
  {
    int basicPosition = (int) retiredPlayer.BasicPosition;
    int index = (int) RatingBand.Calculate((int) retiredPlayer.SupposedPotential);
    PlayerNationalityProfile origProfile = this.origprofile[basicPosition, 2, index];
    PlayerNationalityProfile currentProfile = this.currprofile[basicPosition, 2, index];
    CountryAssociationID nationality;
    if (retiredPlayer.SupposedPotential < (byte) 90)
    {
      nationality = retiredPlayer.CountryDataId;
    }
    else
    {
      nationality = this.CountryLowOnPlayers(origProfile, currentProfile);
      if (nationality == CountryAssociationID.NoAssociation)
      {
        int seed = Game.instance.Random.GetSeed();
        Game.instance.Random.SetSeed((Game.instance.Seed + retiredPlayer.Id) * 1234 % 32768 /*0x8000*/);
        nationality = this.GetRandomCountry(origProfile, currentProfile);
        Game.instance.Random.SetSeed(seed);
      }
      currentProfile.DecrementNationalityCount(retiredPlayer.CountryDataId);
      currentProfile.IncrementNationalityCount(nationality);
    }
    return nationality;
  }

  private CountryAssociationID CountryLowOnPlayers(
    PlayerNationalityProfile origProfile,
    PlayerNationalityProfile currentProfile)
  {
    foreach (CountryAssociationID nationality in origProfile.nationalityList)
    {
      if (!currentProfile.nationalityCount.ContainsKey(nationality) || (double) currentProfile.nationalityCount[nationality] / (double) origProfile.nationalityCount[nationality] < 0.9)
        return nationality;
    }
    return CountryAssociationID.NoAssociation;
  }

  private CountryAssociationID GetRandomCountry(
    PlayerNationalityProfile origProfile,
    PlayerNationalityProfile currentProfile)
  {
    List<CountryAssociationID> nationalityList = origProfile.nationalityList;
    int index1 = Game.instance.Random.GetRand() % nationalityList.Count;
    CountryAssociationID key = CountryAssociationID.NoAssociation;
    for (int index2 = 0; index2 < nationalityList.Count; ++index2)
    {
      key = nationalityList[index1];
      if ((double) currentProfile.nationalityCount[key] / (double) origProfile.nationalityCount[key] >= 1.1)
        index1 = (index1 + 1) % nationalityList.Count;
      else
        break;
    }
    return key;
  }
}
