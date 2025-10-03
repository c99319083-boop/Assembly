// Decompiled with JetBrains decompiler
// Type: DebugCommands
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

#nullable disable
public class DebugCommands : MonoBehaviour
{
  [DebugCommand("get-commands")]
  public void GetCommands()
  {
    string str1 = "Found Commands: \n";
    foreach (MethodInfo methodInfo in ((IEnumerable<Assembly>) AppDomain.CurrentDomain.GetAssemblies()).SelectMany<Assembly, System.Type>((Func<Assembly, IEnumerable<System.Type>>) (x => (IEnumerable<System.Type>) x.GetTypes())).Where<System.Type>((Func<System.Type, bool>) (x => x.IsClass)).SelectMany<System.Type, MethodInfo>((Func<System.Type, IEnumerable<MethodInfo>>) (x => (IEnumerable<MethodInfo>) x.GetMethods())).Where<MethodInfo>((Func<MethodInfo, bool>) (x => ((IEnumerable<object>) x.GetCustomAttributes(typeof (DebugCommandAttribute), false)).ToList<object>().Count > 0)))
    {
      foreach (DebugCommandAttribute customAttribute in (DebugCommandAttribute[]) methodInfo.GetCustomAttributes(typeof (DebugCommandAttribute), false))
      {
        string str2 = $"{str1}Function: {customAttribute.command}\n";
        ParameterInfo[] parameters = methodInfo.GetParameters();
        if (parameters.Length != 0)
        {
          str2 += "Parameters:\n";
          foreach (ParameterInfo parameterInfo in parameters)
            str2 += $"{parameterInfo.Name} - ({parameterInfo.ParameterType})\n";
        }
        str1 = str2 + "\n";
      }
    }
  }

  [DebugCommand("set-int-team")]
  public void SetInternationalTeam(string country)
  {
    CountryAssociationID result;
    if (!Enum.TryParse<CountryAssociationID>(country, true, out result))
      return;
    if (Game.instance.CurrentManagedAssociationId != result)
    {
      InternationalController.Instance.UserTakeInternationalJob(result);
      ModalController.Instance().CloseAllModals();
      InternationalJobController.TakeInternationalJob();
      Save.SaveData();
    }
    else
      Helpers.ShowToast("Already managing selected Team");
  }

  [DebugCommand("get-country-ids")]
  public void GetAllCountryAssociationIds()
  {
    string str = "Available CountryAssociationIDs:";
    foreach (object obj in Enum.GetValues(typeof (CountryAssociationID)))
      str = $"{str}\n{obj?.ToString()}";
  }

  [DebugCommand("injure-player-club")]
  public void InjureClubPlayer(int playerID, int days)
  {
    Game.instance.g_injuredPlayers.AddPlayerInjury(playerID, Game.instance.CurrentDate, Game.instance.CurrentDate.AddDays((double) days), 100);
  }

  [DebugCommand("injure-player-int")]
  public void InjureInternationalPlayer(int playerID, int days)
  {
    Game.instance.g_injuredPlayers.AddPlayerInjury(playerID, Game.instance.CurrentDate, Game.instance.CurrentDate.AddDays((double) days), 200);
  }

  [DebugCommand("transfer-list-all-players")]
  public void TransferListAllPlayers()
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
      player.AddToTransferList();
  }

  [DebugCommand("refresh-spotlight")]
  public void RefreshSpotlight() => SpotlightController.Instance.SpotlightSeedChanged();

  [DebugCommand("set-facility-level")]
  public void SetFacilityLevel(string facilityId, int level)
  {
    Facility result;
    if (Enum.TryParse<Facility>(facilityId, true, out result))
      Game.instance.CurrentFacilities.FacilityLevels[result] = level;
    else if (facilityId == "any")
    {
      Game.instance.CurrentFacilities.FacilityLevels[Facility.ClubZone] = level;
      Game.instance.CurrentFacilities.FacilityLevels[Facility.YouthAcademy] = level;
      Game.instance.CurrentFacilities.FacilityLevels[Facility.Training] = level;
      Game.instance.CurrentFacilities.FacilityLevels[Facility.Scouting] = level;
    }
    else
    {
      string str = "Failed to find a corresponding FacilityId. Valid Facility Ids are:" + "\n Training" + "\n YouthAcademy" + "\n Scouting" + "\n ClubZone";
    }
  }

  [DebugCommand("sim-date")]
  public async void SimToDate(string simDate)
  {
    MatchdayType matchdayTypeBefore = Game.CurrentUserClub.MatchdayType;
    Game.CurrentUserClub.MatchdayType = MatchdayType.EngineQuick;
    DateTime result;
    if (DateTime.TryParse(simDate, out result))
      await DebugTools.DoContinue(result);
    Game.CurrentUserClub.MatchdayType = matchdayTypeBefore;
  }
}
