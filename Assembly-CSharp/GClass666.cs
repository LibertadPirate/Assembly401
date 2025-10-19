using System;
using System.Collections.Generic;
using System.IO;
using EFT;
using UnityEngine;

// Token: 0x02000563 RID: 1379
public class GClass666
{
	// Token: 0x06002CAA RID: 11434 RVA: 0x001946A5 File Offset: 0x001928A5
	public static void AILog(string log, UnityEngine.Object context = null)
	{
		if (LoggingSettings.Instance.AILogging)
		{
			if (context == null)
			{
				Debug.Log(log);
				return;
			}
			Debug.Log(log, context);
		}
	}

	// Token: 0x06002CAB RID: 11435 RVA: 0x00327B14 File Offset: 0x00325D14
	public static void WriteLog(BotOwner owner, string log)
	{
		if (GClass842.DisabledForNow)
		{
			return;
		}
		if (!LoggingSettings.Instance.AILogging)
		{
			return;
		}
		if (owner == null)
		{
			return;
		}
		if (!Application.isEditor)
		{
			return;
		}
		string path = Application.streamingAssetsPath + owner.name;
		if (!File.Exists(path))
		{
			StreamWriter streamWriter = new StreamWriter(path);
			streamWriter.AutoFlush = true;
			GClass666.Dictionary_0.Add(owner.name, streamWriter);
		}
		StreamWriter streamWriter2;
		if (GClass666.Dictionary_0.TryGetValue(owner.name, out streamWriter2))
		{
			log += "\n";
			streamWriter2.Write(log);
		}
	}

	// Token: 0x040023C4 RID: 9156
	[NonSerialized]
	public static Dictionary<string, StreamWriter> Dictionary_0 = new Dictionary<string, StreamWriter>(10);
}
