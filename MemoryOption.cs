// Decompiled with JetBrains decompiler
// Type: MemoryOption
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class MemoryOption
{
  public bool enabled;
  public MemoryOption.Type type;

  public static bool GetDefault(MemoryOption.Type type)
  {
    switch (type)
    {
      case MemoryOption.Type.CUTSCENE_CLEANUP:
      case MemoryOption.Type.MODULAR_CUTSCENES:
      case MemoryOption.Type.MODULAR_PLAYERS:
      case MemoryOption.Type.LOWEST_GRAPHICS_QUALITY:
        return true;
      default:
        return false;
    }
  }

  public static string GetTypeName(MemoryOption.Type type)
  {
    switch (type)
    {
      case MemoryOption.Type.SIMPLE_PLAYER_VISUALS:
        return "Simple Player Visuals";
      case MemoryOption.Type.DISABLE_KIT_TEXT:
        return "Disable Kit Text";
      case MemoryOption.Type.DISABLE_STATS:
        return "Disable Stats Recording";
      case MemoryOption.Type.DISABLE_AM:
        return "Disable Assistant Manager";
      case MemoryOption.Type.DISABLE_SUB_BENCHES:
        return "Disable Sub Benches";
      case MemoryOption.Type.CUTSCENE_CLEANUP:
        return "Cutscenes Self Destruct";
      case MemoryOption.Type.MODULAR_CUTSCENES:
        return "Modular Cutscenes";
      case MemoryOption.Type.MODULAR_PLAYERS:
        return "Modular Players";
      case MemoryOption.Type.POST_MATCH_ASSET_CLEANUP:
        return "Post Match Deletion";
      case MemoryOption.Type.LOWEST_GRAPHICS_QUALITY:
        return "Lowest Graphics Quality";
      default:
        return Enum.GetName(typeof (MemoryOption.Type), (object) type);
    }
  }

  public enum Type
  {
    SIMPLE_PLAYER_VISUALS,
    DISABLE_KIT_TEXT,
    DISABLE_STATS,
    DISABLE_AM,
    DISABLE_SUB_BENCHES,
    CUTSCENE_CLEANUP,
    MODULAR_CUTSCENES,
    MODULAR_PLAYERS,
    POST_MATCH_ASSET_CLEANUP,
    LOWEST_GRAPHICS_QUALITY,
  }
}
