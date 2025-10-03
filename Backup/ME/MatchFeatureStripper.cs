// Decompiled with JetBrains decompiler
// Type: ME.MatchFeatureStripper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace ME;

public static class MatchFeatureStripper
{
  public static bool StartedMatchInLow;

  public static bool StripCutscenes()
  {
    return DontDestroySingleton<SceneController>.Instance.CurrentQualityLevel == SceneController.QualityLevel.LOW || MatchFeatureStripper.StartedMatchInLow;
  }

  public static bool StripHighDefFaces() => false;

  public static bool StripIRLKits() => false;

  public static bool UseHighResCrowds()
  {
    return DontDestroySingleton<SceneController>.Instance.CurrentQualityLevel != SceneController.QualityLevel.LOW;
  }

  public static bool ShouldUseSlowQuickMatch()
  {
    return DontDestroySingleton<SceneController>.Instance.CurrentQualityLevel == SceneController.QualityLevel.LOW;
  }
}
