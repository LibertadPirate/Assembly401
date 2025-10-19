using System;
using EFT.Quests;

// Token: 0x02002131 RID: 8497
public abstract class GClass4017
{
	// Token: 0x0601096A RID: 67946 RVA: 0x00632FA4 File Offset: 0x006311A4
	public static bool Compare(this ECompareMethod compareMethod, double comparer, double value)
	{
		bool result;
		switch (compareMethod)
		{
		case ECompareMethod.MoreOrEqual:
			result = (comparer >= value);
			break;
		case ECompareMethod.Equal:
			result = comparer.ApproxEquals(value);
			break;
		case ECompareMethod.NotEqual:
			result = !comparer.ApproxEquals(value);
			break;
		case ECompareMethod.More:
			result = (comparer > value);
			break;
		case ECompareMethod.Less:
			result = (comparer < value);
			break;
		case ECompareMethod.LessOrEqual:
			result = (comparer <= value);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return result;
	}
}
