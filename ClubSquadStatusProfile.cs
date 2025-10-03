// Decompiled with JetBrains decompiler
// Type: ClubSquadStatusProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ClubSquadStatusProfile
{
  public Dictionary<int, ePlayerSquadStatus> PlayerSquadStatus { get; } = new Dictionary<int, ePlayerSquadStatus>();

  public ClubSquadStatusTypeProfile KeyPlayerProfile { get; } = new ClubSquadStatusTypeProfile();

  public ClubSquadStatusTypeProfile FirstTeamPlayerProfile { get; } = new ClubSquadStatusTypeProfile();

  public ClubSquadStatusTypeProfile RotationPlayerProfile { get; } = new ClubSquadStatusTypeProfile();

  public int SquadCount { get; private set; }

  public int GoalKeeperCount { get; private set; }

  public byte LastAddedPlayerRating { get; private set; }

  public void Reset()
  {
    this.PlayerSquadStatus.Clear();
    this.KeyPlayerProfile.Reset();
    this.FirstTeamPlayerProfile.Reset();
    this.RotationPlayerProfile.Reset();
    this.SquadCount = 0;
    this.GoalKeeperCount = 0;
    this.LastAddedPlayerRating = (byte) 0;
  }

  public void AddPlayer(PlayerData playerData, ePlayerSquadStatus squadStatus)
  {
    this.PlayerSquadStatus[playerData.Id] = squadStatus;
    byte ratingQuick = playerData.RatingQuick;
    this.GetTypeProfile(squadStatus)?.AddPlayer(ratingQuick);
    if (playerData.IsGoalKeeper)
      ++this.GoalKeeperCount;
    ++this.SquadCount;
    this.LastAddedPlayerRating = ratingQuick;
  }

  public ClubSquadStatusTypeProfile GetTypeProfile(ePlayerSquadStatus squadStatus)
  {
    ClubSquadStatusTypeProfile typeProfile;
    switch (squadStatus)
    {
      case ePlayerSquadStatus.KeyPlayer:
        typeProfile = this.KeyPlayerProfile;
        break;
      case ePlayerSquadStatus.FirstTeam:
        typeProfile = this.FirstTeamPlayerProfile;
        break;
      case ePlayerSquadStatus.Rotation:
        typeProfile = this.RotationPlayerProfile;
        break;
      default:
        typeProfile = (ClubSquadStatusTypeProfile) null;
        break;
    }
    return typeProfile;
  }
}
