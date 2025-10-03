// Decompiled with JetBrains decompiler
// Type: MatchCosmeticContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

#nullable disable
public class MatchCosmeticContainer
{
  private Dictionary<TeamID, Texture2D> badgeTextures = new Dictionary<TeamID, Texture2D>();

  public async Task SetClubBadgeTexture(short id, TeamID teamID)
  {
    if (this.badgeTextures.ContainsKey(teamID))
      return;
    Texture2D texture2D = await ImageController.GetInstance().LoadClubBadgeTexture(id);
    if ((Object) texture2D == (Object) null)
      texture2D = this.CreateDefaultBadgeTexture();
    this.badgeTextures.Add(teamID, texture2D);
  }

  public async Task SetInternationalBadgeTexture(int id, TeamID teamId)
  {
    if (this.badgeTextures.ContainsKey(teamId))
      return;
    Texture2D texture2D = await ImageController.GetInstance().LoadInternationalBadgeTexture(id);
    if ((Object) texture2D == (Object) null)
      texture2D = this.CreateDefaultBadgeTexture();
    this.badgeTextures.Add(teamId, texture2D);
  }

  public void SetCreateAClubBadgeTexture(TeamID teamId)
  {
    if (this.badgeTextures.ContainsKey(teamId))
      return;
    Texture2D createClubTexture = ImageController.GetInstance().GetCreateClubTexture(SeController.instance.defaultBadge);
    this.badgeTextures.Add(teamId, createClubTexture);
  }

  public Texture2D GetBadgeTexture(TeamID teamId) => this.badgeTextures[teamId];

  private Texture2D CreateDefaultBadgeTexture()
  {
    Texture2D defaultBadge = ImageController.GetInstance().DefaultBadge;
    Texture2D defaultBadgeTexture = new Texture2D(defaultBadge.width, defaultBadge.height, defaultBadge.format, true);
    defaultBadgeTexture.SetPixels(defaultBadge.GetPixels());
    defaultBadgeTexture.Apply();
    return defaultBadgeTexture;
  }
}
