// Decompiled with JetBrains decompiler
// Type: ClubSacking
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ClubSacking
{
  public static bool DisableUserSacking { get; set; }

  public static bool ProcessManagerSacking()
  {
    return !App.instance.DEBUG_TOOLS_PROCESSING && !App.instance.IsCreateClubSave && !ClubSacking.DisableUserSacking && Game.CurrentUserClubData.NumberOfLeagueGamesPlayed > (short) 10 && Game.instance.ManagedClubProfile.BoardConfidence <= 20 && (Game.instance.ManagedClubProfile.BoardConfidence <= 10 || new Random().Next(0, 2) != 0);
  }
}
