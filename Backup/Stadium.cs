// Decompiled with JetBrains decompiler
// Type: Stadium
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public static class Stadium
{
  public const int MaxStandLevel = 8;
  public const int StadiumPieceAmount = 8;
  public const int MaxStadiumLevel = 64 /*0x40*/;
  public const int MaxStadiumCapacity = 128000;
  public const int StadiumUpgradeReductionDays = -7;
  public static StadiumPiece[] yourStadium;
  public static int yourGrassCut;
  public static bool yourStadiumGenerated;

  public static bool StadiumUpgradeFinished
  {
    get => Game.instance.g_StadiumPieceConstructionFinish <= Game.instance.CurrentDate;
  }

  public static void ProcessStadiumUpgrade()
  {
    Game instance = Game.instance;
    if (!instance.g_StadiumUpgradeInProgress || DateTime.Compare(instance.g_StadiumPieceConstructionFinish, instance.CurrentDate) > 0)
      return;
    Game.instance.CurrentManagedClub.SetUpgradedStadiumValues();
    MessageManager.StadiumExpansionCompletion();
    Stadium.UpdateFacilities3DStadiumModel();
  }

  public static void ReduceStadiumUpgradeTime(int value)
  {
    Game.instance.g_StadiumPieceConstructionFinish = Game.instance.g_StadiumPieceConstructionFinish.AddDays((double) value);
  }

  private static void UpdateFacilities3DStadiumModel()
  {
    if (!((UnityEngine.Object) UI.GetInstance().facilities3DPrefab != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.FindObjectOfType<StadiumScreen>(true)?.CheckStandsForUpdate();
    StadiumGenerator.Instance.RemoveUnderConstructionPiece();
    StadiumGenerator.Instance.shouldReGenerateStadium = true;
  }

  public static StadiumPiece[] SetupStadium(short clubID = -1, bool forceRegen = false)
  {
    bool flag = false;
    StadiumPiece[] pieces = new StadiumPiece[8];
    for (int piecePos = 0; piecePos < pieces.Length; ++piecePos)
      pieces[piecePos] = new StadiumPiece((StadiumGenerator.StadiumPos) piecePos);
    short num;
    if (clubID == (short) -1)
    {
      num = Game.instance.CurrentManagedClubId;
      flag = true;
    }
    else
      num = clubID;
    if (!forceRegen && Stadium.yourStadiumGenerated & flag)
      return Stadium.yourStadium;
    short clubWikiId = Club.GetClubWikiID(num);
    StadiumStaticData.Load();
    StadiumStaticData.StadiumBuilding stadiumBuilding = !StadiumStaticData.StadiumList.ContainsKey(clubWikiId) ? StadiumStaticData.GetFallbackStadium(num) : StadiumStaticData.StadiumList[clubWikiId];
    for (int index = 1; index < stadiumBuilding.stands.Length; index += 2)
    {
      if (stadiumBuilding.stands[index] == (byte) 1)
        stadiumBuilding.stands[index] = (byte) 2;
    }
    for (int index = 0; index < pieces.Length; ++index)
    {
      pieces[index].pieceLevel = (int) stadiumBuilding.stands[index];
      pieces[index].roofType = (int) stadiumBuilding.roof[index];
    }
    StadiumPiece[] endCaps = Stadium.CalculateEndCaps(pieces);
    if (flag | forceRegen)
    {
      Stadium.yourStadium = endCaps;
      Game.instance.CurrentFacilities.StadiumPieces = Stadium.yourStadium;
      Game.instance.g_StadiumUpgradeInProgress = false;
      Game.instance.CurrentFacilities.AddedStadiumSeats = 0;
      Game.instance.g_BuildingSeats = 0;
      Stadium.yourGrassCut = 0;
      PlayerPrefs.SetInt("GrassCutType" + Save.CurrentSlot.ToString(), 0);
      Stadium.yourStadiumGenerated = true;
    }
    return endCaps;
  }

  public static StadiumPiece[] CalculateEndCaps(StadiumPiece[] pieces)
  {
    for (int index = 0; index < pieces.Length; index += 2)
    {
      if (index == 0)
      {
        StadiumPiece piece1 = pieces[pieces.Length - 1];
        if (piece1.pieceLevel > 0 && !piece1.underConstruction)
          pieces[index].leftCap = false;
        StadiumPiece piece2 = pieces[index + 1];
        if (piece2.pieceLevel > 0 && !piece2.underConstruction)
          pieces[index].rightCap = false;
      }
      else if (index != pieces.Length - 1)
      {
        int num = 0;
        if (pieces[index].isCorner)
          num = 1;
        StadiumPiece piece3 = pieces[index - 1];
        if (piece3.pieceLevel > num && !piece3.underConstruction)
          pieces[index].leftCap = false;
        StadiumPiece piece4 = pieces[index + 1];
        if (piece4.pieceLevel > num && !piece4.underConstruction)
          pieces[index].rightCap = false;
      }
    }
    return pieces;
  }

  public static void UpgradePiece(StadiumPiece stadiumPiece, int level)
  {
    Stadium.yourStadium[(int) stadiumPiece.pieceLocation].underConstruction = true;
    Game.instance.g_PrevStandLevel = stadiumPiece.pieceLevel;
    Stadium.yourStadium[(int) stadiumPiece.pieceLocation].pieceLevel = level;
    if (Stadium.yourStadium[(int) stadiumPiece.pieceLocation].roofType == 0 && Stadium.ShouldPieceHaveRoof(Stadium.yourStadium))
      Stadium.yourStadium[(int) stadiumPiece.pieceLocation].roofType = 1;
    Stadium.yourStadium = Stadium.CalculateEndCaps(Stadium.yourStadium);
  }

  public static bool ShouldPieceHaveRoof(StadiumPiece[] pieces)
  {
    int num = 0;
    for (int index = 0; index < pieces.Length; index += 2)
    {
      if (pieces[index].roofType == 1)
        ++num;
    }
    return num >= 2;
  }
}
