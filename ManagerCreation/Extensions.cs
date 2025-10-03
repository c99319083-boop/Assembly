// Decompiled with JetBrains decompiler
// Type: ManagerCreation.Extensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace ManagerCreation;

public static class Extensions
{
  public static bool CanEditColour(this CustomisationType type)
  {
    return type == CustomisationType.Skin || type == CustomisationType.Hair || type == CustomisationType.FacialHair;
  }

  public static bool CanEditItem(this CustomisationType type)
  {
    return type == CustomisationType.Hair || type == CustomisationType.FacialHair || type == CustomisationType.Accessory || type == CustomisationType.Torso || type == CustomisationType.Legs || type == CustomisationType.Shoes;
  }
}
