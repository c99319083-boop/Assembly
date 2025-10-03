// Decompiled with JetBrains decompiler
// Type: ScrollViewFeather
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class ScrollViewFeather : MonoBehaviour
{
  [SerializeField]
  [Range(0.0f, 1f)]
  private float threshold = 0.05f;
  [SerializeField]
  private Image feather;
  [SerializeField]
  private ScrollRect scrollRect;

  private void OnEnable()
  {
    this.scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnScrollValueChanged));
  }

  private void OnDisable()
  {
    this.scrollRect.onValueChanged.RemoveListener(new UnityAction<Vector2>(this.OnScrollValueChanged));
  }

  private void OnScrollValueChanged(Vector2 value)
  {
    this.feather.enabled = (double) value.y > (double) this.threshold;
  }
}
