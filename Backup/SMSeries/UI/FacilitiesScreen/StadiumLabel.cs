// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.StadiumLabel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen;

public class StadiumLabel : MonoBehaviour
{
  [SerializeField]
  private Button button;
  [SerializeField]
  private TMP_Text capacity;

  private void Awake() => this.button.onClick.AddListener(new UnityAction(this.OnClickStadium));

  private void OnEnable()
  {
    this.capacity.text = string.Format("{0:#,###0}", (object) Club.GetStadiumSize(Game.GetCurrentUserClubID()));
  }

  private void OnClickStadium()
  {
    global::UI.GetInstance().Facilities3D.FacilityClick(FacilitySection.Type.STADIUM);
  }
}
