// Decompiled with JetBrains decompiler
// Type: ManagerCreation.ManagerEditor3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using SMSeries.UI.ManagerCreation;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

public class ManagerEditor3D : MonoBehaviour
{
  public AvailableCreationAssets availableCreationAssets;
  public Action<Color> OnSetSkinColour;
  public Action<HeadCreationAssetData> OnSetHeadAsset;
  public Action<HairCreationAssetData> OnSetHairAsset;
  public Action<Color> OnSetHairColour;
  public Action<FacialHairCreationAssetData> OnSetFacialHairAsset;
  public Action<Color> OnSetFacialHairColour;
  public Action<TorsoCreationAssetData> OnSetTorsoAsset;
  public Action<ShoulderCreationAssetData> OnSetShoulderAsset;
  public Action<LegsCreationAssetData> OnSetLegsAsset;
  public Action<ShoesCreationAssetData> OnSetShoesAsset;
  private BoneReferences m_ManagerBoneReferences;
  private Transform m_ManagerMeshParent;
  private SkinnedMeshRenderer m_ManagerHead;
  private Material m_SkinHairMaterial;
  private Material m_SkinMaterial;
  private Material m_HairMeshMaterial;
  private Material m_BeardMeshMaterial;
  private SkinnedMeshRenderer m_HairMesh;
  private SkinnedMeshRenderer m_BeardMesh;
  private SkinnedMeshRenderer m_HeadMesh;
  private SkinnedMeshRenderer m_TorsoMesh;
  private SkinnedMeshRenderer m_ShouldersMesh;
  private SkinnedMeshRenderer m_LegsMesh;
  private SkinnedMeshRenderer m_ShoesMesh;

  public static ManagerEditor3D Instance { get; private set; }

  public ManagerCreationSaveData NewSaveData { get; private set; }

  public ManagerType SelectedManagerType { get; private set; }

  public HairAssetID LastSelectedHairID { get; private set; }

  private void Awake()
  {
    ManagerEditor3D.Instance = this;
    this.NewSaveData = new ManagerCreationSaveData(Game.instance.managerCreationSaveData);
    this.m_ManagerBoneReferences = this.GetComponent<BoneReferences>();
    this.m_ManagerMeshParent = this.transform.Find("MESH_grp");
    this.m_ManagerHead = this.m_ManagerMeshParent.Find("Player_Head").GetComponent<SkinnedMeshRenderer>();
    Material[] sharedMaterials = this.m_ManagerHead.sharedMaterials;
    this.m_SkinHairMaterial = new Material(sharedMaterials[0]);
    this.m_SkinMaterial = new Material(sharedMaterials[1]);
    sharedMaterials[0] = this.m_SkinHairMaterial;
    sharedMaterials[1] = this.m_SkinMaterial;
    this.m_ManagerHead.sharedMaterials = sharedMaterials;
  }

  private void OnDestroy() => ManagerEditor3D.Instance = (ManagerEditor3D) null;

  private void OnEnable()
  {
    ManagerCreationModal.OnConfirmManager += new System.Action(this.SaveManagerCreationChanges);
  }

  private void OnDisable()
  {
    ManagerCreationModal.OnConfirmManager -= new System.Action(this.SaveManagerCreationChanges);
  }

  private void Start() => this.LoadSavedManagerData(this.NewSaveData);

  public void LoadSavedManagerData(ManagerCreationSaveData saveData)
  {
    this.SetSkinColour(Helpers.HexToColour(saveData.SkinColour));
    HeadCreationAssetData headAsset = (HeadCreationAssetData) this.availableCreationAssets.GetHeadAsset(saveData.HeadID);
    HairCreationAssetData hairAsset = (HairCreationAssetData) this.availableCreationAssets.GetHairAsset(saveData.HairID);
    Color colour1 = Helpers.HexToColour(saveData.HairColour);
    this.SetHeadAsset(headAsset);
    this.SetHairAsset(hairAsset);
    this.SetHairColour(colour1);
    FacialHairCreationAssetData facialHairAsset = (FacialHairCreationAssetData) this.availableCreationAssets.GetFacialHairAsset(saveData.FacialHairID);
    Color colour2 = Helpers.HexToColour(saveData.FacialHairColour);
    this.SetFacialHairAsset(facialHairAsset);
    this.SetFacialHairColour(colour2);
    TorsoCreationAssetData torsoAsset = (TorsoCreationAssetData) this.availableCreationAssets.GetTorsoAsset(saveData.TorsoID);
    ShoulderCreationAssetData shoulderAsset = (ShoulderCreationAssetData) this.availableCreationAssets.GetShoulderAsset(saveData.ShoulderID);
    LegsCreationAssetData legsAsset = (LegsCreationAssetData) this.availableCreationAssets.GetLegsAsset(saveData.LegsID);
    ShoesCreationAssetData shoesAsset = (ShoesCreationAssetData) this.availableCreationAssets.GetShoesAsset(saveData.ShoesID);
    this.SetTorsoAsset(torsoAsset);
    this.SetShoulderAsset(shoulderAsset);
    this.SetLegsAsset(legsAsset);
    this.SetShoesAsset(shoesAsset);
  }

  public void SetSkinColour(Color color)
  {
    this.NewSaveData.SkinColour = color.ToHex();
    color = Color.Lerp(Color.white, color, 0.75f);
    this.m_SkinMaterial.SetColor("_SkinColour", color);
    Action<Color> onSetSkinColour = this.OnSetSkinColour;
    if (onSetSkinColour == null)
      return;
    onSetSkinColour(color);
  }

  public void SetHeadAsset(HeadCreationAssetData assetData)
  {
    if ((UnityEngine.Object) this.m_HeadMesh != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.m_HeadMesh.gameObject);
    if ((UnityEngine.Object) assetData != (UnityEngine.Object) null)
    {
      this.NewSaveData.HeadID = assetData.assetID;
      if ((UnityEngine.Object) assetData != (UnityEngine.Object) null)
      {
        this.m_HeadMesh = CharacterSkinnedMeshFactory.LoadResource(CharacterSkinnedMeshFactory.ResourceType.Head, (int) assetData.HeadType, this.m_ManagerBoneReferences, this.m_ManagerMeshParent);
        this.m_HeadMesh.gameObject.layer = this.m_ManagerMeshParent.gameObject.layer;
        this.m_HeadMesh.updateWhenOffscreen = true;
        this.m_HeadMesh.allowOcclusionWhenDynamic = false;
        this.m_HeadMesh.sharedMaterials = CharacterSkinnedMeshFactory.LoadMaterialResources(assetData.MaterialResourcePaths);
      }
    }
    else
      this.NewSaveData.HeadID = HeadAssetID.None;
    HairCreationAssetData hairAsset = (HairCreationAssetData) this.availableCreationAssets.GetHairAsset(this.LastSelectedHairID);
    Color colour = Helpers.HexToColour(ManagerEditor3D.Instance.NewSaveData.HairColour);
    this.SetHairAsset(hairAsset);
    this.SetHairColour(colour);
    Action<HeadCreationAssetData> onSetHeadAsset = this.OnSetHeadAsset;
    if (onSetHeadAsset == null)
      return;
    onSetHeadAsset(assetData);
  }

  public void SetHairAsset(HairCreationAssetData assetData)
  {
    if ((UnityEngine.Object) assetData != (UnityEngine.Object) null)
    {
      this.NewSaveData.HairID = assetData.assetID;
      this.LastSelectedHairID = this.NewSaveData.HairID;
      if ((UnityEngine.Object) this.m_HairMesh != (UnityEngine.Object) null)
        UnityEngine.Object.Destroy((UnityEngine.Object) this.m_HairMesh.gameObject);
      if (this.NewSaveData.HeadID == HeadAssetID.None)
      {
        this.m_HairMesh = CharacterSkinnedMeshFactory.LoadResource(CharacterSkinnedMeshFactory.ResourceType.Hair, (int) assetData.HairType, this.m_ManagerBoneReferences, this.m_ManagerMeshParent);
        if ((UnityEngine.Object) this.m_HairMesh != (UnityEngine.Object) null)
        {
          this.m_HairMesh.gameObject.layer = this.m_ManagerMeshParent.gameObject.layer;
          this.m_HairMesh.updateWhenOffscreen = true;
          this.m_HairMesh.allowOcclusionWhenDynamic = false;
          this.m_HairMeshMaterial = new Material(this.m_HairMesh.sharedMaterials[0]);
          if (assetData.HairType == PlayerModelStaticData.HairType.Long)
            this.m_HairMesh.sharedMaterials = new Material[2]
            {
              this.m_HairMeshMaterial,
              new Material(this.m_HairMesh.sharedMaterials[1])
            };
          else
            this.m_HairMesh.sharedMaterials = new Material[1]
            {
              this.m_HairMeshMaterial
            };
        }
      }
    }
    Action<HairCreationAssetData> onSetHairAsset = this.OnSetHairAsset;
    if (onSetHairAsset == null)
      return;
    onSetHairAsset(assetData);
  }

  public void SetHairColour(Color color)
  {
    this.NewSaveData.HairColour = color.ToHex();
    Color color1 = color;
    Color color2 = Color.Lerp(Color.black, color, 0.5f);
    if ((UnityEngine.Object) this.m_HairMesh != (UnityEngine.Object) null)
    {
      this.m_HairMeshMaterial.SetColor("_Hair_Colour", color1);
      this.m_HairMeshMaterial.SetColor("_Root_Colour", color2);
    }
    this.m_SkinHairMaterial.SetColor("_Hair_Colour", color1);
    this.m_SkinHairMaterial.SetColor("_Root_Colour", color2);
    this.m_SkinMaterial.SetColor("_HairColour", color2);
    this.m_ManagerHead.sharedMaterials = new Material[2]
    {
      this.m_SkinHairMaterial,
      this.m_SkinMaterial
    };
  }

  public void SetFacialHairAsset(FacialHairCreationAssetData assetData)
  {
    this.NewSaveData.FacialHairID = (UnityEngine.Object) assetData != (UnityEngine.Object) null ? assetData.assetID : FacialHairAssetID.None;
    if ((UnityEngine.Object) this.m_BeardMesh != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.m_BeardMesh.gameObject);
    if ((UnityEngine.Object) assetData != (UnityEngine.Object) null)
    {
      this.m_BeardMesh = CharacterSkinnedMeshFactory.LoadResource(CharacterSkinnedMeshFactory.ResourceType.Beard, (int) assetData.BeardType, this.m_ManagerBoneReferences, this.m_ManagerMeshParent);
      if ((UnityEngine.Object) this.m_BeardMesh != (UnityEngine.Object) null)
      {
        this.m_BeardMesh.gameObject.layer = this.m_ManagerMeshParent.gameObject.layer;
        this.m_BeardMesh.updateWhenOffscreen = true;
        this.m_BeardMesh.allowOcclusionWhenDynamic = false;
        this.m_BeardMeshMaterial = new Material(this.m_BeardMesh.sharedMaterials[0]);
        this.m_BeardMesh.sharedMaterials = new Material[1]
        {
          this.m_BeardMeshMaterial
        };
      }
    }
    Action<FacialHairCreationAssetData> setFacialHairAsset = this.OnSetFacialHairAsset;
    if (setFacialHairAsset == null)
      return;
    setFacialHairAsset(assetData);
  }

  public void SetFacialHairColour(Color color)
  {
    this.NewSaveData.FacialHairColour = color.ToHex();
    Color color1 = color;
    Color color2 = Color.Lerp(Color.black, color, 0.75f);
    if ((UnityEngine.Object) this.m_BeardMesh != (UnityEngine.Object) null)
    {
      this.m_BeardMeshMaterial.SetColor("_Hair_Colour", color1);
      this.m_BeardMeshMaterial.SetColor("_Root_Colour", color2);
    }
    this.m_SkinMaterial.SetColor("_BeardColour", color2);
    this.m_ManagerHead.sharedMaterials = new Material[2]
    {
      this.m_SkinHairMaterial,
      this.m_SkinMaterial
    };
  }

  public void SetTorsoAsset(TorsoCreationAssetData assetData)
  {
    this.NewSaveData.TorsoID = assetData.assetID;
    if ((UnityEngine.Object) this.m_TorsoMesh != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.m_TorsoMesh.gameObject);
    this.m_TorsoMesh = CharacterSkinnedMeshFactory.LoadResource(CharacterSkinnedMeshFactory.ResourceType.Torso, (int) assetData.TorsoType, this.m_ManagerBoneReferences, this.m_ManagerMeshParent);
    this.m_TorsoMesh.gameObject.layer = this.m_ManagerMeshParent.gameObject.layer;
    this.m_TorsoMesh.updateWhenOffscreen = true;
    this.m_TorsoMesh.allowOcclusionWhenDynamic = false;
    this.m_TorsoMesh.sharedMaterials = CharacterSkinnedMeshFactory.LoadMaterialResources(assetData.MaterialResourcePaths);
    this.AssignManagerSkinMaterial(assetData.SkinIndex, this.m_TorsoMesh);
    Action<TorsoCreationAssetData> onSetTorsoAsset = this.OnSetTorsoAsset;
    if (onSetTorsoAsset == null)
      return;
    onSetTorsoAsset(assetData);
  }

  public void SetShoulderAsset(ShoulderCreationAssetData assetData)
  {
    this.NewSaveData.ShoulderID = (UnityEngine.Object) assetData != (UnityEngine.Object) null ? assetData.assetID : ShoulderAssetID.None;
    if ((UnityEngine.Object) this.m_ShouldersMesh != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.m_ShouldersMesh.gameObject);
    if ((UnityEngine.Object) assetData != (UnityEngine.Object) null)
    {
      this.m_ShouldersMesh = CharacterSkinnedMeshFactory.LoadResource(CharacterSkinnedMeshFactory.ResourceType.Torso, (int) assetData.TorsoType, this.m_ManagerBoneReferences, this.m_ManagerMeshParent);
      this.m_ShouldersMesh.gameObject.layer = this.m_ManagerMeshParent.gameObject.layer;
      this.m_ShouldersMesh.updateWhenOffscreen = true;
      this.m_ShouldersMesh.allowOcclusionWhenDynamic = false;
      this.m_ShouldersMesh.sharedMaterials = CharacterSkinnedMeshFactory.LoadMaterialResources(assetData.MaterialResourcePaths);
    }
    Action<ShoulderCreationAssetData> setShoulderAsset = this.OnSetShoulderAsset;
    if (setShoulderAsset == null)
      return;
    setShoulderAsset(assetData);
  }

  public void SetLegsAsset(LegsCreationAssetData assetData)
  {
    this.NewSaveData.LegsID = assetData.assetID;
    if ((UnityEngine.Object) this.m_LegsMesh != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.m_LegsMesh.gameObject);
    this.m_LegsMesh = CharacterSkinnedMeshFactory.LoadResource(CharacterSkinnedMeshFactory.ResourceType.Legs, (int) assetData.LegsType, this.m_ManagerBoneReferences, this.m_ManagerMeshParent);
    this.m_LegsMesh.gameObject.layer = this.m_ManagerMeshParent.gameObject.layer;
    this.m_LegsMesh.updateWhenOffscreen = true;
    this.m_LegsMesh.allowOcclusionWhenDynamic = false;
    this.m_LegsMesh.sharedMaterials = CharacterSkinnedMeshFactory.LoadMaterialResources(assetData.MaterialResourcePaths);
    this.AssignManagerSkinMaterial(assetData.SkinIndex, this.m_LegsMesh);
    Action<LegsCreationAssetData> onSetLegsAsset = this.OnSetLegsAsset;
    if (onSetLegsAsset == null)
      return;
    onSetLegsAsset(assetData);
  }

  public void SetShoesAsset(ShoesCreationAssetData assetData)
  {
    this.NewSaveData.ShoesID = assetData.assetID;
    if ((UnityEngine.Object) this.m_ShoesMesh != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.m_ShoesMesh.gameObject);
    this.m_ShoesMesh = CharacterSkinnedMeshFactory.LoadResource(CharacterSkinnedMeshFactory.ResourceType.Feet, (int) assetData.FeetType, this.m_ManagerBoneReferences, this.m_ManagerMeshParent);
    this.m_ShoesMesh.gameObject.layer = this.m_ManagerMeshParent.gameObject.layer;
    this.m_ShoesMesh.updateWhenOffscreen = true;
    this.m_ShoesMesh.allowOcclusionWhenDynamic = false;
    this.m_ShoesMesh.sharedMaterials = CharacterSkinnedMeshFactory.LoadMaterialResources(assetData.MaterialResourcePaths);
    Action<ShoesCreationAssetData> onSetShoesAsset = this.OnSetShoesAsset;
    if (onSetShoesAsset == null)
      return;
    onSetShoesAsset(assetData);
  }

  private void AssignManagerSkinMaterial(int skinIndex, SkinnedMeshRenderer skinnedMeshRenderer)
  {
    if (skinIndex <= -1)
      return;
    Material[] sharedMaterials = skinnedMeshRenderer.sharedMaterials;
    sharedMaterials[skinIndex] = this.m_SkinMaterial;
    skinnedMeshRenderer.sharedMaterials = sharedMaterials;
  }

  private void SaveManagerCreationChanges()
  {
    this.SetManagerType();
    Game.instance.managerCreationSaveData = this.NewSaveData;
    Save.SaveData();
    this.LogManagerCustomiseEvent();
  }

  private void LogManagerCustomiseEvent()
  {
    AnalyticsController.LogEvent("onboardingManagerCustomise", new Dictionary<string, string>()
    {
      {
        "beard",
        this.NewSaveData.FacialHairID.ToString()
      },
      {
        "hairCut",
        this.NewSaveData.HairID.ToString()
      }
    });
  }

  private void SetManagerType()
  {
    UserManagerProfileContainer managerProfileCurrent = UserManagerProfileController.GetUserManagerProfileCurrent();
    if (managerProfileCurrent.BaseManagerType != ManagerType.Basic && managerProfileCurrent.BaseManagerType != ManagerType.Unselected)
      return;
    UserManagerProfileController.SetUserManagerType(this.SelectedManagerType);
  }
}
