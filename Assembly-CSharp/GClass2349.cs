using System;
using EFT;

// Token: 0x020012A0 RID: 4768
public abstract class GClass2349
{
	// Token: 0x0600987A RID: 39034 RVA: 0x001DD350 File Offset: 0x001DB550
	public static string Localized(this LocalizationKey key)
	{
		return key.ToString().Localized(null);
	}
}
