using System;
using UnityEngine;

namespace EFT.UI.Gestures
{
	// Token: 0x02002066 RID: 8294
	public class GestureItemBindAlignment : GesturesBindAlignment
	{
		// Token: 0x06010203 RID: 66051 RVA: 0x00615478 File Offset: 0x00613678
		public override void AlignToCenter()
		{
			base.AlignToCenter();
			Vector2 vector = new Vector2(0.5f, 0f);
			this.BindRoot.anchorMin = vector;
			this.BindRoot.anchorMax = vector;
			this.BindRoot.pivot = new Vector2(0.5f, 1f);
			this.BindRoot.anchoredPosition = new Vector2(0.5f * this.HotkeyImage.rectTransform.rect.width, -this._hotkeySpacing);
		}

		// Token: 0x06010204 RID: 66052 RVA: 0x00615504 File Offset: 0x00613704
		public override void AlignToLeft()
		{
			base.AlignToLeft();
			Vector2 vector = new Vector2(1f, 0.5f);
			this.BindRoot.anchorMin = vector;
			this.BindRoot.anchorMax = vector;
			this.BindRoot.pivot = new Vector2(0f, 0.5f);
			this.BindRoot.anchoredPosition = new Vector2(this._hotkeySpacing, 0f);
		}

		// Token: 0x06010205 RID: 66053 RVA: 0x00615578 File Offset: 0x00613778
		public override void AlignToRight()
		{
			base.AlignToRight();
			Vector2 vector = new Vector2(0f, 0.5f);
			this.BindRoot.anchorMin = vector;
			this.BindRoot.anchorMax = vector;
			this.BindRoot.pivot = new Vector2(1f, 0.5f);
			this.BindRoot.anchoredPosition = new Vector2(-this._hotkeySpacing, 0f);
		}

		// Token: 0x06010206 RID: 66054 RVA: 0x006155EC File Offset: 0x006137EC
		public override void AlignToTop()
		{
			base.AlignToTop();
			Vector2 vector = new Vector2(0.5f, 1f);
			this.BindRoot.anchorMin = vector;
			this.BindRoot.anchorMax = vector;
			this.BindRoot.pivot = new Vector2(0.5f, 0f);
			this.BindRoot.anchoredPosition = new Vector2(0.5f * this.HotkeyImage.rectTransform.rect.width, this._hotkeySpacing);
		}

		// Token: 0x06010207 RID: 66055 RVA: 0x0022746D File Offset: 0x0022566D
		public override void AlignToBottom()
		{
			this.AlignToCenter();
		}

		// Token: 0x0400C63A RID: 50746
		[SerializeField]
		private float _hotkeySpacing = 3f;
	}
}
