using System;
using System.Runtime.Serialization;

namespace EFT.Quests
{
	// Token: 0x0200213F RID: 8511
	public class ConditionExamineItem : ConditionOneTarget
	{
		// Token: 0x060109B9 RID: 68025 RVA: 0x0022CCC1 File Offset: 0x0022AEC1
		[OnDeserialized]
		public void OnDeserialized(StreamingContext context)
		{
			base.value = 1f;
		}
	}
}
