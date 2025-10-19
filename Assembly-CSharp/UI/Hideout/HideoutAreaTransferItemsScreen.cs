using System;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI.Screens;

namespace UI.Hideout
{
	// Token: 0x020009D6 RID: 2518
	public class HideoutAreaTransferItemsScreen : AbstractHideoutAreaTransferItemsScreen<HideoutAreaTransferItemsScreen.GClass3902, HideoutAreaTransferItemsScreen>
	{
		// Token: 0x06005269 RID: 21097 RVA: 0x001AEF30 File Offset: 0x001AD130
		public override void Show(HideoutAreaTransferItemsScreen.GClass3902 controller)
		{
			base.Show(controller.AreaData, controller.InventoryController, true, controller.Session);
		}

		// Token: 0x02002625 RID: 9765
		public class GClass3902 : BaseHideoutAreaTransferItemsScreen<HideoutAreaTransferItemsScreen.GClass3902, HideoutAreaTransferItemsScreen>.GClass3901
		{
			// Token: 0x060118CA RID: 71882 RVA: 0x0023699A File Offset: 0x00234B9A
			public GClass3902(AreaData areaData, InventoryController inventoryController, ISession session) : base(areaData, inventoryController, session)
			{
			}

			// Token: 0x17002DE9 RID: 11753
			// (get) Token: 0x060118CB RID: 71883 RVA: 0x002369A5 File Offset: 0x00234BA5
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17002DEA RID: 11754
			// (get) Token: 0x060118CC RID: 71884 RVA: 0x002369A8 File Offset: 0x00234BA8
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x060118CD RID: 71885 RVA: 0x002369AB File Offset: 0x00234BAB
			public override void CloseAction(bool moveForward)
			{
				base.AreaData = this.Gparam_0._selectedAreaData;
				base.CloseAction(moveForward);
			}
		}
	}
}
