using System;
using EFT.InventoryLogic;

namespace EFT.GameTriggers
{
	// Token: 0x02001BFA RID: 7162
	public interface ITriggerRequirement : IDisposable
	{
		// Token: 0x0600D944 RID: 55620
		void Start();

		// Token: 0x0600D945 RID: 55621
		bool Check(InventoryController inventoryController, SkillManager skillManager);

		// Token: 0x0600D946 RID: 55622
		bool TryRedeem(InventoryController inventoryController, SkillManager skillManager);
	}
}
