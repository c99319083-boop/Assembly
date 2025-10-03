// Decompiled with JetBrains decompiler
// Type: IngameMemoryViewer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Profiling;
using UnityEngine.UI;

#nullable disable
public class IngameMemoryViewer : MonoBehaviour
{
  private static IngameMemoryViewer instance;
  public Button OpenClose;
  public Button Refresh;
  public Button BTexture;
  public Button BMesh;
  public Button BGameobject;
  public Button BUnityobject;
  public Button BMonobehaviour;
  public Button BMaterial;
  public Button BAnimation;
  public Button BPause;
  public Button BMeshFilter;
  public Button BTakeSnapshot;
  public Button BSetComparison;
  public Button BSetViewer;
  public Button BComparisonResume;
  public Button BClearAllData;
  public Button BViewTotalSizes;
  public GameObject parentObject;
  public TextMeshProUGUI display;
  public TextMeshProUGUI allObjectsDisplay;
  public TextMeshProUGUI comparisonDisplay;
  public TextMeshProUGUI comparisonOverview;
  public TextMeshProUGUI memoryInUseDisplay;
  private UnityEngine.Object[] objects;
  private TypeToAnalyse toAnalyse;
  private int index;
  private int startIndex;
  private long totalMemory;
  private string output = "";
  private string listOfAll = "";
  [SerializeField]
  private Transform objectViewer;
  [SerializeField]
  private Transform memoryComparison;
  private long largestMemoryUsed;
  private long smallestMemoryUsed = long.MaxValue;
  private int largestIndex = -1;
  private int smallestIndex = -1;
  private bool pause;
  public MemorySnapshot prevSnapshot;
  public MemorySnapshot currentSnapshot;
  [Header("Memory Options Panel")]
  public Button memoryOptionsButton;
  public GameObject memoryOptions;
  private Dictionary<System.Type, long> objectSizes;

  public static void OpenIngameMemViewer()
  {
    if (!((UnityEngine.Object) IngameMemoryViewer.instance != (UnityEngine.Object) null))
      return;
    IngameMemoryViewer.instance.gameObject.SetActive(!IngameMemoryViewer.instance.gameObject.activeInHierarchy);
  }

  private void Awake() => UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);

  private void PauseClick()
  {
    this.pause = !this.pause;
    if (this.pause)
    {
      this.BPause.GetComponentInChildren<TextMeshProUGUI>().text = "Resume";
      this.BComparisonResume.GetComponentInChildren<TextMeshProUGUI>().text = "Resume";
    }
    else
    {
      this.BPause.GetComponentInChildren<TextMeshProUGUI>().text = "Pause";
      this.BComparisonResume.GetComponentInChildren<TextMeshProUGUI>().text = "Pause";
    }
  }

  private IEnumerator GetDetailsOfObjects()
  {
    IngameMemoryViewer ingameMemoryViewer1 = this;
    yield return (object) new WaitForSeconds(0.5f);
    int num1 = ingameMemoryViewer1.index + 500;
    if (num1 > ingameMemoryViewer1.objects.Length)
      num1 = ingameMemoryViewer1.objects.Length - 1;
    ingameMemoryViewer1.output = "";
    int num2;
    if (ingameMemoryViewer1.objects == null)
    {
      ingameMemoryViewer1.output = $"{ingameMemoryViewer1.output}NO OBJECTS OF TYPE {ingameMemoryViewer1.toAnalyse.ToString()} FOUND";
    }
    else
    {
      IngameMemoryViewer ingameMemoryViewer2 = ingameMemoryViewer1;
      string[] strArray1 = new string[5]
      {
        ingameMemoryViewer1.output,
        "FOUND ",
        null,
        null,
        null
      };
      num2 = ingameMemoryViewer1.objects.Length;
      strArray1[2] = num2.ToString();
      strArray1[3] = " OBJECTS OF TYPE ";
      strArray1[4] = ingameMemoryViewer1.toAnalyse.ToString();
      string str1 = string.Concat(strArray1);
      ingameMemoryViewer2.output = str1;
      ingameMemoryViewer1.output += Environment.NewLine;
      IngameMemoryViewer ingameMemoryViewer3 = ingameMemoryViewer1;
      string output = ingameMemoryViewer1.output;
      string str2 = ingameMemoryViewer1.index.ToString();
      num2 = ingameMemoryViewer1.objects.Length;
      string str3 = num2.ToString();
      string str4 = $"{output}{str2}/{str3}";
      ingameMemoryViewer3.output = str4;
      ingameMemoryViewer1.output += Environment.NewLine;
      if (!ingameMemoryViewer1.pause)
      {
        for (int index = ingameMemoryViewer1.index; index < num1; ++index)
        {
          if (!(ingameMemoryViewer1.objects[index] == (UnityEngine.Object) null))
          {
            long sizeOfObject = ingameMemoryViewer1.GetSizeOfObject(ingameMemoryViewer1.objects[index]);
            if (sizeOfObject > ingameMemoryViewer1.largestMemoryUsed)
            {
              ingameMemoryViewer1.largestMemoryUsed = sizeOfObject;
              ingameMemoryViewer1.largestIndex = index;
            }
            if (sizeOfObject < ingameMemoryViewer1.smallestMemoryUsed)
            {
              ingameMemoryViewer1.smallestMemoryUsed = sizeOfObject;
              ingameMemoryViewer1.smallestIndex = index;
            }
            ingameMemoryViewer1.totalMemory += sizeOfObject;
            ingameMemoryViewer1.listOfAll = $"{ingameMemoryViewer1.listOfAll}{ingameMemoryViewer1.objects[index].GetType().ToString()}:{ingameMemoryViewer1.GetNameOfObject(ingameMemoryViewer1.objects[index])} - {sizeOfObject.ToPrettySize()}";
            Texture texture = ingameMemoryViewer1.objects[index] as Texture;
            if ((UnityEngine.Object) texture != (UnityEngine.Object) null)
            {
              IngameMemoryViewer ingameMemoryViewer4 = ingameMemoryViewer1;
              string[] strArray2 = new string[5]
              {
                ingameMemoryViewer1.listOfAll,
                " Width: ",
                null,
                null,
                null
              };
              num2 = texture.width;
              strArray2[2] = num2.ToString();
              strArray2[3] = " Height ";
              num2 = texture.height;
              strArray2[4] = num2.ToString();
              string str5 = string.Concat(strArray2);
              ingameMemoryViewer4.listOfAll = str5;
            }
            ingameMemoryViewer1.listOfAll += Environment.NewLine;
          }
        }
        ingameMemoryViewer1.index = num1;
      }
      ingameMemoryViewer1.output = $"{ingameMemoryViewer1.output}TOTAL {ingameMemoryViewer1.totalMemory.ToPrettySize()}";
      ingameMemoryViewer1.output += Environment.NewLine;
      ingameMemoryViewer1.output = $"{ingameMemoryViewer1.output}LARGEST {ingameMemoryViewer1.toAnalyse.ToString()} IS {ingameMemoryViewer1.GetNameOfObject(ingameMemoryViewer1.objects[ingameMemoryViewer1.largestIndex])} SIZE {ingameMemoryViewer1.largestMemoryUsed.ToPrettySize()}";
      ingameMemoryViewer1.output += Environment.NewLine;
      ingameMemoryViewer1.output = $"{ingameMemoryViewer1.output}SMALLEST {ingameMemoryViewer1.toAnalyse.ToString()} IS {ingameMemoryViewer1.GetNameOfObject(ingameMemoryViewer1.objects[ingameMemoryViewer1.smallestIndex])} SIZE {ingameMemoryViewer1.smallestMemoryUsed.ToPrettySize()}";
    }
    if (!ingameMemoryViewer1.pause)
      ingameMemoryViewer1.allObjectsDisplay.text = ingameMemoryViewer1.listOfAll;
    ingameMemoryViewer1.display.text = ingameMemoryViewer1.output;
    if (num1 < ingameMemoryViewer1.objects.Length - 1)
    {
      ingameMemoryViewer1.StartCoroutine(ingameMemoryViewer1.GetDetailsOfObjects());
    }
    else
    {
      IngameMemoryViewer ingameMemoryViewer5 = ingameMemoryViewer1;
      string str6 = num1.ToString();
      num2 = ingameMemoryViewer1.objects.Length;
      string str7 = num2.ToString();
      string str8 = $"All objects found {str6}/{str7}";
      ingameMemoryViewer5.output = str8;
      ingameMemoryViewer1.output += Environment.NewLine;
      ingameMemoryViewer1.output = $"{ingameMemoryViewer1.output}TOTAL {ingameMemoryViewer1.totalMemory.ToPrettySize()}";
      ingameMemoryViewer1.output += Environment.NewLine;
      ingameMemoryViewer1.output = $"{ingameMemoryViewer1.output}LARGEST {ingameMemoryViewer1.toAnalyse.ToString()} IS {ingameMemoryViewer1.GetNameOfObject(ingameMemoryViewer1.objects[ingameMemoryViewer1.largestIndex])} SIZE {ingameMemoryViewer1.largestMemoryUsed.ToPrettySize()}";
      ingameMemoryViewer1.output += Environment.NewLine;
      ingameMemoryViewer1.output = $"{ingameMemoryViewer1.output}SMALLEST {ingameMemoryViewer1.toAnalyse.ToString()} IS {ingameMemoryViewer1.GetNameOfObject(ingameMemoryViewer1.objects[ingameMemoryViewer1.smallestIndex])} SIZE {ingameMemoryViewer1.smallestMemoryUsed.ToPrettySize()}";
      ingameMemoryViewer1.display.text = ingameMemoryViewer1.output;
      ingameMemoryViewer1.objects = (UnityEngine.Object[]) null;
      ingameMemoryViewer1.listOfAll = "";
      ingameMemoryViewer1.output = "";
    }
  }

  private void ClearAllData()
  {
    this.display.text = "";
    this.allObjectsDisplay.text = "";
    this.comparisonDisplay.text = "";
    this.comparisonOverview.text = "";
    this.objects = (UnityEngine.Object[]) null;
    this.StopAllCoroutines();
    this.output = "";
    this.listOfAll = "";
  }

  private IEnumerator GetDetailsOfObjects_SnapshotComparison()
  {
    IngameMemoryViewer ingameMemoryViewer = this;
    yield return (object) new WaitForSeconds(0.5f);
    int num = ingameMemoryViewer.index + 500;
    if (num > ingameMemoryViewer.objects.Length)
      num = ingameMemoryViewer.objects.Length - 1;
    ingameMemoryViewer.output = "";
    if (ingameMemoryViewer.objects == null)
    {
      ingameMemoryViewer.output += "NO OBJECTS OF TYPE FOUND";
    }
    else
    {
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}FOUND {ingameMemoryViewer.objects.Length.ToString()} OBJECTS";
      ingameMemoryViewer.output += Environment.NewLine;
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}{ingameMemoryViewer.index.ToString()}/{ingameMemoryViewer.objects.Length.ToString()}";
      ingameMemoryViewer.output += Environment.NewLine;
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}{Profiler.GetTotalAllocatedMemoryLong().ToPrettySize()}:{GC.GetTotalMemory(false).ToPrettySize()}";
      ingameMemoryViewer.output += Environment.NewLine;
      if (!ingameMemoryViewer.pause)
      {
        for (int index = ingameMemoryViewer.index; index < num; ++index)
        {
          if (!(ingameMemoryViewer.objects[index] == (UnityEngine.Object) null))
          {
            long sizeOfObject = ingameMemoryViewer.GetSizeOfObject(ingameMemoryViewer.objects[index]);
            if (sizeOfObject > ingameMemoryViewer.largestMemoryUsed)
            {
              ingameMemoryViewer.largestMemoryUsed = sizeOfObject;
              ingameMemoryViewer.largestIndex = index;
            }
            if (sizeOfObject < ingameMemoryViewer.smallestMemoryUsed)
            {
              ingameMemoryViewer.smallestMemoryUsed = sizeOfObject;
              ingameMemoryViewer.smallestIndex = index;
            }
            ingameMemoryViewer.totalMemory += sizeOfObject;
            if (ingameMemoryViewer.prevSnapshot.objectsInSnapshot.Contains(ingameMemoryViewer.objects[index]))
              ingameMemoryViewer.listOfAll += ingameMemoryViewer.GetRichColouredText($"{ingameMemoryViewer.objects[index].GetType().ToString()}:{ingameMemoryViewer.GetNameOfObject(ingameMemoryViewer.objects[index])} - {sizeOfObject.ToPrettySize()}", Color.cyan);
            else
              ingameMemoryViewer.listOfAll += ingameMemoryViewer.GetRichColouredText($"{ingameMemoryViewer.objects[index].GetType().ToString()}:{ingameMemoryViewer.GetNameOfObject(ingameMemoryViewer.objects[index])} - {sizeOfObject.ToPrettySize()}", Color.black);
            ingameMemoryViewer.listOfAll += Environment.NewLine;
          }
        }
        ingameMemoryViewer.index = num;
      }
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}TOTAL {ingameMemoryViewer.totalMemory.ToPrettySize()}";
      ingameMemoryViewer.output += Environment.NewLine;
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}LARGEST {ingameMemoryViewer.toAnalyse.ToString()} IS {ingameMemoryViewer.GetNameOfObject(ingameMemoryViewer.objects[ingameMemoryViewer.largestIndex])} SIZE {ingameMemoryViewer.largestMemoryUsed.ToPrettySize()}";
      ingameMemoryViewer.output += Environment.NewLine;
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}SMALLEST {ingameMemoryViewer.toAnalyse.ToString()} IS {ingameMemoryViewer.GetNameOfObject(ingameMemoryViewer.objects[ingameMemoryViewer.smallestIndex])} SIZE {ingameMemoryViewer.smallestMemoryUsed.ToPrettySize()}";
    }
    if (!ingameMemoryViewer.pause)
      ingameMemoryViewer.comparisonDisplay.text = ingameMemoryViewer.listOfAll;
    ingameMemoryViewer.comparisonOverview.text = ingameMemoryViewer.output;
    if (num < ingameMemoryViewer.objects.Length - 1)
      ingameMemoryViewer.StartCoroutine(ingameMemoryViewer.GetDetailsOfObjects_SnapshotComparison());
  }

  public string GetRichColouredText(string text, Color c)
  {
    return $"<color=#{ColorUtility.ToHtmlStringRGBA(c)}>{text}</color>";
  }

  private void Start()
  {
    this.OpenClose.onClick.AddListener(new UnityAction(this.SwitchParent));
    this.memoryOptionsButton.onClick.AddListener(new UnityAction(this.ToggleMemoryOptions));
    this.BTexture.onClick.AddListener((UnityAction) (() => this.toAnalyse = TypeToAnalyse.Texture));
    this.BMesh.onClick.AddListener((UnityAction) (() => this.toAnalyse = TypeToAnalyse.Mesh));
    this.BGameobject.onClick.AddListener((UnityAction) (() => this.toAnalyse = TypeToAnalyse.GameObject));
    this.BUnityobject.onClick.AddListener((UnityAction) (() => this.toAnalyse = TypeToAnalyse.UnityObject));
    this.BMonobehaviour.onClick.AddListener((UnityAction) (() => this.toAnalyse = TypeToAnalyse.Monobehaviour));
    this.BAnimation.onClick.AddListener((UnityAction) (() => this.toAnalyse = TypeToAnalyse.Animations));
    this.BMaterial.onClick.AddListener((UnityAction) (() => this.toAnalyse = TypeToAnalyse.Materials));
    this.BPause.onClick.AddListener((UnityAction) (() => this.PauseClick()));
    this.BComparisonResume.onClick.AddListener(new UnityAction(this.PauseClick));
    this.BSetComparison.onClick.AddListener(new UnityAction(this.SetSnapshot));
    this.BSetViewer.onClick.AddListener(new UnityAction(this.SetViewer));
    this.Refresh.onClick.AddListener(new UnityAction(this.PerformAnalysis));
    this.BTakeSnapshot.onClick.AddListener(new UnityAction(this.TakeSnapshot));
    this.BClearAllData.onClick.AddListener(new UnityAction(this.ClearAllData));
    this.BMeshFilter.onClick.AddListener((UnityAction) (() => this.toAnalyse = TypeToAnalyse.MeshFilter));
    this.BViewTotalSizes.onClick.AddListener(new UnityAction(this.GetSizesOfAll));
  }

  public void SwitchParent() => this.parentObject.SetActive(!this.parentObject.activeInHierarchy);

  public void ToggleMemoryOptions()
  {
    this.memoryOptions.SetActive(!this.memoryOptions.activeInHierarchy);
  }

  private void SetSnapshot()
  {
    this.objectViewer.gameObject.SetActive(false);
    this.memoryComparison.gameObject.SetActive(true);
  }

  private void SetViewer()
  {
    this.objectViewer.gameObject.SetActive(true);
    this.memoryComparison.gameObject.SetActive(false);
  }

  public void PerformAnalysis()
  {
    this.objects = this.GetObjectsToAnalyse();
    this.objects = ((IEnumerable<UnityEngine.Object>) this.objects).OrderBy<UnityEngine.Object, long>((Func<UnityEngine.Object, long>) (x => this.GetSizeOfObject(x))).ToArray<UnityEngine.Object>();
    this.objects = ((IEnumerable<UnityEngine.Object>) this.objects).Reverse<UnityEngine.Object>().ToArray<UnityEngine.Object>();
    this.largestIndex = 0;
    this.smallestIndex = 0;
    this.largestMemoryUsed = 0L;
    this.smallestMemoryUsed = long.MaxValue;
    this.totalMemory = 0L;
    this.index = 0;
    this.output = "";
    this.listOfAll = "";
    this.StopAllCoroutines();
    this.StartCoroutine(this.GetDetailsOfObjects());
  }

  private long GetSizeOfObject(UnityEngine.Object o)
  {
    long sizeOfObject = 0;
    if (o == (UnityEngine.Object) null)
      return 0;
    try
    {
      Material o1 = o as Material;
      MeshFilter o2 = o as MeshFilter;
      if ((UnityEngine.Object) o1 != (UnityEngine.Object) null)
      {
        if (o1.HasProperty("_MainTex"))
          sizeOfObject = this.GetSize<Material>(o1) + this.GetSize<Texture>(o1.mainTexture) + this.GetSize<Shader>(o1.shader);
      }
      else
        sizeOfObject = !((UnityEngine.Object) o2 != (UnityEngine.Object) null) ? this.GetSize<UnityEngine.Object>(o) : this.GetSize<MeshFilter>(o2) + this.GetSize<Mesh>(o2.sharedMesh);
    }
    catch
    {
      sizeOfObject = this.GetSize<UnityEngine.Object>(o);
    }
    return sizeOfObject;
  }

  private long GetSize<T>(T o)
  {
    return (object) o == null || (object) o as UnityEngine.Object == (UnityEngine.Object) null ? 0L : Profiler.GetRuntimeMemorySizeLong((object) o as UnityEngine.Object);
  }

  private string GetNameOfObject(UnityEngine.Object o)
  {
    if (o == (UnityEngine.Object) null)
      return "NULL OBJECT";
    Component component = o as Component;
    Material material = o as Material;
    MeshFilter meshFilter = o as MeshFilter;
    if ((UnityEngine.Object) material == (UnityEngine.Object) null)
    {
      if (o.name == "" && (UnityEngine.Object) component != (UnityEngine.Object) null || o.name == string.Empty && (UnityEngine.Object) component != (UnityEngine.Object) null)
        return component.gameObject.name + o.GetType().ToString();
      if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
        return $"{o.name}|{o.GetType().ToString()}";
      if (!((UnityEngine.Object) meshFilter != (UnityEngine.Object) null))
        return $"{o.name}| Gameobject:{component.gameObject.name}{o.GetType().ToString()}";
      string nameOfObject = meshFilter.gameObject.name;
      if ((UnityEngine.Object) meshFilter.sharedMesh != (UnityEngine.Object) null)
        nameOfObject = $"{nameOfObject}MESH NAME: {meshFilter.sharedMesh.name}";
      return nameOfObject;
    }
    string nameOfObject1 = o.name;
    if (material.HasProperty("_MainTex") && (UnityEngine.Object) material.mainTexture != (UnityEngine.Object) null)
      nameOfObject1 = $"{nameOfObject1} TEX:{material.mainTexture.name}";
    return nameOfObject1;
  }

  private UnityEngine.Object[] GetObjectsToAnalyse()
  {
    if (this.toAnalyse == TypeToAnalyse.Texture)
      return (UnityEngine.Object[]) UnityEngine.Resources.FindObjectsOfTypeAll<Texture>();
    if (this.toAnalyse == TypeToAnalyse.GameObject)
      return (UnityEngine.Object[]) UnityEngine.Resources.FindObjectsOfTypeAll<GameObject>();
    if (this.toAnalyse == TypeToAnalyse.UnityObject)
      return UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.Object>();
    if (this.toAnalyse == TypeToAnalyse.Monobehaviour)
      return (UnityEngine.Object[]) UnityEngine.Resources.FindObjectsOfTypeAll<MonoBehaviour>();
    if (this.toAnalyse == TypeToAnalyse.Materials)
      return (UnityEngine.Object[]) UnityEngine.Resources.FindObjectsOfTypeAll<Material>();
    if (this.toAnalyse == TypeToAnalyse.Animations)
      return (UnityEngine.Object[]) UnityEngine.Resources.FindObjectsOfTypeAll<Animation>();
    if (this.toAnalyse == TypeToAnalyse.Mesh)
      return (UnityEngine.Object[]) UnityEngine.Resources.FindObjectsOfTypeAll<Mesh>();
    return this.toAnalyse == TypeToAnalyse.MeshFilter ? (UnityEngine.Object[]) UnityEngine.Resources.FindObjectsOfTypeAll<MeshFilter>() : (UnityEngine.Object[]) null;
  }

  public void TakeSnapshot()
  {
    if (this.prevSnapshot == null && this.currentSnapshot == null)
    {
      this.prevSnapshot = new MemorySnapshot();
      this.prevSnapshot.TakeSnapshot();
    }
    else if (this.prevSnapshot != null && this.currentSnapshot == null)
    {
      this.currentSnapshot = new MemorySnapshot();
      this.currentSnapshot.TakeSnapshot();
      this.PerformSnapshotComparison();
    }
    else
    {
      this.prevSnapshot = this.currentSnapshot;
      this.currentSnapshot = new MemorySnapshot();
      this.currentSnapshot.TakeSnapshot();
      this.PerformSnapshotComparison();
    }
  }

  private void PerformSnapshotComparison()
  {
    UnityEngine.Object[] objectsOfTypeAll = UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.Object>();
    List<UnityEngine.Object> objectList = new List<UnityEngine.Object>();
    for (int index = 0; index < objectsOfTypeAll.Length; ++index)
      objectList.Add(objectsOfTypeAll[index]);
    this.objects = objectList.ToArray();
    this.objects = ((IEnumerable<UnityEngine.Object>) this.objects).OrderBy<UnityEngine.Object, long>((Func<UnityEngine.Object, long>) (x => Profiler.GetRuntimeMemorySizeLong(x))).ToArray<UnityEngine.Object>();
    this.objects = ((IEnumerable<UnityEngine.Object>) this.objects).Reverse<UnityEngine.Object>().ToArray<UnityEngine.Object>();
    this.largestIndex = 0;
    this.smallestIndex = 0;
    this.largestMemoryUsed = 0L;
    this.smallestMemoryUsed = long.MaxValue;
    this.totalMemory = 0L;
    this.index = 0;
    this.output = "";
    this.output += Environment.NewLine;
    this.listOfAll = "SNAPSHOT COMP:";
    this.listOfAll += Environment.NewLine;
    this.listOfAll = $"{this.listOfAll}PREV MEM {this.prevSnapshot.MemoryUseAtSnapshot.ToPrettySize()} NOW MEM {this.currentSnapshot.MemoryUseAtSnapshot.ToPrettySize()}";
    this.listOfAll += Environment.NewLine;
    this.StopAllCoroutines();
    this.StartCoroutine(this.GetDetailsOfObjects_SnapshotComparison());
  }

  public void GetSizesOfAll()
  {
    this.objectSizes = new Dictionary<System.Type, long>();
    this.objects = UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.Object>();
    this.objects = ((IEnumerable<UnityEngine.Object>) this.objects).OrderBy<UnityEngine.Object, long>((Func<UnityEngine.Object, long>) (x => Profiler.GetRuntimeMemorySizeLong(x))).ToArray<UnityEngine.Object>();
    this.objects = ((IEnumerable<UnityEngine.Object>) this.objects).Reverse<UnityEngine.Object>().ToArray<UnityEngine.Object>();
    this.index = 0;
    this.largestIndex = 0;
    this.smallestIndex = 0;
    this.smallestMemoryUsed = 99999999L;
    this.largestMemoryUsed = 0L;
    this.StopAllCoroutines();
    this.StartCoroutine(this.CalculateObjectSizes());
  }

  private IEnumerator CalculateObjectSizes()
  {
    IngameMemoryViewer ingameMemoryViewer = this;
    yield return (object) new WaitForSeconds(0.5f);
    int num = ingameMemoryViewer.index + 500;
    if (num > ingameMemoryViewer.objects.Length)
      num = ingameMemoryViewer.objects.Length - 1;
    ingameMemoryViewer.output = "";
    if (ingameMemoryViewer.objects == null)
    {
      ingameMemoryViewer.output += "NO OBJECTS OF TYPE FOUND";
    }
    else
    {
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}FOUND {ingameMemoryViewer.objects.Length.ToString()} OBJECTS";
      ingameMemoryViewer.output += Environment.NewLine;
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}{ingameMemoryViewer.index.ToString()}/{ingameMemoryViewer.objects.Length.ToString()}";
      ingameMemoryViewer.output += Environment.NewLine;
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}{Profiler.GetTotalAllocatedMemoryLong().ToPrettySize()}:{GC.GetTotalMemory(false).ToPrettySize()}";
      ingameMemoryViewer.output += Environment.NewLine;
      if (!ingameMemoryViewer.pause)
      {
        for (int index = ingameMemoryViewer.index; index < num; ++index)
        {
          if (!(ingameMemoryViewer.objects[index] == (UnityEngine.Object) null))
          {
            long sizeOfObject = ingameMemoryViewer.GetSizeOfObject(ingameMemoryViewer.objects[index]);
            if (sizeOfObject > ingameMemoryViewer.largestMemoryUsed)
            {
              ingameMemoryViewer.largestMemoryUsed = sizeOfObject;
              ingameMemoryViewer.largestIndex = index;
            }
            if (sizeOfObject < ingameMemoryViewer.smallestMemoryUsed)
            {
              ingameMemoryViewer.smallestMemoryUsed = sizeOfObject;
              ingameMemoryViewer.smallestIndex = index;
            }
            ingameMemoryViewer.totalMemory += sizeOfObject;
            if (!ingameMemoryViewer.objectSizes.ContainsKey(ingameMemoryViewer.objects[index].GetType()))
              ingameMemoryViewer.objectSizes.Add(ingameMemoryViewer.objects[index].GetType(), sizeOfObject);
            else
              ingameMemoryViewer.objectSizes[ingameMemoryViewer.objects[index].GetType()] += sizeOfObject;
          }
        }
        ingameMemoryViewer.index = num;
      }
      ingameMemoryViewer.objectSizes = ingameMemoryViewer.objectSizes.OrderBy<KeyValuePair<System.Type, long>, long>((Func<KeyValuePair<System.Type, long>, long>) (x => x.Value)).ToDictionary<KeyValuePair<System.Type, long>, System.Type, long>((Func<KeyValuePair<System.Type, long>, System.Type>) (x => x.Key), (Func<KeyValuePair<System.Type, long>, long>) (x => x.Value));
      ingameMemoryViewer.objectSizes = ingameMemoryViewer.objectSizes.Reverse<KeyValuePair<System.Type, long>>().ToDictionary<KeyValuePair<System.Type, long>, System.Type, long>((Func<KeyValuePair<System.Type, long>, System.Type>) (x => x.Key), (Func<KeyValuePair<System.Type, long>, long>) (x => x.Value));
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}TOTAL {ingameMemoryViewer.totalMemory.ToPrettySize()}";
      ingameMemoryViewer.output += Environment.NewLine;
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}LARGEST {ingameMemoryViewer.toAnalyse.ToString()} IS {ingameMemoryViewer.GetNameOfObject(ingameMemoryViewer.objects[ingameMemoryViewer.largestIndex])} SIZE {ingameMemoryViewer.largestMemoryUsed.ToPrettySize()}";
      ingameMemoryViewer.output += Environment.NewLine;
      ingameMemoryViewer.output = $"{ingameMemoryViewer.output}SMALLEST {ingameMemoryViewer.toAnalyse.ToString()} IS {ingameMemoryViewer.GetNameOfObject(ingameMemoryViewer.objects[ingameMemoryViewer.smallestIndex])} SIZE {ingameMemoryViewer.smallestMemoryUsed.ToPrettySize()}";
      ingameMemoryViewer.listOfAll = "";
      foreach (KeyValuePair<System.Type, long> objectSiz in ingameMemoryViewer.objectSizes)
      {
        ingameMemoryViewer.listOfAll = $"{ingameMemoryViewer.listOfAll}{objectSiz.Key.ToString()} SIZE:{objectSiz.Value.ToPrettySize()}";
        ingameMemoryViewer.listOfAll += Environment.NewLine;
      }
    }
    if (!ingameMemoryViewer.pause)
      ingameMemoryViewer.allObjectsDisplay.text = ingameMemoryViewer.listOfAll;
    ingameMemoryViewer.display.text = ingameMemoryViewer.output;
    if (num < ingameMemoryViewer.objects.Length - 1)
      ingameMemoryViewer.StartCoroutine(ingameMemoryViewer.CalculateObjectSizes());
  }
}
