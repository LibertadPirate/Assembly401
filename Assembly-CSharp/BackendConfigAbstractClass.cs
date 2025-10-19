using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000512 RID: 1298
public abstract class BackendConfigAbstractClass
{
	// Token: 0x06002AD1 RID: 10961 RVA: 0x0019322F File Offset: 0x0019142F
	static BackendConfigAbstractClass()
	{
		Assert.raiseExceptions = true;
	}

	// Token: 0x17000748 RID: 1864
	// (get) Token: 0x06002AD2 RID: 10962 RVA: 0x00321B14 File Offset: 0x0031FD14
	public static string BackendUrl
	{
		get
		{
			if (!BackendConfigAbstractClass.String_0.IsNullOrEmpty<char>())
			{
				return BackendConfigAbstractClass.String_0;
			}
			if (EFTBackendSettings.Instance)
			{
				BackendConfigAbstractClass.String_0 = EFTBackendSettings.Instance.SelectedBackendUrl;
			}
			else
			{
				BackendConfigAbstractClass.String_0 = ((BackendConfigAbstractClass.Config == null || BackendConfigAbstractClass.Config.BackendUrl.IsNullOrEmpty<char>()) ? "https://prod.escapefromtarkov.com" : BackendConfigAbstractClass.Config.BackendUrl);
			}
			return BackendConfigAbstractClass.String_0;
		}
	}

	// Token: 0x17000749 RID: 1865
	// (get) Token: 0x06002AD3 RID: 10963 RVA: 0x00193241 File Offset: 0x00191441
	public static string BackendCacheDir
	{
		get
		{
			return Application.dataPath + "/../cache/";
		}
	}

	// Token: 0x1700074A RID: 1866
	// (get) Token: 0x06002AD4 RID: 10964 RVA: 0x00193252 File Offset: 0x00191452
	public static string ConfigFilePath
	{
		get
		{
			return Application.dataPath + "/../client.config.json";
		}
	}

	// Token: 0x1700074B RID: 1867
	// (get) Token: 0x06002AD6 RID: 10966 RVA: 0x0019326B File Offset: 0x0019146B
	// (set) Token: 0x06002AD5 RID: 10965 RVA: 0x00193263 File Offset: 0x00191463
	public static ApplicationConfigClass Config { get; set; }

	// Token: 0x06002AD7 RID: 10967 RVA: 0x00321B84 File Offset: 0x0031FD84
	public static bool LoadApplicationConfig(ApplicationConfigClass @default = null)
	{
		if (BackendConfigAbstractClass.Config != null)
		{
			return false;
		}
		if (!File.Exists(BackendConfigAbstractClass.ConfigFilePath))
		{
			BackendConfigAbstractClass.Config = @default;
			return false;
		}
		bool result;
		try
		{
			BackendConfigAbstractClass.Config = File.ReadAllText(BackendConfigAbstractClass.ConfigFilePath).ParseJsonTo(Array.Empty<JsonConverter>());
			result = true;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			BackendConfigAbstractClass.Config = @default;
			result = false;
		}
		return result;
	}

	// Token: 0x06002AD8 RID: 10968 RVA: 0x00193272 File Offset: 0x00191472
	public static string smethod_0()
	{
		if (File.Exists(BackendConfigAbstractClass.ConfigFilePath))
		{
			return File.ReadAllText(BackendConfigAbstractClass.ConfigFilePath);
		}
		if (BackendConfigAbstractClass.Config == null)
		{
			return new ApplicationConfigClass().ToJson(Array.Empty<JsonConverter>());
		}
		return BackendConfigAbstractClass.Config.ToJson(Array.Empty<JsonConverter>());
	}

	// Token: 0x06002AD9 RID: 10969 RVA: 0x00321BEC File Offset: 0x0031FDEC
	public static void smethod_1(JObject jObject, string commandKey, string commandValue)
	{
		string propertyName = commandKey;
		string commandKey2 = string.Empty;
		if (commandKey.Contains("__"))
		{
			int num = commandKey.IndexOf("__", StringComparison.Ordinal);
			propertyName = commandKey.Substring(0, num);
			commandKey2 = commandKey.Substring(num + 2);
		}
		JToken jtoken;
		if (!jObject.TryGetValue(propertyName, out jtoken))
		{
			return;
		}
		JObject jobject = jtoken as JObject;
		if (jobject != null)
		{
			BackendConfigAbstractClass.smethod_1(jobject, commandKey2, commandValue);
			return;
		}
		JProperty jproperty = jtoken.Parent as JProperty;
		if (jproperty != null)
		{
			jproperty.Value = commandValue;
		}
	}

	// Token: 0x06002ADA RID: 10970 RVA: 0x00321C70 File Offset: 0x0031FE70
	public static ApplicationConfigClass MergeConfigWith(GClass1676 commandLine)
	{
		JObject jobject = JObject.Parse(BackendConfigAbstractClass.smethod_0());
		foreach (KeyValuePair<string, string> keyValuePair in commandLine.ParsedArgs)
		{
			string text;
			string text2;
			keyValuePair.Deconstruct(out text, out text2);
			string commandKey = text;
			string commandValue = text2;
			BackendConfigAbstractClass.smethod_1(jobject, commandKey, commandValue);
		}
		BackendConfigAbstractClass.Config = JsonConvert.SerializeObject(jobject).ParseJsonTo(Array.Empty<JsonConverter>());
		return BackendConfigAbstractClass.Config;
	}

	// Token: 0x0400221E RID: 8734
	public const string DEFAULT_BACKEND_URL = "https://prod.escapefromtarkov.com";

	// Token: 0x0400221F RID: 8735
	public static readonly GClass639 GitVersion = new GClass639();

	// Token: 0x04002220 RID: 8736
	[NonSerialized]
	public static string String_0;

	// Token: 0x04002221 RID: 8737
	[CompilerGenerated]
	[NonSerialized]
	public static ApplicationConfigClass ApplicationConfigClass;
}
