// Decompiled with JetBrains decompiler
// Type: RenderTextureGenerator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Camera))]
public class RenderTextureGenerator : MonoBehaviour
{
  private bool isRequestPending;
  private bool isCameraPrepared;
  private List<RenderTextureGenerator.RequestTicket> pendingRequests = new List<RenderTextureGenerator.RequestTicket>();
  private RenderTextureGenerator.RequestTicket activeTicket;
  private bool isRenderTexCreated;
  private CustomRenderTexture renderTex;
  private Camera renderCamera;
  private Canvas renderCanvas;
  private Text renderText;

  private void Awake()
  {
    this.renderCamera = this.GetComponent<Camera>();
    this.renderCanvas = this.GetComponentInChildren<Canvas>();
    this.renderText = this.renderCanvas.GetComponentInChildren<Text>();
  }

  private void Update()
  {
    if (!this.isRequestPending)
      return;
    if (this.isCameraPrepared)
    {
      this.renderCamera.Render();
      this.isCameraPrepared = false;
      this.PopulateTexture(this.activeTicket);
      this.pendingRequests.RemoveAt(0);
    }
    if (this.pendingRequests.Count == 0)
    {
      this.isRequestPending = false;
    }
    else
    {
      this.activeTicket = this.pendingRequests[0];
      this.PrepareNewTexture(this.activeTicket);
      this.PrepareCanvas(this.activeTicket);
    }
  }

  public void RequestTexture(
    string outputText,
    int[] dimensions,
    Texture2D output,
    Color textColour,
    bool useOutline,
    Color outlineColour)
  {
    this.isRequestPending = true;
    this.pendingRequests.Add(new RenderTextureGenerator.RequestTicket(outputText, dimensions, output, textColour, useOutline, outlineColour));
  }

  private void PrepareNewTexture(RenderTextureGenerator.RequestTicket ticket)
  {
    if (!this.isRenderTexCreated)
    {
      this.renderTex = new CustomRenderTexture(ticket.dimensions[0], ticket.dimensions[1], RenderTextureFormat.Default, RenderTextureReadWrite.sRGB);
      this.renderTex.autoGenerateMips = false;
      this.renderTex.initializationMode = CustomRenderTextureUpdateMode.OnDemand;
      this.renderTex.updateMode = CustomRenderTextureUpdateMode.OnDemand;
      this.renderCamera.targetTexture = (RenderTexture) this.renderTex;
      this.isRenderTexCreated = true;
    }
    this.isCameraPrepared = true;
  }

  private void PrepareCanvas(RenderTextureGenerator.RequestTicket ticket)
  {
    this.renderText.text = ticket.text;
    this.renderText.color = ticket.textColour;
    Outline component = this.renderText.GetComponent<Outline>();
    component.enabled = ticket.useOutline;
    component.effectColor = ticket.outlineColour;
  }

  private void PopulateTexture(RenderTextureGenerator.RequestTicket ticket)
  {
    RenderTexture.active = (RenderTexture) this.renderTex;
    ticket.output.Reinitialize(this.renderTex.width, this.renderTex.height, this.renderTex.graphicsFormat, true);
    ticket.output.ReadPixels(new Rect(0.0f, 0.0f, (float) this.renderTex.width, (float) this.renderTex.height), 0, 0);
    ticket.output.Apply(true);
  }

  public class RequestTicket
  {
    public Texture2D output;
    public string text;
    public int[] dimensions;
    public Color textColour = Color.white;
    public bool useOutline = true;
    public Color outlineColour = Color.black;

    public RequestTicket(
      string text,
      int[] dimensions,
      Texture2D output,
      Color textColour,
      bool useOutline,
      Color outlineColour)
    {
      this.text = text;
      this.dimensions = dimensions;
      this.output = output;
      this.textColour = textColour;
      this.useOutline = useOutline;
      this.outlineColour = outlineColour;
    }
  }
}
