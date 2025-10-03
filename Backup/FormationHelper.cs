// Decompiled with JetBrains decompiler
// Type: FormationHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class FormationHelper
{
  public int FormationId { get; private set; }

  public int[] LineupPositions { get; private set; } = new int[11];

  public List<int> UniquePositions { get; private set; } = new List<int>();

  public Dictionary<int, int> UniquePositionCount { get; private set; } = new Dictionary<int, int>();

  public PlayerPosition AllPositionsMask { get; private set; }

  public FormationHelper(int formationId) => this.FormationId = formationId;

  public void FillFormationPositions(byte formationId)
  {
    ME.Data.FormationPosData[] posData = FormationData.Formations[(int) formationId].PosData;
    FormationPositionGrid formationPositionGrid = FormationData.GetFormationPositionGrid(formationId);
    for (int lineupIndex = 0; lineupIndex < posData.Length; ++lineupIndex)
    {
      int[] pos = posData[lineupIndex].pos;
      int position = formationPositionGrid.posGrid[pos[1], pos[0]];
      this.SetLineupPosition(lineupIndex, position);
    }
  }

  public void SetLineupPosition(int lineupIndex, int position)
  {
    this.LineupPositions[lineupIndex] = position;
    if (this.UniquePositionCount.ContainsKey(position))
    {
      this.UniquePositionCount[position]++;
    }
    else
    {
      this.UniquePositionCount.Add(position, 1);
      this.UniquePositions.Add(position);
      this.AllPositionsMask |= (PlayerPosition) position;
    }
  }
}
