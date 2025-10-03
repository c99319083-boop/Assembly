// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.GiveawayEvents.GiveawayScene3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;
using SMSeries.UI.Publishing;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.Publishing.GiveawayEvents;

public class GiveawayScene3D : MonoBehaviour
{
  [SerializeField]
  private List<RenderTextureCamera> renderTextureCameras;
  [SerializeField]
  private List<GiveawayOption3D> option3Ds;
  [Header("Positions")]
  [SerializeField]
  private List<Transform> positions;
  [Header("3D Prefabs")]
  [SerializeField]
  private GameObject goldPrefab;
  [SerializeField]
  private GameObject boostPrefab;
  [SerializeField]
  private GameObject cashTokenPrefab;
  [SerializeField]
  private GameObject kitPrefab;
  [SerializeField]
  private GameObject badgePrefab;
  [SerializeField]
  private GameObject managerPrefab;
  private GiveawayEventModal giveawayEventModal;

  public void Populate()
  {
    this.giveawayEventModal = ModalController.Instance().GetActiveModal<GiveawayEventModal>();
    this.PopulateCameras();
    this.Populate3DRewards();
    this.Populate3DOptions();
  }

  private void PopulateCameras()
  {
    for (int index = 0; index < this.renderTextureCameras.Count; ++index)
    {
      this.renderTextureCameras[index].OnCreateRenderTexture += new Action<string, RenderTexture>(this.OnCreateRenderTexture);
      this.renderTextureCameras[index].Populate();
    }
  }

  private void Populate3DRewards()
  {
    for (int index = 0; index < GiveawayEvent.CurrentEvent.CurrentDayRewards.Count; ++index)
    {
      Reward currentDayReward = GiveawayEvent.CurrentEvent.CurrentDayRewards[index];
      Transform position = this.positions[index];
      switch (currentDayReward.ProductType)
      {
        case ShopProducts.ProductType.Gold:
          UnityEngine.Object.Instantiate<GameObject>(this.goldPrefab, position);
          break;
        case ShopProducts.ProductType.CashToken:
          UnityEngine.Object.Instantiate<GameObject>(this.cashTokenPrefab, position);
          break;
        case ShopProducts.ProductType.Boosts:
          UnityEngine.Object.Instantiate<GameObject>(this.boostPrefab, position);
          break;
      }
    }
  }

  private void Populate3DOptions()
  {
    for (int index = 0; index < this.option3Ds.Count; ++index)
      this.giveawayEventModal.OnRevealRemainingProducts += new System.Action(this.option3Ds[index].PlayRevealAnimation);
  }

  private void OnCreateRenderTexture(string textureId, RenderTexture renderTexture)
  {
    this.giveawayEventModal.InjectRenderTexture(textureId, renderTexture);
  }
}
