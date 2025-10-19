using System;
using EFT;
using EFT.Quests;

// Token: 0x02002119 RID: 8473
public abstract class GClass3998
{
	// Token: 0x060108F7 RID: 67831 RVA: 0x006312CC File Offset: 0x0062F4CC
	public static Condition GetConditionCounterTemplate(this IConditional conditional, MongoID counterId)
	{
		foreach (GClass1631 gclass in conditional.Conditions.Values)
		{
			foreach (Condition condition in gclass)
			{
				if (counterId == condition.id)
				{
					return condition;
				}
			}
		}
		throw new Exception(string.Format("condition with id {0} not found", counterId));
	}
}
