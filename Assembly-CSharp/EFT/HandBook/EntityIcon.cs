using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.HandBook
{
	// Token: 0x02001B4A RID: 6986
	public class EntityIcon : UIElement
	{
		// Token: 0x0600D3DF RID: 54239 RVA: 0x0056F354 File Offset: 0x0056D554
		public void Awake()
		{
			this._iconImage.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
			HoverTrigger orAddComponent = this.GetOrAddComponent<HoverTrigger>();
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			orAddComponent.OnHoverStart += this.method_1;
			orAddComponent.OnHoverEnd += this.method_2;
		}

		// Token: 0x0600D3E0 RID: 54240 RVA: 0x0056F3C0 File Offset: 0x0056D5C0
		public void Show(Item item)
		{
			this.item_0 = item;
			base.gameObject.SetActive(this.item_0 != null);
			if (this.item_0 == null)
			{
				return;
			}
			Color color = this.item_0.BackgroundColor.ToColor();
			color.a = 0.3019608f;
			this._colorPanel.color = color;
			this.gclass929_0 = ItemViewFactory.LoadItemIcon(this.item_0, 1, false);
			this.UI.AddDisposable(this.gclass929_0.Changed.Bind(new Action(this.method_0)));
			this._itemStats.SetStaticInfo(this.item_0, true);
		}

		// Token: 0x0600D3E1 RID: 54241 RVA: 0x0056F468 File Offset: 0x0056D668
		public void method_0()
		{
			if (this._loader == null)
			{
				return;
			}
			this._loader.SetActive(this.gclass929_0.Sprite == null);
			this._iconImage.gameObject.SetActive(this.gclass929_0.Sprite != null);
			this._iconImage.sprite = this.gclass929_0.Sprite;
		}

		// Token: 0x0600D3E2 RID: 54242 RVA: 0x0020435F File Offset: 0x0020255F
		public override void Close()
		{
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Close();
			}
			base.Close();
		}

		// Token: 0x0600D3E4 RID: 54244 RVA: 0x0056F4D8 File Offset: 0x0056D6D8
		[CompilerGenerated]
		public void method_1(PointerEventData eventData)
		{
			if (this.item_0 != null)
			{
				this.simpleTooltip_0.Show(this.item_0.Name.Localized(null), null, 0f, null);
			}
		}

		// Token: 0x0600D3E5 RID: 54245 RVA: 0x00204388 File Offset: 0x00202588
		[CompilerGenerated]
		public void method_2(PointerEventData eventData)
		{
			if (this.simpleTooltip_0.gameObject.activeSelf)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0400A395 RID: 41877
		[SerializeField]
		private Image _iconImage;

		// Token: 0x0400A396 RID: 41878
		[SerializeField]
		private Image _colorPanel;

		// Token: 0x0400A397 RID: 41879
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400A398 RID: 41880
		[SerializeField]
		private ItemViewStats _itemStats;

		// Token: 0x0400A399 RID: 41881
		private GClass929 gclass929_0;

		// Token: 0x0400A39A RID: 41882
		private Item item_0;

		// Token: 0x0400A39B RID: 41883
		private SimpleTooltip simpleTooltip_0;
	}
}
