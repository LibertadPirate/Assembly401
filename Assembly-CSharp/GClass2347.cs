using System;
using System.Collections.Generic;

// Token: 0x0200129D RID: 4765
public class GClass2347 : Dictionary<string, string>
{
	// Token: 0x06009866 RID: 39014 RVA: 0x001DD238 File Offset: 0x001DB438
	public GClass2347(IDictionary<string, string> other) : base(other, StringComparer.OrdinalIgnoreCase)
	{
	}

	// Token: 0x06009867 RID: 39015 RVA: 0x004C4A2C File Offset: 0x004C2C2C
	public void Merge(GClass2347 another)
	{
		foreach (KeyValuePair<string, string> keyValuePair in another)
		{
			base[keyValuePair.Key] = keyValuePair.Value;
		}
	}
}
