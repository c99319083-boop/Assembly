// Decompiled with JetBrains decompiler
// Type: FixtureRowImageLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class FixtureRowImageLoader : MonoBehaviour
{
  private short homeTeamID;
  private short awayTeamID;
  private Image homeImage;
  private Image awayImage;
  private bool isInternationalMode;
  private bool loaded;

  private IEnumerator Start()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    FixtureRowImageLoader fixtureRowImageLoader = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      fixtureRowImageLoader.CheckForVisibilty();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) new WaitUntil(new Func<bool>(fixtureRowImageLoader.\u003CStart\u003Eb__6_0));
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void Populate(
    short homeTeamID,
    short awayTeamID,
    bool isInternationalMode,
    Image homeImage,
    Image awayImage)
  {
    this.homeTeamID = homeTeamID;
    this.awayTeamID = awayTeamID;
    this.isInternationalMode = isInternationalMode;
    this.homeImage = homeImage;
    this.awayImage = awayImage;
  }

  public void CheckForVisibilty()
  {
    if (this.GetComponent<RectTransform>().IsFullyVisibleFrom(2))
    {
      if (this.loaded)
        return;
      this.LoadImage(this.homeTeamID, this.homeImage);
      this.LoadImage(this.awayTeamID, this.awayImage);
      this.loaded = true;
    }
    else
    {
      if (!this.loaded)
        return;
      this.UnloadImage(this.homeTeamID, this.homeImage);
      this.UnloadImage(this.awayTeamID, this.awayImage);
      this.loaded = false;
    }
  }

  private void LoadImage(short teamID, Image image)
  {
    if (!((UnityEngine.Object) image.sprite == (UnityEngine.Object) null))
      return;
    if (this.isInternationalMode)
    {
      InternationalTeam internationalTeam = Game.GetInternationalTeam((int) teamID);
      ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, image);
    }
    else
      ImageController.GetInstance().LoadImage((int) teamID, image, ImageType.Club);
  }

  private void UnloadImage(short teamID, Image image)
  {
    if (!((UnityEngine.Object) image.sprite != (UnityEngine.Object) null) || (int) teamID == (int) Game.instance.CurrentManagedClubId && (CountryAssociationID) teamID != Game.instance.CurrentManagedAssociationId)
      return;
    if (this.isInternationalMode)
    {
      ImageController.GetInstance().UnLoadImage(image.sprite, ImageType.International);
      image.sprite = (Sprite) null;
    }
    else
    {
      ImageController.GetInstance().UnLoadImage(image.sprite, ImageType.Club);
      image.sprite = (Sprite) null;
    }
  }
}
