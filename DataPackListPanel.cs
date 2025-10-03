// Decompiled with JetBrains decompiler
// Type: DataPackListPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class DataPackListPanel : MonoBehaviour
{
  [SerializeField]
  private GameObject scrollView;
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private Sprite goldPackSprite;

  public void Awake()
  {
    this.ClearList();
    this.helperRow.SetActive(false);
  }

  public void SetActive(bool show) => this.scrollView.SetActive(show);

  public void DrawDataPackList(JArray jsonArray)
  {
    this.ClearList();
    foreach (JToken json in jsonArray)
    {
      GameObject RowClone = Object.Instantiate<GameObject>(this.helperRow, this.helperRow.transform.parent, false);
      DataPackMetaData metaData = new DataPackMetaData(json.ToObject<Dictionary<string, object>>());
      RowClone.name = metaData.DataPackID.ToString();
      RowClone.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.StartCoroutine(DataPackController.GetInstance().ChangeNamePackCoroutine(metaData.DataPackID, metaData.DataPackName, metaData.DataPackURL))));
      this.DrawDataPackListRow(RowClone, metaData);
    }
    this.helperRow.SetActive(false);
  }

  private void ClearList()
  {
    Transform parent = this.helperRow.transform.parent;
    int childCount = parent.transform.childCount;
    for (int index = 1; index < childCount; ++index)
      Object.Destroy((Object) parent.transform.GetChild(index).gameObject);
  }

  private void DrawDataPackListRow(GameObject RowClone, DataPackMetaData metaData)
  {
    if (metaData.Rating == 5)
      RowClone.transform.Find("Image").GetComponent<Image>().sprite = this.goldPackSprite;
    RowClone.transform.Find("Text").GetComponent<TMP_Text>().text = metaData.DataPackName;
    Transform transform = RowClone.transform.Find("Rating");
    for (int index = 0; index < 5; ++index)
      transform.GetChild(index).Find("Fill").gameObject.SetActive(metaData.Rating > index);
    RowClone.transform.Find("Report").GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowReportDataPackModal(metaData)));
    RowClone.transform.Find("Button_Primary").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.StartCoroutine(DataPackController.GetInstance().ChangeNamePackCoroutine(metaData.DataPackID, metaData.DataPackName, metaData.DataPackURL))));
    RowClone.SetActive(true);
  }
}
