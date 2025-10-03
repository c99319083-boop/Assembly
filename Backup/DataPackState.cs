// Decompiled with JetBrains decompiler
// Type: DataPackState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class DataPackState
{
  private DataPackStateSave dataPackSave;

  public DataPackState()
  {
    this.dataPackSave = new DataPackStateSave();
    this.SetDefaults();
    this.Restore();
  }

  public int GetCurrentPackID() => (int) UserManagerProfileController.GetDataPackID();

  public string GetCurrentPackName() => UserManagerProfileController.GetDataPackName();

  public string GetCurrentPackURL() => UserManagerProfileController.GetDataPackUrl();

  public ForceDataPackSelectionStatus GetForceDataPackSelectionStatus()
  {
    return UserManagerProfileController.GetDataPackStatus();
  }

  public bool GetIsGermanUser() => this.dataPackSave.IsGermanUser;

  public void SetDataPack(int id, string name, string url)
  {
    this.dataPackSave.CurrentPackID = id;
    this.dataPackSave.CurrentPackName = name;
    this.dataPackSave.CurrentPackURL = url;
    if (id == 11)
      this.dataPackSave.CurrentPackName = Translation.GetText("defaultpack");
    this.Persist();
  }

  public void SetForceDataPackSelectionStatus(ForceDataPackSelectionStatus val)
  {
    this.dataPackSave.ShouldForceDataPackSelection = val;
    this.Persist();
  }

  public void SetIsGermanUser()
  {
    this.dataPackSave.IsGermanUser = true;
    this.Persist();
  }

  private void SetDefaults()
  {
    this.dataPackSave.CurrentPackID = 11;
    this.dataPackSave.CurrentPackName = Translation.GetText("defaultpack");
    this.dataPackSave.ShouldForceDataPackSelection = ForceDataPackSelectionStatus.Undecided;
  }

  private void Restore()
  {
    DataPackStateSave dataPackStateSave = PlayerPrefsSerializer.Load<DataPackStateSave>("prefdatapacksave");
    if (dataPackStateSave == null)
      return;
    this.dataPackSave.CurrentPackID = dataPackStateSave.CurrentPackID;
    this.dataPackSave.CurrentPackName = dataPackStateSave.CurrentPackName;
    this.dataPackSave.ShouldForceDataPackSelection = dataPackStateSave.ShouldForceDataPackSelection;
    this.dataPackSave.IsGermanUser = dataPackStateSave.IsGermanUser;
    this.dataPackSave.CurrentPackURL = dataPackStateSave.CurrentPackURL;
  }

  private void Persist()
  {
    PlayerPrefsSerializer.Save("prefdatapacksave", (object) this.dataPackSave);
  }
}
