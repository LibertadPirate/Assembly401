using System;
using System.Collections.Generic;
using EFT.UI.Ragfair;
using UnityEngine;

namespace EFT.HandBook
{
	// Token: 0x02001B56 RID: 6998
	public class HandbookCategoryView : CategoryView
	{
		// Token: 0x0600D466 RID: 54374 RVA: 0x0057131C File Offset: 0x0056F51C
		public override void Show(RagFairClass ragfair, NodeBaseView categoryView, NodeBaseView subcategoryView, EntityNodeClass node, EViewListType viewListType, EWindowType windowType, Dictionary<string, NodeBaseView> viewNodes, string forbiddenItem, Action<NodeBaseView, string> onCategorySelected, Action<NodeBaseView, string> onCategoryConfirmed = null)
		{
			base.Show(ragfair, categoryView, subcategoryView, node, viewListType, windowType, viewNodes, forbiddenItem, onCategorySelected, onCategoryConfirmed);
			base.ToggleObject.SetActive(!base.CanBeSelected || base.CanBeExpanded);
		}

		// Token: 0x0600D467 RID: 54375 RVA: 0x002049C4 File Offset: 0x00202BC4
		public override RectTransform GetSubcategoryContainer()
		{
			return this._nodesContainer;
		}

		// Token: 0x0400A3E1 RID: 41953
		[SerializeField]
		private RectTransform _nodesContainer;
	}
}
