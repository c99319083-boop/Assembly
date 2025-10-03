// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SquadSimplePlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class SquadSimplePlayerRow : MonoBehaviour
{
  [SerializeField]
  private PlayerPosition position;
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private RatingIcon rating;

  public void Populate(PlayerData playerData)
  {
    this.position.Populate(playerData.FavouredPosition());
    this.playerName.text = playerData.FullName;
    this.rating.Populate((float) playerData.DisplayRating);
  }
}
