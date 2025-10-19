using System;
using System.Collections.Generic;

// Token: 0x02000EC7 RID: 3783
public abstract class GClass1663
{
	// Token: 0x06007482 RID: 29826 RVA: 0x00453FF8 File Offset: 0x004521F8
	public static void Release<T>(this IEnumerable<DependencyGraphClass<T>.GClass1661> tokens) where T : GInterface161
	{
		foreach (DependencyGraphClass<T>.GClass1661 gclass in tokens)
		{
			gclass.Release();
		}
	}
}
