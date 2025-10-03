// Decompiled with JetBrains decompiler
// Type: ManagedInternationalTeamProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ManagedInternationalTeamProfile : ManagedTeamProfile
{
  public void InitNewSeason()
  {
    this.InitNewSeason((short) Game.instance.CurrentManagedAssociationId);
  }

  public void AddTrophy(CompetitionID compID)
  {
    string trophyId = "IntCup" + ((int) Competition.GetCupIDForInternationalCompetition(compID)).ToString();
    string imagePath = "Trophies/International/" + trophyId;
    this.AddOrUpdateTrophy(new Trophy(Trophy.TrophyType.Continental, compID, trophyId, imagePath), (short) Game.instance.CurrentManagedInternationalTeam.AssociationID);
  }
}
