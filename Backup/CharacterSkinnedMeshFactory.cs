// Decompiled with JetBrains decompiler
// Type: CharacterSkinnedMeshFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class CharacterSkinnedMeshFactory
{
  private static Dictionary<string, GameObject> hairPrefabs = new Dictionary<string, GameObject>();
  private static Dictionary<string, GameObject> beardPrefabs = new Dictionary<string, GameObject>();
  private static Dictionary<string, GameObject> bodyPartPrefabs = new Dictionary<string, GameObject>();
  private static Dictionary<string, Material> bodyPartMaterials = new Dictionary<string, Material>();

  public static SkinnedMeshRenderer LoadResource(
    CharacterSkinnedMeshFactory.ResourceType type,
    int subType,
    BoneReferences boneReferences,
    Transform parent)
  {
    string resourcePath = string.Empty;
    switch (type)
    {
      case CharacterSkinnedMeshFactory.ResourceType.Hair:
        resourcePath = PlayerModelStaticData.GetHairPrefabResourceName((PlayerModelStaticData.HairType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Beard:
        resourcePath = PlayerModelStaticData.GetBeardPrefabResourceName((PlayerModelStaticData.BeardType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Head:
        resourcePath = PlayerModelStaticData.GetHeadPrefabResourceName((PlayerModelStaticData.HeadType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Arms:
        resourcePath = PlayerModelStaticData.GetArmsPrefabResourceName((PlayerModelStaticData.ArmsType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Torso:
        resourcePath = PlayerModelStaticData.GetTorsoPrefabResourceName((PlayerModelStaticData.TorsoType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Legs:
        resourcePath = PlayerModelStaticData.GetLegsPrefabResourceName((PlayerModelStaticData.LegsType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Feet:
        resourcePath = PlayerModelStaticData.GetFeetPrefabResourceName((PlayerModelStaticData.FeetType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Fullbody:
        resourcePath = PlayerModelStaticData.GetFullBodyPrefabResourceName((PlayerModelStaticData.FullBodyType) subType);
        break;
    }
    if (resourcePath == string.Empty)
      return (SkinnedMeshRenderer) null;
    GameObject prefabFromResources;
    switch (type)
    {
      case CharacterSkinnedMeshFactory.ResourceType.Hair:
        prefabFromResources = CharacterSkinnedMeshFactory.GetHairPrefabFromResources(resourcePath);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Beard:
        prefabFromResources = CharacterSkinnedMeshFactory.GetBeardPrefabFromResources(resourcePath);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Head:
      case CharacterSkinnedMeshFactory.ResourceType.Arms:
      case CharacterSkinnedMeshFactory.ResourceType.Torso:
      case CharacterSkinnedMeshFactory.ResourceType.Legs:
      case CharacterSkinnedMeshFactory.ResourceType.Feet:
      case CharacterSkinnedMeshFactory.ResourceType.Fullbody:
        prefabFromResources = CharacterSkinnedMeshFactory.GetBodyPartPrefabFromResources(resourcePath);
        break;
      default:
        return (SkinnedMeshRenderer) null;
    }
    SkinnedMeshRenderer component = Object.Instantiate<GameObject>(prefabFromResources).GetComponent<SkinnedMeshRenderer>();
    component.gameObject.name = prefabFromResources.name;
    Transform rootBone = (Transform) null;
    bool flag = true;
    switch (type)
    {
      case CharacterSkinnedMeshFactory.ResourceType.Hair:
        rootBone = PlayerModelStaticData.GetHairRootBone(boneReferences, (PlayerModelStaticData.HairType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Beard:
        rootBone = PlayerModelStaticData.GetBeardRootBone(boneReferences, (PlayerModelStaticData.BeardType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Head:
        rootBone = PlayerModelStaticData.GetHeadSkinnedRootBone(boneReferences, (PlayerModelStaticData.HeadType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Arms:
        rootBone = PlayerModelStaticData.GetArmsSkinnedRootBone(boneReferences, (PlayerModelStaticData.ArmsType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Torso:
        rootBone = PlayerModelStaticData.GetTorsoSkinnedRootBone(boneReferences, (PlayerModelStaticData.TorsoType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Legs:
        rootBone = PlayerModelStaticData.GetLegsSkinnedRootBone(boneReferences, (PlayerModelStaticData.LegsType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Feet:
        rootBone = PlayerModelStaticData.GetFeetSkinnedRootBone(boneReferences, (PlayerModelStaticData.FeetType) subType);
        break;
      case CharacterSkinnedMeshFactory.ResourceType.Fullbody:
        rootBone = PlayerModelStaticData.GetFullBodySkinnedRootBone(boneReferences, (PlayerModelStaticData.FullBodyType) subType);
        break;
      default:
        flag = false;
        break;
    }
    if (flag)
    {
      component.bones = component.GetComponent<SkinnedMeshBoneReferencer>().GenerateBonesArray(rootBone);
      component.rootBone = rootBone;
    }
    component.transform.SetParent(parent);
    return component;
  }

  private static GameObject GetHairPrefabFromResources(string resourcePath)
  {
    if (CharacterSkinnedMeshFactory.hairPrefabs.ContainsKey(resourcePath))
      return CharacterSkinnedMeshFactory.hairPrefabs[resourcePath];
    GameObject prefabFromResources = Resources.Load<GameObject>(resourcePath);
    CharacterSkinnedMeshFactory.hairPrefabs.Add(resourcePath, prefabFromResources);
    return prefabFromResources;
  }

  private static GameObject GetBodyPartPrefabFromResources(string resourcePath)
  {
    if (CharacterSkinnedMeshFactory.bodyPartPrefabs.ContainsKey(resourcePath))
      return CharacterSkinnedMeshFactory.bodyPartPrefabs[resourcePath];
    GameObject prefabFromResources = Resources.Load<GameObject>(resourcePath);
    CharacterSkinnedMeshFactory.bodyPartPrefabs.Add(resourcePath, prefabFromResources);
    return prefabFromResources;
  }

  private static GameObject GetBeardPrefabFromResources(string resourcePath)
  {
    if (CharacterSkinnedMeshFactory.beardPrefabs.ContainsKey(resourcePath))
      return CharacterSkinnedMeshFactory.beardPrefabs[resourcePath];
    GameObject prefabFromResources = Resources.Load<GameObject>(resourcePath);
    CharacterSkinnedMeshFactory.beardPrefabs.Add(resourcePath, prefabFromResources);
    return prefabFromResources;
  }

  public static void ClearResourceCache()
  {
    CharacterSkinnedMeshFactory.hairPrefabs.Clear();
    CharacterSkinnedMeshFactory.beardPrefabs.Clear();
    CharacterSkinnedMeshFactory.bodyPartPrefabs.Clear();
    CharacterSkinnedMeshFactory.bodyPartMaterials.Clear();
  }

  public static Material[] LoadMaterialResources(string[] resourcePaths)
  {
    if (resourcePaths == null || resourcePaths.Length == 0)
      return (Material[]) null;
    Material[] materialArray = new Material[resourcePaths.Length];
    for (int index = 0; index < resourcePaths.Length; ++index)
    {
      string resourcePath = resourcePaths[index];
      if (!string.IsNullOrEmpty(resourcePath))
      {
        if (!CharacterSkinnedMeshFactory.bodyPartMaterials.ContainsKey(resourcePath))
        {
          Material material = Resources.Load<Material>(resourcePath);
          CharacterSkinnedMeshFactory.bodyPartMaterials.Add(resourcePath, material);
        }
        materialArray[index] = CharacterSkinnedMeshFactory.bodyPartMaterials[resourcePath];
      }
    }
    return materialArray;
  }

  public enum ResourceType
  {
    Hair,
    Beard,
    Head,
    Arms,
    Torso,
    Legs,
    Feet,
    Fullbody,
  }
}
