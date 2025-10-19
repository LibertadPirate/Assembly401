using System;
using AnimationEventSystem;

// Token: 0x02000D7C RID: 3452
public abstract class GClass1453
{
	// Token: 0x060069FA RID: 27130 RVA: 0x001BE90F File Offset: 0x001BCB0F
	public static string GetCSharpParamName(this EAnimationEventParamType paramType)
	{
		if (paramType == EAnimationEventParamType.None)
		{
			return null;
		}
		if (paramType == EAnimationEventParamType.Boolean)
		{
			return "bool";
		}
		if (paramType == EAnimationEventParamType.Int32)
		{
			return "int";
		}
		if (paramType == EAnimationEventParamType.Float)
		{
			return "float";
		}
		if (paramType == EAnimationEventParamType.String)
		{
			return "string";
		}
		return null;
	}
}
