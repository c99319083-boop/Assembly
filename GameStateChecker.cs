// Decompiled with JetBrains decompiler
// Type: GameStateChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class GameStateChecker : MonoBehaviour
{
  private static GameState _currentGameState;

  public static GameState CurrentGameState => GameStateChecker._currentGameState;

  public static void SetGameStateNoGame() => GameStateChecker._currentGameState = GameState.NoGame;

  public static void SetGameStateInGame() => GameStateChecker._currentGameState = GameState.InGame;

  public static void SetGameStateOutGame()
  {
    GameStateChecker._currentGameState = GameState.OutGame;
  }
}
