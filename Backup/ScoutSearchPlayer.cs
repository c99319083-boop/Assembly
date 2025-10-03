// Decompiled with JetBrains decompiler
// Type: ScoutSearchPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[Serializable]
public class ScoutSearchPlayer
{
  public int playerid;
  public int recommendation;
  public bool recommendationAttributes;
  public int prediction;
  public int currentAbilityCoachReport;
  public int predictedAbilityCoachReport;
  public int rating;
  public bool deleted;
  public PredictedPotential predictedPotential = new PredictedPotential();
  public int lowerRating;
  public int higherRating;
}
