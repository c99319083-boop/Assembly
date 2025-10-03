// Decompiled with JetBrains decompiler
// Type: UIExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public static class UIExtensions
{
  private const float LuminanceThreshold = 0.74f;

  public static bool TryFind(this Transform transform, string path, out Transform transformFound)
  {
    transformFound = transform.Find(path);
    return (Object) transformFound != (Object) null;
  }

  public static void SetCanvasReferenceSize(this CanvasScaler canvasScaler)
  {
    canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
    canvasScaler.referenceResolution = new Vector2(3072f, 1620f);
  }

  public static void ShuffleChildIndex(this Transform transform)
  {
    int index = Game.Rand.Next(0, transform.parent.childCount - 1);
    transform.SetSiblingIndex(index);
  }

  public static void DisableAllChildren(this Transform transform)
  {
    foreach (Component component in transform)
      component.gameObject.SetActive(false);
  }

  public static void DestroyAllChildren(this Transform transform)
  {
    for (int index = transform.childCount - 1; index >= 0; --index)
      Object.Destroy((Object) transform.GetChild(index).gameObject);
  }

  public static void DestroyAllChildren(this Transform transform, params Object[] objsToSkip)
  {
    for (int index = transform.childCount - 1; index >= 0; --index)
    {
      bool flag = false;
      Transform child = transform.GetChild(index);
      foreach (Object @object in objsToSkip)
      {
        if ((Object) child == @object)
        {
          flag = true;
          break;
        }
      }
      if (!flag)
      {
        child.parent = (Transform) null;
        Object.Destroy((Object) child.gameObject);
      }
    }
  }

  public static bool IsLight(this Color color) => (double) color.Luminance() > 0.74000000953674316;

  public static float Luminance(this Color color)
  {
    return (float) (0.2125999927520752 * (double) color.r + 0.71520000696182251 * (double) color.g + 0.0722000002861023 * (double) color.b);
  }

  public static string ToHex(this Color color)
  {
    int num = Mathf.FloorToInt(color.r * (float) byte.MaxValue);
    string str1 = num.ToString("X2");
    num = Mathf.FloorToInt(color.g * (float) byte.MaxValue);
    string str2 = num.ToString("X2");
    num = Mathf.FloorToInt(color.b * (float) byte.MaxValue);
    string str3 = num.ToString("X2");
    return str1 + str2 + str3;
  }

  public static void CenterObject(this RectTransform rectTransform)
  {
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform.parent.GetComponent<RectTransform>(), new Vector2((float) (Screen.width / 2), (float) (Screen.height / 2)), (Camera) null, out localPoint);
    rectTransform.localPosition = (Vector3) localPoint;
  }

  public static string GetAnalyticValue(this eTransferSearchStatus transferStatus)
  {
    string analyticValue;
    switch (transferStatus)
    {
      case eTransferSearchStatus.Any:
        analyticValue = "Any";
        break;
      case eTransferSearchStatus.NotListed:
        analyticValue = "NotListed";
        break;
      case eTransferSearchStatus.Listed:
        analyticValue = "TransferListed";
        break;
      case eTransferSearchStatus.LoanListed:
        analyticValue = "LoanListed";
        break;
      case eTransferSearchStatus.FreeAgent:
        analyticValue = "FreeAgent";
        break;
      default:
        analyticValue = "None";
        break;
    }
    return analyticValue;
  }

  public static Sprite GetImage(this PlayerRatingState playerRatingState)
  {
    return global::UI.GetInstance().GetDevelopmentSprite(playerRatingState);
  }

  public static async void Assign(this Image image, Task<Sprite> spriteTask)
  {
    image.enabled = false;
    Sprite sprite = await spriteTask;
    if (!((Object) image != (Object) null))
      return;
    image.sprite = sprite;
    image.enabled = true;
  }

  public static string GetTranslation(this ManagerBadge managerBadge)
  {
    string text;
    switch (managerBadge)
    {
      case ManagerBadge.None:
      case ManagerBadge.Amateur:
        text = Translation.GetText("manager-badge-amateur");
        break;
      case ManagerBadge.Professional:
        text = Translation.GetText("manager-badge-professional");
        break;
      case ManagerBadge.Elite:
        text = Translation.GetText("manager-badge-elite");
        break;
      case ManagerBadge.WorldClass:
        text = Translation.GetText("manager-badge-worldclass");
        break;
      case ManagerBadge.Legend:
        text = Translation.GetText("manager-badge-legend");
        break;
      default:
        text = Translation.GetText("None");
        break;
    }
    return text;
  }

  public static Sprite GetSprite(this ManagerBadge badge)
  {
    string path;
    switch (badge)
    {
      case ManagerBadge.None:
      case ManagerBadge.Amateur:
        path = "ManagerLevelBadges/level-1";
        break;
      case ManagerBadge.Professional:
        path = "ManagerLevelBadges/level-2";
        break;
      case ManagerBadge.Elite:
        path = "ManagerLevelBadges/level-3";
        break;
      case ManagerBadge.WorldClass:
        path = "ManagerLevelBadges/level-4";
        break;
      case ManagerBadge.Legend:
        path = "ManagerLevelBadges/level-5";
        break;
      default:
        path = "";
        break;
    }
    return UnityEngine.Resources.Load<Sprite>(path);
  }

  public static void SetAllToggles(this ToggleGroup toggleGroup, bool enable, bool sendCallback = true)
  {
    foreach (ToggleExtended componentsInChild in toggleGroup.GetComponentsInChildren<ToggleExtended>())
    {
      if (sendCallback)
        componentsInChild.isOn = enable;
      else
        componentsInChild.SetIsOnWithoutNotify(enable);
    }
  }
}
