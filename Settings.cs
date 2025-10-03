// Decompiled with JetBrains decompiler
// Type: Settings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class Settings : MonoBehaviour
{
  private void OnEnable() => this.GetComponent<Animation>().Play();

  public static void ToggleShadows(Transform shadowsBtn)
  {
    if (PlayerPrefs.GetInt("ShadowsEnabled") == 0)
    {
      shadowsBtn.Find("Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("on").ToUpper();
      shadowsBtn.GetComponent<Image>().color = Helpers.HexToColour("009D05FF");
      PlayerPrefs.SetInt("ShadowsEnabled", 1);
      QualitySettings.shadows = ShadowQuality.HardOnly;
    }
    else
    {
      shadowsBtn.Find("Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("off").ToUpper();
      shadowsBtn.GetComponent<Image>().color = Helpers.HexToColour("8B0000FF");
      QualitySettings.shadows = ShadowQuality.Disable;
      PlayerPrefs.SetInt("ShadowsEnabled", 0);
    }
  }

  public static void ToggleForceResults()
  {
    switch (Game.debugForceResults)
    {
      case Game.DebugForceResults.OFF:
        Game.debugForceResults = Game.DebugForceResults.WIN;
        break;
      case Game.DebugForceResults.WIN:
        Game.debugForceResults = Game.DebugForceResults.LOSE;
        break;
      case Game.DebugForceResults.LOSE:
        Game.debugForceResults = Game.DebugForceResults.DRAW;
        break;
      case Game.DebugForceResults.DRAW:
        Game.debugForceResults = Game.DebugForceResults.OFF;
        break;
    }
  }

  public static void ToggleMatchdayType()
  {
    if (Game.instance.CurrentManagedClub.MatchdayType == MatchdayType.EngineQuick)
      Game.instance.CurrentManagedClub.MatchdayType = MatchdayType.Full3D;
    else
      Game.instance.CurrentManagedClub.MatchdayType = MatchdayType.EngineQuick;
  }

  public static void ToggleFast2DPitchEngine(TextMeshProUGUI buttonText)
  {
    App.debugFast2DPitchEngine = !App.debugFast2DPitchEngine;
    buttonText.text = App.debugFast2DPitchEngine ? "ON" : "OFF";
  }
}
