using System;
using System.IO;
using UnityEngine;

// Token: 0x020007A7 RID: 1959
public abstract class GClass930
{
	// Token: 0x06004168 RID: 16744 RVA: 0x001A328F File Offset: 0x001A148F
	public static void ClearIconCache()
	{
		if (Directory.Exists(GClass930.Path))
		{
			Directory.Delete(GClass930.Path, true);
			Debug.Log("Icon cache cleared successfully");
			return;
		}
		Debug.Log("Cache has been already cleared");
	}

	// Token: 0x040034F7 RID: 13559
	public static readonly string Path = System.IO.Path.Combine(Application.temporaryCachePath, "Icon Cache");
}
