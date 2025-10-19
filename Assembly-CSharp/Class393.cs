using System;
using Comfort.Common;

// Token: 0x02000F91 RID: 3985
public class Class393 : LoggerClass
{
	// Token: 0x06007C8A RID: 31882 RVA: 0x001CB288 File Offset: 0x001C9488
	public static void Setup()
	{
		Singleton<Class393>.Create(new Class393());
	}

	// Token: 0x17001249 RID: 4681
	// (get) Token: 0x06007C8B RID: 31883 RVA: 0x001CB294 File Offset: 0x001C9494
	public static Class393 Instance
	{
		get
		{
			return Singleton<Class393>.Instance;
		}
	}

	// Token: 0x06007C8C RID: 31884 RVA: 0x001CB29B File Offset: 0x001C949B
	public Class393() : base("surprises", LoggerMode.Add, false)
	{
	}

	// Token: 0x040069D3 RID: 27091
	[NonSerialized]
	public const string String_0 = "surprises";
}
