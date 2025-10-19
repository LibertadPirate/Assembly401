using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

// Token: 0x02000F5F RID: 3935
public class GClass721 : LoggerClass
{
	// Token: 0x06007B02 RID: 31490 RVA: 0x004666A8 File Offset: 0x004648A8
	public static void Setup(LoggerMode mode, bool logApplicationMessages = true)
	{
		Singleton<GClass721>.Create(new GClass721(mode, logApplicationMessages));
		foreach (KeyValuePair<LogType, StackTraceLogType> keyValuePair in GClass721.Dictionary_0)
		{
			GClass721.Dictionary_1[keyValuePair.Key] = Application.GetStackTraceLogType(keyValuePair.Key);
			Application.SetStackTraceLogType(keyValuePair.Key, keyValuePair.Value);
		}
	}

	// Token: 0x06007B03 RID: 31491 RVA: 0x001CA5DC File Offset: 0x001C87DC
	public static void Stop()
	{
		Singleton<GClass721>.Instance.Boolean_0 = true;
	}

	// Token: 0x06007B04 RID: 31492 RVA: 0x001CA5E9 File Offset: 0x001C87E9
	public static void Continue()
	{
		Singleton<GClass721>.Instance.Boolean_0 = false;
	}

	// Token: 0x170011DD RID: 4573
	// (get) Token: 0x06007B05 RID: 31493 RVA: 0x001CA5F6 File Offset: 0x001C87F6
	// (set) Token: 0x06007B06 RID: 31494 RVA: 0x001CA5FE File Offset: 0x001C87FE
	public bool Boolean_0 { get; set; }

	// Token: 0x06007B07 RID: 31495 RVA: 0x00466730 File Offset: 0x00464930
	public GClass721(LoggerMode mode, bool logApplicationMessages) : base("Export", mode, logApplicationMessages)
	{
	}

	// Token: 0x06007B08 RID: 31496 RVA: 0x00466788 File Offset: 0x00464988
	public static void Release()
	{
		if (Singleton<GClass721>.Instantiated)
		{
			GClass721 instance = Singleton<GClass721>.Instance;
			Singleton<GClass721>.Release(instance);
			instance.Dispose();
			foreach (KeyValuePair<LogType, StackTraceLogType> keyValuePair in GClass721.Dictionary_1)
			{
				Application.SetStackTraceLogType(keyValuePair.Key, keyValuePair.Value);
			}
		}
	}

	// Token: 0x06007B09 RID: 31497 RVA: 0x00466800 File Offset: 0x00464A00
	public override void LogFormat(LogType logType, string format, params object[] args)
	{
		if (this.Boolean_0)
		{
			return;
		}
		if (args.Length != 0)
		{
			string text = args[0].ToString();
			for (int i = 0; i < this.String_1.Length; i++)
			{
				string value = this.String_1[i];
				if (text.Contains(value))
				{
					return;
				}
			}
		}
		base.LogFormat(logType, format, args);
	}

	// Token: 0x040067CF RID: 26575
	[NonSerialized]
	public const string String_0 = "Export";

	// Token: 0x040067D0 RID: 26576
	[NonSerialized]
	public string[] String_1 = new string[]
	{
		"Material doesn't have a",
		"SpeedTree materials need to be regenerated.",
		"no culling manager registred on this scene",
		"GetObject failed to find Object for Library Representation",
		"This MeshCollider requires the mesh () to be marked as readable in order to be usable with the given transform.",
		"MecanimDataWasBuilt()"
	};

	// Token: 0x040067D1 RID: 26577
	[NonSerialized]
	public static Dictionary<LogType, StackTraceLogType> Dictionary_0 = new Dictionary<LogType, StackTraceLogType>
	{
		{
			LogType.Assert,
			StackTraceLogType.Full
		},
		{
			LogType.Error,
			StackTraceLogType.Full
		},
		{
			LogType.Exception,
			StackTraceLogType.Full
		},
		{
			LogType.Warning,
			StackTraceLogType.Full
		},
		{
			LogType.Log,
			StackTraceLogType.None
		}
	};

	// Token: 0x040067D2 RID: 26578
	[NonSerialized]
	public static Dictionary<LogType, StackTraceLogType> Dictionary_1 = new Dictionary<LogType, StackTraceLogType>();

	// Token: 0x040067D3 RID: 26579
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;
}
