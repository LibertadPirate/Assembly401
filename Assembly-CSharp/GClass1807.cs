using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000F96 RID: 3990
public class GClass1807
{
	// Token: 0x06007CAA RID: 31914 RVA: 0x0046C148 File Offset: 0x0046A348
	public GClass2347 ConvertToLocale()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, string> keyValuePair in this.menu)
		{
			try
			{
				dictionary.Add(keyValuePair.Key, keyValuePair.Value);
			}
			catch (ArgumentException)
			{
				Debug.LogError("<b>Locale</b>. Trying to add duplicate: " + keyValuePair.Key);
			}
		}
		return new GClass2347(dictionary);
	}

	// Token: 0x040069DF RID: 27103
	public Dictionary<string, string> menu;
}
