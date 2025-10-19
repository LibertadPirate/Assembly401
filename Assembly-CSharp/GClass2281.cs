using System;
using EFT;

// Token: 0x020011F5 RID: 4597
public abstract class GClass2281
{
	// Token: 0x06009045 RID: 36933 RVA: 0x001D88C4 File Offset: 0x001D6AC4
	public static bool IsNullOrEmpty(this ResourceKey key)
	{
		return key == null || key.IsEmpty();
	}
}
