using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001420 RID: 5152
	public class CircleOfCultistsPanel : UIElement
	{
		// Token: 0x0600A57D RID: 42365 RVA: 0x004F1848 File Offset: 0x004EFA48
		public void Show(InventoryController inventoryController, AreaData areaData, ISession session)
		{
			this.areaData_0 = areaData;
			this.circleOfCultistsBehaviour_0 = (CircleOfCultistsBehaviour)this.areaData_0.Template.AreaBehaviour;
			int numberOfSlots = this.circleOfCultistsBehaviour_0.Slots.NumberOfSlots;
			this.itemSelectionCell_0 = new ItemSelectionCell[numberOfSlots];
			for (int i = 0; i < numberOfSlots; i++)
			{
				CircleOfCultistsPanel.Class1981 @class = new CircleOfCultistsPanel.Class1981();
				@class.circleOfCultistsPanel_0 = this;
				if (this._itemSelectionsTemplate == null || this == null)
				{
					return;
				}
				Item item = null;
				if (this.circleOfCultistsBehaviour_0.UsingItems.Length > i)
				{
					item = this.circleOfCultistsBehaviour_0.UsingItems[i];
				}
				@class.selector = UnityEngine.Object.Instantiate<ItemSelectionCell>(this._itemSelectionsTemplate, this._root);
				@class.selector.Show(item, new Func<Item, bool>(@class.method_0), new Action<Item>(@class.method_1), this.circleOfCultistsBehaviour_0.Slots.Filters);
				this.itemSelectionCell_0[i] = @class.selector;
				this.dictionary_0[@class.selector] = item;
				ProductionBuildAbstractClass productionBuildAbstractClass = this.areaData_0.CurrentStage.Production.Data[0];
				List<GClass2431> areaProducers = Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(this.areaData_0);
				if (!areaProducers.IsNullOrEmpty<GClass2431>())
				{
					GClass2438 gclass;
					bool itemsSetAbility = !areaProducers[0].ProducingItems.TryGetValue(productionBuildAbstractClass._id, out gclass) || gclass.AvailableForFinish;
					@class.selector.SetItemsSetAbility(itemsSetAbility);
					this.UI.AddDisposable(new Action(@class.method_2));
				}
			}
		}

		// Token: 0x0600A57E RID: 42366 RVA: 0x004F19E4 File Offset: 0x004EFBE4
		public bool method_0(ItemSelectionCell itemView, Item item)
		{
			if (item != null)
			{
				int num = Array.IndexOf<ItemSelectionCell>(this.itemSelectionCell_0, itemView);
				if (num >= 0)
				{
					Item item2 = this.dictionary_0[itemView];
					if (!Singleton<HideoutClass>.Instance.TakeItemsFromAreaSlot(this.areaData_0.Template.Type, num, item2.TemplateId, null))
					{
						itemView.SetItem(item2);
						return false;
					}
				}
			}
			if (this.dictionary_0.ContainsKey(itemView))
			{
				this.dictionary_0[itemView] = null;
			}
			return true;
		}

		// Token: 0x0600A57F RID: 42367 RVA: 0x004F1A5C File Offset: 0x004EFC5C
		public void method_1(ItemSelectionCell sender, Item selectedItem)
		{
			if (selectedItem != null)
			{
				int num = Array.IndexOf<ItemSelectionCell>(this.itemSelectionCell_0, sender);
				if (num >= 0)
				{
					Singleton<HideoutClass>.Instance.PutItemInAreaSlot(this.areaData_0.Template.Type, num, selectedItem, 1);
				}
			}
			if (this.dictionary_0.ContainsKey(sender))
			{
				this.dictionary_0[sender] = selectedItem;
			}
			Item[] installedSupplies = this.dictionary_0.Values.ToArray<Item>();
			this.circleOfCultistsBehaviour_0.InstallConsumableItems(installedSupplies);
		}

		// Token: 0x04008600 RID: 34304
		[SerializeField]
		private Transform _root;

		// Token: 0x04008601 RID: 34305
		[SerializeField]
		private ItemSelectionCell _itemSelectionsTemplate;

		// Token: 0x04008602 RID: 34306
		private AreaData areaData_0;

		// Token: 0x04008603 RID: 34307
		private CircleOfCultistsBehaviour circleOfCultistsBehaviour_0;

		// Token: 0x04008604 RID: 34308
		private ItemSelectionCell[] itemSelectionCell_0;

		// Token: 0x04008605 RID: 34309
		private readonly Dictionary<ItemSelectionCell, Item> dictionary_0 = new Dictionary<ItemSelectionCell, Item>();

		// Token: 0x02002DE4 RID: 11748
		[CompilerGenerated]
		public class Class1981
		{
			// Token: 0x06013502 RID: 79106 RVA: 0x00249BB7 File Offset: 0x00247DB7
			public bool method_0(Item itemToTest)
			{
				return this.circleOfCultistsPanel_0.method_0(this.selector, itemToTest);
			}

			// Token: 0x06013503 RID: 79107 RVA: 0x00249BCB File Offset: 0x00247DCB
			public void method_1(Item selectedItem)
			{
				this.circleOfCultistsPanel_0.method_1(this.selector, selectedItem);
			}

			// Token: 0x06013504 RID: 79108 RVA: 0x00249BDF File Offset: 0x00247DDF
			public void method_2()
			{
				this.selector.Close();
				UnityEngine.Object.Destroy(this.selector.gameObject);
				this.circleOfCultistsPanel_0.dictionary_0.Clear();
			}

			// Token: 0x0400FF87 RID: 65415
			public ItemSelectionCell selector;

			// Token: 0x0400FF88 RID: 65416
			public CircleOfCultistsPanel circleOfCultistsPanel_0;
		}
	}
}
