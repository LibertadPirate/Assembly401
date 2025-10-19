using System;
using System.Reflection;

// Token: 0x02000F8C RID: 3980
public abstract class GClass1801
{
	// Token: 0x06007C76 RID: 31862 RVA: 0x001CB1ED File Offset: 0x001C93ED
	public static bool Validate()
	{
		return GClass1801.smethod_0();
	}

	// Token: 0x06007C77 RID: 31863 RVA: 0x001CB1F4 File Offset: 0x001C93F4
	public static bool smethod_0()
	{
		return !MethodBase.GetCurrentMethod().Name.Equals("MethodToCheck");
	}

	// Token: 0x040069C5 RID: 27077
	[NonSerialized]
	public const string String_0 = "MethodToCheck";
}
