// Decompiled with JetBrains decompiler
// Type: PlayerSquadStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
public class PlayerSquadStatus
{
  private static readonly Dictionary<ePlayerSquadStatus, int> playerStatusValue = new Dictionary<ePlayerSquadStatus, int>()
  {
    {
      ePlayerSquadStatus.KeyPlayer,
      5
    },
    {
      ePlayerSquadStatus.FirstTeam,
      4
    },
    {
      ePlayerSquadStatus.Rotation,
      3
    },
    {
      ePlayerSquadStatus.Backup,
      2
    },
    {
      ePlayerSquadStatus.HotProspect,
      1
    },
    {
      ePlayerSquadStatus.Youngster,
      1
    },
    {
      ePlayerSquadStatus.NotNeeded,
      0
    },
    {
      ePlayerSquadStatus.None,
      0
    }
  };

  public static string GetStatusString(ePlayerSquadStatus status)
  {
    string text;
    switch (status)
    {
      case ePlayerSquadStatus.KeyPlayer:
        text = Translation.GetText("key-player");
        break;
      case ePlayerSquadStatus.FirstTeam:
        text = Translation.GetText("first-team-player");
        break;
      case ePlayerSquadStatus.Rotation:
        text = Translation.GetText("rotation-player");
        break;
      case ePlayerSquadStatus.Backup:
        text = Translation.GetText("backup-player");
        break;
      case ePlayerSquadStatus.HotProspect:
        text = Translation.GetText("hot-prospect");
        break;
      case ePlayerSquadStatus.Youngster:
        text = Translation.GetText("youngster");
        break;
      default:
        text = Translation.GetText("not-needed");
        break;
    }
    return text;
  }

  public static List<ePlayerSquadStatus> GetAvailableSquadStatuses(
    PlayerData playerData,
    PlayerSquadStatus.Mode mode)
  {
    List<ePlayerSquadStatus> availableSquadStatuses = new List<ePlayerSquadStatus>()
    {
      ePlayerSquadStatus.KeyPlayer,
      ePlayerSquadStatus.FirstTeam,
      ePlayerSquadStatus.Rotation,
      ePlayerSquadStatus.Backup
    };
    if (playerData.Age <= 22 && mode != PlayerSquadStatus.Mode.LoanBid)
    {
      availableSquadStatuses.Add(ePlayerSquadStatus.HotProspect);
      availableSquadStatuses.Add(ePlayerSquadStatus.Youngster);
    }
    if (mode == PlayerSquadStatus.Mode.OwnPlayer)
      availableSquadStatuses.Add(ePlayerSquadStatus.NotNeeded);
    return availableSquadStatuses;
  }

  public static List<ePlayerSquadStatus> GetContractOfferSquadStatuses(
    PlayerData playerData,
    PlayerSquadStatus.Mode mode)
  {
    List<ePlayerSquadStatus> availableSquadStatuses = PlayerSquadStatus.GetAvailableSquadStatuses(playerData, mode);
    availableSquadStatuses.Remove(ePlayerSquadStatus.NotNeeded);
    return availableSquadStatuses;
  }

  public static int Compare(ePlayerSquadStatus status1, ePlayerSquadStatus status2)
  {
    return PlayerSquadStatus.playerStatusValue[status1] - PlayerSquadStatus.playerStatusValue[status2];
  }

  public static ePlayerSquadStatus GetNextBestSquadStatus(ePlayerSquadStatus currentSquadStatus)
  {
    int num = PlayerSquadStatus.playerStatusValue[currentSquadStatus];
    List<ePlayerSquadStatus> list = PlayerSquadStatus.playerStatusValue.Keys.ToList<ePlayerSquadStatus>();
    for (int index = 0; index < list.Count; ++index)
    {
      if (PlayerSquadStatus.playerStatusValue[list[index]] == num + 1)
        return list[index];
    }
    return currentSquadStatus;
  }

  public static ePlayerSquadStatus GetNextWorstSquadStatus(ePlayerSquadStatus currentSquadStatus)
  {
    int num = PlayerSquadStatus.playerStatusValue[currentSquadStatus];
    List<ePlayerSquadStatus> list = PlayerSquadStatus.playerStatusValue.Keys.ToList<ePlayerSquadStatus>();
    for (int index = 0; index < list.Count; ++index)
    {
      if (PlayerSquadStatus.playerStatusValue[list[index]] == num - 1)
        return list[index];
    }
    return currentSquadStatus;
  }

  public enum Mode
  {
    OwnPlayer,
    TransferBid,
    LoanBid,
  }
}
