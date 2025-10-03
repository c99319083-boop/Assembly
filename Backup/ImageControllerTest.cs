// Decompiled with JetBrains decompiler
// Type: ImageControllerTest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ImageControllerTest : MonoBehaviour
{
  private const short ManchesterUnitedClubDataID = 49;
  private const short CFRClujClubDataID = 730;
  private const int LionelMessiPlayerDataID = 2772;
  private const int MatejKovarPlayerDataID = 103179;

  private IEnumerator Start()
  {
    ImageControllerTest imageControllerTest = this;
    imageControllerTest.RunCountryFlagImageTests();
    StaticDataParser.PopulateStaticData();
    DataPackController dataPackController = DataPackController.GetInstance();
    yield return (object) imageControllerTest.StartCoroutine(dataPackController.ChangeNamePackCoroutine(20346, "Best Data Pack", "https://datapacks.smstatic.com/1582551750_bestdatapack_24_02_2020.js"));
    imageControllerTest.RunImageControllerTests();
    yield return (object) imageControllerTest.StartCoroutine(dataPackController.ChangeNamePackCoroutine(11, "", (string) null));
    imageControllerTest.RunImageControllerTests();
  }

  private void RunCountryFlagImageTests()
  {
    this.AddSpriteToCanvas(CountryFlagImageController.GetInstance().GetFlagImage("ENG"));
  }

  private void RunImageControllerTests()
  {
    this.RunImageControllerClubTests();
    this.RunImageControllerPlayerTests();
    this.RunImageControllerLeagueTests();
    this.RunImageControllerCupTests();
    this.RunImageControllerContiCompTests();
  }

  private void RunImageControllerClubTests()
  {
    this.AddNewImageToCanvas(ImageType.Club, (int) Game.instance.g_ClubData.Values.Where<Club>((Func<Club, bool>) (club => club.WikiId == (short) 49)).ToList<Club>()[0].ID);
    this.AddNewImageToCanvas(ImageType.Club, (int) Game.instance.g_ClubData.Values.Where<Club>((Func<Club, bool>) (club => club.WikiId == (short) 730)).ToList<Club>()[0].ID);
    this.AddNewImageToCanvas(ImageType.Club, 0);
    this.AddNewImageToCanvas(ImageType.Club, -1);
  }

  private void RunImageControllerPlayerTests()
  {
    this.AddNewImageToCanvas(ImageType.Player, Game.instance.g_PlayerData.Values.Where<PlayerData>((Func<PlayerData, bool>) (kvp => kvp.Id == 2772)).ToList<PlayerData>()[0].Id);
    this.AddNewImageToCanvas(ImageType.Player, Game.instance.g_PlayerData.Values.Where<PlayerData>((Func<PlayerData, bool>) (kvp => kvp.Id == 103179)).ToList<PlayerData>()[0].Id);
    this.AddNewImageToCanvas(ImageType.Player, 0);
    this.AddNewImageToCanvas(ImageType.Player, -1);
  }

  private void RunImageControllerLeagueTests()
  {
    this.AddNewImageToCanvas(ImageType.League, (int) Game.instance.g_LeagueData.Where<KeyValuePair<eLeagueDataId, LeagueData>>((Func<KeyValuePair<eLeagueDataId, LeagueData>, bool>) (kvp => kvp.Value.Id == eLeagueDataId.ENG_PREMIER_LEAGUE)).ToList<KeyValuePair<eLeagueDataId, LeagueData>>()[0].Key);
    this.AddNewImageToCanvas(ImageType.League, (int) Game.instance.g_LeagueData.Where<KeyValuePair<eLeagueDataId, LeagueData>>((Func<KeyValuePair<eLeagueDataId, LeagueData>, bool>) (kvp => kvp.Value.Id == eLeagueDataId.ENG_CHAMPIONSHIP)).ToList<KeyValuePair<eLeagueDataId, LeagueData>>()[0].Key);
    this.AddNewImageToCanvas(ImageType.League, 0);
    this.AddNewImageToCanvas(ImageType.League, -1);
  }

  private void RunImageControllerCupTests()
  {
    this.AddNewImageToCanvas(ImageType.Cup, Game.instance.g_CupData.Where<KeyValuePair<int, CupData>>((Func<KeyValuePair<int, CupData>, bool>) (kvp => kvp.Value.CupDataID == (short) 2)).ToList<KeyValuePair<int, CupData>>()[0].Key);
    this.AddNewImageToCanvas(ImageType.Cup, 0);
    this.AddNewImageToCanvas(ImageType.Cup, -1);
  }

  private void RunImageControllerContiCompTests()
  {
    this.AddNewImageToCanvas(ImageType.ContiComp, (int) Game.instance.g_competitions.Where<KeyValuePair<CompetitionID, Competition>>((Func<KeyValuePair<CompetitionID, Competition>, bool>) (kvp => kvp.Value.ID == CompetitionID.UefaChampionsLeague)).ToList<KeyValuePair<CompetitionID, Competition>>()[0].Key);
    this.AddNewImageToCanvas(ImageType.ContiComp, -1);
  }

  private void AddSpriteToCanvas(Sprite sprite)
  {
    GameObject gameObject = new GameObject();
    gameObject.AddComponent<Image>();
    gameObject.GetComponent<Transform>().SetParent(this.transform);
    gameObject.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
    gameObject.GetComponent<Image>().sprite = sprite;
  }

  private void AddNewImageToCanvas(ImageType type, int id)
  {
    GameObject gameObject = new GameObject();
    gameObject.AddComponent<Image>();
    gameObject.GetComponent<Transform>().SetParent(this.transform);
    gameObject.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
    ImageController.GetInstance().LoadImage(id, gameObject.GetComponent<Image>(), type);
  }
}
