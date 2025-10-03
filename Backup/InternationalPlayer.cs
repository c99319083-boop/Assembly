// Decompiled with JetBrains decompiler
// Type: InternationalPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class InternationalPlayer
{
  public int ID { get; set; }

  public PlayerData Data => Game.playerData(this.ID);

  public CountryAssociationID CountryDataID => this.Data.CountryDataId;

  public InternationalPlayerStatusInfo Status
  {
    get
    {
      InternationalPlayerStatusInfo status1;
      if (Game.CurrentUserManagedAssociation.PlayerStatus.TryGetValue(this.ID, out status1))
        return status1;
      InternationalPlayerStatusInfo status2 = new InternationalPlayerStatusInfo();
      Game.CurrentUserManagedAssociation.PlayerStatus.Add(this.ID, status2);
      return status2;
    }
  }

  public byte Fitness
  {
    get
    {
      return this.CountryDataID == Game.CurrentUserManagedAssociation.AssociationID ? this.Status.Fitness : this.Data.Fitness;
    }
  }

  public byte Morale
  {
    get
    {
      return this.CountryDataID == Game.CurrentUserManagedAssociation.AssociationID ? (byte) ((uint) this.Data.Morale + (uint) this.Status.moraleBoost) : this.Data.Morale;
    }
  }

  public PlayerTeamCohesion Cohesion
  {
    get
    {
      return this.CountryDataID == Game.CurrentUserManagedAssociation.AssociationID ? this.Status.Cohesion : (PlayerTeamCohesion) null;
    }
  }

  public bool IsInjured => this.Data.IsInjured;

  public bool IsSuspended(
    CountryAssociationID assocId,
    eCompetitionType compType,
    CompetitionID compId)
  {
    return this.Data.IsSuspendedInternational(compType, compId);
  }

  public InternationalCareerStats InternationalCareerStats { get; set; } = new InternationalCareerStats();

  public int GetStat(StatType statType)
  {
    return this.InternationalCareerStats.SeasonStats.TotalStats.GetStat(statType);
  }

  public void PostMatch(Fixture fixture)
  {
  }
}
