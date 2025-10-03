// Decompiled with JetBrains decompiler
// Type: PlayerConcernsDebugger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class PlayerConcernsDebugger : MonoBehaviour
{
  public PlayerConcernsDebugConfig LogConcernsBasic = new PlayerConcernsDebugConfig();
  public PlayerConcernsDebugConfig LogLeagueConcerns = new PlayerConcernsDebugConfig();
  public PlayerConcernsDebugConfig LogAllClubConcerns = new PlayerConcernsDebugConfig();
  private static PlayerConcernsDebugger instance;

  public static PlayerConcernsDebugger Instance
  {
    get
    {
      if ((Object) PlayerConcernsDebugger.instance == (Object) null)
        PlayerConcernsDebugger.Create();
      return PlayerConcernsDebugger.instance;
    }
    private set => PlayerConcernsDebugger.instance = value;
  }

  public static void CreateIfMissing()
  {
    if (!((Object) PlayerConcernsDebugger.Instance == (Object) null))
      return;
    PlayerConcernsDebugger.Create();
  }

  private static void Create()
  {
    GameObject target = new GameObject();
    target.name = nameof (PlayerConcernsDebugger);
    target.AddComponent<PlayerConcernsDebugger>();
    Object.DontDestroyOnLoad((Object) target);
    PlayerConcernsDebugger.Instance = target.GetComponent<PlayerConcernsDebugger>();
  }

  public static void Log(IPlayerConcernDebug type, string msg)
  {
  }

  public bool IsLoggable(IPlayerConcernDebug type, short clubID) => false;

  public bool IsLoggable(IPlayerConcernDebug type, PlayerData playerData) => false;

  public bool IsLoggable(IPlayerConcernDebug type) => false;

  private bool IsLoggable(PlayerConcernsDebugConfig config, IPlayerConcernDebug type) => false;
}
