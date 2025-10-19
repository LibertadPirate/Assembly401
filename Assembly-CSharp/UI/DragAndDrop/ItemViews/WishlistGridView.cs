using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

namespace UI.DragAndDrop.ItemViews
{
	// Token: 0x020009DF RID: 2527
	public class WishlistGridView : UIElement
	{
		// Token: 0x060052A4 RID: 21156 RVA: 0x003D591C File Offset: 0x003D3B1C
		public void Show(GClass2067 manager, MongoID templateId, bool examined)
		{
			WishlistGridView.Class735 @class = new WishlistGridView.Class735();
			@class.manager = manager;
			@class.wishlistGridView_0 = this;
			if (@class.manager == null)
			{
				this.method_0(false);
				return;
			}
			this.gclass2067_0 = @class.manager;
			this.mongoID_0 = templateId;
			this.SetExamined(examined);
			@class.manager.OnAddInWishlist += this.method_2;
			@class.manager.OnRemoveFromWishlist += this.method_3;
			@class.manager.OnChangeGroup += this.method_4;
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x060052A5 RID: 21157 RVA: 0x003D59C4 File Offset: 0x003D3BC4
		public void SetExamined(bool examined)
		{
			if (this.gclass2067_0 == null)
			{
				return;
			}
			EWishlistGroup groupType;
			if (examined && this.gclass2067_0.IsInWishlist(this.mongoID_0, true, out groupType))
			{
				this.method_0(true);
				this.method_1(groupType);
				return;
			}
			this.method_0(false);
		}

		// Token: 0x060052A6 RID: 21158 RVA: 0x003D5A0C File Offset: 0x003D3C0C
		public void method_0(bool active)
		{
			if (this._glow != null)
			{
				this._glow.SetActive(active);
			}
			if (this._border != null)
			{
				this._border.SetActive(active);
			}
			if (this._icon != null)
			{
				this._icon.gameObject.SetActive(active);
			}
		}

		// Token: 0x060052A7 RID: 21159 RVA: 0x001AF166 File Offset: 0x001AD366
		public void method_1(EWishlistGroup groupType)
		{
			if (this._icon != null)
			{
				this._icon.sprite = EFTHardSettings.Instance.StaticIcons.WishlistSpritesOutline[groupType];
			}
		}

		// Token: 0x060052A8 RID: 21160 RVA: 0x001AF196 File Offset: 0x001AD396
		public void method_2(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this.mongoID_0)
			{
				return;
			}
			this.method_0(true);
			this.method_1(group);
		}

		// Token: 0x060052A9 RID: 21161 RVA: 0x003D5A6C File Offset: 0x003D3C6C
		public void method_3(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this.mongoID_0)
			{
				return;
			}
			EWishlistGroup groupType;
			if (this.gclass2067_0.IsInWishlist(templateId, true, out groupType))
			{
				this.method_1(groupType);
				return;
			}
			this.method_0(false);
		}

		// Token: 0x060052AA RID: 21162 RVA: 0x001AF1B5 File Offset: 0x001AD3B5
		public void method_4(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this.mongoID_0)
			{
				return;
			}
			this.method_1(group);
		}

		// Token: 0x04004918 RID: 18712
		[SerializeField]
		private GameObject _glow;

		// Token: 0x04004919 RID: 18713
		[SerializeField]
		private GameObject _border;

		// Token: 0x0400491A RID: 18714
		[SerializeField]
		private Image _icon;

		// Token: 0x0400491B RID: 18715
		private MongoID mongoID_0;

		// Token: 0x0400491C RID: 18716
		private GClass2067 gclass2067_0;

		// Token: 0x02002636 RID: 9782
		[CompilerGenerated]
		public class Class735
		{
			// Token: 0x060118F0 RID: 71920 RVA: 0x00667E10 File Offset: 0x00666010
			public void method_0()
			{
				this.manager.OnAddInWishlist -= this.wishlistGridView_0.method_2;
				this.manager.OnRemoveFromWishlist -= this.wishlistGridView_0.method_3;
				this.manager.OnChangeGroup -= this.wishlistGridView_0.method_4;
			}

			// Token: 0x0400DFB6 RID: 57270
			public GClass2067 manager;

			// Token: 0x0400DFB7 RID: 57271
			public WishlistGridView wishlistGridView_0;
		}
	}
}
