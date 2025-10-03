// Decompiled with JetBrains decompiler
// Type: Formation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class Formation
{
  private string name = "";
  public int posDataIdx;

  public int Id { get; set; }

  public string Name
  {
    get
    {
      if (this.Id >= 29)
        return !UI.GetInstance().instantMatchMode && Game.instance.ManagedClubProfile.CustomFormations.ContainsKey(this.Id) ? Game.instance.ManagedClubProfile.CustomFormations[this.Id].Name : Translation.GetText("empty");
      string[][] strArray = new string[4][]
      {
        new string[2]{ "Wingers", "inst-wingers" },
        new string[2]{ "Diamond", "inst-diamond" },
        new string[2]{ "Defensive", "inst-defensive" },
        new string[2]{ "Sweeper", "inst-sweeper" }
      };
      string originalString = this.name;
      for (int index = 0; index < strArray.Length; ++index)
      {
        string str = strArray[index][0];
        string text = Translation.GetText(strArray[index][1] ?? "");
        originalString = Translation.TemplateReplace(originalString, new Dictionary<string, string>()
        {
          {
            str,
            text
          }
        });
      }
      return originalString;
    }
    set => this.name = value;
  }

  public FormationSquadPositions SquadPositions { get; set; } = new FormationSquadPositions();

  public ME.Data.FormationPosData[] PosData { get; set; } = new ME.Data.FormationPosData[0];

  public void SetFormationPositions(FormationPositionDataRec positionDataRec)
  {
    if (this.PosData.Length == 0)
      this.PosData = new ME.Data.FormationPosData[11];
    this.PosData[this.posDataIdx++] = new ME.Data.FormationPosData(positionDataRec.XCoord, positionDataRec.YCoord);
  }

  public void SetRequiredSquadPositions(
    FormationSquadPositionDataRec formationSquadPositionDataRec)
  {
    this.SquadPositions.SetRequiredSquadPositions(formationSquadPositionDataRec);
  }
}
