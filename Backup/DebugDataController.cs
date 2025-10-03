// Decompiled with JetBrains decompiler
// Type: DebugDataController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using SimpleJSON;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
public class DebugDataController
{
  private static void SetValuesFromJSON(object type)
  {
    TextAsset textAsset = (TextAsset) Resources.Load("DataConfig/" + type.GetType().ToString(), typeof (TextAsset));
    if (!((UnityEngine.Object) textAsset != (UnityEngine.Object) null))
      return;
    JSONNode jsonNode = JSON.Parse(textAsset.text);
    FieldInfo[] fields = type.GetType().GetFields();
    int index = 0;
    foreach (KeyValuePair<string, JSONNode> keyValuePair in jsonNode)
    {
      object obj = DebugDataController.ParseValue((object) keyValuePair.Value.Value, fields[index].GetValue(type));
      fields[index].SetValue(type, obj);
      ++index;
    }
  }

  public static void InitConfigData()
  {
    DebugDataController.SetValuesFromJSON((object) new TrainingConfig());
    DebugDataController.SetValuesFromJSON((object) new FinanceConfig());
    DebugDataController.SetValuesFromJSON((object) new ManagerLevelConfig());
    DebugDataController.SetValuesFromJSON((object) new FacilitiesConfig());
    DebugDataController.SetFacilitiesData();
  }

  private static void SetFacilitiesData()
  {
    try
    {
      TextAsset textAsset1 = (TextAsset) Resources.Load("DataConfig/FacilitiesYouthConfig", typeof (TextAsset));
      FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy].Levels = JObject.Parse(textAsset1.text).SelectToken("Levels").ToObject<List<FacilityLevel>>();
      TextAsset textAsset2 = (TextAsset) Resources.Load("DataConfig/FacilitiesTrainingConfig", typeof (TextAsset));
      FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Training].Levels = JObject.Parse(textAsset2.text).SelectToken("Levels").ToObject<List<FacilityLevel>>();
      TextAsset textAsset3 = (TextAsset) Resources.Load("DataConfig/FacilitiesStadiumConfig", typeof (TextAsset));
      FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.ClubZone].Levels = JObject.Parse(textAsset3.text).SelectToken("Levels").ToObject<List<FacilityLevel>>();
      TextAsset textAsset4 = (TextAsset) Resources.Load("DataConfig/FacilitiesScoutConfig", typeof (TextAsset));
      FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting].Levels = JObject.Parse(textAsset4.text).SelectToken("Levels").ToObject<List<FacilityLevel>>();
    }
    catch
    {
    }
  }

  public static object ParseValue(object value, object dataType)
  {
    object obj = (object) null;
    switch (dataType)
    {
      case int _:
        try
        {
          obj = (object) int.Parse(value.ToString());
          break;
        }
        catch
        {
          DebugDataController.ShowErrorToast();
          break;
        }
      case float _:
        try
        {
          obj = (object) float.Parse(value.ToString());
          break;
        }
        catch
        {
          DebugDataController.ShowErrorToast();
          break;
        }
      case double _:
        try
        {
          obj = (object) double.Parse(value.ToString());
          break;
        }
        catch
        {
          DebugDataController.ShowErrorToast();
          break;
        }
      case short _:
        try
        {
          obj = (object) short.Parse(value.ToString());
          break;
        }
        catch
        {
          DebugDataController.ShowErrorToast();
          break;
        }
      case byte _:
        try
        {
          obj = (object) byte.Parse(value.ToString());
          break;
        }
        catch
        {
          DebugDataController.ShowErrorToast();
          break;
        }
      case Decimal _:
        try
        {
          obj = (object) Decimal.Parse(value.ToString());
          break;
        }
        catch
        {
          DebugDataController.ShowErrorToast();
          break;
        }
      case bool _:
        try
        {
          obj = (object) bool.Parse(value.ToString());
          break;
        }
        catch
        {
          DebugDataController.ShowErrorToast();
          break;
        }
      case string _:
        obj = (object) value.ToString();
        break;
    }
    return obj;
  }

  public static bool IsFieldEditableType(object dataType)
  {
    switch (dataType)
    {
      case int _:
        return true;
      case float _:
        return true;
      case double _:
        return true;
      case byte _:
        return true;
      case Decimal _:
        return true;
      case short _:
        return true;
      case bool _:
        return true;
      case string _:
        return true;
      default:
        return false;
    }
  }

  private static void ShowErrorToast() => Helpers.ShowToast("Error occured");
}
