// Decompiled with JetBrains decompiler
// Type: TrophyImageController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class TrophyImageController : MonoBehaviour
{
  private static TrophyImageController instance;
  private Dictionary<string, Sprite> trophies;

  public static TrophyImageController GetInstance() => TrophyImageController.instance;

  public void Clear() => this.trophies = new Dictionary<string, Sprite>();

  public Sprite GetTrophySprite(CompetitionID compID, eCompetitionType compType)
  {
    switch (compType)
    {
      case eCompetitionType.International:
        return this.GetInternationalTrophyImage(compID);
      case eCompetitionType.League:
        return this.GetLeagueTrophyImage((eLeagueDataId) compID);
      case eCompetitionType.Cup:
        return this.GetCupTrophyImage(Game.instance.g_season.GetCupFromID(compID));
      case eCompetitionType.Continental:
        return this.GetContiTrophyImage(compID);
      default:
        return (Sprite) null;
    }
  }

  public Sprite GetLeagueTrophyImage(eLeagueDataId id)
  {
    string key = DflLicenseHelper.IsDflLicensedLeague(id) ? $"League-{((int) id).ToString()}-dfl" : "League - " + ((int) id).ToString();
    if (!this.trophies.ContainsKey(key))
    {
      Sprite image = Resources.Load<Sprite>("Trophies/Leagues/" + key);
      this.SetTrophyImage(key, image);
    }
    return this.trophies[key];
  }

  public Sprite GetCupTrophyImage(Cup cup)
  {
    string key = $"{Game.instance.g_CountryData[(int) cup.AssocID].Code} - {cup.CupDataID.ToString()}";
    if (!this.trophies.ContainsKey(key))
    {
      Sprite image = Resources.Load<Sprite>("Trophies/Cup/" + key);
      this.SetTrophyImage(key, image);
    }
    return this.trophies[key];
  }

  public Sprite GetContiTrophyImage(CompetitionID id)
  {
    string key = "Cont - " + ((int) id).ToString();
    if (!this.trophies.ContainsKey(key))
    {
      Sprite image = Resources.Load<Sprite>("Trophies/Continental/" + key);
      this.SetTrophyImage(key, image);
    }
    return this.trophies[key];
  }

  public Sprite GetInternationalTrophyImage(CompetitionID compId)
  {
    return this.GetInternationalTrophyImage(Competition.GetCupIDForInternationalCompetition(compId));
  }

  public Sprite GetInternationalTrophyImage(CupID id)
  {
    return Resources.Load<Sprite>("Trophies/International/" + ("IntCup" + ((int) id).ToString()));
  }

  private void SetTrophyImage(string key, Sprite image)
  {
    this.trophies[key] = !((UnityEngine.Object) image == (UnityEngine.Object) null) ? image : throw new ArgumentNullException();
  }

  private void Awake()
  {
    if ((UnityEngine.Object) TrophyImageController.instance == (UnityEngine.Object) null)
    {
      TrophyImageController.instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    }
    else
    {
      if (!((UnityEngine.Object) TrophyImageController.instance != (UnityEngine.Object) this))
        return;
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
  }

  private void Start() => this.Clear();
}
