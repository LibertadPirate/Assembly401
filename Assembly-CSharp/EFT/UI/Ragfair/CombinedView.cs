using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HandBook;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Ragfair
{
	// Token: 0x02002093 RID: 8339
	public class CombinedView : UIElement
	{
		// Token: 0x17002AFF RID: 11007
		// (get) Token: 0x06010416 RID: 66582 RVA: 0x00228DE1 File Offset: 0x00226FE1
		public NodeBaseView CategoryView
		{
			get
			{
				return this._categoryView;
			}
		}

		// Token: 0x17002B00 RID: 11008
		// (get) Token: 0x06010417 RID: 66583 RVA: 0x00228DE9 File Offset: 0x00226FE9
		public NodeBaseView SubcategoryView
		{
			get
			{
				return this._subcategoryView;
			}
		}

		// Token: 0x17002B01 RID: 11009
		// (get) Token: 0x06010418 RID: 66584 RVA: 0x0061EB3C File Offset: 0x0061CD3C
		public NodeBaseView SelectedView
		{
			get
			{
				if (this._categoryView.gameObject.activeSelf)
				{
					return this.CategoryView;
				}
				if (this._subcategoryView.gameObject.activeSelf)
				{
					return this.SubcategoryView;
				}
				if (this._categoryView.Node == null)
				{
					return this.SubcategoryView;
				}
				return this.CategoryView;
			}
		}

		// Token: 0x06010419 RID: 66585 RVA: 0x0061EB98 File Offset: 0x0061CD98
		public void Show([CanBeNull] RagFairClass ragfair, NodeBaseView categoryView, NodeBaseView subcategoryView, EntityNodeClass node, EViewListType viewListType, EWindowType windowType, Dictionary<string, NodeBaseView> viewNodes, string forbiddenItem, Action<NodeBaseView, string> onSelection, Action<NodeBaseView, string> onConfirmedSelection = null)
		{
			CombinedView.Class3449 @class = new CombinedView.Class3449();
			@class.node = node;
			@class.combinedView_0 = this;
			this.ragFairClass = ragfair;
			this.eviewListType_0 = viewListType;
			base.ShowGameObject();
			if (@class.node.Data.Type == ENodeType.Category)
			{
				this._categoryView.Show(this.ragFairClass, categoryView, subcategoryView, @class.node, this.eviewListType_0, windowType, viewNodes, forbiddenItem, onSelection, onConfirmedSelection);
			}
			else
			{
				this._subcategoryView.Show(this.ragFairClass, categoryView, subcategoryView, @class.node, this.eviewListType_0, windowType, viewNodes, forbiddenItem, onSelection, onConfirmedSelection);
			}
			if (this.eviewListType_0.IsUpdateChildStatus())
			{
				@class.node.OnCountUpdated += this.method_0;
				this.UI.AddDisposable(new Action(@class.method_0));
			}
			this.method_0(@class.node);
		}

		// Token: 0x0601041A RID: 66586 RVA: 0x0061EC7C File Offset: 0x0061CE7C
		public void method_0(EntityNodeClass node)
		{
			if (this == null)
			{
				return;
			}
			string handbookId = this.ragFairClass.FilterRule.HandbookId;
			HandbookData data = node.Data;
			if (handbookId == ((data != null) ? data.Id : null))
			{
				base.gameObject.SetActive(true);
				return;
			}
			base.gameObject.SetActive(node.CanShowNodeView(this.eviewListType_0));
		}

		// Token: 0x0601041B RID: 66587 RVA: 0x0061ECE4 File Offset: 0x0061CEE4
		public override void Close()
		{
			if (this._categoryView.gameObject.activeSelf)
			{
				this._categoryView.Close();
			}
			if (this._subcategoryView.gameObject.activeSelf)
			{
				this._subcategoryView.Close();
			}
			base.Close();
		}

		// Token: 0x0400C7D5 RID: 51157
		[SerializeField]
		private CategoryView _categoryView;

		// Token: 0x0400C7D6 RID: 51158
		[SerializeField]
		private NodeBaseView _subcategoryView;

		// Token: 0x0400C7D7 RID: 51159
		private EViewListType eviewListType_0;

		// Token: 0x0400C7D8 RID: 51160
		private RagFairClass ragFairClass;

		// Token: 0x020037F5 RID: 14325
		[CompilerGenerated]
		public class Class3449
		{
			// Token: 0x06015670 RID: 87664 RVA: 0x00260DD6 File Offset: 0x0025EFD6
			public void method_0()
			{
				this.node.OnCountUpdated -= this.combinedView_0.method_0;
			}

			// Token: 0x0401224D RID: 74317
			public EntityNodeClass node;

			// Token: 0x0401224E RID: 74318
			public CombinedView combinedView_0;
		}
	}
}
