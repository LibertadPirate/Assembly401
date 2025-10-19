using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x02002095 RID: 8341
	public class SubcategoryView : NodeBaseView
	{
		// Token: 0x06010441 RID: 66625 RVA: 0x0061F44C File Offset: 0x0061D64C
		public override void Show(RagFairClass ragfair, NodeBaseView categoryView, NodeBaseView subcategoryView, EntityNodeClass node, EViewListType viewListType, EWindowType windowType, Dictionary<string, NodeBaseView> viewNodes, string forbiddenItem, Action<NodeBaseView, string> onCategorySelected, Action<NodeBaseView, string> onCategoryConfirmed = null)
		{
			base.Show(ragfair, categoryView, subcategoryView, node, viewListType, windowType, viewNodes, forbiddenItem, onCategorySelected, onCategoryConfirmed);
			if (this._canvasGroup != null)
			{
				this._canvasGroup.SetUnlockStatus(!base.IsForbidden, true);
			}
			this.method_4(node);
		}

		// Token: 0x06010442 RID: 66626 RVA: 0x0061F49C File Offset: 0x0061D69C
		public void method_4(EntityNodeClass node)
		{
			bool flag = node.Parent == null || node.Children.Count > 0;
			this._mainLayoutElement.preferredHeight = (float)(flag ? 32 : 25);
			int num = flag ? 16 : 14;
			this.CategoryElementName.fontSize = (float)num;
			this.CategoryChildCount.fontSize = (float)num;
		}

		// Token: 0x06010443 RID: 66627 RVA: 0x0061F4FC File Offset: 0x0061D6FC
		public override void OffersCountUpdatedHandler(EntityNodeClass node)
		{
			if (this == null || base.gameObject == null)
			{
				return;
			}
			if (this.ViewListType == EViewListType.WeaponBuild && this.WindowType == EWindowType.OpenBuild)
			{
				base.gameObject.SetActive(true);
				this.CategoryChildCount.gameObject.SetActive(false);
				return;
			}
			base.OffersCountUpdatedHandler(node);
		}

		// Token: 0x0400C7F8 RID: 51192
		private const int int_0 = 32;

		// Token: 0x0400C7F9 RID: 51193
		private const int int_1 = 25;

		// Token: 0x0400C7FA RID: 51194
		private const int int_2 = 16;

		// Token: 0x0400C7FB RID: 51195
		private const int int_3 = 14;

		// Token: 0x0400C7FC RID: 51196
		[SerializeField]
		private LayoutElement _mainLayoutElement;

		// Token: 0x0400C7FD RID: 51197
		[SerializeField]
		private CanvasGroup _canvasGroup;
	}
}
