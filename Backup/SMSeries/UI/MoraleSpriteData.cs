// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MoraleSpriteData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI;

[CreateAssetMenu(fileName = "Sprite Data", menuName = "UI/Data/Create Morale Sprite Data")]
public class MoraleSpriteData : ScriptableObject
{
  [Header("Morale")]
  [SerializeField]
  private Sprite morale1;
  [SerializeField]
  private Sprite morale2;
  [SerializeField]
  private Sprite morale3;
  [SerializeField]
  private Sprite morale4;
  [SerializeField]
  private Sprite morale5;
  [SerializeField]
  private Sprite morale6;
  [SerializeField]
  private Sprite morale7;
  [SerializeField]
  private Sprite morale8;
  [SerializeField]
  private Sprite morale9;
  [SerializeField]
  private Sprite morale10;
  [Header("Development")]
  [SerializeField]
  private Sprite arrowNeutral;
  [SerializeField]
  private Sprite decline;
  [SerializeField]
  private Sprite developing;
  [SerializeField]
  private Sprite noChange;

  public Sprite ArrowNeutral => this.arrowNeutral;

  public Sprite Decline => this.decline;

  public Sprite Developing => this.developing;

  public Sprite NoChange => this.noChange;

  public Sprite GetSprite(int sprite)
  {
    Sprite sprite1;
    switch (sprite)
    {
      case 1:
        sprite1 = this.morale1;
        break;
      case 2:
        sprite1 = this.morale2;
        break;
      case 3:
        sprite1 = this.morale3;
        break;
      case 4:
        sprite1 = this.morale4;
        break;
      case 5:
        sprite1 = this.morale5;
        break;
      case 6:
        sprite1 = this.morale6;
        break;
      case 7:
        sprite1 = this.morale7;
        break;
      case 8:
        sprite1 = this.morale8;
        break;
      case 9:
        sprite1 = this.morale9;
        break;
      case 10:
        sprite1 = this.morale10;
        break;
      default:
        sprite1 = this.morale10;
        break;
    }
    return sprite1;
  }

  public Sprite GetMoralSprite(int morale)
  {
    Sprite moralSprite;
    switch (morale)
    {
      case 1:
        moralSprite = this.morale10;
        break;
      case 2:
        moralSprite = this.morale9;
        break;
      case 3:
        moralSprite = this.morale8;
        break;
      case 4:
        moralSprite = this.morale7;
        break;
      case 5:
        moralSprite = this.morale6;
        break;
      case 6:
        moralSprite = this.morale5;
        break;
      case 7:
        moralSprite = this.morale4;
        break;
      case 8:
        moralSprite = this.morale3;
        break;
      case 9:
        moralSprite = this.morale2;
        break;
      case 10:
        moralSprite = this.morale1;
        break;
      case 12:
        moralSprite = this.decline;
        break;
      case 13:
        moralSprite = this.developing;
        break;
      case 14:
        moralSprite = this.noChange;
        break;
      default:
        moralSprite = this.morale10;
        break;
    }
    return moralSprite;
  }

  public Sprite GetPatienceSprite(double patience)
  {
    return patience > 3.5 ? (patience < 4.0 ? this.morale5 : (patience == 4.0 ? this.morale3 : this.morale1)) : (patience > 2.0 ? this.morale6 : (patience == 0.0 ? this.morale9 : this.morale7));
  }

  public Sprite GetDevelopmentSprite(PlayerRatingState playerRatingState)
  {
    Sprite developmentSprite;
    switch (playerRatingState)
    {
      case PlayerRatingState.INCREASING:
        developmentSprite = this.Developing;
        break;
      case PlayerRatingState.PEAK:
        developmentSprite = this.NoChange;
        break;
      case PlayerRatingState.DECLINING:
        developmentSprite = this.Decline;
        break;
      default:
        developmentSprite = (Sprite) null;
        break;
    }
    return developmentSprite;
  }
}
