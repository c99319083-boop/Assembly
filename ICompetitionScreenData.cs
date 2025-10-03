// Decompiled with JetBrains decompiler
// Type: ICompetitionScreenData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public interface ICompetitionScreenData
{
  Dictionary<int, StatContainer> GetPlayerStats();

  Dictionary<short, short> GetHonours();

  ChosenLeague GetChosenLeague();

  Dictionary<string, List<Turn>> GetSchedule();

  Competition GetCompetitionForStagesView();
}
