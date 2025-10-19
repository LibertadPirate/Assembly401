using System;
using EFT.InventoryLogic;
using EFT.UI;

namespace EFT
{
	// Token: 0x020012F5 RID: 4853
	public abstract class ServiceView : UIElement
	{
		// Token: 0x06009C43 RID: 40003
		public abstract bool CheckAvailable(TraderClass trader);

		// Token: 0x06009C44 RID: 40004
		public abstract void Show(TraderClass trader, Profile profile, InventoryController controller, HealthControllerClass healthController, QuestBookClass quests, GClass1638 achievements, ItemUiContext context, ISession session);

		// Token: 0x06009C45 RID: 40005 RVA: 0x001DFA87 File Offset: 0x001DDC87
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x06009C46 RID: 40006 RVA: 0x001DFA95 File Offset: 0x001DDC95
		public ServiceView()
		{
		}
	}
}
