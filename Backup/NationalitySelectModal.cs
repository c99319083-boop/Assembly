// Decompiled with JetBrains decompiler
// Type: NationalitySelectModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class NationalitySelectModal : MonoBehaviour
{
  public Action<CountryAssociationID> OnNationalitySelected;
  private Transform helperRow;
  private CountryAssociationID selectedNationalityID;

  public void NationalitySelected(CountryAssociationID id)
  {
    Action<CountryAssociationID> nationalitySelected = this.OnNationalitySelected;
    if (nationalitySelected == null)
      return;
    nationalitySelected(id);
  }

  private void Awake()
  {
    this.helperRow = this.transform.Find("BottomPanel/ScrollView/Viewport/Content/HelperToggle");
    this.PopulateNationalityOptions();
    this.PopulateConfirmButton();
  }

  private void PopulateNationalityOptions()
  {
    foreach (CountryData countryData in Game.instance.g_CountryData.Values)
    {
      if (countryData != null)
        this.PopulateNationalityOption(countryData.ID);
    }
    this.helperRow.gameObject.SetActive(false);
  }

  private void PopulateNationalityOption(CountryAssociationID nationalityID)
  {
    CountryData countryData = Game.instance.g_CountryData[(int) nationalityID];
    Sprite flagImage = CountryFlagImageController.GetInstance().GetFlagImage(countryData.Code);
    if (!((UnityEngine.Object) flagImage != (UnityEngine.Object) null))
      return;
    Transform transform = UnityEngine.Object.Instantiate<Transform>(this.helperRow, this.helperRow.parent);
    transform.name = "Nationality Option " + nationalityID.ToString();
    transform.Find("Image").GetComponent<Image>().sprite = flagImage;
    transform.Find("Text").GetComponent<TMP_Text>().text = countryData.Nationality;
    transform.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (enable => this.selectedNationalityID = nationalityID));
  }

  private void PopulateConfirmButton()
  {
    Button component = this.transform.Find("BottomPanel/ConfirmButton").GetComponent<Button>();
    component.transform.Find("Text").GetComponent<TMP_Text>().text = Translation.GetText("confirm");
    component.onClick.AddListener((UnityAction) (() =>
    {
      this.NationalitySelected(this.selectedNationalityID);
      ModalController.Instance().CloseModal();
    }));
  }
}
