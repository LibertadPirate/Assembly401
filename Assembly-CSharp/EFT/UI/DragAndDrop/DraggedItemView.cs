using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200201F RID: 8223
	public class DraggedItemView : MonoBehaviour
	{
		// Token: 0x17002A4D RID: 10829
		// (get) Token: 0x0600FF21 RID: 65313 RVA: 0x00224BEE File Offset: 0x00222DEE
		// (set) Token: 0x0600FF22 RID: 65314 RVA: 0x00224BF6 File Offset: 0x00222DF6
		public ItemContextClass ItemContext { get; set; }

		// Token: 0x17002A4E RID: 10830
		// (get) Token: 0x0600FF23 RID: 65315 RVA: 0x00224BFF File Offset: 0x00222DFF
		public RectTransform RectTransform_0
		{
			get
			{
				if (this.rectTransform_0 == null)
				{
					this.rectTransform_0 = (RectTransform)base.transform;
				}
				return this.rectTransform_0;
			}
		}

		// Token: 0x0600FF24 RID: 65316 RVA: 0x00224C26 File Offset: 0x00222E26
		public static DraggedItemView Create(ItemContextAbstractClass originalItemContext, ItemRotation itemRotation, Color imageColor, ItemUiContext itemUiContext)
		{
			return ItemViewFactory.CreateFromPrefab<DraggedItemView>("drag_layout").method_0(originalItemContext, itemRotation, imageColor, itemUiContext);
		}

		// Token: 0x0600FF25 RID: 65317 RVA: 0x00609CC4 File Offset: 0x00607EC4
		public DraggedItemView method_0(ItemContextAbstractClass originalItemContext, ItemRotation itemRotation, Color imageColor, ItemUiContext itemUiContext)
		{
			this.itemUiContext_0 = itemUiContext;
			this.RectTransform_0.SetParent(this.itemUiContext_0.DragLayer);
			this.RectTransform_0.ResetTransform();
			this.item_0 = originalItemContext.Item;
			this.gclass929_0 = ItemViewFactory.LoadItemIcon(this.item_0, 1, false);
			this.action_0 = this.gclass929_0.Changed.Bind(new Action(this.method_1));
			this.ItemContext = new ItemContextClass(originalItemContext, itemRotation);
			Vector2 vector = new Vector2(0.5f, 0.5f);
			this.RectTransform_0.anchorMin = vector;
			this.RectTransform_0.anchorMax = vector;
			this.RectTransform_0.pivot = vector;
			this.method_2(itemRotation);
			this.itemUiContext_0.RegisterView(this.ItemContext);
			this._mainImage.color = imageColor;
			return this;
		}

		// Token: 0x0600FF26 RID: 65318 RVA: 0x00609DA4 File Offset: 0x00607FA4
		public void UpdateTargetUnderCursor(global::IContainer containerUnderCursor, ItemContextAbstractClass itemUnderCursor)
		{
			GridView gridView = containerUnderCursor as GridView;
			LocationInGrid from = (gridView != null) ? gridView.CalculateItemLocation(this.ItemContext) : null;
			if (containerUnderCursor == this.iContainer && itemUnderCursor == this.itemContextAbstractClass && from == this.locationInGrid_0)
			{
				return;
			}
			if ((UnityEngine.Object)this.iContainer != null && containerUnderCursor != this.iContainer)
			{
				this.iContainer.DisableHighlight();
			}
			this.iContainer = containerUnderCursor;
			this.itemContextAbstractClass = itemUnderCursor;
			this.locationInGrid_0 = from;
			if (containerUnderCursor != null)
			{
				containerUnderCursor.HighlightItemViewPosition(this.ItemContext, itemUnderCursor, false);
			}
			GInterface499 ginterface = containerUnderCursor as GInterface499;
			if (ginterface == null)
			{
				return;
			}
			ginterface.FitGridForItem(this.item_0);
		}

		// Token: 0x0600FF27 RID: 65319 RVA: 0x00224C3B File Offset: 0x00222E3B
		public void Kill()
		{
			this.UpdateTargetUnderCursor(null, null);
			this.action_0();
			this.itemUiContext_0.UnregisterView(this.ItemContext);
		}

		// Token: 0x0600FF28 RID: 65320 RVA: 0x00609E50 File Offset: 0x00608050
		public void method_1()
		{
			this._mainImage.gameObject.SetActive(this.gclass929_0.Sprite != null);
			this._mainImage.sprite = this.gclass929_0.Sprite;
			this._mainImage.SetNativeSize();
		}

		// Token: 0x0600FF29 RID: 65321 RVA: 0x00609EA0 File Offset: 0x006080A0
		public void method_2(ItemRotation rotation)
		{
			this.ItemContext.ItemRotation = rotation;
			Quaternion rotation2 = (rotation == ItemRotation.Horizontal) ? ItemViewFactory.HorizontalRotation : ItemViewFactory.VerticalRotation;
			this._mainImage.transform.rotation = rotation2;
			this.RectTransform_0.sizeDelta = ItemViewFactory.GetCellPixelSize(this.item_0.CalculateRotatedSize(rotation));
			this.method_3();
		}

		// Token: 0x0600FF2A RID: 65322 RVA: 0x00609F04 File Offset: 0x00608104
		public void OnDrag(PointerEventData eventData)
		{
			if (this.RectTransform_0 == null)
			{
				return;
			}
			this.method_3();
			RectTransform rectTransform = base.transform.RectTransform();
			Vector2 size = rectTransform.rect.size;
			Vector2 pivot = rectTransform.pivot;
			Vector2 b = size * pivot * rectTransform.lossyScale;
			Vector2 vector = base.transform.position;
			this.ItemContext.SetPosition(vector, vector - b);
			this.method_4(eventData);
		}

		// Token: 0x0600FF2B RID: 65323 RVA: 0x00224C61 File Offset: 0x00222E61
		public void method_3()
		{
			this.RectTransform_0.position = Input.mousePosition;
		}

		// Token: 0x0600FF2C RID: 65324 RVA: 0x00609F8C File Offset: 0x0060818C
		public void method_4(PointerEventData eventData)
		{
			GameObject gameObject = eventData.pointerCurrentRaycast.gameObject;
			if (gameObject == null)
			{
				this.nullable_0 = null;
				this.scrollRect_0 = null;
				return;
			}
			this.scrollRect_0 = gameObject.GetComponentInParent<ScrollRect>();
			if (this.scrollRect_0 == null)
			{
				this.nullable_0 = null;
				return;
			}
			RectTransform rectTransform = this.scrollRect_0.RectTransform();
			Rect globalBounds = rectTransform.GetGlobalBounds();
			Vector2 vector = eventData.position / rectTransform.lossyScale;
			Vector2 vector2 = vector - globalBounds.min;
			Vector2 vector3 = globalBounds.max - vector;
			Vector2 zero = Vector2.zero;
			float num = vector2.x;
			if (num < 64f && num >= 0f)
			{
				zero.x = vector2.x - 64f;
			}
			else
			{
				num = vector3.x;
				if (num < 64f && num >= 0f)
				{
					zero.x = 64f - vector3.x;
				}
			}
			num = vector2.y;
			if (num < 64f && num >= 0f)
			{
				zero.y = vector2.y - 64f;
			}
			else
			{
				num = vector3.y;
				if (num < 64f && num >= 0f)
				{
					zero.y = 64f - vector3.y;
				}
			}
			Vector2 size = globalBounds.size;
			Vector2 size2 = this.scrollRect_0.content.GetGlobalBounds().size;
			Vector2 zero2 = Vector2.zero;
			Vector2 vector4 = size2 - size;
			if (vector4.x.Positive())
			{
				zero2.x = 1200f / vector4.x;
			}
			if (vector4.y.Positive())
			{
				zero2.y = 1200f / vector4.y;
			}
			if (zero2.x.Negative())
			{
				zero2.x = 0f;
			}
			if (zero2.y.Negative())
			{
				zero2.y = 0f;
			}
			this.vector2_0 = zero / 64f * zero2;
		}

		// Token: 0x0600FF2D RID: 65325 RVA: 0x0060A1C0 File Offset: 0x006083C0
		public void method_5()
		{
			if (this.scrollRect_0 == null)
			{
				this.nullable_0 = null;
				return;
			}
			if (!this.scrollRect_0.enabled || !this.scrollRect_0.gameObject.activeInHierarchy)
			{
				this.scrollRect_0 = null;
				this.nullable_0 = null;
				return;
			}
			if (this.nullable_0 == null)
			{
				this.nullable_0 = new double?(EFTDateTimeClass.UtcNowUnix);
				return;
			}
			double utcNowUnix = EFTDateTimeClass.UtcNowUnix;
			float d = (float)(utcNowUnix - this.nullable_0.Value);
			Vector2 b = this.vector2_0 * d;
			Vector2 vector = this.scrollRect_0.normalizedPosition + b;
			vector.x = Math.Clamp(vector.x, 0f, 1f);
			vector.y = Math.Clamp(vector.y, 0f, 1f);
			this.scrollRect_0.normalizedPosition = vector;
			this.nullable_0 = new double?(utcNowUnix);
		}

		// Token: 0x0600FF2E RID: 65326 RVA: 0x0060A2C4 File Offset: 0x006084C4
		public void Update()
		{
			this.method_6();
			this.method_5();
			if ((Input.GetKeyUp(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyUp(KeyCode.RightControl) || Input.GetKeyDown(KeyCode.RightControl)) && (UnityEngine.Object)this.iContainer != null)
			{
				this.iContainer.HighlightItemViewPosition(this.ItemContext, this.itemContextAbstractClass, false);
			}
		}

		// Token: 0x0600FF2F RID: 65327 RVA: 0x0060A33C File Offset: 0x0060853C
		public void method_6()
		{
			GridView gridView = this.iContainer as GridView;
			if (gridView != null && gridView.SourceContext.RotationLock != null)
			{
				this.method_7(gridView.SourceContext.RotationLock.Value);
				return;
			}
			this.method_8();
		}

		// Token: 0x0600FF30 RID: 65328 RVA: 0x00224C73 File Offset: 0x00222E73
		public void method_7(ItemRotation targetRotation)
		{
			if (this.ItemContext.ItemRotation != targetRotation)
			{
				this.method_2(targetRotation);
			}
		}

		// Token: 0x0600FF31 RID: 65329 RVA: 0x0060A390 File Offset: 0x00608590
		public void method_8()
		{
			if (Input.GetKeyDown(KeyCode.R))
			{
				this.method_2((this.ItemContext.ItemRotation == ItemRotation.Horizontal) ? ItemRotation.Vertical : ItemRotation.Horizontal);
				if ((UnityEngine.Object)this.iContainer != null)
				{
					this.iContainer.HighlightItemViewPosition(this.ItemContext, this.itemContextAbstractClass, false);
				}
			}
		}

		// Token: 0x0600FF32 RID: 65330 RVA: 0x00224C8A File Offset: 0x00222E8A
		public void OnDisable()
		{
			this.scrollRect_0 = null;
			this.nullable_0 = null;
		}

		// Token: 0x0600FF33 RID: 65331 RVA: 0x00224C9F File Offset: 0x00222E9F
		public void OnDestroy()
		{
			ItemContextClass itemContext = this.ItemContext;
			if (itemContext != null)
			{
				itemContext.Dispose();
			}
			this.ItemContext = null;
		}

		// Token: 0x0400C3CD RID: 50125
		[SerializeField]
		private Image _mainImage;

		// Token: 0x0400C3CE RID: 50126
		private Item item_0;

		// Token: 0x0400C3CF RID: 50127
		private GClass929 gclass929_0;

		// Token: 0x0400C3D0 RID: 50128
		private Action action_0;

		// Token: 0x0400C3D1 RID: 50129
		private RectTransform rectTransform_0;

		// Token: 0x0400C3D2 RID: 50130
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C3D3 RID: 50131
		private global::IContainer iContainer;

		// Token: 0x0400C3D4 RID: 50132
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400C3D5 RID: 50133
		private LocationInGrid locationInGrid_0;

		// Token: 0x0400C3D6 RID: 50134
		[CompilerGenerated]
		private ItemContextClass itemContextClass;

		// Token: 0x0400C3D7 RID: 50135
		private ScrollRect scrollRect_0;

		// Token: 0x0400C3D8 RID: 50136
		private Vector2 vector2_0;

		// Token: 0x0400C3D9 RID: 50137
		private double? nullable_0;
	}
}
