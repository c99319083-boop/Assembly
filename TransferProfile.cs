// Decompiled with JetBrains decompiler
// Type: TransferProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TransferProfile
{
  private const byte BandingsRetirementYearsCutoff = 1;

  public SquadProfile SquadProfile { get; } = new SquadProfile();

  public Under21Profile Under21Profile { get; } = new Under21Profile();

  public TransferProfileData OriginalProfile { get; set; } = new TransferProfileData();

  public TransferProfileData ActiveProfile { get; } = new TransferProfileData();

  public RatingBandingGroup RequiredBands { get; set; }

  internal int SquadSizeDifference
  {
    get => (int) this.OriginalProfile.NumPlayers - (int) this.ActiveProfile.NumPlayers;
  }

  public short OriginalAverageAge => (short) this.OriginalProfile.averageAge.Calculate;

  private void Reset() => this.ActiveProfile.Reset();

  internal void CalculateRequiredRatingBands()
  {
    this.RequiredBands = this.ActiveProfile.RatingBandingGroup.Differences(this.OriginalProfile.RatingBandingGroup);
  }

  public void Update(Club clubData, bool setOriginalRatings = false)
  {
    this.Reset();
    foreach (PlayerData playerData in clubData.GetPlayersInclLoanedOut())
    {
      this.AddPlayer(playerData, setOriginalRatings);
      if (playerData.YearsToRetirement <= 1 && (int) clubData.ID == (int) Game.instance.CurrentManagedClubId && playerData.Contract.RemainingDays < 365.0)
      {
        PlayerStatusInfo statusInfo = playerData.StatusInfo;
        if (statusInfo != null && !statusInfo.RetirementWarned)
          statusInfo.RetirementWarned = true;
      }
    }
    this.OriginalProfile.CheckGoalkeepers();
    this.SquadProfile.RefreshClubTopPlayers(clubData);
  }

  public void AddPlayer(
    PlayerData playerData,
    bool setOriginalRatings,
    bool refresh = false,
    short clubId = -1)
  {
    this.ActiveProfile.AddPlayer(playerData, (int) clubId);
    if (setOriginalRatings)
    {
      this.OriginalProfile.AddPlayer(playerData, (int) clubId);
      if (playerData.Age < 21)
        ++this.Under21Profile.PlayerCount;
    }
    if (!refresh)
      return;
    this.RefreshClubTopPlayers(Game.clubData(clubId));
  }

  public void RemovePlayer(PlayerData playerData, bool refreshClub = false, short clubId = -1)
  {
    this.ActiveProfile.RemovePlayer(playerData);
    if (!refreshClub)
      return;
    this.RefreshClubTopPlayers(Game.clubData(clubId));
  }

  public void RefreshClubTopPlayers(Club clubData)
  {
    this.SquadProfile.RefreshClubTopPlayers(clubData);
  }
}
