using System;
using EFT.HandBook;
using UnityEngine;

namespace UI.Trading_UI.Ragfair.NodeView
{
	// Token: 0x020009D1 RID: 2513
	public class WishlistCategoryView : HandbookCategoryView
	{
		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06005244 RID: 21060 RVA: 0x001AEDB9 File Offset: 0x001ACFB9
		public override Color DefaultBackgroundColor
		{
			get
			{
				return this._defaultBackgroundColor;
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06005245 RID: 21061 RVA: 0x001AEDC1 File Offset: 0x001ACFC1
		public override Color HoverBackgroundColor
		{
			get
			{
				return this._hoverBackgroundColor;
			}
		}

		// Token: 0x040048BD RID: 18621
		[SerializeField]
		private Color _defaultBackgroundColor;

		// Token: 0x040048BE RID: 18622
		[SerializeField]
		private Color _hoverBackgroundColor;
	}
}
