using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ComponentAce.Compression.Libs.zlib;
using Newtonsoft.Json;

// Token: 0x0200052A RID: 1322
public class Class312
{
	// Token: 0x06002B55 RID: 11093 RVA: 0x0032433C File Offset: 0x0032253C
	public static Class312 CreateFromLegacyParams(LegacyParamsStruct legacyParams)
	{
		string[] array = legacyParams.Url.Replace("https://", "").Split(new char[]
		{
			'/'
		}, 2);
		string backendName = array[0];
		string backendMethod = "/" + array[1];
		return new Class312
		{
			BackendName = backendName,
			BackendMethod = backendMethod,
			FallbackBackendNames = null,
			ShouldUseCache = legacyParams.UseCache,
			OverrideCacheId = legacyParams.CacheId,
			DefaultObjectInCaseOfCache = legacyParams.DefaultObjectInCaseOfCache,
			Params = legacyParams.Params,
			Retries = legacyParams.Retries,
			TimeoutSeconds = ((legacyParams.TimeoutSeconds > 0) ? legacyParams.TimeoutSeconds : LegacyParamsStruct.DefaultTimeoutSeconds),
			HandlingMode = legacyParams.HandlingMode,
			RunInMainThread = legacyParams.RunInMainThread
		};
	}

	// Token: 0x17000759 RID: 1881
	// (get) Token: 0x06002B56 RID: 11094 RVA: 0x00193792 File Offset: 0x00191992
	// (set) Token: 0x06002B57 RID: 11095 RVA: 0x0019379A File Offset: 0x0019199A
	public long RequestId { get; set; }

	// Token: 0x1700075A RID: 1882
	// (get) Token: 0x06002B58 RID: 11096 RVA: 0x001937A3 File Offset: 0x001919A3
	// (set) Token: 0x06002B59 RID: 11097 RVA: 0x001937AB File Offset: 0x001919AB
	public ETransportProtocolType ProtocolType { get; set; }

	// Token: 0x1700075B RID: 1883
	// (get) Token: 0x06002B5A RID: 11098 RVA: 0x00324410 File Offset: 0x00322610
	public uint? Crc
	{
		get
		{
			GClass648 gclass648_ = this.Gclass648_0;
			if (gclass648_ == null)
			{
				return null;
			}
			return new uint?(gclass648_.crc);
		}
	}

	// Token: 0x1700075C RID: 1884
	// (get) Token: 0x06002B5B RID: 11099 RVA: 0x001937B4 File Offset: 0x001919B4
	public GClass648 CachedResponse
	{
		get
		{
			return this.Gclass648_0;
		}
	}

	// Token: 0x1700075D RID: 1885
	// (get) Token: 0x06002B5C RID: 11100 RVA: 0x001937BC File Offset: 0x001919BC
	public bool CacheValidationConfigured
	{
		get
		{
			return this.Gclass648_0 != null;
		}
	}

	// Token: 0x1700075E RID: 1886
	// (get) Token: 0x06002B5D RID: 11101 RVA: 0x001937C7 File Offset: 0x001919C7
	public byte[] Data
	{
		get
		{
			return this.Byte_0;
		}
	}

	// Token: 0x1700075F RID: 1887
	// (get) Token: 0x06002B5E RID: 11102 RVA: 0x001937CF File Offset: 0x001919CF
	public string ParamsJsonText
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x17000760 RID: 1888
	// (get) Token: 0x06002B5F RID: 11103 RVA: 0x001937D7 File Offset: 0x001919D7
	public string MainURLNamePath
	{
		get
		{
			return this.BackendName + this.BackendMethod;
		}
	}

	// Token: 0x17000761 RID: 1889
	// (get) Token: 0x06002B60 RID: 11104 RVA: 0x001937EA File Offset: 0x001919EA
	public string MainURLFull
	{
		get
		{
			return Class312.TransportPrefixes[this.ProtocolType] + this.MainURLNamePath;
		}
	}

	// Token: 0x17000762 RID: 1890
	// (get) Token: 0x06002B61 RID: 11105 RVA: 0x0032443C File Offset: 0x0032263C
	public string CurSelectedURLNamePath
	{
		get
		{
			if (this.Byte_3 == 0)
			{
				return this.MainURLNamePath;
			}
			return ((this.Byte_1 == 0) ? this.BackendName : this.FallbackBackendNames[(int)(this.Byte_1 - 1)]) + this.BackendMethod + string.Format("?retry={0}", this.Byte_3);
		}
	}

	// Token: 0x17000763 RID: 1891
	// (get) Token: 0x06002B62 RID: 11106 RVA: 0x00193807 File Offset: 0x00191A07
	public string CurSelectedURLFull
	{
		get
		{
			return Class312.TransportPrefixes[this.ProtocolType] + this.CurSelectedURLNamePath;
		}
	}

	// Token: 0x17000764 RID: 1892
	// (get) Token: 0x06002B63 RID: 11107 RVA: 0x00193824 File Offset: 0x00191A24
	public byte CurrentRetryCycle
	{
		get
		{
			return this.Byte_2;
		}
	}

	// Token: 0x17000765 RID: 1893
	// (get) Token: 0x06002B64 RID: 11108 RVA: 0x0019382C File Offset: 0x00191A2C
	public string CacheID
	{
		get
		{
			if (!this.ShouldUseCache)
			{
				return null;
			}
			return this.OverrideCacheId ?? this.BackendMethod;
		}
	}

	// Token: 0x06002B65 RID: 11109 RVA: 0x00193848 File Offset: 0x00191A48
	public void SetupIdAndProtocol(long id, ETransportProtocolType protocol)
	{
		this.RequestId = id;
		this.ProtocolType = protocol;
	}

	// Token: 0x06002B66 RID: 11110 RVA: 0x00324498 File Offset: 0x00322698
	public void SetupCacheValidation(Class310 cache)
	{
		if (!this.ShouldUseCache)
		{
			return;
		}
		this.Ginterface17_0 = cache;
		GClass648 gclass = cache.smethod_0(this.CacheID);
		if (gclass != null)
		{
			this.Gclass648_0 = gclass;
		}
	}

	// Token: 0x06002B67 RID: 11111 RVA: 0x003244CC File Offset: 0x003226CC
	public void SetupDataBlock(bool zipped)
	{
		this.String_0 = ((this.Params != null) ? this.Params.ToJson(Array.Empty<JsonConverter>()) : "");
		this.Byte_0 = (zipped ? SimpleZlib.CompressToBytes(this.String_0, 9, null) : Encoding.UTF8.GetBytes(this.String_0));
	}

	// Token: 0x06002B68 RID: 11112 RVA: 0x00193858 File Offset: 0x00191A58
	public void SaveResponseToCache(string responseJsonData)
	{
		if (!this.ShouldUseCache)
		{
			throw new Exception("BackendRequestData: request ShouldUseCache is false, but you try to cache response for some reason!");
		}
		this.Ginterface17_0.Save(this.CacheID, responseJsonData);
	}

	// Token: 0x06002B69 RID: 11113 RVA: 0x00324528 File Offset: 0x00322728
	public void IncreaseRetryIndex()
	{
		this.Byte_3 += 1;
		if (this.FallbackBackendNames != null && this.FallbackBackendNames.Length != 0)
		{
			this.Byte_1 += 1;
			int num = 1 + this.FallbackBackendNames.Length;
			if ((int)this.Byte_1 >= num)
			{
				this.Byte_1 = 0;
				this.Byte_2 += 1;
			}
			return;
		}
		this.Byte_2 += 1;
	}

	// Token: 0x04002298 RID: 8856
	public static readonly Dictionary<ETransportProtocolType, string> TransportPrefixes = new Dictionary<ETransportProtocolType, string>
	{
		{
			ETransportProtocolType.HTTPS,
			"https://"
		},
		{
			ETransportProtocolType.WSS,
			"wss://"
		}
	};

	// Token: 0x04002299 RID: 8857
	public string BackendName;

	// Token: 0x0400229A RID: 8858
	public string BackendMethod;

	// Token: 0x0400229B RID: 8859
	public string[] FallbackBackendNames;

	// Token: 0x0400229C RID: 8860
	public bool ShouldUseCache;

	// Token: 0x0400229D RID: 8861
	public string OverrideCacheId;

	// Token: 0x0400229E RID: 8862
	public object DefaultObjectInCaseOfCache;

	// Token: 0x0400229F RID: 8863
	public object Params;

	// Token: 0x040022A0 RID: 8864
	public byte? Retries;

	// Token: 0x040022A1 RID: 8865
	public int TimeoutSeconds;

	// Token: 0x040022A2 RID: 8866
	public ERequestHandlingMode HandlingMode;

	// Token: 0x040022A3 RID: 8867
	public bool RunInMainThread;

	// Token: 0x040022A4 RID: 8868
	[NonSerialized]
	public GClass648 Gclass648_0;

	// Token: 0x040022A5 RID: 8869
	[NonSerialized]
	public GInterface17 Ginterface17_0;

	// Token: 0x040022A6 RID: 8870
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x040022A7 RID: 8871
	[NonSerialized]
	public string String_0 = "";

	// Token: 0x040022A8 RID: 8872
	[NonSerialized]
	public byte Byte_1;

	// Token: 0x040022A9 RID: 8873
	[NonSerialized]
	public byte Byte_2;

	// Token: 0x040022AA RID: 8874
	[NonSerialized]
	public byte Byte_3;

	// Token: 0x040022AB RID: 8875
	[CompilerGenerated]
	[NonSerialized]
	public long Long_0;

	// Token: 0x040022AC RID: 8876
	[CompilerGenerated]
	[NonSerialized]
	public ETransportProtocolType EtransportProtocolType_0;
}
