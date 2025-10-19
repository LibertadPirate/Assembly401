using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EFC RID: 7932
	public class ServicesListView : UIElement
	{
		// Token: 0x0600F3F2 RID: 62450 RVA: 0x005E2534 File Offset: 0x005E0734
		public void Show(TraderClass trader, Profile profile, InventoryController inventoryController, IHealthController healthController, QuestBookClass quests, ItemUiContext context, ISession session)
		{
			ServicesListView.Class3092 @class = new ServicesListView.Class3092();
			@class.trader = trader;
			@class.servicesListView_0 = this;
			base.ShowGameObject();
			List<ServicesListView.ServiceInfo> list = this._possibleServices.Where(new Func<ServicesListView.ServiceInfo, bool>(@class.method_0)).ToList<ServicesListView.ServiceInfo>();
			if (list.Count <= 0)
			{
				return;
			}
			GClass3822<ServicesListView.ServiceInfo, ServiceListItem> source = this.UI.AddViewList<ServicesListView.ServiceInfo, ServiceListItem>(list, this._serviceItemTemplate, this._serviceListContainer, new Action<ServicesListView.ServiceInfo, ServiceListItem>(@class.method_1));
			this.method_0(source.First<KeyValuePair<ServicesListView.ServiceInfo, ServiceListItem>>().Value);
		}

		// Token: 0x0600F3F3 RID: 62451 RVA: 0x005E25BC File Offset: 0x005E07BC
		public bool CheckAvailableServices(TraderClass trader)
		{
			ServicesListView.Class3093 @class = new ServicesListView.Class3093();
			@class.trader = trader;
			return this._possibleServices.Any(new Func<ServicesListView.ServiceInfo, bool>(@class.method_0));
		}

		// Token: 0x0600F3F4 RID: 62452 RVA: 0x005E25F0 File Offset: 0x005E07F0
		public void method_0(ServiceListItem serviceItem)
		{
			if (this.serviceListItem_0 != null)
			{
				if (serviceItem == this.serviceListItem_0)
				{
					return;
				}
				this.serviceListItem_0.ServiceInfo.ServiceView.Close();
				this.serviceListItem_0.UpdateView(false);
				this.serviceListItem_0.ServiceInfo.ServiceView.Hide();
			}
			serviceItem.UpdateView(true);
			this.serviceListItem_0 = serviceItem;
		}

		// Token: 0x0400BAE5 RID: 47845
		[SerializeField]
		private RectTransform _serviceListContainer;

		// Token: 0x0400BAE6 RID: 47846
		[SerializeField]
		private ServiceListItem _serviceItemTemplate;

		// Token: 0x0400BAE7 RID: 47847
		[SerializeField]
		private ServicesListView.ServiceInfo[] _possibleServices;

		// Token: 0x0400BAE8 RID: 47848
		private ServiceListItem serviceListItem_0;

		// Token: 0x020035EB RID: 13803
		[Serializable]
		public class ServiceInfo
		{
			// Token: 0x04011B78 RID: 72568
			public string Name;

			// Token: 0x04011B79 RID: 72569
			public Sprite IconBackground;

			// Token: 0x04011B7A RID: 72570
			public Sprite Icon;

			// Token: 0x04011B7B RID: 72571
			public ServiceView ServiceView;
		}

		// Token: 0x020035EC RID: 13804
		[CompilerGenerated]
		public class Class3092
		{
			// Token: 0x06014FF0 RID: 86000 RVA: 0x0025C1D1 File Offset: 0x0025A3D1
			public bool method_0(ServicesListView.ServiceInfo info)
			{
				return info.ServiceView.CheckAvailable(this.trader);
			}

			// Token: 0x06014FF1 RID: 86001 RVA: 0x0025C1E4 File Offset: 0x0025A3E4
			public void method_1(ServicesListView.ServiceInfo service, ServiceListItem serviceView)
			{
				serviceView.Init(new Action<ServiceListItem>(this.servicesListView_0.method_0), service);
			}

			// Token: 0x04011B7C RID: 72572
			public TraderClass trader;

			// Token: 0x04011B7D RID: 72573
			public ServicesListView servicesListView_0;
		}

		// Token: 0x020035ED RID: 13805
		[CompilerGenerated]
		public class Class3093
		{
			// Token: 0x06014FF3 RID: 86003 RVA: 0x0025C206 File Offset: 0x0025A406
			public bool method_0(ServicesListView.ServiceInfo info)
			{
				return info.ServiceView.CheckAvailable(this.trader);
			}

			// Token: 0x04011B7E RID: 72574
			public TraderClass trader;
		}
	}
}
