using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.UI;
using EFT.UI.Ragfair;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.HandBook
{
	// Token: 0x02001B4E RID: 6990
	public class HandbookCategoriesPanel : BrowseCategoriesPanel
	{
		// Token: 0x0600D419 RID: 54297 RVA: 0x002045A2 File Offset: 0x002027A2
		public override void Awake()
		{
			this.SearchInputField.onValueChanged.AddListener(new UnityAction<string>(this.method_3));
		}

		// Token: 0x0600D41A RID: 54298 RVA: 0x00570810 File Offset: 0x0056EA10
		public Task Show(RagFairClass ragfair, HandbookClass handbook, GClass1625 nodes, GClass1625 filteredNodes, ItemUiContext itemUiContext, List<MongoID> questItems, Action<NodeBaseView, string> onSelection)
		{
			HandbookCategoriesPanel.Struct931 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.handbookCategoriesPanel_0 = this;
			@struct.ragfair = ragfair;
			@struct.handbook = handbook;
			@struct.nodes = nodes;
			@struct.filteredNodes = filteredNodes;
			@struct.itemUiContext = itemUiContext;
			@struct.questItems = questItems;
			@struct.onSelection = onSelection;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HandbookCategoriesPanel.Struct931>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600D41B RID: 54299 RVA: 0x002045C0 File Offset: 0x002027C0
		public override void FilterHandler()
		{
			this._entitiesPanel.ClearEntity();
			base.FilterHandler();
		}

		// Token: 0x0600D41C RID: 54300 RVA: 0x002045D3 File Offset: 0x002027D3
		public override void Close()
		{
			this._entitiesPanel.Close();
			base.Close();
		}

		// Token: 0x0600D41E RID: 54302 RVA: 0x00570890 File Offset: 0x0056EA90
		[CompilerGenerated]
		public void method_3(string arg)
		{
			HandbookCategoriesPanel.Struct930 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.handbookCategoriesPanel_0 = this;
			@struct.arg = arg;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<HandbookCategoriesPanel.Struct930>(ref @struct);
		}

		// Token: 0x0400A3C2 RID: 41922
		[SerializeField]
		private EntitiesPanel _entitiesPanel;

		// Token: 0x0400A3C3 RID: 41923
		[SerializeField]
		protected CombinedView WishlistCombinedCategoryView;

		// Token: 0x0200324A RID: 12874
		[CompilerGenerated]
		public class Class2524
		{
			// Token: 0x06014413 RID: 82963 RVA: 0x006E7DF8 File Offset: 0x006E5FF8
			public CombinedView method_0(EntityNodeClass node)
			{
				if (!(node.Id == "Wishlist") && (node.Parent == null || !(node.Parent.Id == "Wishlist")))
				{
					return this.handbookCategoriesPanel_0.CombinedCategoryView;
				}
				return this.handbookCategoriesPanel_0.WishlistCombinedCategoryView;
			}

			// Token: 0x06014414 RID: 82964 RVA: 0x0025458B File Offset: 0x0025278B
			public Transform method_1(EntityNodeClass arg)
			{
				return this.handbookCategoriesPanel_0.CategoryViewsContainer;
			}

			// Token: 0x06014415 RID: 82965 RVA: 0x006E7E50 File Offset: 0x006E6050
			public void method_2(EntityNodeClass item, CombinedView view)
			{
				if (item.Data.Type == ENodeType.Category)
				{
					if (item.Data.Id == "5b619f1a86f77450a702a6f3")
					{
						IEnumerable<EntityNodeClass> children = item.Children;
						Func<EntityNodeClass, bool> predicate;
						if ((predicate = this.func_0) == null)
						{
							predicate = (this.func_0 = new Func<EntityNodeClass, bool>(this.method_3));
						}
						item.SetChildrenCount(children.Count(predicate));
					}
					CombinedView combinedView = this.method_0(item);
					RagFairClass ragfair = this.handbookCategoriesPanel_0.Ragfair;
					NodeBaseView categoryView = combinedView.CategoryView;
					NodeBaseView subcategoryView = combinedView.SubcategoryView;
					EViewListType viewListType = EViewListType.Handbook;
					EWindowType windowType = EWindowType.Handbook;
					Dictionary<string, NodeBaseView> viewNodes = this.handbookCategoriesPanel_0.ViewNodes;
					string empty = string.Empty;
					Action<NodeBaseView, string> onSelection;
					if ((onSelection = this.action_0) == null)
					{
						onSelection = (this.action_0 = new Action<NodeBaseView, string>(this.method_4));
					}
					view.Show(ragfair, categoryView, subcategoryView, item, viewListType, windowType, viewNodes, empty, onSelection, null);
					this.handbookCategoriesPanel_0.ViewNodes.Add(item.Data.Id, view.SelectedView);
					return;
				}
				this.handbookCategoriesPanel_0._entitiesPanel.AddToFilteredList(item);
			}

			// Token: 0x06014416 RID: 82966 RVA: 0x00254598 File Offset: 0x00252798
			public bool method_3(EntityNodeClass x)
			{
				return this.questItems.Contains(x.Data.Item.TemplateId);
			}

			// Token: 0x06014417 RID: 82967 RVA: 0x002545B5 File Offset: 0x002527B5
			public void method_4(NodeBaseView nodeView, string id)
			{
				this.handbookCategoriesPanel_0._entitiesPanel.ShowEntity(nodeView.Node);
				this.handbookCategoriesPanel_0.OnSelection(nodeView, id);
			}

			// Token: 0x04010E78 RID: 69240
			public HandbookCategoriesPanel handbookCategoriesPanel_0;

			// Token: 0x04010E79 RID: 69241
			public List<MongoID> questItems;

			// Token: 0x04010E7A RID: 69242
			public Func<EntityNodeClass, bool> func_0;

			// Token: 0x04010E7B RID: 69243
			public Action<NodeBaseView, string> action_0;
		}
	}
}
