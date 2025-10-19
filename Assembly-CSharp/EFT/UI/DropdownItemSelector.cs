using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EBA RID: 7866
	public class DropdownItemSelector : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600F264 RID: 62052 RVA: 0x0021AE64 File Offset: 0x00219064
		public void Awake()
		{
			this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_1));
		}

		// Token: 0x0600F265 RID: 62053 RVA: 0x005DB48C File Offset: 0x005D968C
		public void Init(IEnumerable<Item> items, InventoryController inventoryController, GClass3455 itemContext)
		{
			this.method_4();
			foreach (Item item in items)
			{
				ItemView item2 = this.method_0(itemContext, item, inventoryController, this._container.transform);
				this.list_0.Add(item2);
			}
			if (this.list_0.Count > 0)
			{
				this.SelectItem(this.list_0[0].Item);
			}
			this.method_3();
		}

		// Token: 0x0600F266 RID: 62054 RVA: 0x005DB520 File Offset: 0x005D9720
		public ItemView method_0(GClass3455 sourceContext, Item item, TraderControllerClass itemController, Transform container)
		{
			DropdownItemSelector.Class3041 @class = new DropdownItemSelector.Class3041();
			@class.itemView = ItemUiContext.Instance.CreateItemView(item, sourceContext, ItemRotation.Horizontal, itemController, null, null, null, false, true);
			Transform transform = @class.itemView.transform;
			transform.localPosition = Vector3.zero;
			transform.rotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			transform.SetParent(container, false);
			this.UI.AddDisposable(new Action(@class.method_0));
			return @class.itemView;
		}

		// Token: 0x0600F267 RID: 62055 RVA: 0x005DB5A0 File Offset: 0x005D97A0
		public void SelectItem(Item item)
		{
			DropdownItemSelector.Class3040 @class = new DropdownItemSelector.Class3040();
			@class.item = item;
			this._toggle.isOn = false;
			if (this.itemView_0 != null)
			{
				this.itemView_0.transform.SetParent(this._container.transform);
			}
			this.itemView_0 = this.list_0.FirstOrDefault(new Func<ItemView, bool>(@class.method_0));
			if (this.itemView_0 == null)
			{
				Debug.LogError("There is no view for selected item");
				return;
			}
			this.itemView_0.transform.SetParent(this._containerForFirstMap.transform);
			RectTransform component = this.itemView_0.GetComponent<RectTransform>();
			component.pivot = Vector2.up;
			component.localPosition = Vector3.zero;
			component.anchoredPosition = Vector2.zero;
			this.itemView_0.transform.SetAsFirstSibling();
			this.itemView_0.gameObject.SetActive(true);
		}

		// Token: 0x0600F268 RID: 62056 RVA: 0x0021AE82 File Offset: 0x00219082
		public void method_1(bool isOn)
		{
			if (isOn)
			{
				this.method_2();
				return;
			}
			this.method_3();
		}

		// Token: 0x0600F269 RID: 62057 RVA: 0x005DB68C File Offset: 0x005D988C
		public void method_2()
		{
			this._scrollbar.gameObject.SetActive(true);
			this._scrollRect.gameObject.SetActive(true);
			foreach (ItemView itemView in this.list_0)
			{
				itemView.gameObject.SetActive(true);
			}
		}

		// Token: 0x0600F26A RID: 62058 RVA: 0x005DB708 File Offset: 0x005D9908
		public void method_3()
		{
			this._scrollbar.gameObject.SetActive(false);
			this._scrollRect.gameObject.SetActive(false);
			foreach (ItemView itemView in this.list_0)
			{
				if (itemView != this.itemView_0)
				{
					itemView.gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x0600F26B RID: 62059 RVA: 0x0021AE94 File Offset: 0x00219094
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.list_0.Count > 1)
			{
				this._toggle.gameObject.SetActive(true);
			}
		}

		// Token: 0x0600F26C RID: 62060 RVA: 0x0021AEB5 File Offset: 0x002190B5
		public void OnPointerExit(PointerEventData eventData)
		{
			this._toggle.gameObject.SetActive(false);
		}

		// Token: 0x0600F26D RID: 62061 RVA: 0x005DB794 File Offset: 0x005D9994
		public void method_4()
		{
			foreach (ItemView itemView in this.list_0)
			{
				itemView.Kill();
			}
			this.list_0.Clear();
		}

		// Token: 0x0600F26E RID: 62062 RVA: 0x0021AEC8 File Offset: 0x002190C8
		public override void Close()
		{
			this.method_4();
			base.Close();
		}

		// Token: 0x0400B933 RID: 47411
		[SerializeField]
		private GameObject _container;

		// Token: 0x0400B934 RID: 47412
		[SerializeField]
		private GameObject _containerForFirstMap;

		// Token: 0x0400B935 RID: 47413
		[SerializeField]
		private Toggle _toggle;

		// Token: 0x0400B936 RID: 47414
		[SerializeField]
		private ScrollRect _scrollRect;

		// Token: 0x0400B937 RID: 47415
		[SerializeField]
		private Scrollbar _scrollbar;

		// Token: 0x0400B938 RID: 47416
		private readonly List<ItemView> list_0 = new List<ItemView>();

		// Token: 0x0400B939 RID: 47417
		private ItemView itemView_0;

		// Token: 0x020035AF RID: 13743
		[CompilerGenerated]
		public class Class3040
		{
			// Token: 0x06014F5B RID: 85851 RVA: 0x0025B9E8 File Offset: 0x00259BE8
			public bool method_0(ItemView view)
			{
				return view.Item == this.item;
			}

			// Token: 0x04011ACB RID: 72395
			public Item item;
		}

		// Token: 0x020035B0 RID: 13744
		[CompilerGenerated]
		public class Class3041
		{
			// Token: 0x06014F5D RID: 85853 RVA: 0x0025BA00 File Offset: 0x00259C00
			public void method_0()
			{
				this.itemView.Kill();
			}

			// Token: 0x04011ACC RID: 72396
			public ItemView itemView;
		}
	}
}
