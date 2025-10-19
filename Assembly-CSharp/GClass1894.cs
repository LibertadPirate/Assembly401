using System;
using EFT;

// Token: 0x02001009 RID: 4105
public abstract class GClass1894
{
	// Token: 0x06007F50 RID: 32592 RVA: 0x004738FC File Offset: 0x00471AFC
	public static float ToTimeFlow(this ETimeFlowType timeFlowType)
	{
		switch (timeFlowType)
		{
		case ETimeFlowType.x0:
			return 0f;
		case ETimeFlowType.x0_14:
			return 1f;
		case ETimeFlowType.x0_25:
			return 1.75f;
		case ETimeFlowType.x0_5:
			return 3.5f;
		case ETimeFlowType.x1:
			return 7f;
		case ETimeFlowType.x2:
			return 14f;
		case ETimeFlowType.x4:
			return 28f;
		case ETimeFlowType.x8:
			return 56f;
		default:
			return 1f;
		}
	}
}
