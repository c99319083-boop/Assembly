// Decompiled with JetBrains decompiler
// Type: Generator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class Generator
{
  private const string NoForename = "No";
  private const string NoSurname = "Name";
  public static Generator.NameParts GeneratedName;

  public static DateTime GetPlayerDOB(int age)
  {
    DateTime dateTime = Game.instance.CurrentDate.AddYears(-age);
    int max = 364;
    if (!DateTime.IsLeapYear(dateTime.Year))
      --max;
    return dateTime.AddDays((double) -Game.instance.Random.GetRand(max));
  }

  public static DateTime GetManagerDOB()
  {
    DateTime dateTime = Game.instance.CurrentDate.AddYears(-Game.instance.Random.GetRand(40, 50));
    int max = 364;
    if (!DateTime.IsLeapYear(dateTime.Year))
      --max;
    return dateTime.AddDays((double) -Game.instance.Random.GetRand(max));
  }

  public static Generator.NameParts GetName(CountryAssociationID countrydataid)
  {
    Generator.GeneratedName.Reset();
    PlayerDataList gPlayerData = Game.instance.g_PlayerData;
    int count = Game.instance.g_PlayerData.Count;
    int playerId1 = Game.instance.Random.GetRand() % count;
    for (int index = 0; index < count; ++index)
    {
      PlayerData playerData;
      if (gPlayerData.TryGetValue(playerId1, out playerData) && playerData.CountryDataId == countrydataid && playerData.Forename != "")
      {
        Generator.GeneratedName.Forename = playerData.Forename;
        break;
      }
      playerId1 = (playerId1 + 1) % count;
    }
    int playerId2 = Game.instance.Random.GetRand() % count;
    for (int index = 0; index < count; ++index)
    {
      PlayerData playerData;
      if (gPlayerData.TryGetValue(playerId2, out playerData) && playerData.CountryDataId == countrydataid && playerData.Surname != "")
      {
        Generator.GeneratedName.Surname = playerData.Surname;
        break;
      }
      playerId2 = (playerId2 + 1) % count;
    }
    if (Generator.GeneratedName.Forename == "No" && Generator.GeneratedName.Surname == "Name")
    {
      Generator.GeneratedName.Forename = "Player";
      Generator.GeneratedName.Surname = Game.instance.g_PlayerData.Count.ToString();
    }
    return Generator.GeneratedName;
  }

  public struct NameParts
  {
    public string Forename;
    public string Surname;

    public void Reset()
    {
      this.Forename = "No";
      this.Surname = "Name";
    }
  }
}
