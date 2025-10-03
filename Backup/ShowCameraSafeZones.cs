// Decompiled with JetBrains decompiler
// Type: ShowCameraSafeZones
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using UnityEngine;

#nullable disable
public class ShowCameraSafeZones : MonoBehaviour
{
  private MatchCameraSetting currentCamSetting;
  private RectTransform[] safezoneImages = new RectTransform[4];

  private void Start()
  {
    this.currentCamSetting = GameObject.Find("MatchCameraPoints").GetComponent<MatchCameraSetting>();
    for (int index = 0; index < 4; ++index)
      this.safezoneImages[index] = this.transform.GetChild(index).GetComponent<RectTransform>();
  }

  private void Update()
  {
    Vector4 vector4_1 = new Vector4();
    Vector4 vector4_2;
    switch (SeController.instance.CalculatePlayDirection())
    {
      case SeController.PlayDirection.MOVING_LEFT_TO_RIGHT:
        vector4_2 = this.currentCamSetting.leftToRightViewportLimits;
        break;
      case SeController.PlayDirection.MOVING_RIGHT_TO_LEFT:
        vector4_2 = this.currentCamSetting.rightToLeftViewportLimits;
        break;
      default:
        vector4_2 = this.currentCamSetting.leftToRightViewportLimits;
        break;
    }
    this.safezoneImages[0].anchorMin = new Vector2(0.0f, 0.0f);
    this.safezoneImages[0].anchorMax = new Vector2(vector4_2.x, 1f);
    this.safezoneImages[0].offsetMin = Vector2.zero;
    this.safezoneImages[0].offsetMax = Vector2.zero;
    this.safezoneImages[1].anchorMin = new Vector2(1f - vector4_2.y, 0.0f);
    this.safezoneImages[1].anchorMax = new Vector2(1f, 1f);
    this.safezoneImages[1].offsetMin = Vector2.zero;
    this.safezoneImages[1].offsetMax = Vector2.zero;
    this.safezoneImages[2].anchorMin = new Vector2(vector4_2.x, 0.0f);
    this.safezoneImages[2].anchorMax = new Vector2(1f - vector4_2.y, vector4_2.w);
    this.safezoneImages[2].offsetMin = Vector2.zero;
    this.safezoneImages[2].offsetMax = Vector2.zero;
    this.safezoneImages[3].anchorMin = new Vector2(vector4_2.x, 1f - vector4_2.z);
    this.safezoneImages[3].anchorMax = new Vector2(1f - vector4_2.y, 1f);
    this.safezoneImages[3].offsetMin = Vector2.zero;
    this.safezoneImages[3].offsetMax = Vector2.zero;
  }
}
