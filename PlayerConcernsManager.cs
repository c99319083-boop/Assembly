// Decompiled with JetBrains decompiler
// Type: PlayerConcernsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayerConcernsManager
{
  public PlayerConcernPlayerForm PlayerForm { get; set; } = new PlayerConcernPlayerForm();

  public PlayerConcernContractWage ContractWage { get; set; } = new PlayerConcernContractWage();

  public PlayerConcernSquadStatus ContractSquadStatus { get; set; } = new PlayerConcernSquadStatus();

  public PlayerConcernClubResults ClubResults { get; set; } = new PlayerConcernClubResults();

  public PlayerConcernClubStatus ClubStatus { get; set; } = new PlayerConcernClubStatus();

  public PlayerConcernColourCode ColourCode { get; set; } = new PlayerConcernColourCode();

  public static void OnConcernChange(
    PlayerData playerData,
    PlayerConcern playerConcern,
    int concernChange)
  {
    if (concernChange <= 0 || !playerConcern.IsConcerned)
      return;
    if ((int) playerData.ClubId == (int) Game.GetCurrentUserClubID())
      PlayerConcernEventFactory.CreateConcernEvent(playerConcern, playerData.Id);
    if (!playerData.IsOnShortList)
      return;
    MessageManager.ConcernShortlistedPlayer(playerData.Id);
  }

  public static PlayerConcern GetSeriousConcernIfExists(PlayerData playerData)
  {
    PlayerConcern seriousConcernIfExists = (PlayerConcern) null;
    foreach (IMoraleHandler allConcern in PlayerConcernsManager.GetAllConcerns(playerData))
    {
      if (allConcern is PlayerConcern playerConcern && playerConcern.IsConcerned)
      {
        System.Type type = playerConcern.GetType();
        if ((type == typeof (PlayerConcernClubStatus) || type == typeof (PlayerConcernGameTime) || type == typeof (PlayerConcernSquadStatus) || type == typeof (PlayerConcernSquadStatusExtra) || type == typeof (PlayerConcernContractWage) || type == typeof (PlayerConcernColourCode) || type == typeof (PlayerConcernManagerRelationship)) && (seriousConcernIfExists == null || playerConcern.GetMoraleEffect(playerData) < seriousConcernIfExists.GetMoraleEffect(playerData)))
          seriousConcernIfExists = playerConcern;
      }
    }
    return seriousConcernIfExists;
  }

  public static bool HasSeriousConcern(PlayerData playerData)
  {
    return PlayerConcernsManager.GetSeriousConcernIfExists(playerData) != null;
  }

  public static List<IMoraleHandler> GetAllConcerns(PlayerData playerData)
  {
    List<IMoraleHandler> allConcerns = new List<IMoraleHandler>();
    foreach (IMoraleHandler moraleHandler in playerData.Concerns.GetAll())
      allConcerns.Add(moraleHandler);
    if (Game.instance.CurrentManagedClub.PlayerStatus.ContainsKey(playerData.Id))
    {
      foreach (IMoraleHandler moraleHandler in playerData.ConcernsManagedClub.GetAll())
        allConcerns.Add(moraleHandler);
    }
    return allConcerns;
  }

  public int CalculateMoraleEffect(PlayerData playerData)
  {
    return this.PlayerForm.GetMoraleEffect(playerData) + this.ContractWage.GetMoraleEffect(playerData) + this.ContractSquadStatus.GetMoraleEffect(playerData) + this.ClubResults.GetMoraleEffect(playerData) + this.ClubStatus.GetMoraleEffect(playerData) + this.ColourCode.GetMoraleEffect(playerData);
  }

  private List<IMoraleHandler> GetAll()
  {
    return new List<IMoraleHandler>()
    {
      (IMoraleHandler) this.PlayerForm,
      (IMoraleHandler) this.ContractWage,
      (IMoraleHandler) this.ContractSquadStatus,
      (IMoraleHandler) this.ClubResults,
      (IMoraleHandler) this.ClubStatus,
      (IMoraleHandler) this.ColourCode
    };
  }

  public bool IsConcernPaused(ConcernType concernType, PlayerData playerData)
  {
    if ((int) playerData.ClubId == (int) Game.GetCurrentUserClubID())
    {
      DateTime concernUnpauseDate = playerData.ConcernsManagedClub.GetConcernUnpauseDate(concernType);
      if (concernUnpauseDate != new DateTime())
        return Game.instance.CurrentDate.Date < concernUnpauseDate.Date;
    }
    return false;
  }
}
