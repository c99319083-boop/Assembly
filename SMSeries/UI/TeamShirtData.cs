// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamShirtData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public struct TeamShirtData(Color primaryColour, Color secondaryColor, ClubKitStyle kitStyle)
{
  public Color PrimaryColour { get; private set; } = primaryColour;

  public Color SecondaryColour { get; private set; } = secondaryColor;

  public ClubKitStyle KitStyle { get; private set; } = kitStyle;
}
