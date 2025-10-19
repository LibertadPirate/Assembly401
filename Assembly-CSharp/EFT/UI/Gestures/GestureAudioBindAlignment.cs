using System;
using TMPro;
using UnityEngine;

namespace EFT.UI.Gestures
{
	// Token: 0x02002064 RID: 8292
	public class GestureAudioBindAlignment : GesturesBindAlignment
	{
		// Token: 0x060101F4 RID: 66036 RVA: 0x006153B4 File Offset: 0x006135B4
		public override void AlignToCenter()
		{
			base.AlignToCenter();
			this._situationLabel.alignment = TextAlignmentOptions.Left;
			this.BindRoot.pivot = new Vector2(0.5f, 0.5f);
			this.BindRoot.anchoredPosition += 0.5f * this.HotkeyImage.rectTransform.rect.width * Vector2.right;
		}

		// Token: 0x060101F5 RID: 66037 RVA: 0x0022736F File Offset: 0x0022556F
		public override void AlignToLeft()
		{
			base.AlignToLeft();
			this._situationLabel.alignment = TextAlignmentOptions.Left;
			this.BindRoot.pivot = new Vector2(0f, 0.5f);
		}

		// Token: 0x060101F6 RID: 66038 RVA: 0x002273A1 File Offset: 0x002255A1
		public override void AlignToRight()
		{
			base.AlignToRight();
			this._situationLabel.alignment = TextAlignmentOptions.Right;
			this.BindRoot.pivot = new Vector2(1f, 0.5f);
		}

		// Token: 0x0400C637 RID: 50743
		[SerializeField]
		private CustomTextMeshProUGUI _situationLabel;
	}
}
