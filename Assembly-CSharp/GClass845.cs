using System;
using System.Net;
using ComponentAce.Compression.Libs.zlib;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x020006AA RID: 1706
public class GClass845 : WebClient
{
	// Token: 0x0600387C RID: 14460 RVA: 0x0019C5E5 File Offset: 0x0019A7E5
	public GClass845()
	{
		base.Headers.Add("Content-Type", "application/json");
	}

	// Token: 0x0600387D RID: 14461 RVA: 0x0019C614 File Offset: 0x0019A814
	public override WebRequest GetWebRequest(Uri address)
	{
		WebRequest webRequest = base.GetWebRequest(address);
		webRequest.Timeout = this.Timeout;
		return webRequest;
	}

	// Token: 0x0600387E RID: 14462 RVA: 0x0034DD24 File Offset: 0x0034BF24
	public new string UploadString(string address, string data, string method = "POST")
	{
		string result;
		try
		{
			if (this.ZipTraffic)
			{
				result = SimpleZlib.Decompress(base.UploadData(address, method, SimpleZlib.CompressToBytes(data, 9, null)), null);
			}
			else
			{
				result = base.UploadString(address, data);
			}
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("Can't upload string to '{0}', exception occured: {1}", new object[]
			{
				address,
				ex.Message
			});
			throw;
		}
		return result;
	}

	// Token: 0x0600387F RID: 14463 RVA: 0x0034DD90 File Offset: 0x0034BF90
	public new string DownloadString(string address)
	{
		string result;
		try
		{
			if (this.ZipTraffic)
			{
				byte[] array = base.DownloadData(address);
				result = Pooled9LevelZLib.DecompressNonAlloc(array, array.Length, null);
			}
			else
			{
				result = base.DownloadString(address);
			}
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("Can't Download String from '{0}', exception occured: {1}", new object[]
			{
				address,
				ex.Message
			});
			throw;
		}
		return result;
	}

	// Token: 0x06003880 RID: 14464 RVA: 0x0034DDF4 File Offset: 0x0034BFF4
	public T ParseDataFromJson<T>(string json)
	{
		JToken jtoken = JObject.Parse(json)["data"];
		if (jtoken == null)
		{
			Debug.LogError("Can't parse data from json");
			return default(T);
		}
		return jtoken.ToObject<T>();
	}

	// Token: 0x06003881 RID: 14465 RVA: 0x0034DE30 File Offset: 0x0034C030
	public int ParseErrorCodeFromJson(string json)
	{
		JObject jobject = JObject.Parse(json);
		if (jobject["err"] == null)
		{
			Debug.LogError("Can't parse error code from json");
			return -1;
		}
		return jobject["err"].Value<int>();
	}

	// Token: 0x04002C6E RID: 11374
	public int Timeout = 30000;

	// Token: 0x04002C6F RID: 11375
	public bool ZipTraffic = true;
}
