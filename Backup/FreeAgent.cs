// Decompiled with JetBrains decompiler
// Type: FreeAgent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class FreeAgent
{
  public int PlayerId { get; set; }

  public int Rating { get; set; }

  public CountryAssociationID AssocId { get; set; }

  public DateTime DateAdded { get; set; }

  public FreeAgent()
  {
  }

  public FreeAgent(PlayerData player)
  {
    this.PlayerId = player.Id;
    this.DateAdded = Game.instance.CurrentDate;
    this.Rating = (int) this.playerData.RatingQuick;
    this.AssocId = this.playerData.CountryDataId;
  }

  private PlayerData player { get; set; }

  public PlayerData playerData
  {
    get
    {
      if (this.player == null)
        this.player = Game.playerData(this.PlayerId);
      return this.player;
    }
  }
}
