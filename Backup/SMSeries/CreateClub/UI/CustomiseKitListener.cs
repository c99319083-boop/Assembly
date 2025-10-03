// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.CustomiseKitListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.CreateClub.UI;

public class CustomiseKitListener : MonoBehaviour
{
  [SerializeField]
  private bool isHomeKit;
  [SerializeField]
  private Image premiumKit;
  [SerializeField]
  private Image customKit;
  [SerializeField]
  private Image baseShirt;
  [SerializeField]
  private Image kitStyle;
  [SerializeField]
  private Image shorts;
  [SerializeField]
  private Image socks;

  private void Awake()
  {
    KitCustomisationData customisationData1 = new KitCustomisationData(true);
    KitCustomisationData customisationData2 = new KitCustomisationData(false);
    this.PopulateKit(this.isHomeKit ? customisationData1 : customisationData2);
  }

  private void OnEnable()
  {
    CustomiseKitModal.OnConfirmKit += new Action<KitCustomisationData>(this.PopulateKit);
  }

  private void OnDisable()
  {
    CustomiseKitModal.OnConfirmKit -= new Action<KitCustomisationData>(this.PopulateKit);
  }

  private void PopulateKit(KitCustomisationData customisationData)
  {
    if (this.isHomeKit != customisationData.IsHome)
      return;
    CreateClubKitData kitData = customisationData.KitData;
    this.premiumKit.gameObject.SetActive(!string.IsNullOrEmpty(kitData.CustomKitID));
    this.customKit.gameObject.SetActive(string.IsNullOrEmpty(kitData.CustomKitID));
    if (string.IsNullOrEmpty(kitData.CustomKitID))
    {
      this.baseShirt.color = Helpers.HexToColour(kitData.PrimColour);
      this.kitStyle.enabled = (UnityEngine.Object) customisationData.KitStyleImage != (UnityEngine.Object) null;
      this.kitStyle.sprite = customisationData.KitStyleImage;
      this.kitStyle.color = Helpers.HexToColour(kitData.SecColour);
      this.shorts.color = Helpers.HexToColour(kitData.ShortsColour);
      this.socks.color = Helpers.HexToColour(kitData.SocksColour);
    }
    else
      this.premiumKit.sprite = customisationData.PremiumKitImage;
  }
}
