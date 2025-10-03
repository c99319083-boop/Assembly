// Decompiled with JetBrains decompiler
// Type: GBug.CommandPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace GBug;

public class CommandPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_InputField inputField;
  [SerializeField]
  private Button submitButton;
  [Header("Feedback")]
  [SerializeField]
  private GameObject commandFeedbackPanel;
  private GameObject commandFeedbackInstance;
  private ParallelQuery<MethodInfo> methods;

  private void Awake()
  {
    this.submitButton.onClick.AddListener(new UnityAction(this.OnClickSubmit));
    this.commandFeedbackInstance = UnityEngine.Object.Instantiate<GameObject>(this.commandFeedbackPanel, this.transform.parent);
    this.commandFeedbackInstance.SetActive(false);
    this.CacheMethods();
  }

  private void CacheMethods()
  {
    this.methods = ((IEnumerable<Assembly>) AppDomain.CurrentDomain.GetAssemblies()).AsParallel<Assembly>().SelectMany<Assembly, System.Type>((Func<Assembly, IEnumerable<System.Type>>) (assembly => (IEnumerable<System.Type>) assembly.GetTypes())).Where<System.Type>((Func<System.Type, bool>) (type => type.IsClass && type.IsSubclassOf(typeof (MonoBehaviour)))).SelectMany<System.Type, MethodInfo>((Func<System.Type, IEnumerable<MethodInfo>>) (type => (IEnumerable<MethodInfo>) type.GetMethods())).Where<MethodInfo>((Func<MethodInfo, bool>) (method => method.IsDefined(typeof (DebugCommandAttribute), false)));
  }

  private void OnClickSubmit()
  {
    DebugCommandData commandData = this.GetCommandData(this.inputField.text);
    bool flag = false;
    foreach (MethodInfo method in this.methods)
    {
      foreach (DebugCommandAttribute customAttribute in (DebugCommandAttribute[]) method.GetCustomAttributes(typeof (DebugCommandAttribute), false))
      {
        if (customAttribute.command == commandData.Command)
        {
          foreach (object obj in UnityEngine.Object.FindObjectsOfType(method.DeclaringType))
          {
            method.Invoke(obj, commandData.Parameters);
            flag = true;
          }
        }
      }
    }
    this.commandFeedbackInstance.SetActive(true);
    if (flag)
      this.commandFeedbackInstance.GetComponentInChildren<TMP_Text>().SetText(commandData.Command + " Command Successful");
    else
      this.commandFeedbackInstance.GetComponentInChildren<TMP_Text>().SetText("No Function Found For Command: " + commandData.Command);
  }

  private DebugCommandData GetCommandData(string input)
  {
    DebugCommandData commandData = new DebugCommandData();
    int length = input.IndexOf(' ');
    if (length != -1)
    {
      string str = input.Substring(0, length);
      string[] array = ((IEnumerable<string>) input.Substring(length + 1).Split(new char[1]
      {
        ','
      }, StringSplitOptions.RemoveEmptyEntries)).Select<string, string>((Func<string, string>) (p => p.Trim())).ToArray<string>();
      commandData.Command = str;
      commandData.Parameters = new object[array.Length];
      for (int index = 0; index < array.Length; ++index)
      {
        object type = this.ConvertToType(array[index]);
        commandData.Parameters[index] = type;
      }
    }
    else
    {
      string str = input;
      string[] strArray = new string[0];
      commandData.Command = str;
      commandData.Parameters = (object[]) strArray;
    }
    return commandData;
  }

  private object ConvertToType(string input)
  {
    bool result1;
    if (bool.TryParse(input, out result1))
      return (object) result1;
    int result2;
    if (int.TryParse(input, out result2))
      return (object) result2;
    float result3;
    if (float.TryParse(input, out result3))
      return (object) result3;
    double result4;
    return double.TryParse(input, out result4) ? (object) result4 : (object) input;
  }
}
