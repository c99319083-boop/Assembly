// Decompiled with JetBrains decompiler
// Type: ManyMatchesDebugChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ManyMatchesDebugChecker : MonoBehaviour
{
  public bool ShouldPause;
  private static ManyMatchesDebugChecker instance;
  private bool cachedNames;
  private Dictionary<int, string> homeNamesCache;
  private Dictionary<int, string> awayNamesCache;
  public List<ManyMatchCheckState> statesToCheck;
  public Dictionary<ManyMatchCheckState, List<CheckStateInstance>> outputData;
  private cState prevState;
  public float timeToSetTo = -1f;
  private float timeOfLastState;

  private void CacheNames()
  {
  }

  public string GetName(TeamID team, int player) => $"PLAYER {team.ToString()}:{player.ToString()}";

  public static ManyMatchesDebugChecker Instance
  {
    get
    {
      if ((Object) ManyMatchesDebugChecker.instance == (Object) null)
        ManyMatchesDebugChecker.instance = Object.FindObjectOfType<ManyMatchesDebugChecker>(true);
      return ManyMatchesDebugChecker.instance;
    }
  }

  public void AddState(ManyMatchCheckState state)
  {
  }

  private void AddOutputData(string data, ManyMatchCheckState state, float time)
  {
  }

  public void PerformCheck(cState state)
  {
  }

  public void Rewind(float timeToSetTo)
  {
  }

  private void Update()
  {
  }
}
