using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F5D RID: 8029
	public class BuildsCategoriesPanel : BrowseCategoriesPanel
	{
		// Token: 0x0600F790 RID: 63376 RVA: 0x005ED928 File Offset: 0x005EBB28
		public Task Show(RagFairClass ragfair, HandbookClass handbook, GClass1625 nodes, GClass1625 filteredNodes, [CanBeNull] SimpleContextMenu contextMenu, EViewListType viewListType, EWindowType windowType, [CanBeNull] string initialNodeId, Action<NodeBaseView, string> onSelection, Action<NodeBaseView, string> onConfirmedSelection)
		{
			BuildsCategoriesPanel.Struct1168 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.buildsCategoriesPanel_0 = this;
			@struct.ragfair = ragfair;
			@struct.handbook = handbook;
			@struct.nodes = nodes;
			@struct.filteredNodes = filteredNodes;
			@struct.contextMenu = contextMenu;
			@struct.viewListType = viewListType;
			@struct.windowType = windowType;
			@struct.initialNodeId = initialNodeId;
			@struct.onSelection = onSelection;
			@struct.onConfirmedSelection = onConfirmedSelection;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BuildsCategoriesPanel.Struct1168>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400BDB3 RID: 48563
		[SerializeField]
		private ScrollRectNoDrag _scrollRect;

		// Token: 0x02003668 RID: 13928
		[CompilerGenerated]
		public class Class3156
		{
			// Token: 0x06015133 RID: 86323 RVA: 0x0025CFFD File Offset: 0x0025B1FD
			public CombinedView method_0(EntityNodeClass arg)
			{
				return this.buildsCategoriesPanel_0.CombinedCategoryView;
			}

			// Token: 0x06015134 RID: 86324 RVA: 0x0025D00A File Offset: 0x0025B20A
			public Transform method_1(EntityNodeClass arg)
			{
				return this.buildsCategoriesPanel_0.CategoryViewsContainer;
			}

			// Token: 0x06015135 RID: 86325 RVA: 0x0070A328 File Offset: 0x00708528
			public void method_2(EntityNodeClass node, CombinedView view)
			{
				view.Show(this.buildsCategoriesPanel_0.Ragfair, this.buildsCategoriesPanel_0.CombinedCategoryView.CategoryView, this.buildsCategoriesPanel_0.CombinedCategoryView.SubcategoryView, node, this.viewListType, this.windowType, this.buildsCategoriesPanel_0.ViewNodes, string.Empty, this.buildsCategoriesPanel_0.OnSelection, this.onConfirmedSelection);
				this.buildsCategoriesPanel_0.ViewNodes.Add(node.Data.Id, view.SelectedView);
				if (!(node.Data.Id != "Builds") && !this.initialNodeId.IsNullOrEmpty())
				{
					NodeBaseView nodeBaseView = this.buildsCategoriesPanel_0.GetNode(this.initialNodeId);
					if (nodeBaseView == null)
					{
						nodeBaseView = view.CategoryView;
					}
					((CategoryView)nodeBaseView).OpenCategory();
					RectTransform child = nodeBaseView.RectTransform();
					this.buildsCategoriesPanel_0._scrollRect.KeepChildInScrollViewPort(child, EMoveDirection.UpToDown, default(Vector2));
					return;
				}
			}

			// Token: 0x04011D2F RID: 73007
			public BuildsCategoriesPanel buildsCategoriesPanel_0;

			// Token: 0x04011D30 RID: 73008
			public EViewListType viewListType;

			// Token: 0x04011D31 RID: 73009
			public EWindowType windowType;

			// Token: 0x04011D32 RID: 73010
			public Action<NodeBaseView, string> onConfirmedSelection;

			// Token: 0x04011D33 RID: 73011
			public string initialNodeId;
		}
	}
}
