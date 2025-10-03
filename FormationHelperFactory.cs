// Decompiled with JetBrains decompiler
// Type: FormationHelperFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class FormationHelperFactory
{
  private static Dictionary<int, FormationHelper> formationHelpersDict = new Dictionary<int, FormationHelper>();

  public static FormationHelper GetFormationHelper(byte formationId)
  {
    if (FormationHelperFactory.formationHelpersDict.ContainsKey((int) formationId))
      return FormationHelperFactory.formationHelpersDict[(int) formationId];
    FormationHelper formationHelper = new FormationHelper((int) formationId);
    formationHelper.FillFormationPositions(formationId);
    FormationHelperFactory.formationHelpersDict[(int) formationId] = formationHelper;
    return formationHelper;
  }

  public static void UpdateFormationHelperCustom(byte formationID)
  {
    if (!FormationHelperFactory.formationHelpersDict.ContainsKey((int) formationID))
      return;
    FormationHelper formationHelper = new FormationHelper((int) formationID);
    formationHelper.FillFormationPositions(formationID);
    FormationHelperFactory.formationHelpersDict[(int) formationID] = formationHelper;
  }
}
