// Decompiled with JetBrains decompiler
// Type: FPSLabel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class FPSLabel : Text
{
  [SerializeField]
  protected float _updateInterval = 0.5f;
  [SerializeField]
  protected string _formatString = "{0:0} FPS";
  private float _fps;
  private float _accum;
  private int _frames;
  private float _timeleft;

  public float updateInterval
  {
    get => this._updateInterval;
    set => this._updateInterval = value;
  }

  public string formatString
  {
    get => this._formatString;
    set => this._formatString = value;
  }

  public float fps
  {
    get => this._fps;
    set => this._fps = value;
  }

  protected virtual void Update()
  {
    this._timeleft -= Time.deltaTime;
    this._accum += Time.timeScale / Time.deltaTime;
    ++this._frames;
    if ((double) this._timeleft > 0.0)
      return;
    this.fps = this._accum / (float) this._frames;
    this.text = string.Format(this.formatString, (object) this.fps);
    this._timeleft = this.updateInterval;
    this._accum = 0.0f;
    this._frames = 0;
  }

  public void UpdateFPS()
  {
    this._timeleft = 0.0f;
    this.Update();
  }
}
