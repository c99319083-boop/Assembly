// Decompiled with JetBrains decompiler
// Type: MemoryOptions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class MemoryOptions : MonoBehaviour
{
  public GameObject templateRow;
  public static List<MemoryOption> memoryOptions = new List<MemoryOption>();

  public static bool GetMemoryOptionEnabled(MemoryOption.Type type)
  {
    for (int index = 0; index < MemoryOptions.memoryOptions.Count; ++index)
    {
      if (MemoryOptions.memoryOptions[index].type == type)
        return MemoryOptions.memoryOptions[index].enabled;
    }
    return MemoryOption.GetDefault(type);
  }

  private void Start()
  {
    this.CreateMemoryOptionRow(MemoryOption.Type.SIMPLE_PLAYER_VISUALS);
    this.CreateMemoryOptionRow(MemoryOption.Type.DISABLE_KIT_TEXT);
    this.CreateMemoryOptionRow(MemoryOption.Type.DISABLE_AM);
    this.CreateMemoryOptionRow(MemoryOption.Type.DISABLE_STATS);
    this.CreateMemoryOptionRow(MemoryOption.Type.LOWEST_GRAPHICS_QUALITY, true);
    this.templateRow.SetActive(false);
  }

  private void CreateMemoryOptionRow(MemoryOption.Type type, bool defaultValue = false)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.templateRow, this.templateRow.transform.parent, false);
    gameObject.transform.Find("Label").GetComponent<Text>().text = MemoryOption.GetTypeName(type);
    MemoryOption memoryOption = new MemoryOption();
    memoryOption.enabled = defaultValue;
    memoryOption.type = type;
    MemoryOptions.memoryOptions.Add(memoryOption);
    gameObject.GetComponent<Toggle>().isOn = defaultValue;
    gameObject.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (value => memoryOption.enabled = value));
  }
}
