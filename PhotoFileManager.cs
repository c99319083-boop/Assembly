// Decompiled with JetBrains decompiler
// Type: PhotoFileManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class PhotoFileManager
{
  public List<string> PhotoURLDictionary { get; set; } = new List<string>();

  public int Find(string str)
  {
    int num = -1;
    for (int index = 0; index < this.PhotoURLDictionary.Count; ++index)
    {
      if (this.PhotoURLDictionary[index] == str)
      {
        num = index;
        break;
      }
    }
    return num;
  }

  public int Add(string str)
  {
    int count = this.Find(str);
    if (count == -1)
    {
      count = this.PhotoURLDictionary.Count;
      this.PhotoURLDictionary.Add(str);
    }
    return count;
  }

  public string Url(int Id) => this.PhotoURLDictionary[Id];
}
