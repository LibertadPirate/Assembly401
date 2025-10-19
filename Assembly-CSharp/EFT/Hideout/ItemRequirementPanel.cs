using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001448 RID: 5192
	public class ItemRequirementPanel : UIElement, GInterface258, GInterface489, IDisposable
	{
		// Token: 0x0600A689 RID: 42633 RVA: 0x004F4C60 File Offset: 0x004F2E60
		public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, Requirement requirement, EAreaType areaType, bool ignoreFulfillment)
		{
			ItemRequirementPanel.Class2005 @class = new ItemRequirementPanel.Class2005();
			@class.itemRequirementPanel_0 = this;
			@class.ignoreFulfillment = ignoreFulfillment;
			@class.itemRequirement = (ItemRequirement)requirement;
			base.ShowGameObject();
			HideoutItemViewFactory itemIconViewFactory = this._itemIconViewFactory;
			ItemFactoryClass instance = Singleton<ItemFactoryClass>.Instance;
			MongoID templateId = @class.itemRequirement.TemplateId;
			int num = (int)areaType;
			itemIconViewFactory.Show(instance.GetHideoutSchemeItem(templateId, num.ToString("0"), EOwnerType.HideoutUpgrade, @class.itemRequirement.IsSpawnedInSession), inventoryController, itemUiContext);
			this.UI.AddDisposable<HideoutItemViewFactory>(this._itemIconViewFactory);
			this.UI.AddDisposable(requirement.OnFulfillmentChange.Bind(new Action(@class.method_0)));
		}

		// Token: 0x040086BA RID: 34490
		[SerializeField]
		private HideoutItemViewFactory _itemIconViewFactory;

		// Token: 0x02002E0E RID: 11790
		[CompilerGenerated]
		public class Class2005
		{
			// Token: 0x0601356E RID: 79214 RVA: 0x006C1478 File Offset: 0x006BF678
			public void method_0()
			{
				int intCount = this.itemRequirement.IntCount;
				this.itemRequirementPanel_0._itemIconViewFactory.ShowInfo(true, !this.ignoreFulfillment);
				this.itemRequirementPanel_0._itemIconViewFactory.FulfilledStatus = this.itemRequirement.Fulfilled;
				if (!this.ignoreFulfillment)
				{
					this.itemRequirementPanel_0._itemIconViewFactory.SetError(this.itemRequirement.Error);
					this.itemRequirementPanel_0._itemIconViewFactory.SetCounterText(string.Format("<color=#{2}><b>{0}</b></color>/{1}", Mathf.Clamp(this.itemRequirement.UserItemsCount, 0, intCount).FormatSeparate(" "), intCount.FormatSeparate(" "), "C5C3B2"));
					return;
				}
				this.itemRequirementPanel_0._itemIconViewFactory.SetCounterText(string.Format("<color=#{2}><b>{0}</b></color>/{1}", intCount.FormatSeparate(" "), intCount.FormatSeparate(" "), "C5C3B2"));
			}

			// Token: 0x04010021 RID: 65569
			public ItemRequirement itemRequirement;

			// Token: 0x04010022 RID: 65570
			public ItemRequirementPanel itemRequirementPanel_0;

			// Token: 0x04010023 RID: 65571
			public bool ignoreFulfillment;
		}
	}
}
