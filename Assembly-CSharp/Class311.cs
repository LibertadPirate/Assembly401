using System;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x02000526 RID: 1318
public abstract class Class311
{
	// Token: 0x06002B52 RID: 11090 RVA: 0x003242F8 File Offset: 0x003224F8
	public static GClass648 smethod_0([CanBeNull] this Class310 cache, string url)
	{
		try
		{
			string text = (cache != null) ? cache.Load(url) : null;
			if (text != null)
			{
				return text.ParseJsonTo(Array.Empty<JsonConverter>());
			}
		}
		catch (Exception)
		{
		}
		return null;
	}
}
