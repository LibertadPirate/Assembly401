using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EE5 RID: 7909
	public class ItemOnGrid : UIElement
	{
		// Token: 0x0600F361 RID: 62305 RVA: 0x005DF658 File Offset: 0x005DD858
		public void Show([CanBeNull] Item item, bool correctSize = true, bool examined = true)
		{
			ItemOnGrid.Class3080 @class = new ItemOnGrid.Class3080();
			@class.itemOnGrid_0 = this;
			@class.examined = examined;
			base.ShowGameObject();
			XYCellSizeStruct cellPixelSize = ItemViewFactory.GetCellPixelSize((item != null) ? item.CalculateCellSize() : new XYCellSizeStruct(1, 1));
			LayoutElement component = base.GetComponent<LayoutElement>();
			if (component != null)
			{
				component.minWidth = (float)cellPixelSize.X;
				component.minHeight = (float)cellPixelSize.Y;
			}
			else
			{
				((RectTransform)base.transform).sizeDelta = cellPixelSize;
			}
			@class.itemIcon = ((item != null) ? ItemViewFactory.LoadItemIcon(item, 1, false) : null);
			if (@class.itemIcon != null)
			{
				this.UI.BindEvent(@class.itemIcon.Changed, new Action(@class.method_0));
				return;
			}
			this.Icon.gameObject.SetActive(false);
		}

		// Token: 0x0400BA3E RID: 47678
		[SerializeField]
		protected Image Icon;

		// Token: 0x020035D8 RID: 13784
		[CompilerGenerated]
		public class Class3080
		{
			// Token: 0x06014FC1 RID: 85953 RVA: 0x00704A1C File Offset: 0x00702C1C
			public void method_0()
			{
				this.itemOnGrid_0.Icon.gameObject.SetActive(this.itemIcon.Sprite != null);
				this.itemOnGrid_0.Icon.sprite = this.itemIcon.Sprite;
				this.itemOnGrid_0.Icon.SetNativeSize();
				this.itemOnGrid_0.Icon.color = (this.examined ? new Color(255f, 255f, 255f, 255f) : new Color(0f, 0f, 0f, 178f));
			}

			// Token: 0x04011B36 RID: 72502
			public ItemOnGrid itemOnGrid_0;

			// Token: 0x04011B37 RID: 72503
			public GClass929 itemIcon;

			// Token: 0x04011B38 RID: 72504
			public bool examined;
		}
	}
}
