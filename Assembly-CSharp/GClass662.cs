using System;

// Token: 0x02000560 RID: 1376
public abstract class GClass662<T> where T : class, new()
{
	// Token: 0x17000799 RID: 1945
	// (get) Token: 0x06002C99 RID: 11417 RVA: 0x0019458E File Offset: 0x0019278E
	public static T Instance
	{
		get
		{
			T result;
			if ((result = GClass662<T>.Gparam_0) == null)
			{
				result = (GClass662<T>.Gparam_0 = Activator.CreateInstance<T>());
			}
			return result;
		}
	}

	// Token: 0x06002C9A RID: 11418 RVA: 0x001945A9 File Offset: 0x001927A9
	public GClass662()
	{
	}

	// Token: 0x040023BE RID: 9150
	[NonSerialized]
	public static T Gparam_0;
}
