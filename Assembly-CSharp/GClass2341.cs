using System;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001288 RID: 4744
public abstract class GClass2341
{
	// Token: 0x06009708 RID: 38664 RVA: 0x004C1664 File Offset: 0x004BF864
	public static GClass648 Download(string url, CancellationToken token)
	{
		GClass648 result;
		using (GClass845 gclass = new GClass845
		{
			Encoding = Encoding.UTF8,
			ZipTraffic = true
		})
		{
			string text;
			try
			{
				text = gclass.DownloadString(url);
			}
			catch (Exception message)
			{
				Debug.LogError(message);
				return null;
			}
			if (!token.IsCancellationRequested)
			{
				try
				{
					return text.ParseJsonTo(Array.Empty<JsonConverter>());
				}
				catch (Exception)
				{
					Debug.LogError("Critical error. Response:" + text);
					return null;
				}
			}
			result = null;
		}
		return result;
	}
}
