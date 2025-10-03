// Decompiled with JetBrains decompiler
// Type: SMBotPlayer.Driver
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace SMBotPlayer;

public class Driver : MonoBehaviour
{
  private const float ActionTimeout = 60f;
  private float timeout;

  public static Driver Perform { get; private set; }

  private void Awake()
  {
    if ((UnityEngine.Object) Driver.Perform == (UnityEngine.Object) null)
    {
      Driver.Perform = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    }
    else
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }

  public IEnumerator Click(string buttonName, float delayInSeconds = 0.0f)
  {
    GameObject gameObject = this.GetGameObject(buttonName);
    Button component;
    if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null && gameObject.TryGetComponent<Button>(out component))
      yield return (object) this.Click(component, delayInSeconds);
    else
      Debug.LogError((object) $"Couldn't find button {buttonName} to click");
  }

  public IEnumerator ClickChildButton(
    string parentName,
    string buttonName,
    int childIndex,
    float delayInSeconds = 0.0f)
  {
    Transform transform = this.GetGameObject(parentName).transform.GetChild(childIndex).Find(buttonName);
    Button component;
    if ((UnityEngine.Object) transform != (UnityEngine.Object) null && transform.TryGetComponent<Button>(out component))
      yield return (object) this.Click(component, delayInSeconds);
    else
      Debug.LogError((object) ("Couldn't find button in " + parentName));
  }

  public IEnumerator Click(Button button, float delayInSeconds = 0.0f)
  {
    Driver driver = this;
    yield return (object) new WaitForSeconds(delayInSeconds);
    yield return (object) driver.StartCoroutine(driver.WaitFor(new Func<bool>(condition)));
    yield return (object) new WaitForSeconds(delayInSeconds);
    if (condition())
      button.onClick.Invoke();
    yield return (object) 0;

    bool condition() => this.IsActiveInHierarchy(button.name) && button.interactable;
  }

  public IEnumerator Select(ISelectHandler selectable, Transform trans, float delayInSeconds = 0.0f)
  {
    Driver driver = this;
    yield return (object) new WaitForSeconds(delayInSeconds);
    yield return (object) driver.StartCoroutine(driver.WaitFor(new Func<bool>(condition)));
    yield return (object) new WaitForSeconds(delayInSeconds);
    if (condition())
      selectable.OnSelect((BaseEventData) null);
    yield return (object) 0;

    bool condition() => this.IsActiveInHierarchy(trans.name);
  }

  public IEnumerator ScrollTo(string gameObjectName, float delayInSeconds = 0.0f)
  {
    Driver driver = this;
    yield return (object) 0;
    yield return (object) new WaitForSeconds(delayInSeconds);
    yield return (object) driver.StartCoroutine(driver.WaitFor(new Func<bool>(condition)));
    if (!condition())
      throw new Exception("SMBOT: Could not find gameobject " + gameObjectName);
    GameObject buttonGameObj = driver.GetGameObject(gameObjectName);
    GameObject gameObject = buttonGameObj;
    ScrollRect scrollRect = (ScrollRect) null;
    int num = 0;
    do
    {
      gameObject = gameObject.transform.parent.gameObject;
      scrollRect = gameObject.GetComponent<ScrollRect>();
    }
    while ((UnityEngine.Object) scrollRect == (UnityEngine.Object) null && num++ < 5);
    if (!((UnityEngine.Object) scrollRect != (UnityEngine.Object) null))
      throw new Exception("SMBOT: No ScrollRect for " + gameObjectName);
    Vector2 startPosition = (Vector2) scrollRect.content.localPosition;
    Vector2 finalPosition = scrollRect.GetSnapToPositionToBringChildIntoView(buttonGameObj.GetComponent<RectTransform>());
    float startTime = Time.time;
    while ((double) Time.time < (double) startTime + (double) delayInSeconds)
    {
      scrollRect.content.localPosition = (Vector3) Vector2.Lerp(startPosition, finalPosition, (Time.time - startTime) / delayInSeconds);
      yield return (object) null;
    }
    scrollRect.content.localPosition = (Vector3) scrollRect.GetSnapToPositionToBringChildIntoView(buttonGameObj.GetComponent<RectTransform>());
    startPosition = new Vector2();
    finalPosition = new Vector2();
    buttonGameObj = (GameObject) null;
    scrollRect = (ScrollRect) null;
    yield return (object) 0;

    bool condition() => this.IsActiveInHierarchy(gameObjectName);
  }

  public IEnumerator WaitFor(Func<bool> condition)
  {
    yield return (object) 0;
    for (this.timeout = 0.0f; (double) this.timeout < 60.0 && !condition(); this.timeout += Time.deltaTime)
      yield return (object) new WaitForEndOfFrame();
    yield return (object) 0;
  }

  public bool IsActiveInHierarchy(string gameObjectName)
  {
    GameObject gameObject = this.GetGameObject(gameObjectName);
    return (UnityEngine.Object) gameObject != (UnityEngine.Object) null && gameObject.activeSelf && gameObject.activeInHierarchy;
  }

  public bool IsInteractable(string gameObjectName)
  {
    GameObject gameObject = this.GetGameObject(gameObjectName);
    return (UnityEngine.Object) gameObject != (UnityEngine.Object) null && gameObject.activeSelf && gameObject.activeInHierarchy && gameObject.GetComponent<Button>().interactable;
  }

  private GameObject GetGameObject(string gameObjectName) => GameObject.Find(gameObjectName);
}
