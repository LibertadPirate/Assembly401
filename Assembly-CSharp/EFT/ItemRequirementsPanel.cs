using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012E1 RID: 4833
	public class ItemRequirementsPanel : UIElement
	{
		// Token: 0x06009C1E RID: 39966 RVA: 0x001DF895 File Offset: 0x001DDA95
		public void Show(StashGridClass stashGrid, ItemRequirements[] requirements, Color goodColor, Color badColor, Action<bool> onAvailableChanged)
		{
			base.ShowGameObject();
			this.bool_0 = true;
			this.CreateItemsViews(stashGrid, requirements, goodColor, badColor, onAvailableChanged);
		}

		// Token: 0x06009C1F RID: 39967 RVA: 0x004D4778 File Offset: 0x004D2978
		public void UpdateView()
		{
			if (this.gclass3822_0 == null)
			{
				return;
			}
			foreach (KeyValuePair<ItemRequirements, RequiredItem> keyValuePair in this.gclass3822_0)
			{
				keyValuePair.Value.UpdateView();
			}
		}

		// Token: 0x06009C20 RID: 39968 RVA: 0x004D47D4 File Offset: 0x004D29D4
		public void CreateItemsViews(StashGridClass stashGrid, [CanBeNull] ItemRequirements[] requirements, Color goodColor, Color badColor, [CanBeNull] Action<bool> onAvailableChanged)
		{
			ItemRequirementsPanel.Class1810 @class = new ItemRequirementsPanel.Class1810();
			@class.stashGrid = stashGrid;
			@class.itemRequirementsPanel_0 = this;
			@class.goodColor = goodColor;
			@class.badColor = badColor;
			@class.onAvailableChanged = onAvailableChanged;
			if (requirements.IsNullOrEmpty<ItemRequirements>())
			{
				return;
			}
			this.gclass3822_0 = this.UI.AddViewList<ItemRequirements, RequiredItem>(requirements, this._template, base.transform, new Action<ItemRequirements, RequiredItem>(@class.method_0));
		}

		// Token: 0x06009C21 RID: 39969 RVA: 0x001DF8B1 File Offset: 0x001DDAB1
		public Sprite method_0(ECurrencyType currencyType)
		{
			switch (currencyType)
			{
			case ECurrencyType.RUB:
				return this._rubSprite;
			case ECurrencyType.USD:
				return this._dollarSprite;
			case ECurrencyType.EUR:
				return this._euroSprite;
			case ECurrencyType.GP:
				return this._gpSprite;
			default:
				return null;
			}
		}

		// Token: 0x04007E89 RID: 32393
		[SerializeField]
		private RequiredItem _template;

		// Token: 0x04007E8A RID: 32394
		[SerializeField]
		private Sprite _rubSprite;

		// Token: 0x04007E8B RID: 32395
		[SerializeField]
		private Sprite _euroSprite;

		// Token: 0x04007E8C RID: 32396
		[SerializeField]
		private Sprite _dollarSprite;

		// Token: 0x04007E8D RID: 32397
		[SerializeField]
		private Sprite _gpSprite;

		// Token: 0x04007E8E RID: 32398
		[SerializeField]
		private HoverTooltipArea _tooltipArea;

		// Token: 0x04007E8F RID: 32399
		private bool bool_0;

		// Token: 0x04007E90 RID: 32400
		private GClass3822<ItemRequirements, RequiredItem> gclass3822_0;

		// Token: 0x04007E91 RID: 32401
		private readonly Dictionary<string, Sprite> dictionary_0 = new Dictionary<string, Sprite>();

		// Token: 0x04007E92 RID: 32402
		private readonly Dictionary<string, Item> dictionary_1 = new Dictionary<string, Item>();

		// Token: 0x02002CA9 RID: 11433
		[CompilerGenerated]
		public class Class1810
		{
			// Token: 0x0601318D RID: 78221 RVA: 0x006B22BC File Offset: 0x006B04BC
			public void method_0(ItemRequirements item, RequiredItem view)
			{
				ItemRequirementsPanel.Class1811 @class = new ItemRequirementsPanel.Class1811();
				@class.class1810_0 = this;
				@class.item = item;
				@class.view = view;
				if (GClass3130.TryGetCurrencyType(@class.item._tpl, out @class.moneyType))
				{
					Sprite sprite = this.itemRequirementsPanel_0.method_0(@class.moneyType);
					@class.view.Show(@class.item, this.goodColor, this.badColor, new Func<bool>(@class.method_0), sprite);
					this.itemRequirementsPanel_0._tooltipArea.SetMessageText(GClass3130.GetCurrencyString(@class.moneyType).Localized(null), false);
					if (@class.method_0() || !this.itemRequirementsPanel_0.bool_0)
					{
						return;
					}
					this.itemRequirementsPanel_0.bool_0 = false;
					Action<bool> action = this.onAvailableChanged;
					if (action == null)
					{
						return;
					}
					action(false);
					return;
				}
				else
				{
					Sprite sprite2;
					if (!this.itemRequirementsPanel_0.dictionary_0.TryGetValue(@class.item._tpl, out sprite2) || sprite2 == null)
					{
						ItemRequirementsPanel.Class1812 class2 = new ItemRequirementsPanel.Class1812();
						class2.class1811_0 = @class;
						Item item2 = Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), class2.class1811_0.item._tpl, null);
						this.itemRequirementsPanel_0.dictionary_1[class2.class1811_0.item._tpl] = item2;
						class2.itemIcon = ItemViewFactory.LoadItemIcon(item2, 1, false);
						this.itemRequirementsPanel_0.UI.BindEvent(class2.itemIcon.Changed, new Action(class2.method_0));
						sprite2 = class2.itemIcon.Sprite;
						this.itemRequirementsPanel_0.dictionary_0[class2.class1811_0.item._tpl] = sprite2;
					}
					@class.view.Show(@class.item, this.goodColor, this.badColor, new Func<bool>(@class.method_1), sprite2);
					this.itemRequirementsPanel_0._tooltipArea.SetMessageText(this.itemRequirementsPanel_0.dictionary_1[@class.item._tpl].LocalizedName(), false);
					if (@class.method_1() || !this.itemRequirementsPanel_0.bool_0)
					{
						return;
					}
					this.itemRequirementsPanel_0.bool_0 = false;
					Action<bool> action2 = this.onAvailableChanged;
					if (action2 == null)
					{
						return;
					}
					action2(false);
					return;
				}
			}

			// Token: 0x0400FB27 RID: 64295
			public StashGridClass stashGrid;

			// Token: 0x0400FB28 RID: 64296
			public ItemRequirementsPanel itemRequirementsPanel_0;

			// Token: 0x0400FB29 RID: 64297
			public Color goodColor;

			// Token: 0x0400FB2A RID: 64298
			public Color badColor;

			// Token: 0x0400FB2B RID: 64299
			public Action<bool> onAvailableChanged;
		}

		// Token: 0x02002CAA RID: 11434
		[CompilerGenerated]
		public class Class1811
		{
			// Token: 0x0601318F RID: 78223 RVA: 0x006B250C File Offset: 0x006B070C
			public bool method_0()
			{
				Dictionary<ECurrencyType, int> moneySums = GClass3373.GetMoneySums(this.class1810_0.stashGrid.ContainedItems.Keys);
				return this.item.count <= (float)moneySums[this.moneyType];
			}

			// Token: 0x06013190 RID: 78224 RVA: 0x006B2554 File Offset: 0x006B0754
			public bool method_1()
			{
				int num = this.class1810_0.stashGrid.ContainedItems.Keys.Count(new Func<Item, bool>(this.method_2));
				return this.item.count <= (float)num;
			}

			// Token: 0x06013191 RID: 78225 RVA: 0x002477FB File Offset: 0x002459FB
			public bool method_2(Item x)
			{
				return x.TemplateId == this.item._tpl;
			}

			// Token: 0x0400FB2C RID: 64300
			public ItemRequirements item;

			// Token: 0x0400FB2D RID: 64301
			public ECurrencyType moneyType;

			// Token: 0x0400FB2E RID: 64302
			public RequiredItem view;

			// Token: 0x0400FB2F RID: 64303
			public ItemRequirementsPanel.Class1810 class1810_0;
		}

		// Token: 0x02002CAB RID: 11435
		[CompilerGenerated]
		public class Class1812
		{
			// Token: 0x06013193 RID: 78227 RVA: 0x006B259C File Offset: 0x006B079C
			public void method_0()
			{
				this.class1811_0.class1810_0.itemRequirementsPanel_0.dictionary_0[this.class1811_0.item._tpl] = this.itemIcon.Sprite;
				this.class1811_0.view.Show(this.class1811_0.item, this.class1811_0.class1810_0.goodColor, this.class1811_0.class1810_0.badColor, new Func<bool>(this.class1811_0.method_1), this.itemIcon.Sprite);
			}

			// Token: 0x0400FB30 RID: 64304
			public GClass929 itemIcon;

			// Token: 0x0400FB31 RID: 64305
			public ItemRequirementsPanel.Class1811 class1811_0;
		}
	}
}
