// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PlayerCardProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class PlayerCardProfile : PlayerCard
{
  [SerializeField]
  private PlayerCard playerCardSmall;
  [SerializeField]
  private TMP_Text position;
  [SerializeField]
  private TMP_Text positions;
  [SerializeField]
  private TMP_Text value;
  [SerializeField]
  private TMP_Text age;
  [SerializeField]
  private TMP_Text wage;
  [SerializeField]
  private TMP_Text foot;
  [SerializeField]
  private Image footLeft;
  [SerializeField]
  private Image footRight;
  [SerializeField]
  private Image footBoth;
  [SerializeField]
  private TMP_Text contract;
  [SerializeField]
  private TMP_Text weight;
  [SerializeField]
  private TMP_Text height;

  public override void Populate(PlayerData playerData)
  {
    this.playerCardSmall.Populate(playerData);
    this.PopulateBasicInfo(playerData);
    if (playerData.IsFreeAgent)
    {
      this.wage.SetText("-");
      this.contract.SetText("-");
    }
    else
    {
      this.wage.SetText(MonetaryHelpers.GetValueText((double) playerData.Contract.Wage));
      this.contract.SetText(Helpers.GetTimeRemaining(Game.instance.CurrentDate, playerData.Contract.ExpiryDate));
    }
  }

  public override void Populate(YouthPlayer youthPlayer)
  {
    this.playerCardSmall.Populate(youthPlayer);
    this.PopulateBasicInfo(youthPlayer.PlayerData);
    this.wage.SetText("-");
    this.contract.SetText("-");
  }

  private void PopulateBasicInfo(PlayerData playerData)
  {
    this.position.SetText(Helpers.GetPlayerDescriptionString((int) playerData.GetDescription()));
    this.position.color = Helpers.GetPositionColour(playerData.FavouredPosition());
    this.positions.SetText(Helpers.GetPlayerPositionString(playerData.Position));
    this.positions.color = Helpers.GetPositionColour(playerData.FavouredPosition());
    this.value.SetText(MonetaryHelpers.GetValueText((double) playerData.Value));
    this.age.SetText("{0}", (float) playerData.Age);
    this.foot.SetText(Helpers.GetPreferredFootString((int) playerData.Foot));
    this.footRight.enabled = playerData.Foot == (byte) 0;
    this.footLeft.enabled = playerData.Foot == (byte) 1;
    this.footBoth.enabled = playerData.Foot == (byte) 2;
    this.weight.SetText("{0}" + Translation.GetText("stat-kg"), (float) playerData.Weight);
    this.height.SetText("{0}" + Translation.GetText("stat-cm"), (float) playerData.Height);
  }

  public override void RemoveOnClick() => this.playerCardSmall.RemoveOnClick();
}
