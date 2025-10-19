using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001DF0 RID: 7664
	public class FilterPanel : UIElement
	{
		// Token: 0x140003CD RID: 973
		// (add) Token: 0x0600EAD6 RID: 60118 RVA: 0x005BB928 File Offset: 0x005B9B28
		// (remove) Token: 0x0600EAD7 RID: 60119 RVA: 0x005BB960 File Offset: 0x005B9B60
		public event Action CurrentFilterChanged
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1700282F RID: 10287
		// (get) Token: 0x0600EAD8 RID: 60120 RVA: 0x00214EC2 File Offset: 0x002130C2
		// (set) Token: 0x0600EAD9 RID: 60121 RVA: 0x00214ECA File Offset: 0x002130CA
		public FilterPanel.Class2832 Class2832_0 { get; set; }

		// Token: 0x0600EADA RID: 60122 RVA: 0x005BB998 File Offset: 0x005B9B98
		public static bool smethod_0(Item item, Type[] types)
		{
			FilterPanel.Class2835 @class = new FilterPanel.Class2835();
			@class.itemType = item.GetType();
			return types.Any(new Func<Type, bool>(@class.method_0));
		}

		// Token: 0x0600EADB RID: 60123 RVA: 0x005BB9CC File Offset: 0x005B9BCC
		public virtual void Awake()
		{
			if (this._tabs != null)
			{
				return;
			}
			this._tooltip = ItemUiContext.Instance.Tooltip;
			Tab[] filterTabs = this._filterTabs;
			this._tabs = new GClass3808(filterTabs, this._filterTabs[0], false);
			for (int i = 0; i < FilterPanel.class2832_0.Length; i++)
			{
				FilterPanel.Class2836 @class = new FilterPanel.Class2836();
				@class.filterPanel_0 = this;
				int num = i;
				@class.filterRule = FilterPanel.class2832_0[i];
				this.dictionary_0.Add(@class.filterRule.Type, this._filterTabs[num]);
				this._filterTabs[num].Init(new FilterPanel.Class3065(this, @class.filterRule));
				if (this._filterTabs.Length == FilterPanel.class2832_0.Length && !(this._tooltip == null))
				{
					HoverTrigger hoverTrigger = this._filterTabs[num].gameObject.AddComponent<HoverTrigger>();
					hoverTrigger.OnHoverStart += @class.method_0;
					hoverTrigger.OnHoverEnd += this.method_2;
				}
				else
				{
					Debug.LogError("Filter tabs length != FilterRules count");
				}
			}
		}

		// Token: 0x0600EADC RID: 60124 RVA: 0x00214ED3 File Offset: 0x002130D3
		public void FilterChanged()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600EADD RID: 60125 RVA: 0x00214EE5 File Offset: 0x002130E5
		public virtual void PreInit(TraderAssortmentControllerClass assortment, [CanBeNull] IEnumerable<Item> items)
		{
		}

		// Token: 0x0600EADE RID: 60126 RVA: 0x005BBADC File Offset: 0x005B9CDC
		public virtual void Show()
		{
			base.ShowGameObject();
			if (this._tabs == null)
			{
				this.Awake();
			}
			foreach (KeyValuePair<FilterPanel.EFilterItemType, FilterTab> keyValuePair in this.dictionary_0)
			{
				FilterPanel.EFilterItemType efilterItemType;
				FilterTab filterTab;
				keyValuePair.Deconstruct(out efilterItemType, out filterTab);
				FilterPanel.EFilterItemType efilterItemType2 = efilterItemType;
				filterTab.vmethod_0(efilterItemType2 == FilterPanel.EFilterItemType.All);
			}
			if (this.Class2832_0 == null)
			{
				this.Class2832_0 = FilterPanel.class2832_0.First<FilterPanel.Class2832>();
			}
			this._tabs.Show(this.RememberChoice ? this.dictionary_0[this.Class2832_0.Type] : this._filterTabs[0], true);
		}

		// Token: 0x0600EADF RID: 60127 RVA: 0x00214EE7 File Offset: 0x002130E7
		public virtual void RegisterItem(Item item)
		{
			if (this.hashSet_0.Add(item))
			{
				this.SetFilterTabAlpha(item);
			}
		}

		// Token: 0x0600EAE0 RID: 60128 RVA: 0x00214EFE File Offset: 0x002130FE
		public virtual void UnregisterItem(Item item)
		{
			if (this.hashSet_0.Remove(item))
			{
				this.SetFilterTabAlpha(item);
			}
		}

		// Token: 0x0600EAE1 RID: 60129 RVA: 0x005BBBA4 File Offset: 0x005B9DA4
		public void method_0()
		{
			this.Class2832_0 = null;
			this.hashSet_0.Clear();
			foreach (KeyValuePair<FilterPanel.EFilterItemType, FilterTab> keyValuePair in this.dictionary_0)
			{
				FilterPanel.EFilterItemType efilterItemType;
				FilterTab filterTab;
				keyValuePair.Deconstruct(out efilterItemType, out filterTab);
				FilterPanel.EFilterItemType efilterItemType2 = efilterItemType;
				filterTab.vmethod_0(efilterItemType2 == FilterPanel.EFilterItemType.All);
			}
		}

		// Token: 0x0600EAE2 RID: 60130 RVA: 0x005BBC1C File Offset: 0x005B9E1C
		public virtual void SetFilterTabAlpha(Item item)
		{
			FilterPanel.Class2832[] array = FilterPanel.class2832_0;
			for (int i = 0; i < array.Length; i++)
			{
				FilterPanel.Class2837 @class = new FilterPanel.Class2837();
				@class.filterRule = array[i];
				if (@class.filterRule.Type == FilterPanel.EFilterItemType.All)
				{
					this.dictionary_0[@class.filterRule.Type].vmethod_0(true);
				}
				else if (@class.filterRule.Check(item))
				{
					this.dictionary_0[@class.filterRule.Type].vmethod_0(this.hashSet_0.Any(new Func<Item, bool>(@class.method_0)));
				}
			}
		}

		// Token: 0x0600EAE3 RID: 60131 RVA: 0x00214F15 File Offset: 0x00213115
		public virtual bool IsFilteredSingleItem(Item item)
		{
			return this.Class2832_0.Check(item);
		}

		// Token: 0x0600EAE4 RID: 60132 RVA: 0x005BBCBC File Offset: 0x005B9EBC
		public virtual IEnumerable<Item> GetFilteredItems(IEnumerable<Item> allItems)
		{
			if (this.Class2832_0.Type.Equals(FilterPanel.EFilterItemType.All))
			{
				return allItems;
			}
			return allItems.Where(new Func<Item, bool>(this.method_3));
		}

		// Token: 0x0600EAE5 RID: 60133 RVA: 0x00214F23 File Offset: 0x00213123
		public virtual void ClearChoice()
		{
			this.RememberChoice = false;
			this.Class2832_0 = FilterPanel.class2832_0.First<FilterPanel.Class2832>();
		}

		// Token: 0x0600EAE6 RID: 60134 RVA: 0x00214F3C File Offset: 0x0021313C
		public void method_1(FilterPanel.Class2832 filter)
		{
			this.Class2832_0 = filter;
			this.FilterChanged();
		}

		// Token: 0x0600EAE7 RID: 60135 RVA: 0x005BBD00 File Offset: 0x005B9F00
		public void ClearItems()
		{
			this.hashSet_0.Clear();
			foreach (KeyValuePair<FilterPanel.EFilterItemType, FilterTab> keyValuePair in this.dictionary_0)
			{
				FilterPanel.EFilterItemType efilterItemType;
				FilterTab filterTab;
				keyValuePair.Deconstruct(out efilterItemType, out filterTab);
				FilterPanel.EFilterItemType efilterItemType2 = efilterItemType;
				filterTab.vmethod_0(efilterItemType2 == FilterPanel.EFilterItemType.All);
			}
		}

		// Token: 0x0600EAE8 RID: 60136 RVA: 0x00214F4B File Offset: 0x0021314B
		public override void Close()
		{
			base.Close();
			this.method_0();
			if (this._tabs != null)
			{
				this._tabs.TryHide();
			}
			if (this._tooltip != null)
			{
				this._tooltip.Close();
			}
		}

		// Token: 0x0600EAEB RID: 60139 RVA: 0x00214FA4 File Offset: 0x002131A4
		[CompilerGenerated]
		public void method_2(PointerEventData arg)
		{
			this._tooltip.Close();
		}

		// Token: 0x0600EAEC RID: 60140 RVA: 0x00214FB1 File Offset: 0x002131B1
		[CompilerGenerated]
		public bool method_3(Item item)
		{
			return this.Class2832_0.Check(item);
		}

		// Token: 0x0400B27C RID: 45692
		private static readonly FilterPanel.Class2832[] class2832_0 = new FilterPanel.Class2832[]
		{
			new FilterPanel.Class2832(FilterPanel.EFilterItemType.All),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Weapon, new Type[]
			{
				typeof(Weapon)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Magazine, new Type[]
			{
				typeof(MagazineItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Ammo, new Type[]
			{
				typeof(AmmoItemClass),
				typeof(AmmoBox)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Meds, new Type[]
			{
				typeof(MedsItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Food, new Type[]
			{
				typeof(FoodDrinkItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Knife, new Type[]
			{
				typeof(KnifeItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Mod, new Type[]
			{
				typeof(Mod)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Grenade, new Type[]
			{
				typeof(ThrowWeapItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Barter, new Type[]
			{
				typeof(BarterItemItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Rig, new Type[]
			{
				typeof(VestItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Goggles, new Type[]
			{
				typeof(VisorsItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Container, new Type[]
			{
				typeof(SearchableItemItemClass),
				typeof(SimpleContainerItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Armor, new Type[]
			{
				typeof(ArmorItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Info, new Type[]
			{
				typeof(InfoItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Keys, new Type[]
			{
				typeof(KeyItemClass)
			}),
			new FilterPanel.Class2834(FilterPanel.EFilterItemType.Special, new Type[]
			{
				typeof(SpecItemItemClass)
			}),
			new FilterPanel.Class2833(FilterPanel.EFilterItemType.FoundInRaid)
		};

		// Token: 0x0400B27D RID: 45693
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400B27E RID: 45694
		[SerializeField]
		protected FilterTab[] _filterTabs;

		// Token: 0x0400B27F RID: 45695
		public bool RememberChoice;

		// Token: 0x0400B280 RID: 45696
		protected SimpleTooltip _tooltip;

		// Token: 0x0400B281 RID: 45697
		protected GClass3808 _tabs;

		// Token: 0x0400B282 RID: 45698
		private readonly Dictionary<FilterPanel.EFilterItemType, FilterTab> dictionary_0 = GClass866<FilterPanel.EFilterItemType>.GetDictWith<FilterTab>();

		// Token: 0x0400B283 RID: 45699
		private readonly HashSet<Item> hashSet_0 = new HashSet<Item>();

		// Token: 0x0400B284 RID: 45700
		[CompilerGenerated]
		private FilterPanel.Class2832 class2832_1;

		// Token: 0x02003468 RID: 13416
		public enum EFilterItemType
		{
			// Token: 0x04011688 RID: 71304
			None,
			// Token: 0x04011689 RID: 71305
			All,
			// Token: 0x0401168A RID: 71306
			Ammo,
			// Token: 0x0401168B RID: 71307
			Barter,
			// Token: 0x0401168C RID: 71308
			Container,
			// Token: 0x0401168D RID: 71309
			Food,
			// Token: 0x0401168E RID: 71310
			Goggles,
			// Token: 0x0401168F RID: 71311
			Rig,
			// Token: 0x04011690 RID: 71312
			Armor,
			// Token: 0x04011691 RID: 71313
			Grenade,
			// Token: 0x04011692 RID: 71314
			Info,
			// Token: 0x04011693 RID: 71315
			Keys,
			// Token: 0x04011694 RID: 71316
			Knife,
			// Token: 0x04011695 RID: 71317
			Magazine,
			// Token: 0x04011696 RID: 71318
			Meds,
			// Token: 0x04011697 RID: 71319
			Mod,
			// Token: 0x04011698 RID: 71320
			Special,
			// Token: 0x04011699 RID: 71321
			Weapon,
			// Token: 0x0401169A RID: 71322
			FoundInRaid
		}

		// Token: 0x02003469 RID: 13417
		public class Class2832
		{
			// Token: 0x170033F2 RID: 13298
			// (get) Token: 0x06014B84 RID: 84868 RVA: 0x00258DC9 File Offset: 0x00256FC9
			public FilterPanel.EFilterItemType Type { get; }

			// Token: 0x06014B85 RID: 84869 RVA: 0x00258DD1 File Offset: 0x00256FD1
			public Class2832(FilterPanel.EFilterItemType filterType)
			{
				this.Type = filterType;
			}

			// Token: 0x06014B86 RID: 84870 RVA: 0x00258DE0 File Offset: 0x00256FE0
			public virtual bool Check(Item item)
			{
				return true;
			}

			// Token: 0x0401169B RID: 71323
			[CompilerGenerated]
			[NonSerialized]
			public FilterPanel.EFilterItemType EfilterItemType_0;
		}

		// Token: 0x0200346A RID: 13418
		public class Class2833 : FilterPanel.Class2832
		{
			// Token: 0x06014B87 RID: 84871 RVA: 0x00258DE3 File Offset: 0x00256FE3
			public Class2833(FilterPanel.EFilterItemType type) : base(type)
			{
			}

			// Token: 0x06014B88 RID: 84872 RVA: 0x00258DEC File Offset: 0x00256FEC
			public override bool Check(Item item)
			{
				return item.MarkedAsSpawnedInSession;
			}
		}

		// Token: 0x0200346B RID: 13419
		public class Class2834 : FilterPanel.Class2832
		{
			// Token: 0x06014B89 RID: 84873 RVA: 0x00258DF4 File Offset: 0x00256FF4
			public Class2834(FilterPanel.EFilterItemType filterType, params Type[] types) : base(filterType)
			{
				this.Type_0 = types;
			}

			// Token: 0x06014B8A RID: 84874 RVA: 0x00258E04 File Offset: 0x00257004
			public override bool Check(Item item)
			{
				return FilterPanel.smethod_0(item, this.Type_0);
			}

			// Token: 0x0401169C RID: 71324
			[NonSerialized]
			public Type[] Type_0;
		}

		// Token: 0x0200346C RID: 13420
		public class Class3065 : GClass3799
		{
			// Token: 0x06014B8B RID: 84875 RVA: 0x00258E12 File Offset: 0x00257012
			public Class3065(FilterPanel panel, FilterPanel.Class2832 rule)
			{
				this.Class2832_0 = rule;
				this.FilterPanel_0 = panel;
			}

			// Token: 0x06014B8C RID: 84876 RVA: 0x00258E28 File Offset: 0x00257028
			public override void Show()
			{
				this.FilterPanel_0.method_1(this.Class2832_0);
			}

			// Token: 0x0401169D RID: 71325
			[NonSerialized]
			public FilterPanel.Class2832 Class2832_0;

			// Token: 0x0401169E RID: 71326
			[NonSerialized]
			public FilterPanel FilterPanel_0;
		}

		// Token: 0x0200346D RID: 13421
		[CompilerGenerated]
		public class Class2835
		{
			// Token: 0x06014B8E RID: 84878 RVA: 0x00258E43 File Offset: 0x00257043
			public bool method_0(Type x)
			{
				return x.IsAssignableFrom(this.itemType);
			}

			// Token: 0x0401169F RID: 71327
			public Type itemType;
		}

		// Token: 0x0200346E RID: 13422
		[CompilerGenerated]
		public class Class2836
		{
			// Token: 0x06014B90 RID: 84880 RVA: 0x006FA808 File Offset: 0x006F8A08
			public void method_0(PointerEventData arg)
			{
				this.filterPanel_0._tooltip.Show(this.filterRule.Type.ToString().Localized(null), null, 0.25f, null);
			}

			// Token: 0x040116A0 RID: 71328
			public FilterPanel.Class2832 filterRule;

			// Token: 0x040116A1 RID: 71329
			public FilterPanel filterPanel_0;
		}

		// Token: 0x0200346F RID: 13423
		[CompilerGenerated]
		public class Class2837
		{
			// Token: 0x06014B92 RID: 84882 RVA: 0x00258E61 File Offset: 0x00257061
			public bool method_0(Item x)
			{
				return this.filterRule.Check(x);
			}

			// Token: 0x040116A2 RID: 71330
			public FilterPanel.Class2832 filterRule;
		}
	}
}
