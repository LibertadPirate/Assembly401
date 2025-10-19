using System;
using System.Runtime.Serialization;

namespace EFT.Quests
{
	// Token: 0x0200213A RID: 8506
	public class ConditionCompleteCondition : ConditionOneTarget
	{
		// Token: 0x06010999 RID: 67993 RVA: 0x0022CB3F File Offset: 0x0022AD3F
		[OnDeserialized]
		public void OnDeserialized(StreamingContext context)
		{
			base.value = 1f;
		}
	}
}
