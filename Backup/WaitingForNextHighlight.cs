// Decompiled with JetBrains decompiler
// Type: WaitingForNextHighlight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using TMPro;
using UnityEngine;

#nullable disable
public class WaitingForNextHighlight : MonoBehaviour
{
  private static WaitingForNextHighlight instance;
  private const string WaitingForHighlightKey = "menu-waitingForHighlight";
  private CanvasGroup cg;
  [SerializeField]
  private float rotationSpeed = -150f;
  [SerializeField]
  private GameObject rotatingIcon;

  public static WaitingForNextHighlight Instance
  {
    get
    {
      if ((Object) WaitingForNextHighlight.instance == (Object) null)
        WaitingForNextHighlight.instance = Object.FindObjectOfType<WaitingForNextHighlight>(true);
      return WaitingForNextHighlight.instance;
    }
  }

  private void Init() => this.cg = this.GetComponent<CanvasGroup>();

  private void Awake() => this.Init();

  private void Start()
  {
    this.GetComponentInChildren<TextMeshProUGUI>().text = MatchdayData.instance.GetTranslation.Execute("menu-waitingForHighlight");
  }

  private void Update()
  {
    if ((Object) SeController.instance != (Object) null)
    {
      if (SeController.highlightMode == 5 && !SeController.instance.AllowQuickMatchHighlights)
      {
        this.Close();
        return;
      }
      if ((double) SeController.instance.TimeScale <= 1.1000000238418579)
      {
        this.Close();
        return;
      }
      if ((Object) TacticsScreen.Instance != (Object) null && (Object) TacticsScreen.Instance.gameObject != (Object) null && TacticsScreen.Instance.gameObject.activeInHierarchy)
      {
        this.Close();
        return;
      }
      if ((Object) TacticsScreen.Instance == (Object) null)
      {
        if ((Object) OverviewParent.Instance != (Object) null)
        {
          if (OverviewParent.Instance.isOpen() && !SeController.instance.IsMatchPaused)
            this.Open();
          else
            this.Close();
        }
      }
      else if ((Object) OverviewParent.Instance != (Object) null && (Object) TacticsScreen.Instance != (Object) null)
      {
        if (OverviewParent.Instance.isOpen() && !SeController.instance.IsMatchPaused)
          this.Open();
        else
          this.Close();
      }
    }
    this.rotatingIcon.transform.Rotate(0.0f, 0.0f, this.rotationSpeed * Time.deltaTime);
  }

  public void Open() => this.cg.alpha = 1f;

  public void Close() => this.cg.alpha = 0.0f;
}
