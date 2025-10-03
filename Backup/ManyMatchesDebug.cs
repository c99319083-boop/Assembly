// Decompiled with JetBrains decompiler
// Type: ManyMatchesDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ManyMatchesDebug : MonoBehaviour
{
  public static ManyMatchesDebug Instance;
  public static string disp1text;
  public Text disp1;
  public int gotRight;
  public int gotWrong;

  private void Awake() => ManyMatchesDebug.Instance = this;

  private void Update() => this.disp1.text = ManyMatchesDebug.disp1text;
}
