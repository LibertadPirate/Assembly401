using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;
using ComponentAce.Compression.Libs.zlib;
using UnityEngine;

// Token: 0x02000525 RID: 1317
public class Class310 : GInterface17, IDisposable
{
	// Token: 0x17000758 RID: 1880
	// (get) Token: 0x06002B4B RID: 11083 RVA: 0x0019374E File Offset: 0x0019194E
	public Class310.Class387 Class387_0 { get; }

	// Token: 0x06002B4C RID: 11084 RVA: 0x00193756 File Offset: 0x00191956
	public Class310(string dir)
	{
		this.String_0 = dir;
		this.Class387_0 = new Class310.Class387();
	}

	// Token: 0x06002B4D RID: 11085 RVA: 0x00324020 File Offset: 0x00322220
	public string method_0(string url)
	{
		string md5Hash = Class304.GetMd5Hash(url);
		return this.String_0 + md5Hash;
	}

	// Token: 0x06002B4E RID: 11086 RVA: 0x00324040 File Offset: 0x00322240
	public bool Exists(string url)
	{
		try
		{
			return File.Exists(this.method_0(url));
		}
		catch (Exception e)
		{
			this.Class387_0.LogException(e);
		}
		return false;
	}

	// Token: 0x06002B4F RID: 11087 RVA: 0x00324080 File Offset: 0x00322280
	public string Load(string url)
	{
		try
		{
			string text = this.method_0(url);
			this.Class387_0.LogInfo("BackendCache.Load File name: {0}, URL: {1}", new object[]
			{
				text,
				url
			});
			if (File.Exists(text))
			{
				this.Class387_0.LogInfo("BackendCache.Load File name: {0} - exists", new object[]
				{
					text
				});
				byte[] array = File.ReadAllBytes(text);
				this.Class387_0.LogInfo("BackendCache.Load File name: {0} , read bytes: {1}", new object[]
				{
					text,
					array.Length
				});
				for (int i = 0; i < array.Length; i++)
				{
					array[i] ^= 13;
				}
				this.Class387_0.LogInfo("BackendCache.Load File name: {0} , bytes decoded: {1}", new object[]
				{
					text,
					array.Length
				});
				string text2 = Pooled9LevelZLib.DecompressNonAlloc(array, array.Length, null);
				this.Class387_0.LogInfo("BackendCache.Load File name: {0} , decompressed, string length: {1}", new object[]
				{
					text,
					text2.Length
				});
				return text2;
			}
			this.Class387_0.LogInfo("BackendCache.Load File name: {0} - NOT exists", new object[]
			{
				text
			});
		}
		catch (Exception e)
		{
			this.Class387_0.LogException(e);
		}
		return null;
	}

	// Token: 0x06002B50 RID: 11088 RVA: 0x003241C8 File Offset: 0x003223C8
	public void Save(string url, string data)
	{
		try
		{
			if (!Directory.Exists(this.String_0))
			{
				Directory.CreateDirectory(this.String_0);
			}
			string text = this.method_0(url);
			this.Class387_0.LogInfo("BackendCache.Save File name: {0}, URL: {1}", new object[]
			{
				text,
				url
			});
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			if (string.IsNullOrEmpty(data))
			{
				Debug.LogError("Attempting to save empty cash file url: " + url);
			}
			else
			{
				byte[] array = ArrayPool<byte>.Shared.Rent(data.Length + 16);
				int num = Pooled9LevelZLib.CompressToBytesNonAlloc(data, array, null);
				this.Class387_0.LogInfo("BackendCache.Compressed File name: {0}, URL: {1} Bytes to write {2}", new object[]
				{
					text,
					url,
					num
				});
				for (int i = 0; i < num; i++)
				{
					array[i] ^= 13;
				}
				using (FileStream fileStream = File.Open(text, FileMode.OpenOrCreate))
				{
					fileStream.Write(array, 0, num);
				}
				ArrayPool<byte>.Shared.Return(array, false);
			}
		}
		catch (Exception e)
		{
			this.Class387_0.LogException(e);
		}
	}

	// Token: 0x06002B51 RID: 11089 RVA: 0x00193770 File Offset: 0x00191970
	public void Dispose()
	{
		Class310.Class387 class387_ = this.Class387_0;
		if (class387_ == null)
		{
			return;
		}
		class387_.Dispose();
	}

	// Token: 0x0400228B RID: 8843
	[CompilerGenerated]
	[NonSerialized]
	public Class310.Class387 Class387_0_1;

	// Token: 0x0400228C RID: 8844
	[NonSerialized]
	public string String_0;

	// Token: 0x0200230A RID: 8970
	public class Class387 : LoggerClass
	{
		// Token: 0x06010FCB RID: 69579 RVA: 0x00230CA1 File Offset: 0x0022EEA1
		public Class387() : base("backendCache", LoggerMode.Add, false)
		{
		}
	}
}
