using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001426 RID: 5158
	[UsedImplicitly]
	public class FuelSupplyPanel : AbstractPanel<List<HideoutControllerClass>>
	{
		// Token: 0x170018B2 RID: 6322
		// (get) Token: 0x0600A591 RID: 42385 RVA: 0x001E5E5D File Offset: 0x001E405D
		public IHideoutConsumer IHideoutConsumer
		{
			get
			{
				return this.gclass2447_0 as IHideoutConsumer;
			}
		}

		// Token: 0x0600A592 RID: 42386 RVA: 0x004F1EC4 File Offset: 0x004F00C4
		public override Task ShowContents()
		{
			FuelSupplyPanel.Struct676 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.fuelSupplyPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<FuelSupplyPanel.Struct676>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A593 RID: 42387 RVA: 0x004F1F08 File Offset: 0x004F0108
		public Task method_1(IHideoutConsumer consumer)
		{
			FuelSupplyPanel.Struct675 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.fuelSupplyPanel_0 = this;
			@struct.consumer = consumer;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<FuelSupplyPanel.Struct675>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A594 RID: 42388 RVA: 0x004F1F54 File Offset: 0x004F0154
		public bool method_2(ItemSelectionCell itemView, Item item)
		{
			if (item != null)
			{
				int num = Array.IndexOf<ItemSelectionCell>(this.itemSelectionCell_0, itemView);
				if (num >= 0)
				{
					BarterItemItemClass barterItemItemClass = this.dictionary_0[itemView];
					if (!Singleton<HideoutClass>.Instance.TakeItemsFromAreaSlot(base.AreaData.Template.Type, num, barterItemItemClass.TemplateId, null))
					{
						itemView.SetItem(barterItemItemClass);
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

		// Token: 0x0600A595 RID: 42389 RVA: 0x004F1FCC File Offset: 0x004F01CC
		public void method_3(ItemSelectionCell sender, Item selectedItem)
		{
			if (selectedItem != null)
			{
				int num = Array.IndexOf<ItemSelectionCell>(this.itemSelectionCell_0, sender);
				if (num >= 0)
				{
					Singleton<HideoutClass>.Instance.PutItemInAreaSlot(base.AreaData.Template.Type, num, selectedItem, 1);
				}
			}
			if (this.dictionary_0.ContainsKey(sender))
			{
				this.dictionary_0[sender] = (selectedItem as BarterItemItemClass);
			}
			BarterItemItemClass[] installedSupplies = this.dictionary_0.Values.ToArray<BarterItemItemClass>();
			this.IHideoutConsumer.InstallConsumableItems(installedSupplies);
		}

		// Token: 0x0600A596 RID: 42390 RVA: 0x001E5E6A File Offset: 0x001E406A
		public override void SetInfo()
		{
		}

		// Token: 0x0600A597 RID: 42391 RVA: 0x004F2048 File Offset: 0x004F0248
		public void method_4(Item item, int index)
		{
			ItemSelectionCell itemSelectionCell = this.itemSelectionCell_0[index];
			this.dictionary_0[itemSelectionCell] = (item as BarterItemItemClass);
			itemSelectionCell.SetItem(item);
		}

		// Token: 0x0600A598 RID: 42392 RVA: 0x001E5E6C File Offset: 0x001E406C
		public override void Close()
		{
			Dictionary<ItemSelectionCell, BarterItemItemClass> dictionary = this.dictionary_0;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			this.IHideoutConsumer.OnConsumableItemChanged -= this.method_4;
			base.Close();
		}

		// Token: 0x04008613 RID: 34323
		[SerializeField]
		private GameObject _header;

		// Token: 0x04008614 RID: 34324
		[SerializeField]
		private Transform _fuelTankListContainer;

		// Token: 0x04008615 RID: 34325
		[SerializeField]
		private FuelSelectionCell _fuelTankTemplate;

		// Token: 0x04008616 RID: 34326
		private GClass2447 gclass2447_0;

		// Token: 0x04008617 RID: 34327
		private bool bool_0;

		// Token: 0x04008618 RID: 34328
		private readonly Dictionary<ItemSelectionCell, BarterItemItemClass> dictionary_0 = new Dictionary<ItemSelectionCell, BarterItemItemClass>();

		// Token: 0x04008619 RID: 34329
		private ItemSelectionCell[] itemSelectionCell_0;

		// Token: 0x02002DE7 RID: 11751
		[CompilerGenerated]
		public class Class1982
		{
			// Token: 0x0601350A RID: 79114 RVA: 0x00249C30 File Offset: 0x00247E30
			public bool method_0(Item itemToTest)
			{
				return this.fuelSupplyPanel_0.method_2(this.selector, itemToTest);
			}

			// Token: 0x0601350B RID: 79115 RVA: 0x00249C44 File Offset: 0x00247E44
			public void method_1(Item selectedItem)
			{
				this.fuelSupplyPanel_0.method_3(this.selector, selectedItem);
			}

			// Token: 0x0601350C RID: 79116 RVA: 0x00249C58 File Offset: 0x00247E58
			public void method_2()
			{
				this.selector.Close();
				UnityEngine.Object.Destroy(this.selector.gameObject);
				this.fuelSupplyPanel_0.dictionary_0.Clear();
			}

			// Token: 0x0400FF91 RID: 65425
			public FuelSelectionCell selector;

			// Token: 0x0400FF92 RID: 65426
			public FuelSupplyPanel fuelSupplyPanel_0;
		}
	}
}
