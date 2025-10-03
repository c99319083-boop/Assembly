// Decompiled with JetBrains decompiler
// Type: NxGnBestU19
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Linq;

#nullable disable
public class NxGnBestU19
{
  internal static void Calculate()
  {
    DateTime earliestBirthday = new DateTime(Game.instance.CurrentDate.Year - 19, 1, 1);
    foreach (int playerId in Game.instance.g_PlayerData.Values.Where<PlayerData>((Func<PlayerData, bool>) (x => x.DateOfBirth >= earliestBirthday)).OrderByDescending<PlayerData, byte>((Func<PlayerData, byte>) (x => x.GetRating())).Take<PlayerData>(50).Select<PlayerData, int>((Func<PlayerData, int>) (x => x.Id)).ToList<int>())
      Game.playerData(playerId).AddAward(AwardType.NxGnU19);
    MessageManager.NxGnBestU19();
  }
}
