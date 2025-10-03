// Decompiled with JetBrains decompiler
// Type: ValueModifierController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using UnityEngine;

#nullable disable
public static class ValueModifierController
{
  private static ValueModifierList ModifierList = new ValueModifierList();

  public static void PopulateStaticValueModifiers()
  {
    ValueModifierController.ModifierList = JsonConvert.DeserializeObject<ValueModifierList>(((TextAsset) Resources.Load("ValueModifiersJson", typeof (TextAsset))).text, new JsonSerializerSettings()
    {
      TypeNameHandling = TypeNameHandling.Objects
    });
  }

  public static double ApplyModifier(ModifierType type, double value)
  {
    ValueModifier valueModifier = ValueModifierController.ModifierList.ValueModifiers[(int) type];
    return value * (double) valueModifier.ModAmount;
  }
}
