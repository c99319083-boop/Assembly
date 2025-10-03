// Decompiled with JetBrains decompiler
// Type: ManyMatchesUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ManyMatchesUI : MonoBehaviour
{
  public static ManyMatchesUI Instance;
  private int MaxInstances = 6;
  private int currentBatchIndex;
  public List<Process> activeProcesses;
  public TMP_Dropdown playerContinent;
  public TMP_Dropdown oppContinent;
  public TMP_Dropdown playerCountry;
  public TMP_Dropdown oppCountry;
  public TMP_Dropdown playerTeam;
  public TMP_Dropdown oppTeam;
  public TMP_Dropdown playerLeague;
  public TMP_Dropdown oppLeague;
  public TMP_Dropdown playerFormation;
  public TMP_Dropdown oppFormation;
  public List<string> countryDataPlayer;
  public List<string> countryDataOpp;
  public Button StartMatches;
  public Button HideUI;
  public Button ShowHighlights;
  public Button OpenFile;
  public Button SaveFile;
  public Button RunBatch;
  public Button GenerateFormationData;
  public Button HideMatchOverview;
  private HashSet<short> validCountryIDs = new HashSet<short>();
  public List<string> playerLeagueIds = new List<string>();
  public List<string> oppLeagueIds = new List<string>();
  public GameObject bg;

  public int GetNumMatchesToRun() => 2;
}
