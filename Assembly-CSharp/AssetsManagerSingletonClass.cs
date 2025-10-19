using System;
using Comfort.Common;

// Token: 0x02000F93 RID: 3987
public class AssetsManagerSingletonClass : Singleton<IAssetsManager>
{
	// Token: 0x1700124B RID: 4683
	// (get) Token: 0x06007C98 RID: 31896 RVA: 0x001CB2FC File Offset: 0x001C94FC
	// (set) Token: 0x06007C99 RID: 31897 RVA: 0x001CB303 File Offset: 0x001C9503
	public static IAssetsManager Manager
	{
		get
		{
			return Singleton<IAssetsManager>.Instance;
		}
		set
		{
			Singleton<IAssetsManager>.Create(value);
		}
	}
}
