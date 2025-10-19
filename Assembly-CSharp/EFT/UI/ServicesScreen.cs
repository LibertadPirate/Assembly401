using System;
using EFT.HealthSystem;
using EFT.InventoryLogic;

namespace EFT.UI
{
	// Token: 0x02001F11 RID: 7953
	public class ServicesScreen : UIElement
	{
		// Token: 0x0600F4BE RID: 62654 RVA: 0x005E5424 File Offset: 0x005E3624
		public void Show(TraderClass trader, Profile profile, InventoryController inventoryController, IHealthController healthController, QuestBookClass quests, GClass1638 achievements, ItemUiContext context, ISession session)
		{
			base.ShowGameObject();
			Profile.ETraderType key;
			ServiceView serviceView;
			if (Profile.TraderInfo.TraderIdToType.TryGetValue(trader.Id, out key) && this.Services.TryGetValue(key, out serviceView))
			{
				this.serviceView_0 = serviceView;
				this.serviceView_0.Show(trader, profile, inventoryController, (HealthControllerClass)healthController, quests, achievements, context, session);
				return;
			}
		}

		// Token: 0x0600F4BF RID: 62655 RVA: 0x005E5488 File Offset: 0x005E3688
		public bool CheckAvailableServices(TraderClass trader, ESessionMode sessionMode)
		{
			Profile.ETraderType etraderType;
			Profile.TraderInfo.TraderIdToType.TryGetValue(trader.Id, out etraderType);
			ServiceView serviceView;
			return (etraderType != Profile.ETraderType.ArenaManager || sessionMode != ESessionMode.Pve || trader.Settings.CanTransferItemsFromPve) && this.Services.TryGetValue(etraderType, out serviceView);
		}

		// Token: 0x0600F4C0 RID: 62656 RVA: 0x0021CB8F File Offset: 0x0021AD8F
		public override void Close()
		{
			this.serviceView_0.Close();
			base.Close();
		}

		// Token: 0x0400BB90 RID: 48016
		public ServicesScreen.ServicesDictionary Services = new ServicesScreen.ServicesDictionary();

		// Token: 0x0400BB91 RID: 48017
		private ServiceView serviceView_0;

		// Token: 0x0200360D RID: 13837
		[Serializable]
		public class ServicesDictionary : SerializableEnumDictionary<Profile.ETraderType, ServiceView>
		{
		}
	}
}
