using System;
using System.Runtime.CompilerServices;
using EFT.UI.WeaponModding;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001E34 RID: 7732
	public class ItemInfoWindowLabels : UIElement
	{
		// Token: 0x1700288B RID: 10379
		// (get) Token: 0x0600ED2F RID: 60719 RVA: 0x00216DD3 File Offset: 0x00214FD3
		public DragTrigger DragTrigger_0
		{
			get
			{
				if (this.dragTrigger_0 == null)
				{
					this.dragTrigger_0 = this._previewPanel.AddComponent<DragTrigger>();
				}
				return this.dragTrigger_0;
			}
		}

		// Token: 0x1700288C RID: 10380
		// (get) Token: 0x0600ED30 RID: 60720 RVA: 0x00216DFA File Offset: 0x00214FFA
		public ScrollTrigger ScrollTrigger_0
		{
			get
			{
				if (this.scrollTrigger_0 == null)
				{
					this.scrollTrigger_0 = this._previewPanel.AddComponent<ScrollTrigger>();
				}
				return this.scrollTrigger_0;
			}
		}

		// Token: 0x0600ED31 RID: 60721 RVA: 0x005C3FF4 File Offset: 0x005C21F4
		public void Show(WeaponPreview weaponPreview, bool canDrag = true)
		{
			this.weaponPreview_0 = weaponPreview;
			if (canDrag)
			{
				this.DragTrigger_0.onDrag += this.method_4;
				this.UI.AddDisposable(new Action(this.method_6));
			}
			this.ScrollTrigger_0.OnOnScroll += this.method_5;
			this.UI.AddDisposable(new Action(this.method_7));
			base.ShowGameObject();
		}

		// Token: 0x0600ED32 RID: 60722 RVA: 0x00216E21 File Offset: 0x00215021
		public void method_0(string value)
		{
			this._caption.text = value;
		}

		// Token: 0x0600ED33 RID: 60723 RVA: 0x00216E2F File Offset: 0x0021502F
		public void method_1(string value, bool addToText = false)
		{
			this._itemType.text = (addToText ? (this._itemType.text + value) : value);
		}

		// Token: 0x0600ED34 RID: 60724 RVA: 0x00216E53 File Offset: 0x00215053
		public void method_2(string value)
		{
			this._description.text = value;
		}

		// Token: 0x0600ED35 RID: 60725 RVA: 0x00216E61 File Offset: 0x00215061
		public void method_3(string value)
		{
			this._weightText.text = value;
		}

		// Token: 0x0600ED36 RID: 60726 RVA: 0x00216E6F File Offset: 0x0021506F
		public void method_4(PointerEventData pointerData)
		{
			this.weaponPreview_0.Rotate(pointerData.delta.x, pointerData.delta.y, 0f, 0f);
		}

		// Token: 0x0600ED37 RID: 60727 RVA: 0x00216E9C File Offset: 0x0021509C
		public void method_5(PointerEventData pointerData)
		{
			this.weaponPreview_0.Zoom(pointerData.scrollDelta.y * 0.12f);
		}

		// Token: 0x0600ED39 RID: 60729 RVA: 0x00216EC2 File Offset: 0x002150C2
		[CompilerGenerated]
		public void method_6()
		{
			this.dragTrigger_0.onDrag -= this.method_4;
		}

		// Token: 0x0600ED3A RID: 60730 RVA: 0x00216EDB File Offset: 0x002150DB
		[CompilerGenerated]
		public void method_7()
		{
			this.scrollTrigger_0.OnOnScroll -= this.method_5;
		}

		// Token: 0x0400B427 RID: 46119
		private const float float_0 = 0.12f;

		// Token: 0x0400B428 RID: 46120
		[SerializeField]
		private GameObject _previewPanel;

		// Token: 0x0400B429 RID: 46121
		[SerializeField]
		private CustomTextMeshProUGUI _caption;

		// Token: 0x0400B42A RID: 46122
		[SerializeField]
		private CustomTextMeshProUGUI _itemType;

		// Token: 0x0400B42B RID: 46123
		[SerializeField]
		private CustomTextMeshProUGUI _description;

		// Token: 0x0400B42C RID: 46124
		[SerializeField]
		private CustomTextMeshProUGUI _weightText;

		// Token: 0x0400B42D RID: 46125
		private DragTrigger dragTrigger_0;

		// Token: 0x0400B42E RID: 46126
		private ScrollTrigger scrollTrigger_0;

		// Token: 0x0400B42F RID: 46127
		private WeaponPreview weaponPreview_0;
	}
}
