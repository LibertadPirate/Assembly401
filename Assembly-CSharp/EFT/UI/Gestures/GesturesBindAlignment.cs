using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Gestures
{
	// Token: 0x02002069 RID: 8297
	public abstract class GesturesBindAlignment : MonoBehaviour, PredefinedLayoutGroup.GInterface500
	{
		// Token: 0x0601021B RID: 66075 RVA: 0x0022757D File Offset: 0x0022577D
		public virtual void AlignToCenter()
		{
			this._textField.alignment = TextAlignmentOptions.Center;
			this.method_0();
		}

		// Token: 0x0601021C RID: 66076 RVA: 0x00227595 File Offset: 0x00225795
		public virtual void AlignToLeft()
		{
			this._textField.alignment = TextAlignmentOptions.Left;
			this.method_1();
		}

		// Token: 0x0601021D RID: 66077 RVA: 0x002275AD File Offset: 0x002257AD
		public virtual void AlignToRight()
		{
			this._textField.alignment = TextAlignmentOptions.Right;
			this.method_0();
		}

		// Token: 0x0601021E RID: 66078 RVA: 0x002275C5 File Offset: 0x002257C5
		public virtual void AlignToTop()
		{
			this.AlignToCenter();
		}

		// Token: 0x0601021F RID: 66079 RVA: 0x002275CD File Offset: 0x002257CD
		public virtual void AlignToBottom()
		{
			this.AlignToCenter();
		}

		// Token: 0x06010220 RID: 66080 RVA: 0x006159B8 File Offset: 0x00613BB8
		public void method_0()
		{
			RectTransform rectTransform = this.HotkeyImage.rectTransform;
			if (!GesturesBindAlignment.smethod_0(rectTransform))
			{
				return;
			}
			GesturesBindAlignment.smethod_1(rectTransform);
			this.HotkeyImage.sprite = this._leftHotkeySprite;
		}

		// Token: 0x06010221 RID: 66081 RVA: 0x006159F4 File Offset: 0x00613BF4
		public void method_1()
		{
			RectTransform rectTransform = this.HotkeyImage.rectTransform;
			if (GesturesBindAlignment.smethod_0(rectTransform))
			{
				return;
			}
			GesturesBindAlignment.smethod_1(rectTransform);
			this.HotkeyImage.sprite = this._rightHotkeySprite;
		}

		// Token: 0x06010222 RID: 66082 RVA: 0x002275D5 File Offset: 0x002257D5
		public static bool smethod_0(RectTransform rectTransform)
		{
			return rectTransform.anchorMin.x > 0.5f;
		}

		// Token: 0x06010223 RID: 66083 RVA: 0x002275E9 File Offset: 0x002257E9
		public static void smethod_1(RectTransform rectTransform)
		{
			RectTransformUtility.FlipLayoutOnAxis(rectTransform, 0, false, false);
		}

		// Token: 0x06010224 RID: 66084 RVA: 0x002275F4 File Offset: 0x002257F4
		public GesturesBindAlignment()
		{
		}

		// Token: 0x0400C64F RID: 50767
		[SerializeField]
		protected RectTransform BindRoot;

		// Token: 0x0400C650 RID: 50768
		[SerializeField]
		protected Image HotkeyImage;

		// Token: 0x0400C651 RID: 50769
		[SerializeField]
		private CustomTextMeshProUGUI _textField;

		// Token: 0x0400C652 RID: 50770
		[SerializeField]
		private Sprite _leftHotkeySprite;

		// Token: 0x0400C653 RID: 50771
		[SerializeField]
		private Sprite _rightHotkeySprite;
	}
}
