using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.HandBook;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F09 RID: 7945
	public class RagfairCategoriesPanel : BrowseCategoriesPanel
	{
		// Token: 0x17002922 RID: 10530
		// (get) Token: 0x0600F469 RID: 62569 RVA: 0x005E3E2C File Offset: 0x005E202C
		public override string FilterString
		{
			get
			{
				return base.Ragfair.FilterRule.HandbookId;
			}
		}

		// Token: 0x17002923 RID: 10531
		// (get) Token: 0x0600F46A RID: 62570 RVA: 0x0021C78D File Offset: 0x0021A98D
		public override bool DisplayLoadingStatus
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600F46B RID: 62571 RVA: 0x0021C790 File Offset: 0x0021A990
		public override void Awake()
		{
			base.Awake();
			this.SearchInputField.gameObject.AddComponent<ClickTrigger>().Init(new Action<PointerEventData>(this.method_10));
		}

		// Token: 0x0600F46C RID: 62572 RVA: 0x005E3E4C File Offset: 0x005E204C
		public Task Show(string forbiddenItem, RagFairClass ragfair, HandbookClass handbook, [CanBeNull] GClass1625 originalNodes, GClass1625 nodes, GClass1625 filteredNodes, SimpleContextMenu contextMenu, EViewListType viewListType, EWindowType windowType, Action<NodeBaseView, string> onSelection, Action<NodeBaseView, string> onCreation = null, Action<string> onFindById = null)
		{
			RagfairCategoriesPanel.Struct1137 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.ragfairCategoriesPanel_0 = this;
			@struct.forbiddenItem = forbiddenItem;
			@struct.ragfair = ragfair;
			@struct.handbook = handbook;
			@struct.originalNodes = originalNodes;
			@struct.nodes = nodes;
			@struct.filteredNodes = filteredNodes;
			@struct.contextMenu = contextMenu;
			@struct.viewListType = viewListType;
			@struct.windowType = windowType;
			@struct.onSelection = onSelection;
			@struct.onCreation = onCreation;
			@struct.onFindById = onFindById;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<RagfairCategoriesPanel.Struct1137>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F46D RID: 62573 RVA: 0x0021C7B9 File Offset: 0x0021A9B9
		public void ClearIdFilter()
		{
			this.string_1 = string.Empty;
			this.SearchInputField.text = string.Empty;
		}

		// Token: 0x0600F46E RID: 62574 RVA: 0x0021C7D6 File Offset: 0x0021A9D6
		public void method_3(GClass3940 cancellableFilter)
		{
			base.Filter(this.SearchInputField.text).HandleExceptions();
		}

		// Token: 0x0600F46F RID: 62575 RVA: 0x005E3EF8 File Offset: 0x005E20F8
		public void method_4(EntityNodeClass node)
		{
			RagfairCategoriesPanel.Class3103 @class = new RagfairCategoriesPanel.Class3103();
			@class.node = node;
			string text;
			EntityNodeClass entityNodeClass;
			base.FilteredNodes.FirstOrDefault(new Func<KeyValuePair<string, EntityNodeClass>, bool>(@class.method_0)).Deconstruct(out text, out entityNodeClass);
			EntityNodeClass entityNodeClass2 = entityNodeClass;
			if (entityNodeClass2 == null)
			{
				return;
			}
			entityNodeClass2.SetChildrenCount(@class.node.Count);
		}

		// Token: 0x0600F470 RID: 62576 RVA: 0x0021C7EE File Offset: 0x0021A9EE
		public void method_5(EntityNodeClass node)
		{
			if (base.FilteredNodes.ContainsKey(node.Data.Id))
			{
				base.FilteredNodes.Remove(node.Data.Id);
			}
		}

		// Token: 0x0600F471 RID: 62577 RVA: 0x0021C81F File Offset: 0x0021AA1F
		public void method_6(EntityNodeClass node)
		{
			if (!base.FilteredNodes.ContainsKey(node.Data.Id))
			{
				base.FilteredNodes.Add(node.Data.Id, node);
			}
		}

		// Token: 0x0600F472 RID: 62578 RVA: 0x0021C850 File Offset: 0x0021AA50
		public void method_7()
		{
			base.FilteredNodes.Clear();
		}

		// Token: 0x0600F473 RID: 62579 RVA: 0x0021C85D File Offset: 0x0021AA5D
		public void SetInputFieldText(string text)
		{
			this.SearchInputField.text = text;
		}

		// Token: 0x0600F474 RID: 62580 RVA: 0x005E3F4C File Offset: 0x005E214C
		public void method_8(EntityNodeClass node)
		{
			this.ViewNodes.Remove(node.Data.Id);
			if (this.ViewNodes.Count > 0)
			{
				NodeBaseView value = this.ViewNodes.First<KeyValuePair<string, NodeBaseView>>().Value;
				this.OnSelection(value, value.Node.Data.Id);
				return;
			}
			this.OnSelection(null, string.Empty);
		}

		// Token: 0x0600F475 RID: 62581 RVA: 0x005E3FC0 File Offset: 0x005E21C0
		public void method_9(string arg)
		{
			RagfairCategoriesPanel.Struct1136 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.ragfairCategoriesPanel_0 = this;
			@struct.arg = arg;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<RagfairCategoriesPanel.Struct1136>(ref @struct);
		}

		// Token: 0x0600F476 RID: 62582 RVA: 0x0021C86B File Offset: 0x0021AA6B
		public override bool Allowed(EntityNodeClass node)
		{
			return node.Parent == null || !node.Parent.Data.Id.Contains("5b619f1a86f77450a702a6f3");
		}

		// Token: 0x0600F477 RID: 62583 RVA: 0x005E4000 File Offset: 0x005E2200
		public override void Close()
		{
			this.SearchInputField.onEndEdit.RemoveListener(new UnityAction<string>(this.method_9));
			this.string_1 = string.Empty;
			this.SearchInputField.text = string.Empty;
			this.ViewNodes.Clear();
			base.Close();
		}

		// Token: 0x0600F479 RID: 62585 RVA: 0x005E4058 File Offset: 0x005E2258
		[CompilerGenerated]
		public void method_10(PointerEventData eventData)
		{
			RagfairCategoriesPanel.Class3104 @class = new RagfairCategoriesPanel.Class3104();
			@class.ragfairCategoriesPanel_0 = this;
			@class.buffer = GUIUtility.systemCopyBuffer;
			if (string.IsNullOrEmpty(@class.buffer))
			{
				return;
			}
			if (!@class.buffer.StartsWith("#"))
			{
				return;
			}
			if (base.ContextMenu.gameObject.activeSelf)
			{
				base.ContextMenu.Close();
				return;
			}
			if (eventData.button != PointerEventData.InputButton.Right)
			{
				return;
			}
			base.ContextMenu.Show<GClass3787.EOfferIdContextInteraction>(eventData.position, new GClass3787(new Action(base.ContextMenu.Close), null, null, new Action(@class.method_0)), null, null);
		}

		// Token: 0x0400BB32 RID: 47922
		private Action<string> action_2;

		// Token: 0x0400BB33 RID: 47923
		private string string_1;

		// Token: 0x02003600 RID: 13824
		[CompilerGenerated]
		public class Class3103
		{
			// Token: 0x06015028 RID: 86056 RVA: 0x0025C4BC File Offset: 0x0025A6BC
			public bool method_0(KeyValuePair<string, EntityNodeClass> x)
			{
				return x.Key == this.node.Data.Id && x.Value != this.node;
			}

			// Token: 0x04011BD4 RID: 72660
			public EntityNodeClass node;
		}

		// Token: 0x02003601 RID: 13825
		[CompilerGenerated]
		public class Class3104
		{
			// Token: 0x0601502A RID: 86058 RVA: 0x0025C4F8 File Offset: 0x0025A6F8
			public void method_0()
			{
				this.ragfairCategoriesPanel_0.SearchInputField.text = this.buffer;
				this.ragfairCategoriesPanel_0.SearchInputField.Select();
			}

			// Token: 0x04011BD5 RID: 72661
			public string buffer;

			// Token: 0x04011BD6 RID: 72662
			public RagfairCategoriesPanel ragfairCategoriesPanel_0;
		}

		// Token: 0x02003602 RID: 13826
		[CompilerGenerated]
		public class Class3105
		{
			// Token: 0x0601502C RID: 86060 RVA: 0x0025C528 File Offset: 0x0025A728
			public CombinedView method_0(EntityNodeClass arg)
			{
				return this.ragfairCategoriesPanel_0.CombinedCategoryView;
			}

			// Token: 0x0601502D RID: 86061 RVA: 0x0025C535 File Offset: 0x0025A735
			public Transform method_1(EntityNodeClass arg)
			{
				return this.ragfairCategoriesPanel_0.CategoryViewsContainer;
			}

			// Token: 0x0601502E RID: 86062 RVA: 0x00706920 File Offset: 0x00704B20
			public void method_2(EntityNodeClass node, CombinedView view)
			{
				if (node.Data.Id.Contains("5b619f1a86f77450a702a6f3"))
				{
					return;
				}
				view.Show(this.ragfairCategoriesPanel_0.Ragfair, this.ragfairCategoriesPanel_0.CombinedCategoryView.CategoryView, this.ragfairCategoriesPanel_0.CombinedCategoryView.SubcategoryView, node, this.viewListType, this.windowType, this.ragfairCategoriesPanel_0.ViewNodes, this.forbiddenItem, this.ragfairCategoriesPanel_0.OnSelection, null);
				this.ragfairCategoriesPanel_0.ViewNodes.Add(node.Data.Id, view.SelectedView);
				Action<NodeBaseView, string> action = this.onCreation;
				if (action == null)
				{
					return;
				}
				action((node.Data.Type == ENodeType.Item) ? view.SubcategoryView : view.CategoryView, node.Data.Id);
			}

			// Token: 0x0601502F RID: 86063 RVA: 0x007069F8 File Offset: 0x00704BF8
			public void method_3()
			{
				this.originalNodes.ItemRemoved -= this.ragfairCategoriesPanel_0.method_5;
				this.originalNodes.ItemAdded -= this.ragfairCategoriesPanel_0.method_6;
				this.originalNodes.AllItemsRemoved -= this.ragfairCategoriesPanel_0.method_7;
			}

			// Token: 0x06015030 RID: 86064 RVA: 0x00706A5C File Offset: 0x00704C5C
			public void method_4()
			{
				this.ragfairCategoriesPanel_0.ViewList.OnRemove -= this.ragfairCategoriesPanel_0.method_8;
				this.ragfair.CancellableFilters.ItemAdded -= this.ragfairCategoriesPanel_0.method_3;
				this.ragfair.CancellableFilters.ItemRemoved -= this.ragfairCategoriesPanel_0.method_3;
			}

			// Token: 0x04011BD7 RID: 72663
			public RagfairCategoriesPanel ragfairCategoriesPanel_0;

			// Token: 0x04011BD8 RID: 72664
			public EViewListType viewListType;

			// Token: 0x04011BD9 RID: 72665
			public EWindowType windowType;

			// Token: 0x04011BDA RID: 72666
			public string forbiddenItem;

			// Token: 0x04011BDB RID: 72667
			public Action<NodeBaseView, string> onCreation;

			// Token: 0x04011BDC RID: 72668
			public GClass1625 originalNodes;

			// Token: 0x04011BDD RID: 72669
			public RagFairClass ragfair;
		}

		// Token: 0x02003603 RID: 13827
		[CompilerGenerated]
		public class Class3106
		{
			// Token: 0x06015032 RID: 86066 RVA: 0x0025C54A File Offset: 0x0025A74A
			public void method_0()
			{
				this.value.OnCountUpdated -= this.class3105_0.ragfairCategoriesPanel_0.method_4;
			}

			// Token: 0x04011BDE RID: 72670
			public EntityNodeClass value;

			// Token: 0x04011BDF RID: 72671
			public RagfairCategoriesPanel.Class3105 class3105_0;
		}
	}
}
