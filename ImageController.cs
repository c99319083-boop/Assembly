// Decompiled with JetBrains decompiler
// Type: ImageController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public class ImageController : MonoBehaviour
{
  private const int KitBadgeTimeout = 10;
  private const string PlayerImageUrl = "https://cdn.soccerwiki.org/images/player/";
  private const string ClubImageUrl = "https://smimgs.com/images/logos/clubs/";
  private const string LeagueImageUrl = "https://smimgs.com/images/logos/leagues/";
  private const string CupImageUrl = "https://smimgs.com/images/logos/cups/";
  private static ImageController instance;
  [SerializeField]
  public Texture2D DefaultBadge;
  private Dictionary<string, Cache> cachedPlayerImages;
  private Dictionary<string, Cache> cachedManagerImages;
  private Dictionary<string, Cache> cachedClubImages;
  private Dictionary<string, Cache> cachedCupImages;
  private Dictionary<string, Cache> cachedLeagueImages;
  private Dictionary<string, Cache> cachedInternationalImages;
  private Sprite missingPlayerImage;
  private Sprite missingClubImage;
  private Sprite missingCreateClubImage;
  private Sprite missingCupImage;
  private string PlayerImageDirectory;
  private string ManagerImageDirectory;
  private string ClubImageDirectory;
  private string CupImageDirectory;
  private string LeagueImageDirectory;
  private string ContiCompImageDirectory;
  private string CreatedClubImageDirectory;

  private bool ImagesEnabled => true;

  private string InternationalFlagFilePath => "COUNTRYFLAGS/flag";

  public static ImageController GetInstance() => ImageController.instance;

  private void Awake()
  {
    if ((UnityEngine.Object) ImageController.instance == (UnityEngine.Object) null)
    {
      ImageController.instance = this;
      this.CreatedClubImageDirectory = Application.persistentDataPath + "/CaCBadges/";
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    }
    else
    {
      if (!((UnityEngine.Object) ImageController.instance != (UnityEngine.Object) this))
        return;
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
  }

  private void Start()
  {
    this.missingPlayerImage = UnityEngine.Resources.Load<Sprite>("noimagefound");
    this.missingClubImage = UnityEngine.Resources.Load<Sprite>("noimagefoundclub");
    this.missingCupImage = UnityEngine.Resources.Load<Sprite>("icon_league");
    this.missingCreateClubImage = UnityEngine.Resources.Load<Sprite>("SM23CaCBadgeDefault");
    this.InitialiseImageCaches();
  }

  private void InitialiseImageCaches()
  {
    this.cachedPlayerImages = new Dictionary<string, Cache>();
    this.cachedManagerImages = new Dictionary<string, Cache>();
    this.cachedClubImages = new Dictionary<string, Cache>();
    this.cachedCupImages = new Dictionary<string, Cache>();
    this.cachedLeagueImages = new Dictionary<string, Cache>();
    this.cachedInternationalImages = new Dictionary<string, Cache>();
  }

  public void ClearCachedImages()
  {
    this.ClearImagesInCache(ref this.cachedPlayerImages);
    this.ClearImagesInCache(ref this.cachedManagerImages);
    this.ClearImagesInCache(ref this.cachedClubImages);
    this.ClearImagesInCache(ref this.cachedInternationalImages);
  }

  public void ClearCachedPlayerImages()
  {
    if (this.cachedPlayerImages == null)
      return;
    this.ClearImagesInCache(ref this.cachedPlayerImages);
  }

  private void ClearImagesInCache(ref Dictionary<string, Cache> cache)
  {
    if (cache == null)
      return;
    foreach (KeyValuePair<string, Cache> keyValuePair in cache)
      UnityEngine.Object.Destroy((UnityEngine.Object) keyValuePair.Value.sprite.texture);
    cache = new Dictionary<string, Cache>();
  }

  public void ClearCaCBadgeFromCache()
  {
    string logoFilename = Club.GetLogoFilename(Game.instance.CurrentManagedClubId);
    if (!this.cachedClubImages.ContainsKey(logoFilename))
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.cachedClubImages[logoFilename].sprite.texture);
    this.cachedClubImages.Remove(logoFilename);
  }

  public void ClearOldCaCBadges()
  {
    string fileName = Game.clubData(Game.instance.CurrentManagedClubId).photoFile.FileName;
    List<string> stringList = new List<string>();
    foreach (KeyValuePair<string, Cache> cachedClubImage in this.cachedClubImages)
    {
      string key = cachedClubImage.Key;
      if ((key.Contains("CaCBadge") || string.IsNullOrEmpty(key)) && key != fileName)
        stringList.Add(key);
    }
    for (int index = 0; index < stringList.Count; ++index)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.cachedClubImages[stringList[index]].sprite.texture);
      this.cachedClubImages.Remove(stringList[index]);
    }
  }

  public void LoadGenericImage(string imageName, Image imageToChange, ImageType type)
  {
    this.StartCoroutine(this.LoadGenericImageRoutine(imageName, imageToChange, type));
  }

  private IEnumerator LoadGenericImageRoutine(
    string imageName,
    Image imageToChange,
    ImageType type)
  {
    if ((UnityEngine.Object) imageToChange != (UnityEngine.Object) null)
    {
      if (this.ImagesEnabled && !string.IsNullOrEmpty(imageName))
      {
        if (!imageName.EndsWith(".png") && !imageName.EndsWith(".jpg") && !imageName.EndsWith(".jpeg"))
        {
          imageToChange.sprite = this.LoadDefaultImage(type);
        }
        else
        {
          imageToChange.enabled = false;
          using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(imageName))
          {
            yield return (object) www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
              Texture2D content = DownloadHandlerTexture.GetContent(www);
              content.name = $"{Path.GetFileName(imageName)}_{type.ToPreComputeString()}";
              content.Apply(true, true);
              imageToChange.sprite = Sprite.Create(content, new Rect(0.0f, 0.0f, (float) content.width, (float) content.height), new Vector2(0.5f, 0.5f));
              imageToChange.enabled = true;
            }
            else
              imageToChange.sprite = this.LoadDefaultImage(type);
          }
        }
      }
      else
        imageToChange.sprite = this.LoadDefaultImage(type);
    }
  }

  private IEnumerator LoadSaveSlotClubImageRoutine(
    string imageURL,
    SaveMetadata saveMetaData,
    Image imageToChange)
  {
    using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(imageURL))
    {
      yield return (object) www.SendWebRequest();
      if (www.isNetworkError || www.isHttpError)
      {
        CrashReportLogging.LogToConsole(www.error);
        if ((UnityEngine.Object) imageToChange != (UnityEngine.Object) null)
        {
          imageToChange.sprite = this.LoadDefaultImage(ImageType.Club);
          imageToChange.color = Helpers.HexToColour(saveMetaData.PrimaryColour);
        }
      }
      else if ((UnityEngine.Object) imageToChange != (UnityEngine.Object) null)
      {
        Texture2D content = DownloadHandlerTexture.GetContent(www);
        content.wrapMode = TextureWrapMode.Clamp;
        content.name = $"{Path.GetFileName(imageURL)}_{ImageType.Club.ToPreComputeString()}";
        imageToChange.sprite = Sprite.Create(content, new Rect(0.0f, 0.0f, (float) content.width, (float) content.height), new Vector2(0.5f, 0.5f));
        imageToChange.enabled = true;
      }
      else
        this.DestroyDownloadedTexture(www);
    }
  }

  public void LoadSaveSlotClubImage(Image imageToChange, SaveMetadata saveMetaData)
  {
    string str = saveMetaData.ClubBadge;
    if (saveMetaData.CreateAClubSave)
    {
      imageToChange.sprite = this.LoadCreateClubImage(str);
    }
    else
    {
      if (CustomLogoHelper.IsCustomLogoClub(saveMetaData.WikiId, saveMetaData.DataPackID) || str == "")
        str = CustomLogoHelper.GetClubCustomLogo(saveMetaData.WikiId);
      this.StartCoroutine(this.LoadSaveSlotClubImageRoutine(str, saveMetaData, imageToChange));
    }
  }

  public async Task<Texture2D> LoadClubBadgeTexture(short clubID)
  {
    Texture2D logoTexture = (Texture2D) null;
    string uri = Club.GetLogoFilename(clubID);
    short wikiId = Game.clubData(clubID).WikiId;
    if (CustomLogoHelper.IsCustomLogoClub(wikiId) || uri == "")
      uri = CustomLogoHelper.GetClubCustomLogo(wikiId);
    UnityWebRequest www = UnityWebRequestTexture.GetTexture(uri, false);
    www.timeout = 10;
    using (www)
    {
      www.SendWebRequest();
      while (!www.isDone)
        await Task.Delay(1);
      if (!www.isNetworkError)
      {
        if (!www.isHttpError)
        {
          Texture2D content = DownloadHandlerTexture.GetContent(www);
          logoTexture = new Texture2D(content.width, content.height, content.format, false);
          logoTexture.SetPixels(content.GetPixels(), 0);
          logoTexture.Apply(true);
        }
      }
    }
    Texture2D texture2D = logoTexture;
    logoTexture = (Texture2D) null;
    www = (UnityWebRequest) null;
    return texture2D;
  }

  public async Task<Texture2D> LoadInternationalBadgeTexture(int teamID)
  {
    Texture2D logoTexture = (Texture2D) null;
    InternationalTeam internationalTeam = Game.GetInternationalTeam(teamID);
    if (internationalTeam.LogoFilename != string.Empty)
    {
      UnityWebRequest www = UnityWebRequestTexture.GetTexture(internationalTeam.LogoFilename, false);
      www.timeout = 10;
      using (www)
      {
        www.SendWebRequest();
        while (!www.isDone)
          await Task.Delay(1);
        if (!www.isNetworkError)
        {
          if (!www.isHttpError)
          {
            Texture2D content = DownloadHandlerTexture.GetContent(www);
            logoTexture = new Texture2D(content.width, content.height, content.format, false);
            logoTexture.SetPixels(content.GetPixels(), 0);
            logoTexture.Apply(true);
          }
        }
      }
      www = (UnityWebRequest) null;
    }
    Texture2D texture2D = logoTexture;
    logoTexture = (Texture2D) null;
    return texture2D;
  }

  public Texture2D GetCreateClubTexture(Texture2D targetTexture)
  {
    string fileName = Game.CurrentUserClubData.photoFile.FileName;
    if (fileName == "SM23CaCBadgeDefault")
      return UnityEngine.Resources.Load<Sprite>(fileName).texture;
    string path = $"{this.GetImageDirectory(ImageType.CreatedClub)}{fileName}.png";
    try
    {
      byte[] data = File.ReadAllBytes(path);
      targetTexture = new Texture2D(64 /*0x40*/, 64 /*0x40*/, TextureFormat.ARGB32, false);
      targetTexture.LoadImage(data);
      targetTexture.name = $"{Path.GetFileName(path)}_{ImageType.Club.ToPreComputeString()}";
    }
    catch (Exception ex)
    {
    }
    return targetTexture;
  }

  public IEnumerator LoadLeagueBadgeTexture(
    CompetitionID leagueID,
    Texture2D targetTexture,
    ImageType type)
  {
    string uri = "";
    switch (type)
    {
      case ImageType.Cup:
        uri = CupData.GetCupLogoFilename((int) leagueID);
        break;
      case ImageType.ContiComp:
        if (Game.instance.g_competitions.ContainsKey(leagueID))
        {
          uri = Game.instance.g_competitions[leagueID].LogoFilename;
          break;
        }
        break;
      default:
        uri = LeagueData.GetLogoFilename((eLeagueDataId) leagueID);
        break;
    }
    if (type == ImageType.League && leagueID != CompetitionID.None && (CustomLogoHelper.IsCustomLogoLeague((eLeagueDataId) leagueID) || uri == ""))
      uri = CustomLogoHelper.GetLeagueCustomLogo((int) leagueID);
    if (uri != "")
    {
      using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(uri, false))
      {
        yield return (object) www.SendWebRequest();
        if (!www.isNetworkError && !www.isHttpError)
        {
          Texture2D content = DownloadHandlerTexture.GetContent(www);
          targetTexture.Reinitialize(content.width, content.height, content.format, false);
          targetTexture.SetPixels(content.GetPixels(), 0);
          targetTexture.Apply(true);
        }
      }
    }
  }

  public string GetFilenameByType(int id, ImageType type)
  {
    string filenameByType = string.Empty;
    try
    {
      switch (type)
      {
        case ImageType.Player:
          filenameByType = Game.playerData(id).PhotoFileName;
          break;
        case ImageType.Club:
          filenameByType = Club.GetLogoFilename((short) id);
          break;
        case ImageType.Cup:
          filenameByType = CupData.GetCupLogoFilename(id);
          break;
        case ImageType.League:
          filenameByType = LeagueData.GetLogoFilename((eLeagueDataId) id);
          break;
        case ImageType.ContiComp:
          if (Game.instance.g_competitions.ContainsKey((CompetitionID) id))
          {
            filenameByType = Game.instance.g_competitions[(CompetitionID) id].LogoFilename;
            break;
          }
          break;
        case ImageType.CreatedClub:
          filenameByType = Game.clubData((short) id).photoFile.FileName;
          break;
        case ImageType.Manager:
          filenameByType = Game.managerData(id).PhotoFileName;
          break;
      }
    }
    catch
    {
    }
    return filenameByType;
  }

  public void LoadInternationalTeamImage(InternationalTeam internationalTeam, Image imageToChange)
  {
    if (internationalTeam == null)
      return;
    this.StartCoroutine(this.LoadInternationalTeamImageCoroutine(internationalTeam, imageToChange));
  }

  private IEnumerator LoadInternationalTeamImageCoroutine(
    InternationalTeam internationalTeam,
    Image imageToChange)
  {
    ImageController imageController = this;
    string fileName = internationalTeam.LogoFilename;
    bool flag = false;
    if (!string.IsNullOrEmpty(fileName))
    {
      yield return (object) imageController.StartCoroutine(imageController.LoadImageRoutine(fileName, imageToChange, ImageType.International, (int) internationalTeam.AssociationID));
      flag = imageController.cachedInternationalImages.ContainsKey(fileName);
    }
    if (!flag && (UnityEngine.Object) imageToChange != (UnityEngine.Object) null)
    {
      fileName = imageController.InternationalFlagFilePath + internationalTeam.Code;
      imageToChange.sprite = UnityEngine.Resources.Load<Sprite>(fileName);
    }
  }

  public void LoadImage(int id, Image imageToChange, ImageType type)
  {
    if (type == ImageType.Club && CreateClub.IsClubCreatedClub((short) id))
      type = ImageType.CreatedClub;
    if (id >= 0)
      this.StartCoroutine(this.LoadImageRoutine(ImageController.instance.GetFilenameByType(id, type), imageToChange, type, id));
    else
      imageToChange.sprite = this.LoadDefaultImage(type);
  }

  public void UnLoadImage(Sprite spriteToUnload, ImageType imageType)
  {
    Dictionary<string, Cache> imageCache = this.GetImageCache(imageType);
    if (imageCache == null)
      return;
    string key = imageCache.FirstOrDefault<KeyValuePair<string, Cache>>((Func<KeyValuePair<string, Cache>, bool>) (x => (UnityEngine.Object) x.Value.sprite == (UnityEngine.Object) spriteToUnload)).Key;
    if (key == null)
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) imageCache[key].sprite.texture);
    imageCache.Remove(key);
  }

  private IEnumerator LoadImageRoutine(
    string imageName,
    Image imageToChange,
    ImageType type,
    int id)
  {
    if (type == ImageType.Club && CreateClub.IsClubCreatedClub((short) id))
      type = ImageType.CreatedClub;
    switch (type)
    {
      case ImageType.Club:
        short wikiId = Game.clubData((short) id).WikiId;
        if (CustomLogoHelper.IsCustomLogoClub(wikiId) || imageName == "")
        {
          imageName = CustomLogoHelper.GetClubCustomLogo(wikiId);
          break;
        }
        break;
      case ImageType.League:
        if (CustomLogoHelper.IsCustomLogoLeague((eLeagueDataId) id) || imageName == "")
        {
          imageName = CustomLogoHelper.GetLeagueCustomLogo(id);
          break;
        }
        break;
      case ImageType.CreatedClub:
        imageName = Game.clubData((short) id).photoFile.FileName;
        break;
    }
    if (!string.IsNullOrEmpty(imageName) && this.ImagesEnabled)
    {
      string imageUrl = imageName;
      Dictionary<string, Cache> imageCache = this.GetImageCache(type);
      string defaultUrl = this.GetDefaultURL(type);
      if (imageUrl.EndsWith(".gif") || string.IsNullOrEmpty(imageName))
      {
        imageToChange.sprite = this.LoadDefaultImage(type);
        if (type == ImageType.Club)
          imageToChange.color = Club.GetHomePrimaryColour((short) id);
      }
      else
      {
        bool flag1 = imageCache != null && imageCache.ContainsKey(imageName);
        if (type == ImageType.CreatedClub && CreateClub.CaCBadgeIsDirty)
          flag1 = false;
        bool flag2 = false;
        string path = "";
        if (!flag1 && imageUrl.EndsWith(".png"))
        {
          path = this.GetImageFilePath(type, imageUrl, id);
          flag2 = File.Exists(path);
        }
        bool flag3 = false;
        if (flag1 | flag2)
        {
          if (flag1)
          {
            imageToChange.sprite = imageCache[imageName].sprite;
            imageToChange.enabled = true;
            flag3 = true;
          }
          else
          {
            try
            {
              Texture2D texture = ES2.LoadImage(path);
              texture.Apply(true, true);
              texture.name = $"{Path.GetFileName(imageName)}_{type.ToPreComputeString()}";
              imageToChange.sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, (float) texture.width, (float) texture.height), new Vector2(0.5f, 0.5f));
              flag3 = true;
              if (imageCache != null)
              {
                if (!imageCache.ContainsKey(imageName))
                  Cache.AddImageToCache(imageName, DateTime.Now, imageToChange.sprite, imageCache);
              }
            }
            catch (Exception ex)
            {
            }
          }
          if (type == ImageType.Club)
          {
            if (imageName == defaultUrl)
              imageToChange.color = Club.GetHomePrimaryColour((short) id);
            else
              imageToChange.color = Color.white;
          }
        }
        if (!flag3)
        {
          imageToChange.enabled = false;
          if (type != ImageType.CreatedClub)
          {
            bool flag4;
            using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(imageUrl))
            {
              yield return (object) www.SendWebRequest();
              if (www.isNetworkError || www.isHttpError)
              {
                if ((UnityEngine.Object) imageToChange != (UnityEngine.Object) null)
                {
                  imageToChange.sprite = this.LoadDefaultImage(type);
                  imageToChange.enabled = true;
                  if (type == ImageType.Club)
                    imageToChange.color = Club.GetHomePrimaryColour((short) id);
                }
                flag4 = false;
              }
              else
              {
                if ((UnityEngine.Object) imageToChange != (UnityEngine.Object) null)
                {
                  if (!imageUrl.EndsWith(".png") && !imageUrl.EndsWith(".jpg") && !imageUrl.EndsWith(".jpeg"))
                  {
                    imageToChange.sprite = this.LoadDefaultImage(type);
                    if (type == ImageType.Club)
                      imageToChange.color = Club.GetHomePrimaryColour((short) id);
                  }
                  else if (imageCache != null && imageCache.ContainsKey(imageName))
                  {
                    imageToChange.sprite = imageCache[imageName].sprite;
                    imageToChange.enabled = true;
                    if (type == ImageType.Club)
                      imageToChange.color = Color.white;
                    this.DestroyDownloadedTexture(www);
                  }
                  else
                  {
                    Texture2D content = DownloadHandlerTexture.GetContent(www);
                    content.name = $"{Path.GetFileName(imageName)}_{type.ToPreComputeString()}";
                    content.wrapMode = TextureWrapMode.Clamp;
                    string imageDirectory = this.GetImageDirectory(type);
                    if (imageUrl.EndsWith(".png"))
                    {
                      if (!string.IsNullOrEmpty(imageDirectory))
                      {
                        try
                        {
                          string imageFilePath = this.GetImageFilePath(type, imageUrl, id);
                          if (!string.IsNullOrEmpty(imageFilePath))
                            ES2.SaveImage(content, imageFilePath);
                        }
                        catch (Exception ex)
                        {
                        }
                      }
                    }
                    content.Apply(true, true);
                    imageToChange.sprite = Sprite.Create(content, new Rect(0.0f, 0.0f, (float) content.width, (float) content.height), new Vector2(0.5f, 0.5f));
                    imageToChange.enabled = true;
                    if (type == ImageType.Club)
                      imageToChange.color = Color.white;
                    if (imageCache != null && !imageCache.ContainsKey(imageName))
                      Cache.AddImageToCache(imageName, DateTime.Now, imageToChange.sprite, imageCache);
                  }
                }
                else
                  this.DestroyDownloadedTexture(www);
                flag4 = false;
              }
            }
            return flag4;
          }
          Sprite clubImage = this.LoadCreateClubImage(imageName);
          imageToChange.sprite = clubImage;
          imageToChange.enabled = true;
          if (imageCache.ContainsKey(imageName))
            imageCache[imageName].sprite = clubImage;
        }
      }
      imageUrl = (string) null;
      imageCache = (Dictionary<string, Cache>) null;
    }
    else
    {
      imageToChange.sprite = this.LoadDefaultImage(type);
      if (type == ImageType.Club)
        imageToChange.color = Club.GetHomePrimaryColour((short) id);
    }
  }

  private void DestroyDownloadedTexture(UnityWebRequest uwr)
  {
    Texture2D content = DownloadHandlerTexture.GetContent(uwr);
    content.name = "To Delete";
    content.Apply(true, true);
    UnityEngine.Object.Destroy((UnityEngine.Object) content);
  }

  private string GetImageFilePath(ImageType type, string imageURL, int id)
  {
    if (type == ImageType.Generic)
      return imageURL;
    if (type == ImageType.Club)
    {
      Club club;
      if (!((UnityEngine.Object) App.instance != (UnityEngine.Object) null) || id == -1 || !Game.instance.g_ClubData.TryGetValue((int) (short) id, out club))
        return "";
      id = (int) club.WikiId;
    }
    if (type == ImageType.Player)
    {
      PlayerData playerData;
      if (!((UnityEngine.Object) App.instance != (UnityEngine.Object) null) || !Game.instance.g_PlayerData.TryGetValue(id, out playerData))
        return "";
      id = playerData.WikiId;
    }
    if (type == ImageType.CreatedClub)
      return this.GetImageDirectory(type) + Game.clubData((short) id).photoFile.FileName;
    return imageURL.Contains("/dfl/") ? $"{this.GetImageDirectory(type)}{id.ToString()}-dfl.png" : $"{this.GetImageDirectory(type)}{id.ToString()}.png";
  }

  private string GetImageDirectory(ImageType type)
  {
    string imageDirectory;
    switch (type)
    {
      case ImageType.Player:
        imageDirectory = this.PlayerImageDirectory;
        break;
      case ImageType.Club:
        imageDirectory = this.ClubImageDirectory;
        break;
      case ImageType.Cup:
        imageDirectory = this.CupImageDirectory;
        break;
      case ImageType.League:
        imageDirectory = this.LeagueImageDirectory;
        break;
      case ImageType.ContiComp:
        imageDirectory = this.ContiCompImageDirectory;
        break;
      case ImageType.CreatedClub:
        imageDirectory = this.CreatedClubImageDirectory;
        break;
      case ImageType.Manager:
        imageDirectory = this.ManagerImageDirectory;
        break;
      default:
        imageDirectory = (string) null;
        break;
    }
    return imageDirectory;
  }

  private Dictionary<string, Cache> GetImageCache(ImageType type)
  {
    Dictionary<string, Cache> imageCache;
    switch (type)
    {
      case ImageType.Player:
        imageCache = this.cachedPlayerImages;
        break;
      case ImageType.Club:
      case ImageType.CreatedClub:
        imageCache = this.cachedClubImages;
        break;
      case ImageType.Cup:
      case ImageType.ContiComp:
        imageCache = this.cachedCupImages;
        break;
      case ImageType.League:
        imageCache = this.cachedLeagueImages;
        break;
      case ImageType.International:
        imageCache = this.cachedInternationalImages;
        break;
      case ImageType.Manager:
        imageCache = this.cachedManagerImages;
        break;
      default:
        imageCache = (Dictionary<string, Cache>) null;
        break;
    }
    return imageCache;
  }

  private string GetDefaultURL(ImageType type)
  {
    string defaultUrl;
    switch (type)
    {
      case ImageType.Player:
        defaultUrl = "https://cdn.soccerwiki.org/images/player/";
        break;
      case ImageType.Club:
        defaultUrl = "https://smimgs.com/images/logos/clubs/";
        break;
      case ImageType.Cup:
      case ImageType.ContiComp:
        defaultUrl = "https://smimgs.com/images/logos/cups/";
        break;
      case ImageType.League:
        defaultUrl = "https://smimgs.com/images/logos/leagues/";
        break;
      default:
        defaultUrl = (string) null;
        break;
    }
    return defaultUrl;
  }

  public void Clear() => TrophyImageController.GetInstance().Clear();

  public void SetupImageCacheDirectories(int dataPackId)
  {
    string str = $"{Application.persistentDataPath + "/Images/"}{dataPackId.ToString()}/";
    this.PlayerImageDirectory = str + "Players/";
    this.ManagerImageDirectory = str + "Managers/";
    this.ClubImageDirectory = str + "Clubs/";
    this.CupImageDirectory = str + "Cups/";
    this.LeagueImageDirectory = str + "Leagues/";
    this.ContiCompImageDirectory = str + "ContiComp/";
  }

  public void DeleteImageCacheDirectories()
  {
    string path = Application.persistentDataPath + "/Images/";
    if (!Directory.Exists(path))
      return;
    Directory.Delete(path, true);
  }

  public Sprite LoadDefaultImage(ImageType imageType)
  {
    Sprite sprite;
    switch (imageType)
    {
      case ImageType.Player:
      case ImageType.Manager:
        sprite = this.missingPlayerImage;
        break;
      case ImageType.Club:
      case ImageType.International:
        sprite = this.missingClubImage;
        break;
      case ImageType.Cup:
      case ImageType.League:
      case ImageType.ContiComp:
      case ImageType.InternationalCup:
        sprite = this.missingCupImage;
        break;
      case ImageType.CreatedClub:
        sprite = this.missingCreateClubImage;
        break;
      default:
        sprite = this.missingPlayerImage;
        break;
    }
    return sprite;
  }

  public Sprite LoadUserManagerImage()
  {
    Sprite sprite;
    return this.TryLoadManagerCreationImage(out sprite) ? sprite : this.LoadDefaultImage(ImageType.Manager);
  }

  private bool TryLoadManagerCreationImage(out Sprite sprite)
  {
    string path = $"{Application.persistentDataPath}/ManagerCreation/{Save.saveUID}.png";
    try
    {
      byte[] data = File.ReadAllBytes(path);
      Texture2D texture2D = new Texture2D(64 /*0x40*/, 64 /*0x40*/, TextureFormat.ARGB32, false);
      texture2D.LoadImage(data);
      texture2D.name = Path.GetFileName(path);
      sprite = Sprite.Create(texture2D, new Rect(0.0f, 0.0f, (float) texture2D.width, (float) texture2D.height), new Vector2(0.5f, 0.5f));
      return true;
    }
    catch (Exception ex)
    {
    }
    sprite = (Sprite) null;
    return false;
  }

  public Sprite LoadCreateClubImage(string fileName)
  {
    Cache cache;
    if (!CreateClub.CaCBadgeIsDirty && this.cachedClubImages != null && this.cachedClubImages.TryGetValue(fileName, out cache))
      return cache.sprite;
    string path = $"{this.CreatedClubImageDirectory}{fileName}.png";
    try
    {
      byte[] data = File.ReadAllBytes(path);
      Texture2D texture2D = new Texture2D(64 /*0x40*/, 64 /*0x40*/, TextureFormat.ARGB32, false, true);
      texture2D.LoadImage(data);
      texture2D.name = $"{Path.GetFileName(path)}_{ImageType.Club.ToPreComputeString()}";
      Sprite sprite = Sprite.Create(texture2D, new Rect(0.0f, 0.0f, (float) texture2D.width, (float) texture2D.height), new Vector2(0.5f, 0.5f));
      this.AddToCache(fileName, sprite, this.cachedClubImages);
      return sprite;
    }
    catch (Exception ex)
    {
    }
    CreateClub.CaCBadgeIsDirty = false;
    return this.LoadDefaultImage(ImageType.CreatedClub);
  }

  public async Task<Sprite> LoadInternationalCupImage(int competitionId)
  {
    ResourceRequest resourceRequest = UnityEngine.Resources.LoadAsync<Sprite>($"Trophies/International/IntCup{competitionId}");
    UnityEngine.Object @object = await resourceRequest;
    Sprite sprite = !(resourceRequest.asset != (UnityEngine.Object) null) ? this.LoadDefaultImage(ImageType.InternationalCup) : resourceRequest.asset as Sprite;
    resourceRequest = (ResourceRequest) null;
    return sprite;
  }

  private void AddToCache(string imageUrl, Sprite sprite, Dictionary<string, Cache> imageCache)
  {
    if (imageCache == null || imageCache.ContainsKey(imageUrl))
      return;
    Cache.AddImageToCache(imageUrl, DateTime.Now, sprite, imageCache);
  }
}
