// Decompiled with JetBrains decompiler
// Type: Console
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Image))]
public class Console : UIBehaviour, IUpdateSelectedHandler, IEventSystemHandler
{
  [SerializeField]
  protected Image _cursor;
  [SerializeField]
  protected Text _consoleText;
  [SerializeField]
  protected bool _singleton;
  [SerializeField]
  private float _blinkRate = 0.85f;
  [SerializeField]
  private bool _useEscapeChar;
  [SerializeField]
  private char _escapeChar = '>';
  [SerializeField]
  private bool _allowInput;
  [SerializeField]
  private bool _isPasswordLine;
  [SerializeField]
  private bool _usePasswordChar;
  [SerializeField]
  private char _passwordChar = '*';
  protected string _text = "";
  protected float _blinkStartTime;
  protected int _index;
  protected bool _shouldUpdate;
  private static Console _instance;
  protected Event _event = new Event();
  protected TextGenerator _textGenerator;
  protected Queue<ReadCallback> _readCallbackQueue = new Queue<ReadCallback>();
  protected Queue<ReadlineCallback> _readlineCallbackQueue = new Queue<ReadlineCallback>();
  protected List<ConsoleCommand> _commands = new List<ConsoleCommand>();

  public static Console instance
  {
    get => Console._instance;
    set => Console._instance = value;
  }

  public bool allowInput
  {
    get => this._allowInput;
    set => this._allowInput = value;
  }

  public bool isPasswordLine
  {
    get => this._isPasswordLine;
    set => this._isPasswordLine = value;
  }

  public bool usePasswordChar
  {
    get => this._usePasswordChar;
    set => this._usePasswordChar = value;
  }

  public char passwordChar
  {
    get => this._passwordChar;
    set => this._passwordChar = value;
  }

  public char escapeChar
  {
    get => this._escapeChar;
    set => this._escapeChar = value;
  }

  public bool useEscapeChar
  {
    get => this._useEscapeChar;
    set => this._useEscapeChar = value;
  }

  public float blinkRate
  {
    get => this._blinkRate;
    set => this._blinkRate = value;
  }

  protected override void Awake()
  {
    if (!this._singleton || !((UnityEngine.Object) Console.instance == (UnityEngine.Object) null))
      return;
    Console.instance = this;
  }

  protected override void Start()
  {
    this._consoleText.text += "\n";
    if (!this.useEscapeChar)
      return;
    this._consoleText.text += this.escapeChar.ToString();
    this._index = 1;
  }

  protected virtual void OnEable()
  {
    this._blinkStartTime = Time.unscaledTime;
    this._cursor.enabled = true;
  }

  protected override void OnDisable() => this._cursor.enabled = false;

  protected virtual void LateUpdate()
  {
    this._cursor.enabled = ((double) Time.unscaledTime - (double) this._blinkStartTime) % (1.0 / (double) this.blinkRate) < 1.0 / (double) this.blinkRate / 2.0;
    if (!this._allowInput)
      return;
    if (this._shouldUpdate)
    {
      if (this._textGenerator == null)
        this._textGenerator = new TextGenerator();
      this.UpdateTextgen();
      this.UpdateSize();
      this.UpdateCursor();
      this._shouldUpdate = false;
    }
    if (this._textGenerator == null)
    {
      this._shouldUpdate = true;
    }
    else
    {
      while (Event.PopEvent(this._event))
      {
        if (this._event.type == EventType.KeyDown)
        {
          this._shouldUpdate = true;
          char ch;
          switch (this._event.keyCode)
          {
            case KeyCode.Backspace:
              if (this.useEscapeChar && this._index > 1 || !this.useEscapeChar && this._index > 0)
              {
                this._text = this._text.Remove(this._index - (this.useEscapeChar ? 2 : 1), 1);
                if (!this.isPasswordLine || this._usePasswordChar)
                  this._consoleText.text = this._consoleText.text.Remove(this._consoleText.text.Length - this.GetInputLine().Length + this._index - 1, 1);
                --this._index;
                continue;
              }
              continue;
            case KeyCode.Return:
            case KeyCode.KeypadEnter:
              if (this.useEscapeChar)
              {
                Text consoleText = this._consoleText;
                string text = consoleText.text;
                ch = this.escapeChar;
                string str = ch.ToString();
                consoleText.text = $"{text}\n{str}";
                this._index = 1;
              }
              else
              {
                this._consoleText.text += "\n";
                this._index = 0;
              }
              if (this._readlineCallbackQueue.Count != 0)
                this._readlineCallbackQueue.Dequeue()(this, this._text);
              else
                this.ProcessCommand(this._text);
              this._text = "";
              continue;
            case KeyCode.Delete:
              if (this._index < this.GetInputLine().Length)
              {
                this._text = this._text.Remove(this._index - (this.useEscapeChar ? 1 : 0), 1);
                if (!this.isPasswordLine || this.usePasswordChar)
                {
                  this._consoleText.text = this._consoleText.text.Remove(this._consoleText.text.Length - this.GetInputLine().Length + this._index, 1);
                  continue;
                }
                continue;
              }
              continue;
            case KeyCode.UpArrow:
            case KeyCode.DownArrow:
              continue;
            case KeyCode.RightArrow:
              if (this._index <= this.GetInputLine().Length - 1)
              {
                ++this._index;
                continue;
              }
              continue;
            case KeyCode.LeftArrow:
              if (this.useEscapeChar && this._index > 1 || !this.useEscapeChar && this._index > 0)
              {
                --this._index;
                continue;
              }
              continue;
            case KeyCode.Home:
              this._index = !this.useEscapeChar ? 0 : 1;
              continue;
            case KeyCode.End:
              this._index = this.GetInputLine().Length;
              continue;
            default:
              if (this._event.character != char.MinValue && this._event.character != '\n' && this._event.character != '\r' && this._event.character != '\t')
              {
                this._blinkStartTime = Time.unscaledTime;
                if (this._readCallbackQueue.Count != 0)
                {
                  this._readCallbackQueue.Dequeue()(this, (int) this._event.character);
                  continue;
                }
                if (this.useEscapeChar)
                {
                  string text = this._text;
                  int startIndex = this._index - 1;
                  ch = this._event.character;
                  string str = ch.ToString();
                  this._text = text.Insert(startIndex, str);
                }
                else
                {
                  string text = this._text;
                  int index = this._index;
                  ch = this._event.character;
                  string str = ch.ToString();
                  this._text = text.Insert(index, str);
                }
                if (!this.isPasswordLine)
                {
                  Text consoleText = this._consoleText;
                  string text = this._consoleText.text;
                  int startIndex = this._consoleText.text.Length - this.GetInputLine().Length + this._index;
                  ch = this._event.character;
                  string str1 = ch.ToString();
                  string str2 = text.Insert(startIndex, str1);
                  consoleText.text = str2;
                }
                else if (this.usePasswordChar)
                {
                  Text consoleText = this._consoleText;
                  string text = this._consoleText.text;
                  int startIndex = this._consoleText.text.Length - this.GetInputLine().Length + this._index;
                  ch = this.passwordChar;
                  string str3 = ch.ToString();
                  string str4 = text.Insert(startIndex, str3);
                  consoleText.text = str4;
                }
                ++this._index;
                continue;
              }
              continue;
          }
        }
      }
    }
  }

  protected virtual string GetInputLine()
  {
    string[] strArray = this._consoleText.text.Split('\n', StringSplitOptions.None);
    return strArray[strArray.Length - 1];
  }

  protected virtual string GetLastLine()
  {
    int startCharIdx = this._textGenerator.GetLinesArray()[this._textGenerator.lineCount - 1].startCharIdx;
    return startCharIdx >= this._consoleText.text.Length ? "" : this._consoleText.text.Substring(startCharIdx);
  }

  public void OnUpdateSelected(BaseEventData eventData)
  {
    if (!this._allowInput)
      return;
    eventData.Use();
  }

  protected virtual void UpdateTextgen()
  {
    this._textGenerator.Populate(this._consoleText.text, this._consoleText.GetGenerationSettings(new Vector2(this._consoleText.GetComponent<RectTransform>().rect.size.x, float.MaxValue)));
  }

  protected virtual void UpdateCursor()
  {
    Vector2 vector2 = new Vector2(1f, (float) this._textGenerator.GetLinesArray()[this._textGenerator.lineCount - 1].height);
    this._cursor.rectTransform.sizeDelta = vector2;
    if (this.isPasswordLine && !this.usePasswordChar)
    {
      Vector2 cursorPos = this._textGenerator.characters[this._textGenerator.characters.Count - 1].cursorPos;
      this._cursor.transform.localPosition = new Vector3(cursorPos.x, cursorPos.y - vector2.y * 0.5f + this._consoleText.GetComponent<RectTransform>().rect.size.y, 0.0f);
    }
    else
    {
      Vector2 cursorPos = this._textGenerator.characters[this._textGenerator.characters.Count - this.GetInputLine().Length + this._index - 1].cursorPos;
      this._cursor.transform.localPosition = new Vector3(cursorPos.x, cursorPos.y - vector2.y * 0.5f + this._consoleText.GetComponent<RectTransform>().rect.size.y, 0.0f);
    }
  }

  protected virtual void UpdateSize()
  {
    float y = 0.0f;
    foreach (UILineInfo line in (IEnumerable<UILineInfo>) this._textGenerator.lines)
      y += (float) line.height;
    if ((UnityEngine.Object) this.GetComponent<ScrollRect>() != (UnityEngine.Object) null)
      this.GetComponent<ScrollRect>().scrollSensitivity = (float) this._textGenerator.lines[this._textGenerator.lineCount - 1].height;
    this._consoleText.rectTransform.sizeDelta = new Vector2(this._consoleText.rectTransform.sizeDelta.x, y);
  }

  public virtual void Write(string output)
  {
    this._consoleText.text = this._consoleText.text.Insert(this._consoleText.text.Length - this.GetInputLine().Length - 1, output);
    this._shouldUpdate = true;
  }

  public virtual void Write(string output, Color color)
  {
    string str = "" + ((Color32) color).r.ToString("X2") + ((Color32) color).g.ToString("X2") + ((Color32) color).b.ToString("X2");
    this._consoleText.text = this._consoleText.text.Insert(this._consoleText.text.Length - this.GetInputLine().Length - 1, $"<color=#{str}>{output}</color>");
    this._shouldUpdate = true;
  }

  public virtual void WriteLine(string output)
  {
    this._consoleText.text = this._consoleText.text.Insert(this._consoleText.text.Length - this.GetInputLine().Length - 1, "\n" + output);
    this._shouldUpdate = true;
  }

  public virtual void WriteLine(string output, Color color)
  {
    string str = "" + ((Color32) color).r.ToString("X2") + ((Color32) color).g.ToString("X2") + ((Color32) color).b.ToString("X2");
    this._consoleText.text = this._consoleText.text.Insert(this._consoleText.text.Length - this.GetInputLine().Length - 1, $"\n<color=#{str}>{output}</color>");
    this._shouldUpdate = true;
  }

  public virtual void SetTextColor(Color color)
  {
    this._consoleText.color = color;
    this._cursor.color = color;
  }

  public virtual void SetBackgroundColor(Color color) => this.GetComponent<Image>().color = color;

  public virtual void Read(ReadCallback d) => this._readCallbackQueue.Enqueue(d);

  public virtual void ReadLine(ReadlineCallback d) => this._readlineCallbackQueue.Enqueue(d);

  public virtual void ProcessCommand(string cmd)
  {
    string[] args = cmd.Split(' ', StringSplitOptions.None);
    if (this._commands.Exists((Predicate<ConsoleCommand>) (c => c.command.ToLower() == args[0].ToLower() || ((IEnumerable<string>) c.AbstractedCommands).Any<string>((Func<string, bool>) (s => s.ToLower() == args[0].ToLower())))))
    {
      this._commands.Find((Predicate<ConsoleCommand>) (c => c.command.ToLower() == args[0].ToLower() || ((IEnumerable<string>) c.AbstractedCommands).Any<string>((Func<string, bool>) (s => s.ToLower() == args[0].ToLower())))).ExecuteCommand(this, args);
    }
    else
    {
      if (!(args[0] != ""))
        return;
      this.WriteLine($"\"{args[0]}\" is not recognized as a valid command...");
      if (this.useEscapeChar)
        this._index = 1;
      else
        this._index = 0;
    }
  }

  public virtual void ClearConsole()
  {
    this._consoleText.text = "";
    this._consoleText.text += "\n";
    this._index = 0;
    if (this.useEscapeChar)
    {
      this._consoleText.text += this.escapeChar.ToString();
      this._index = 1;
    }
    this._text = "";
  }

  protected virtual void ClearConsole(string[] args) => this.ClearConsole();

  public bool RegisterCommand(ConsoleCommand cmd)
  {
    if (this._commands.Exists((Predicate<ConsoleCommand>) (c => c.command.ToLower() == cmd.command.ToLower())))
      return false;
    this._commands.Add(cmd);
    this._commands = this._commands.OrderBy<ConsoleCommand, string>((Func<ConsoleCommand, string>) (c => c.command)).ToList<ConsoleCommand>();
    return true;
  }

  public bool UnRegisterCommand(ConsoleCommand cmd) => this._commands.Remove(cmd);

  public bool UnregisterCommandByName(string cmd)
  {
    return this._commands.Remove(this._commands.Find((Predicate<ConsoleCommand>) (c => c.command.ToLower() == cmd)));
  }

  public void DisplayCommands()
  {
    foreach (ConsoleCommand command in this._commands)
    {
      if (command.displayInHelp)
        this.WriteLine($"{command.command}: {command.help}");
    }
  }

  protected virtual void DisplayCommands(string[] arags) => this.DisplayCommands();

  protected virtual void InitalizeCommands()
  {
    this.RegisterCommand((ConsoleCommand) new ConsoleCommandInvoke("Help", "Show this help message.", true, new string[1]
    {
      "?"
    }, new CommandCallBack(this.DisplayCommands)));
    this.RegisterCommand((ConsoleCommand) new ConsoleCommandInvoke("Cls", "Clears the console.", true, new string[1]
    {
      "clear"
    }, new CommandCallBack(this.ClearConsole)));
  }
}
