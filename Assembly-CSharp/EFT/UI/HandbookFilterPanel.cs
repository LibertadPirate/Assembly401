using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HandBook;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001DFB RID: 7675
	public class HandbookFilterPanel : FilterPanel
	{
		// Token: 0x0600EB45 RID: 60229 RVA: 0x005BD034 File Offset: 0x005BB234
		public override void Awake()
		{
			FilterTab[] filterTabs = this._filterTabs;
			if (filterTabs != null && filterTabs.Length != 0)
			{
				return;
			}
			this._tooltip = ItemUiContext.Instance.Tooltip;
			this.float_0 = float.MaxValue;
			if (this.hoverTrigger_0 == null)
			{
				this.hoverTrigger_0 = this._subTabsContainer.gameObject.AddComponent<HoverTrigger>();
				this.hoverTrigger_0.OnHoverStart += this.method_11;
				this.hoverTrigger_0.OnHoverEnd += this.method_12;
			}
			this.list_0 = new List<EntityNodeClass>
			{
				null
			};
			List<FilterTab> list = new List<FilterTab>
			{
				this.method_8(null, base.transform)
			};
			this.handbookClass = Singleton<HandbookClass>.Instance;
			List<HandbookData> list2 = this.handbookClass.Categories.Where(new Func<HandbookData, bool>(this.method_13)).OrderByDescending(new Func<HandbookData, int>(HandbookFilterPanel.Class2848.class2848_0.method_0)).ToList<HandbookData>();
			HandbookSpecialCategory[] specialCategories = this._specialCategories;
			for (int i = 0; i < specialCategories.Length; i++)
			{
				HandbookFilterPanel.Class2849 @class = new HandbookFilterPanel.Class2849();
				@class.special = specialCategories[i];
				EntityNodeClass entityNodeClass = this.handbookClass[@class.special.CategoryId];
				if (entityNodeClass != null)
				{
					int num = -1;
					if (!string.IsNullOrEmpty(@class.special.PlaceAfter))
					{
						num = list2.FindIndex(new Predicate<HandbookData>(@class.method_0)) + 1;
					}
					if (num < 0)
					{
						num = list2.Count;
					}
					list2.Insert(num, entityNodeClass.Data);
				}
			}
			foreach (HandbookData handbookData in list2)
			{
				EntityNodeClass entityNodeClass2 = this.handbookClass[handbookData.Id];
				if (entityNodeClass2 != null)
				{
					this.dictionary_1[entityNodeClass2.Data.Id] = new HashSet<Item>();
					HierarchyFilterTab hierarchyFilterTab = this.method_8(entityNodeClass2, base.transform);
					list.Add(hierarchyFilterTab);
					this.list_0.Add(entityNodeClass2);
					if (handbookData.Id == "5b47574386f77428ca22b33e")
					{
						this.int_0 = this.list_0.Count - 1;
					}
					List<Tab> list3 = new List<Tab>();
					if (entityNodeClass2.Children != null && entityNodeClass2.Children.Count > 0 && handbookData.Id != "5b47574386f77428ca22b33e")
					{
						foreach (EntityNodeClass entityNodeClass3 in entityNodeClass2.Children.Where(new Func<EntityNodeClass, bool>(HandbookFilterPanel.Class2848.class2848_0.method_1)).OrderBy(new Func<EntityNodeClass, string>(HandbookFilterPanel.Class2848.class2848_0.method_2)).ToArray<EntityNodeClass>())
						{
							HierarchyFilterTab hierarchyFilterTab2 = this.method_8(entityNodeClass3, this._hiddenSubGroupsContainer);
							hierarchyFilterTab2.Init(hierarchyFilterTab);
							list3.Add(hierarchyFilterTab2);
							list.Add(hierarchyFilterTab2);
							this.list_0.Add(entityNodeClass3);
							this.dictionary_1[entityNodeClass3.Data.Id] = new HashSet<Item>();
						}
					}
					hierarchyFilterTab.Init(list3);
				}
			}
			this._filterTabs = list.ToArray();
			Tab[] filterTabs2 = this._filterTabs;
			this._tabs = new GClass3808(filterTabs2, this._filterTabs[0], false);
			for (int j = 0; j < this._filterTabs.Length; j++)
			{
				int nodeIndex = j;
				if (this.list_0[j] != null)
				{
					this._filterTabs[j].vmethod_0(false);
				}
				this._filterTabs[j].Init(new HandbookFilterPanel.Class2847(this, nodeIndex));
			}
		}

		// Token: 0x0600EB46 RID: 60230 RVA: 0x002153EF File Offset: 0x002135EF
		public void method_4(int index)
		{
			this.int_1 = index;
			base.FilterChanged();
		}

		// Token: 0x0600EB47 RID: 60231 RVA: 0x005BD41C File Offset: 0x005BB61C
		public void method_5(HoverTrigger hoverTrigger, [CanBeNull] HierarchyFilterTab tab)
		{
			if (hoverTrigger == this.hoverTrigger_0)
			{
				this.float_0 = float.MaxValue;
				this.hoverTrigger_1 = hoverTrigger;
				return;
			}
			if (tab == null || !tab.Interactable)
			{
				return;
			}
			this.float_0 = float.MaxValue;
			HoverTrigger component = tab.transform.parent.GetComponent<HoverTrigger>();
			if (component != null)
			{
				this.hoverTrigger_1 = component;
				return;
			}
			if (this.hierarchyFilterTab_0 != null && this.hierarchyFilterTab_0 != tab)
			{
				this.method_7();
			}
			this.hierarchyFilterTab_0 = tab;
			IEnumerable<Tab> subTabs = tab.SubTabs;
			if (subTabs == null)
			{
				return;
			}
			foreach (Tab tab2 in subTabs)
			{
				tab2.transform.SetParent(this._subTabsContainer, false);
			}
			RectTransform component2 = tab.GetComponent<RectTransform>();
			this._subTabsContainer.anchoredPosition = new Vector2(this._subTabsContainer.anchoredPosition.x, component2.anchoredPosition.y + component2.sizeDelta.y * component2.pivot.y);
		}

		// Token: 0x0600EB48 RID: 60232 RVA: 0x005BD554 File Offset: 0x005BB754
		public void method_6(HoverTrigger hoverTrigger)
		{
			if (hoverTrigger == this.hoverTrigger_0)
			{
				this.hoverTrigger_1 = null;
			}
			if (this.hierarchyFilterTab_0 != null && this.hoverTrigger_1 == null)
			{
				this.float_0 = Time.time + 0.2f;
			}
		}

		// Token: 0x0600EB49 RID: 60233 RVA: 0x005BD5A4 File Offset: 0x005BB7A4
		public void method_7()
		{
			if (!(this.hierarchyFilterTab_0 == null) && this.hierarchyFilterTab_0.SubTabs != null)
			{
				foreach (Tab tab in this.hierarchyFilterTab_0.SubTabs)
				{
					tab.transform.SetParent(this._hiddenSubGroupsContainer, false);
				}
				this._subTabsContainer.anchoredPosition = new Vector2(this._subTabsContainer.anchoredPosition.x, 0f);
				this.hierarchyFilterTab_0 = null;
				this.float_0 = float.MaxValue;
				return;
			}
		}

		// Token: 0x0600EB4A RID: 60234 RVA: 0x002153FE File Offset: 0x002135FE
		public void Update()
		{
			if (this.float_0 >= Time.time)
			{
				return;
			}
			this.method_7();
			this.float_0 = float.MaxValue;
		}

		// Token: 0x0600EB4B RID: 60235 RVA: 0x005BD658 File Offset: 0x005BB858
		public HierarchyFilterTab method_8([CanBeNull] EntityNodeClass node, Transform parent)
		{
			HandbookFilterPanel.Class2850 @class = new HandbookFilterPanel.Class2850();
			@class.node = node;
			@class.handbookFilterPanel_0 = this;
			@class.tab = UnityEngine.Object.Instantiate<HierarchyFilterTab>(this._tabTemplate, parent, false);
			string name = "All";
			if (@class.node != null)
			{
				name = @class.node.Data.Name;
				HandbookSpecialCategory handbookSpecialCategory = this._specialCategories.FirstOrDefault(new Func<HandbookSpecialCategory, bool>(@class.method_0));
				if (handbookSpecialCategory != null && handbookSpecialCategory.CategoryIcon != null)
				{
					@class.tab.SetIcon(handbookSpecialCategory.CategoryIcon);
				}
				else if (!string.IsNullOrEmpty(@class.node.Data.Icon))
				{
					if (RagFairClass.IconsLoader != null)
					{
						RagFairClass.IconsLoader.GetIcon(@class.node.Data.Icon, new Action<Sprite>(@class.method_1));
					}
					else
					{
						this.dictionary_2.Add(@class.tab, @class.node);
					}
				}
			}
			@class.tab.name = name;
			@class.hover = @class.tab.gameObject.AddComponent<HoverTrigger>();
			@class.hover.OnHoverStart += @class.method_2;
			@class.hover.OnHoverEnd += @class.method_3;
			@class.tab.gameObject.SetActive(true);
			return @class.tab;
		}

		// Token: 0x0600EB4C RID: 60236 RVA: 0x005BD7B0 File Offset: 0x005BB9B0
		public void method_9()
		{
			using (Dictionary<FilterTab, EntityNodeClass>.Enumerator enumerator = new Dictionary<FilterTab, EntityNodeClass>(this.dictionary_2).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					HandbookFilterPanel.Class2851 @class = new HandbookFilterPanel.Class2851();
					@class.tabToLoad = enumerator.Current;
					RagFairClass.IconsLoader.GetIcon(@class.tabToLoad.Value.Data.Icon, new Action<Sprite>(@class.method_0));
					this.dictionary_2.Remove(@class.tabToLoad.Key);
				}
			}
		}

		// Token: 0x0600EB4D RID: 60237 RVA: 0x005BD850 File Offset: 0x005BBA50
		public override void PreInit(TraderAssortmentControllerClass assortment, IEnumerable<Item> items)
		{
			this.traderAssortmentControllerClass = assortment;
			if (items == null)
			{
				return;
			}
			foreach (Item item in items)
			{
				this.RegisterItem(item);
			}
		}

		// Token: 0x0600EB4E RID: 60238 RVA: 0x005BD8A4 File Offset: 0x005BBAA4
		public override void Show()
		{
			base.ShowGameObject();
			this._tooltip = ItemUiContext.Instance.Tooltip;
			if (this._filterTabs == null || this._filterTabs.Length == 0)
			{
				this.Awake();
			}
			if (this.dictionary_2.Count > 0)
			{
				this.method_9();
			}
			FilterTab tab = (!this.RememberChoice || this.int_1 >= this.list_0.Count) ? this._filterTabs[0] : this._filterTabs[this.int_1];
			this._tabs.Show(tab, false);
		}

		// Token: 0x0600EB4F RID: 60239 RVA: 0x005BD934 File Offset: 0x005BBB34
		public override void RegisterItem(Item item)
		{
			BarterScheme barterScheme = this.traderAssortmentControllerClass.GetSchemeForItem(item) ?? this.traderAssortmentControllerClass.GetSchemeForClone(item);
			HashSet<Item> hashSet;
			if (barterScheme != null && !GClass3130.IsCurrencyId(barterScheme[0][0]._tpl) && this.dictionary_1.TryGetValue(this.handbookClass["5b47574386f77428ca22b33e"].Data.Id, out hashSet))
			{
				hashSet.Add(item);
				this.method_10();
			}
			EntityNodeClass entityNodeClass = this.handbookClass[item.TemplateId];
			if (entityNodeClass == null)
			{
				return;
			}
			if (entityNodeClass.TopParent.Data.ParentId == "5b47574386f77428ca22b33e")
			{
				return;
			}
			for (EntityNodeClass parent = entityNodeClass.Parent; parent != null; parent = parent.Parent)
			{
				if (this.dictionary_1.TryGetValue(parent.Data.Id, out hashSet))
				{
					hashSet.Add(item);
				}
			}
			this.SetFilterTabAlpha(item);
		}

		// Token: 0x0600EB50 RID: 60240 RVA: 0x005BDA2C File Offset: 0x005BBC2C
		public override void UnregisterItem(Item item)
		{
			BarterScheme barterScheme = this.traderAssortmentControllerClass.GetSchemeForItem(item) ?? this.traderAssortmentControllerClass.GetSchemeForClone(item);
			HashSet<Item> hashSet;
			if (barterScheme != null && !GClass3130.IsCurrencyId(barterScheme[0][0]._tpl) && this.dictionary_1.TryGetValue(this.handbookClass["5b47574386f77428ca22b33e"].Data.Id, out hashSet))
			{
				hashSet.Remove(item);
				this.method_10();
			}
			foreach (KeyValuePair<string, HashSet<Item>> keyValuePair in this.dictionary_1)
			{
				keyValuePair.Value.Remove(item);
			}
			this.SetFilterTabAlpha(item);
		}

		// Token: 0x0600EB51 RID: 60241 RVA: 0x005BDB04 File Offset: 0x005BBD04
		public void method_10()
		{
			if (this.int_0 >= 0)
			{
				this._filterTabs[this.int_0].vmethod_0(this.dictionary_1[this.list_0[this.int_0].Data.Id].Count > 0);
			}
		}

		// Token: 0x0600EB52 RID: 60242 RVA: 0x005BDB5C File Offset: 0x005BBD5C
		public override void SetFilterTabAlpha(Item item)
		{
			HandbookFilterPanel.Class2852 @class = new HandbookFilterPanel.Class2852();
			EntityNodeClass entityNodeClass = this.handbookClass[item.TemplateId];
			if (entityNodeClass == null)
			{
				return;
			}
			@class.parentNode = entityNodeClass.Parent;
			while (@class.parentNode != null)
			{
				List<EntityNodeClass> list = this.list_0;
				Predicate<EntityNodeClass> match;
				if ((match = @class.predicate_0) == null)
				{
					match = (@class.predicate_0 = new Predicate<EntityNodeClass>(@class.method_0));
				}
				int num = list.FindIndex(match);
				if (num >= 0)
				{
					this._filterTabs[num].vmethod_0(this.dictionary_1[this.list_0[num].Data.Id].Count > 0);
				}
				@class.parentNode = @class.parentNode.Parent;
			}
		}

		// Token: 0x0600EB53 RID: 60243 RVA: 0x005BDC18 File Offset: 0x005BBE18
		public override IEnumerable<Item> GetFilteredItems(IEnumerable<Item> allItems)
		{
			if (this.list_0 != null && this.int_1 < this.list_0.Count && this.list_0[this.int_1] != null && this.dictionary_1.ContainsKey(this.list_0[this.int_1].Data.Id))
			{
				return this.dictionary_1[this.list_0[this.int_1].Data.Id];
			}
			return allItems;
		}

		// Token: 0x0600EB54 RID: 60244 RVA: 0x0021541F File Offset: 0x0021361F
		public override bool IsFilteredSingleItem(Item item)
		{
			return true;
		}

		// Token: 0x0600EB55 RID: 60245 RVA: 0x005BDCA4 File Offset: 0x005BBEA4
		public override void Close()
		{
			foreach (KeyValuePair<string, HashSet<Item>> keyValuePair in this.dictionary_1)
			{
				keyValuePair.Value.Clear();
			}
			for (int i = 0; i < this._filterTabs.Length; i++)
			{
				if (this.list_0[i] != null)
				{
					this._filterTabs[i].vmethod_0(false);
				}
			}
			this.method_7();
			this.float_0 = float.MaxValue;
			base.Close();
		}

		// Token: 0x0600EB56 RID: 60246 RVA: 0x00215422 File Offset: 0x00213622
		public override void ClearChoice()
		{
			this.int_1 = 0;
			base.ClearChoice();
		}

		// Token: 0x0600EB58 RID: 60248 RVA: 0x00215431 File Offset: 0x00213631
		[CompilerGenerated]
		public void method_11(PointerEventData arg)
		{
			this.method_5(this.hoverTrigger_0, null);
		}

		// Token: 0x0600EB59 RID: 60249 RVA: 0x00215440 File Offset: 0x00213640
		[CompilerGenerated]
		public void method_12(PointerEventData arg)
		{
			this.method_6(this.hoverTrigger_0);
		}

		// Token: 0x0600EB5A RID: 60250 RVA: 0x0021544E File Offset: 0x0021364E
		[CompilerGenerated]
		public bool method_13(HandbookData cat)
		{
			return string.IsNullOrEmpty(cat.ParentId) && !this.hashSet_1.Contains(cat.Id);
		}

		// Token: 0x0400B321 RID: 45857
		private readonly HashSet<string> hashSet_1 = new HashSet<string>
		{
			"5b619f1a86f77450a702a6f3",
			"5b5f78b786f77447ed5636af"
		};

		// Token: 0x0400B322 RID: 45858
		private const string string_0 = "5b47574386f77428ca22b33e";

		// Token: 0x0400B323 RID: 45859
		private int int_0 = -1;

		// Token: 0x0400B324 RID: 45860
		[SerializeField]
		private HierarchyFilterTab _tabTemplate;

		// Token: 0x0400B325 RID: 45861
		[SerializeField]
		private RectTransform _subTabsContainer;

		// Token: 0x0400B326 RID: 45862
		[SerializeField]
		private RectTransform _hiddenSubGroupsContainer;

		// Token: 0x0400B327 RID: 45863
		[SerializeField]
		private HandbookSpecialCategory[] _specialCategories;

		// Token: 0x0400B328 RID: 45864
		private HoverTrigger hoverTrigger_0;

		// Token: 0x0400B329 RID: 45865
		private HandbookClass handbookClass;

		// Token: 0x0400B32A RID: 45866
		private TraderAssortmentControllerClass traderAssortmentControllerClass;

		// Token: 0x0400B32B RID: 45867
		private List<EntityNodeClass> list_0;

		// Token: 0x0400B32C RID: 45868
		private int int_1;

		// Token: 0x0400B32D RID: 45869
		private HierarchyFilterTab hierarchyFilterTab_0;

		// Token: 0x0400B32E RID: 45870
		private readonly Dictionary<string, HashSet<Item>> dictionary_1 = new Dictionary<string, HashSet<Item>>();

		// Token: 0x0400B32F RID: 45871
		private readonly Dictionary<FilterTab, EntityNodeClass> dictionary_2 = new Dictionary<FilterTab, EntityNodeClass>();

		// Token: 0x0400B330 RID: 45872
		private float float_0;

		// Token: 0x0400B331 RID: 45873
		private HoverTrigger hoverTrigger_1;

		// Token: 0x0200347C RID: 13436
		public class Class2847 : GInterface486
		{
			// Token: 0x06014BAD RID: 84909 RVA: 0x00258FC4 File Offset: 0x002571C4
			public Class2847(HandbookFilterPanel panel, int nodeIndex)
			{
				this.HandbookFilterPanel_0 = panel;
				this.Int_0 = nodeIndex;
			}

			// Token: 0x06014BAE RID: 84910 RVA: 0x00258FDA File Offset: 0x002571DA
			public void Show()
			{
				this.HandbookFilterPanel_0.method_4(this.Int_0);
			}

			// Token: 0x06014BAF RID: 84911 RVA: 0x00258FED File Offset: 0x002571ED
			public Task<bool> TryHide()
			{
				return Task.FromResult<bool>(true);
			}

			// Token: 0x040116CA RID: 71370
			[NonSerialized]
			public int Int_0;

			// Token: 0x040116CB RID: 71371
			[NonSerialized]
			public HandbookFilterPanel HandbookFilterPanel_0;
		}

		// Token: 0x0200347D RID: 13437
		[CompilerGenerated]
		[Serializable]
		public class Class2848
		{
			// Token: 0x06014BB2 RID: 84914 RVA: 0x00259009 File Offset: 0x00257209
			public int method_0(HandbookData cat)
			{
				return cat.Order;
			}

			// Token: 0x06014BB3 RID: 84915 RVA: 0x00259011 File Offset: 0x00257211
			public bool method_1(EntityNodeClass child)
			{
				return child.Data.Type == ENodeType.Category;
			}

			// Token: 0x06014BB4 RID: 84916 RVA: 0x00259021 File Offset: 0x00257221
			public string method_2(EntityNodeClass child)
			{
				return child.Data.Name.Localized(null);
			}

			// Token: 0x040116CC RID: 71372
			public static readonly HandbookFilterPanel.Class2848 class2848_0 = new HandbookFilterPanel.Class2848();

			// Token: 0x040116CD RID: 71373
			public static Func<HandbookData, int> func_0;

			// Token: 0x040116CE RID: 71374
			public static Func<EntityNodeClass, bool> func_1;

			// Token: 0x040116CF RID: 71375
			public static Func<EntityNodeClass, string> func_2;
		}

		// Token: 0x0200347E RID: 13438
		[CompilerGenerated]
		public class Class2849
		{
			// Token: 0x06014BB6 RID: 84918 RVA: 0x0025903C File Offset: 0x0025723C
			public bool method_0(HandbookData cat)
			{
				return cat.Id == this.special.PlaceAfter;
			}

			// Token: 0x040116D0 RID: 71376
			public HandbookSpecialCategory special;
		}

		// Token: 0x0200347F RID: 13439
		[CompilerGenerated]
		public class Class2850
		{
			// Token: 0x06014BB8 RID: 84920 RVA: 0x0025905C File Offset: 0x0025725C
			public bool method_0(HandbookSpecialCategory cat)
			{
				return cat.CategoryId == this.node.Data.Id;
			}

			// Token: 0x06014BB9 RID: 84921 RVA: 0x00259079 File Offset: 0x00257279
			public void method_1(Sprite iconSprite)
			{
				this.tab.SetIcon(iconSprite);
			}

			// Token: 0x06014BBA RID: 84922 RVA: 0x006FAFB4 File Offset: 0x006F91B4
			public void method_2(PointerEventData arg)
			{
				this.handbookFilterPanel_0._tooltip.Show(this.tab.name.Localized(null), null, 0.25f, null);
				this.handbookFilterPanel_0.method_5(this.hover, this.tab);
			}

			// Token: 0x06014BBB RID: 84923 RVA: 0x00259087 File Offset: 0x00257287
			public void method_3(PointerEventData arg)
			{
				this.handbookFilterPanel_0._tooltip.Close();
				this.handbookFilterPanel_0.method_6(this.hover);
			}

			// Token: 0x040116D1 RID: 71377
			public EntityNodeClass node;

			// Token: 0x040116D2 RID: 71378
			public HierarchyFilterTab tab;

			// Token: 0x040116D3 RID: 71379
			public HandbookFilterPanel handbookFilterPanel_0;

			// Token: 0x040116D4 RID: 71380
			public HoverTrigger hover;
		}

		// Token: 0x02003480 RID: 13440
		[CompilerGenerated]
		public class Class2851
		{
			// Token: 0x06014BBD RID: 84925 RVA: 0x002590B2 File Offset: 0x002572B2
			public void method_0(Sprite iconSprite)
			{
				this.tabToLoad.Key.SetIcon(iconSprite);
			}

			// Token: 0x040116D5 RID: 71381
			public KeyValuePair<FilterTab, EntityNodeClass> tabToLoad;
		}

		// Token: 0x02003481 RID: 13441
		[CompilerGenerated]
		public class Class2852
		{
			// Token: 0x06014BBF RID: 84927 RVA: 0x002590CD File Offset: 0x002572CD
			public bool method_0(EntityNodeClass node)
			{
				return node != null && node.Data.Id == this.parentNode.Data.Id;
			}

			// Token: 0x040116D6 RID: 71382
			public EntityNodeClass parentNode;

			// Token: 0x040116D7 RID: 71383
			public Predicate<EntityNodeClass> predicate_0;
		}
	}
}
