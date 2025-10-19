using System;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020006C9 RID: 1737
public abstract class GClass868
{
	// Token: 0x060039C4 RID: 14788 RVA: 0x00351340 File Offset: 0x0034F540
	public static bool TryGetEndpointPath(this string url, out string result)
	{
		Match match = Regex.Match(url, "https?://[^/]+/(.+)");
		if (match.Success)
		{
			string value = match.Groups[1].Value;
			result = value.Replace("/", "-");
			return true;
		}
		result = null;
		return false;
	}

	// Token: 0x060039C5 RID: 14789 RVA: 0x0035138C File Offset: 0x0034F58C
	public static void SaveAsJson(this object obj, string fileName)
	{
		try
		{
			File.WriteAllText(Application.dataPath + "/" + fileName + ".json", obj.ToPrettyJson(Array.Empty<JsonConverter>()));
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("SaveAsJson failed: {0}", arg));
		}
	}
}
