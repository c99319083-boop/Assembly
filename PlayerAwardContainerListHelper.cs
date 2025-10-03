// Decompiled with JetBrains decompiler
// Type: PlayerAwardContainerListHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class PlayerAwardContainerListHelper
{
  public static PlayerAwardContainer FindType(List<PlayerAwardContainer> list, AwardType type)
  {
    return list.FirstOrDefault<PlayerAwardContainer>((Func<PlayerAwardContainer, bool>) (item => item.awardType == type));
  }

  public static void RemoveUnannouncedAwards(List<PlayerAwardContainer> list)
  {
    for (int index = list.Count - 1; index >= 0; --index)
    {
      if (list[index].awardType == AwardType.WorldPlayerYearRunnerUp || list[index].awardType == AwardType.WorldGKYearRunnerUp)
      {
        list.RemoveAt(index);
        break;
      }
      if ((list[index].awardType == AwardType.WorldPlayerYear || list[index].awardType == AwardType.WorldGKYear) && Game.instance.sqLiteService.playerAwardTbl.GetSeasonAward(AwardType.WorldPlayerYearRunnerUp, list[index].seasonID).Count() > 0)
        list.RemoveAt(index);
    }
  }
}
