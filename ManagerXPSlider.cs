// Decompiled with JetBrains decompiler
// Type: ManagerXPSlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ManagerXPSlider : MonoBehaviour
{
  private readonly Color32 maxLevelColour = new Color32(byte.MaxValue, (byte) 180, (byte) 0, byte.MaxValue);
  [Header("Animation & Lerp")]
  [SerializeField]
  private bool isLevelUpModal;
  [SerializeField]
  private bool progBarFilling;
  [Tooltip("Adjust this value to control the speed that the XP bar will fill")]
  [SerializeField]
  [Range(1f, 2f)]
  private float updateSpeed = 1.5f;
  [SerializeField]
  private AnimationCurve fillCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  private float t;
  [SerializeField]
  private Slider xpSlider;
  [SerializeField]
  private TextMeshProUGUI pointsText;
  private GameObject particleSparks;
  private float initialValue;
  [HideInInspector]
  public float currentXP;
  private float barXP;
  private float currentLevelMaxXP;
  private float currentLevelMinXP;
  private int currentLevel;

  private void Awake()
  {
    this.particleSparks = this.transform.Find("HandleSlideArea/Handle").gameObject;
    this.xpSlider.minValue = 0.0f;
    this.xpSlider.maxValue = 1f;
  }

  private void OnEnable()
  {
    if (!this.isLevelUpModal)
      this.StartFilling();
    UserManagerProfileController.OnManagerProfileUpdated += new System.Action(this.ManagerProfileUpdated);
  }

  private void OnDisable()
  {
    UserManagerProfileController.OnManagerProfileUpdated -= new System.Action(this.ManagerProfileUpdated);
  }

  private void Update()
  {
    if (!this.progBarFilling)
      return;
    if ((double) this.barXP < (double) this.currentXP)
    {
      this.t += Time.deltaTime / this.updateSpeed;
      this.barXP = Mathf.Lerp(this.initialValue, this.currentXP, this.fillCurve.Evaluate(this.t));
      this.xpSlider.value = Mathf.InverseLerp(this.currentLevelMinXP, this.currentLevelMaxXP, this.barXP);
      this.pointsText.SetText($"{Mathf.Clamp((float) (int) this.barXP, this.currentLevelMinXP, this.currentLevelMaxXP).ToString()} / {this.currentLevelMaxXP.ToString()}");
    }
    if ((double) this.barXP < (double) this.currentXP)
      return;
    this.particleSparks.GetComponent<Animation>().Play("ObjFadeAway");
    this.progBarFilling = false;
  }

  public void SetInstantValue(float initialValue)
  {
    this.initialValue = initialValue;
    this.currentLevelMaxXP = (float) UserManagerProfileController.GetLevel(this.currentLevel).NextLevelXPRequired;
    this.currentLevelMinXP = this.currentLevelMaxXP - 1000f;
    this.xpSlider.value = Mathf.InverseLerp(this.currentLevelMinXP, this.currentLevelMaxXP, initialValue);
    this.barXP = initialValue;
    this.pointsText.SetText($"{initialValue.ToString()} / {this.currentLevelMaxXP.ToString()}");
  }

  public void AddPostMatchXP(float xpAmountPostMatch)
  {
    this.t = 0.0f;
    this.barXP = 0.0f;
    this.currentXP = xpAmountPostMatch;
    this.StartFilling();
  }

  public void ResetAfterLevelUp(float currentXP, float maxLevelXP)
  {
    this.initialValue = 0.0f;
    this.barXP = 0.0f;
    this.currentXP = currentXP;
    this.currentLevelMaxXP = maxLevelXP;
    this.currentLevelMinXP = this.currentLevelMaxXP - 1000f;
  }

  public void Populate(int currentLevel)
  {
    this.currentLevel = currentLevel;
    if (currentLevel < 500)
      this.InitProgressBar(currentLevel);
    else
      this.SetProgressBarMaxLevel();
  }

  public void StartFilling()
  {
    this.ToggleParticleSparks(true);
    this.progBarFilling = true;
  }

  public void InstantUnfill()
  {
    this.t = 0.0f;
    this.xpSlider.value = 0.0f;
    this.progBarFilling = false;
    this.ToggleParticleSparks(false);
  }

  private void ToggleParticleSparks(bool active)
  {
    if (!((UnityEngine.Object) this.particleSparks != (UnityEngine.Object) null))
      return;
    this.particleSparks.SetActive(active);
  }

  public void SetProgressBarMaxLevel()
  {
    this.ToggleParticleSparks(false);
    this.pointsText.SetText(Translation.GetText("max"));
    this.transform.Find("CurrentLevel/LevelBackGround/LevelOuter").GetComponent<Image>().color = (Color) this.maxLevelColour;
    this.transform.Find("CurrentLevel/LevelBackGround/LevelOuter/NextLevel").GetComponent<TMP_Text>().SetText(Translation.GetText("max"));
    Transform transform = this.transform.Find("NextLevel/LevelBackGround/LevelOuter");
    transform.Find("NextLevel").gameObject.SetActive(false);
    transform.Find("Trophy").gameObject.SetActive(true);
    transform.GetComponent<Image>().color = (Color) this.maxLevelColour;
    this.xpSlider.value = 1f;
    this.progBarFilling = false;
  }

  private void ManagerProfileUpdated()
  {
    this.Populate(CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel);
    this.StartFilling();
  }

  private void InitProgressBar(int currentLevel)
  {
    this.barXP = 0.0f;
    this.currentLevelMaxXP = (float) UserManagerProfileController.GetLevel(currentLevel).NextLevelXPRequired;
    this.currentLevelMinXP = this.currentLevelMaxXP - 1000f;
    this.currentXP = (float) UserManagerProfileController.GetUserManagerProfileCurrent().ManagerXP;
    this.xpSlider.value = Mathf.InverseLerp(this.currentLevelMinXP, this.currentLevelMaxXP, this.initialValue);
    this.transform.Find("CurrentLevel/LevelBackGround/LevelOuter/NextLevel").GetComponent<TMP_Text>().SetText("{0}", (float) currentLevel);
    int num = currentLevel + 1;
    if (num <= 500)
      this.transform.Find("NextLevel/LevelBackGround/LevelOuter/NextLevel").GetComponent<TMP_Text>().SetText("{0}", (float) num);
    else
      this.SetProgressBarMaxLevel();
  }
}
