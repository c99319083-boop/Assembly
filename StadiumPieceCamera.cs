// Decompiled with JetBrains decompiler
// Type: StadiumPieceCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class StadiumPieceCamera : MonoBehaviour
{
  [SerializeField]
  private StadiumGenerator.StadiumPos stadiumPos;
  private Transform piece;

  private void OnEnable()
  {
    StadiumScreen.OnChangeStadiumCamera += new Action<StadiumGenerator.StadiumPos>(this.ChangeStadiumCamera);
    StadiumScreen.OnResetStadiumCamera += new System.Action(this.ResetStadiumCamera);
    this.piece = this.transform.Find("Piece");
    this.piece.gameObject.SetActive(false);
  }

  private void OnDisable()
  {
    StadiumScreen.OnChangeStadiumCamera -= new Action<StadiumGenerator.StadiumPos>(this.ChangeStadiumCamera);
    StadiumScreen.OnResetStadiumCamera -= new System.Action(this.ResetStadiumCamera);
  }

  private void ChangeStadiumCamera(StadiumGenerator.StadiumPos stadiumPos)
  {
    if (stadiumPos == this.stadiumPos)
      this.piece.gameObject.SetActive(true);
    else
      this.piece.gameObject.SetActive(false);
  }

  private void ResetStadiumCamera() => this.piece.gameObject.SetActive(false);
}
