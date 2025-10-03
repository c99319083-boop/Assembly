// Decompiled with JetBrains decompiler
// Type: FSG.Utilities.Crypto
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

#nullable disable
namespace FSG.Utilities;

public sealed class Crypto
{
  private readonly object cryptLock = new object();
  private readonly string pw;
  private readonly byte[] salt;
  private Aes aes;
  private ICryptoTransform currentEncryptor;
  private ICryptoTransform currentDecryptor;

  private ICryptoTransform encryptor
  {
    get
    {
      if (this.currentEncryptor == null || !this.currentEncryptor.CanReuseTransform)
        this.currentEncryptor = this.aes.CreateEncryptor();
      return this.currentEncryptor;
    }
  }

  private ICryptoTransform decryptor
  {
    get
    {
      if (this.currentDecryptor == null || !this.currentDecryptor.CanReuseTransform)
        this.currentDecryptor = this.aes.CreateDecryptor();
      return this.currentDecryptor;
    }
  }

  public Crypto(string pw, string salt)
  {
    if (salt.Length != 20)
      throw new Exception("Invalid salt length. Must be 20");
    this.pw = pw;
    this.salt = Encoding.ASCII.GetBytes(salt);
    Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(this.pw, this.salt);
    this.aes = (Aes) new AesManaged();
    this.aes.Key = rfc2898DeriveBytes.GetBytes(this.aes.KeySize / 8);
    this.aes.IV = rfc2898DeriveBytes.GetBytes(this.aes.BlockSize / 8);
  }

  public byte[] Encrypt(byte[] input)
  {
    lock (this.cryptLock)
    {
      using (MemoryStream memoryStream = new MemoryStream())
      {
        using (CryptoStream cryptoStream = new CryptoStream((Stream) memoryStream, this.encryptor, CryptoStreamMode.Write))
          cryptoStream.Write(input, 0, input.Length);
        return memoryStream.ToArray();
      }
    }
  }

  public byte[] Decrypt(byte[] input)
  {
    lock (this.cryptLock)
    {
      using (MemoryStream memoryStream = new MemoryStream())
      {
        using (CryptoStream cryptoStream = new CryptoStream((Stream) memoryStream, this.decryptor, CryptoStreamMode.Write))
          cryptoStream.Write(input, 0, input.Length);
        return memoryStream.ToArray();
      }
    }
  }
}
