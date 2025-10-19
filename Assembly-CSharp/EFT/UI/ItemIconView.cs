using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EA9 RID: 7849
	public class ItemIconView : UIElement
	{
		// Token: 0x170028F8 RID: 10488
		// (get) Token: 0x0600F1F6 RID: 61942 RVA: 0x0021A8EC File Offset: 0x00218AEC
		public Image MainImage
		{
			get
			{
				return this._mainImage;
			}
		}

		// Token: 0x170028F9 RID: 10489
		// (get) Token: 0x0600F1F7 RID: 61943 RVA: 0x0021A8F4 File Offset: 0x00218AF4
		public GameObject IconLoader
		{
			get
			{
				return this._iconLoader;
			}
		}

		// Token: 0x0600F1F8 RID: 61944 RVA: 0x0021A8FC File Offset: 0x00218AFC
		public void Awake()
		{
			HoverTrigger orAddComponent = base.gameObject.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += this.method_2;
			orAddComponent.OnHoverEnd += this.OnHoverEnd;
		}

		// Token: 0x0600F1F9 RID: 61945 RVA: 0x005D9054 File Offset: 0x005D7254
		public void Show([CanBeNull] Item item, Action<bool, PointerEventData> onHover, Sprite emptyIconSprite = null)
		{
			base.ShowGameObject();
			this.action_0 = onHover;
			if (item != null)
			{
				this.ItemIcon = ItemViewFactory.LoadItemIcon(item, 1, false);
				this.UI.AddDisposable(this.ItemIcon.Changed.Bind(new Action(this.method_0)));
				return;
			}
			if (emptyIconSprite == null)
			{
				Debug.LogError("Id is null or empty here");
				return;
			}
			this.method_1(emptyIconSprite);
		}

		// Token: 0x0600F1FA RID: 61946 RVA: 0x0021A92D File Offset: 0x00218B2D
		public virtual void OnHoverEnd(PointerEventData eventData)
		{
			Action<bool, PointerEventData> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(false, eventData);
		}

		// Token: 0x0600F1FB RID: 61947 RVA: 0x005D90C4 File Offset: 0x005D72C4
		public void method_0()
		{
			if (this._iconLoader != null)
			{
				this._iconLoader.SetActive(this.ItemIcon.Sprite == null);
			}
			if (this._mainImage == null)
			{
				return;
			}
			this._mainImage.gameObject.SetActive(this.ItemIcon.Sprite != null);
			this._mainImage.sprite = this.ItemIcon.Sprite;
			this._mainImage.SetNativeSize();
			this.UpdateScale();
		}

		// Token: 0x0600F1FC RID: 61948 RVA: 0x005D9154 File Offset: 0x005D7354
		public void method_1(Sprite emptySprite)
		{
			if (this._iconLoader != null)
			{
				this._iconLoader.SetActive(this.ItemIcon.Sprite == null);
			}
			if (this._mainImage == null)
			{
				return;
			}
			this._mainImage.gameObject.SetActive(emptySprite != null);
			this._mainImage.sprite = emptySprite;
			this._mainImage.SetNativeSize();
			this.UpdateScale();
		}

		// Token: 0x0600F1FD RID: 61949 RVA: 0x005D91D0 File Offset: 0x005D73D0
		public virtual void UpdateScale()
		{
			if (!this._mainImage.gameObject.activeSelf)
			{
				return;
			}
			Vector2 sizeDelta = ((this._mainRect == null) ? ((RectTransform)this._mainImage.transform) : this._mainRect).sizeDelta;
			Quaternion quaternion = Quaternion.Euler(this._iconRotation);
			Vector3 vector = quaternion * ((RectTransform)this._mainImage.transform).rect.size;
			float val = sizeDelta.x / Mathf.Abs(vector.x);
			float val2 = sizeDelta.y / Mathf.Abs(vector.y);
			Vector3 localScale = Vector3.one * Math.Min(val, val2);
			Transform transform = this._mainImage.transform;
			transform.localRotation = quaternion;
			transform.localScale = localScale;
		}

		// Token: 0x0600F1FF RID: 61951 RVA: 0x0021A963 File Offset: 0x00218B63
		[CompilerGenerated]
		public void method_2(PointerEventData eventData)
		{
			Action<bool, PointerEventData> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(true, eventData);
		}

		// Token: 0x0400B88C RID: 47244
		[SerializeField]
		private Image _mainImage;

		// Token: 0x0400B88D RID: 47245
		[SerializeField]
		private GameObject _iconLoader;

		// Token: 0x0400B88E RID: 47246
		[SerializeField]
		private Vector3 _iconRotation = new Vector3(0f, 0f, 45f);

		// Token: 0x0400B88F RID: 47247
		[SerializeField]
		private RectTransform _mainRect;

		// Token: 0x0400B890 RID: 47248
		private Action<bool, PointerEventData> action_0;

		// Token: 0x0400B891 RID: 47249
		protected GClass929 ItemIcon;
	}
}
