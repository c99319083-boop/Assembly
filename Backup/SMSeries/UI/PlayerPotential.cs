// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PlayerPotential
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class PlayerPotential : MonoBehaviour
{
  [SerializeField]
  private RatingIcon lowPotential;
  [SerializeField]
  private RatingIcon highPotential;
  [SerializeField]
  private GameObject potentialDivider;
  [SerializeField]
  private GameObject peakTick;
  [SerializeField]
  private GameObject declineArrow;

  public void Populate(PlayerData playerData, PredictedPotential predictedPotential = null)
  {
    this.Init();
    switch (playerData.RatingState)
    {
      case PlayerRatingState.PEAK:
        this.ShowPeakRating();
        break;
      case PlayerRatingState.DECLINING:
        this.ShowInDecline();
        break;
      default:
        this.ShowPotentialRange(predictedPotential ?? playerData.ScoutsPotential);
        break;
    }
  }

  private void Init()
  {
    this.lowPotential.transform.parent.gameObject.SetActive(false);
    this.highPotential.transform.parent.gameObject.SetActive(false);
    this.potentialDivider.SetActive(false);
    this.peakTick.SetActive(false);
    this.declineArrow.SetActive(false);
  }

  private void ShowInDecline() => this.declineArrow.SetActive(true);

  private void ShowPeakRating() => this.peakTick.SetActive(true);

  private void ShowPotentialRange(PredictedPotential potential)
  {
    this.lowPotential.transform.parent.gameObject.SetActive(true);
    this.lowPotential.Populate((float) potential.Lower);
    this.highPotential.transform.parent.gameObject.SetActive(true);
    this.highPotential.Populate((float) potential.Upper);
    this.potentialDivider.SetActive(true);
  }
}
