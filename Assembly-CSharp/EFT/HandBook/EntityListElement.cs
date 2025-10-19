using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.UI;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.HandBook
{
	// Token: 0x02001B4B RID: 6987
	public class EntityListElement : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x1700243B RID: 9275
		// (get) Token: 0x0600D3E6 RID: 54246 RVA: 0x002043A7 File Offset: 0x002025A7
		// (set) Token: 0x0600D3E7 RID: 54247 RVA: 0x002043AF File Offset: 0x002025AF
		public bool Boolean_0 { get; set; }

		// Token: 0x1700243C RID: 9276
		// (get) Token: 0x0600D3E8 RID: 54248 RVA: 0x002043B8 File Offset: 0x002025B8
		public Color Color_0
		{
			get
			{
				return new Color(0.275f, 0.275f, 0.275f, 0.314f);
			}
		}

		// Token: 0x1700243D RID: 9277
		// (get) Token: 0x0600D3E9 RID: 54249 RVA: 0x0056F524 File Offset: 0x0056D724
		public Color Color_1
		{
			get
			{
				Color color_ = this.Color_0;
				return new Color(color_.r, color_.g, color_.b, 0.85f);
			}
		}

		// Token: 0x0600D3EA RID: 54250 RVA: 0x0056F554 File Offset: 0x0056D754
		public void Show(EntityNodeClass node, Action<EntityNodeClass> onChosen, GClass2067 wishlist)
		{
			EntityListElement.Class2518 @class = new EntityListElement.Class2518();
			@class.entityListElement_0 = this;
			@class.wishlist = wishlist;
			this.entityNodeClass = node;
			this.action_0 = onChosen;
			this._icon.Show(node.Data.Item);
			string text = node.Data.FromBuild ? node.Data.Name : node.Data.Name.Localized(null);
			this._name.text = text;
			this._itemCategory.text = string.Join(" > ", node.Category.TakeLast(2).Select(new Func<string, string>(EntityListElement.Class2517.class2517_0.method_0)).ToArray<string>());
			this.entityNodeClass.OnNewStatusUpdated += this.method_0;
			this.UI.AddDisposable(new Action(@class.method_0));
			this.gclass2067_0 = @class.wishlist;
			EWishlistGroup key;
			bool flag = @class.wishlist.IsInWishlist(node.Data.Item.TemplateId, true, out key);
			this._wishlistPanel.SetActive(flag);
			this._wishlistIcon.gameObject.SetActive(flag);
			this._wishlistIcon.sprite = (flag ? EFTHardSettings.Instance.StaticIcons.WishlistSpritesOutline[key] : null);
			@class.wishlist.OnAddInWishlist += this.method_2;
			@class.wishlist.OnRemoveFromWishlist += this.method_3;
			@class.wishlist.OnChangeGroup += this.method_4;
			this.UI.AddDisposable(new Action(@class.method_1));
			this.method_0(this.entityNodeClass.New);
			base.ShowGameObject();
			this.DeselectView();
		}

		// Token: 0x0600D3EB RID: 54251 RVA: 0x002043D3 File Offset: 0x002025D3
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (this.Boolean_0)
			{
				return;
			}
			this._background.color = this.Color_1;
		}

		// Token: 0x0600D3EC RID: 54252 RVA: 0x002043EF File Offset: 0x002025EF
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			if (this.Boolean_0)
			{
				return;
			}
			this.DeselectView();
		}

		// Token: 0x0600D3ED RID: 54253 RVA: 0x00204400 File Offset: 0x00202600
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			if (this.Boolean_0)
			{
				return;
			}
			this.method_1();
			this.action_0(this.entityNodeClass);
		}

		// Token: 0x0600D3EE RID: 54254 RVA: 0x00204422 File Offset: 0x00202622
		public void method_0(bool isNew)
		{
			if (this == null)
			{
				return;
			}
			if (this._newNodeObject == null)
			{
				return;
			}
			this._newNodeObject.SetActive(isNew);
		}

		// Token: 0x0600D3EF RID: 54255 RVA: 0x0056F730 File Offset: 0x0056D930
		public void method_1()
		{
			this.Boolean_0 = true;
			this._background.color = this._selectedBackgroundColor;
			this._name.color = this._hoverTextColor;
			this._itemCategory.color = this._hoverTextColor;
		}

		// Token: 0x0600D3F0 RID: 54256 RVA: 0x0056F784 File Offset: 0x0056D984
		public void DeselectView()
		{
			this.Boolean_0 = false;
			this._background.color = this.Color_0;
			this._name.color = this._defaultTextColor;
			this._itemCategory.color = this._defaultCategoryColor;
		}

		// Token: 0x0600D3F1 RID: 54257 RVA: 0x0056F7D8 File Offset: 0x0056D9D8
		public void method_2(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this.entityNodeClass.Data.Item.TemplateId)
			{
				return;
			}
			this._wishlistIcon.sprite = EFTHardSettings.Instance.StaticIcons.WishlistSpritesOutline[group];
			this._wishlistPanel.SetActive(true);
			this._wishlistIcon.gameObject.SetActive(true);
		}

		// Token: 0x0600D3F2 RID: 54258 RVA: 0x0056F840 File Offset: 0x0056DA40
		public void method_3(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this.entityNodeClass.Data.Item.TemplateId)
			{
				return;
			}
			EWishlistGroup key;
			if (this.gclass2067_0.IsInWishlist(templateId, true, out key))
			{
				this._wishlistIcon.sprite = EFTHardSettings.Instance.StaticIcons.WishlistSpritesOutline[key];
				return;
			}
			this._wishlistPanel.SetActive(false);
			this._wishlistIcon.gameObject.SetActive(false);
		}

		// Token: 0x0600D3F3 RID: 54259 RVA: 0x00204449 File Offset: 0x00202649
		public void method_4(MongoID templateId, EWishlistGroup group)
		{
			if (templateId != this.entityNodeClass.Data.Item.TemplateId)
			{
				return;
			}
			this._wishlistIcon.sprite = EFTHardSettings.Instance.StaticIcons.WishlistSpritesOutline[group];
		}

		// Token: 0x0600D3F4 RID: 54260 RVA: 0x00204489 File Offset: 0x00202689
		public override void Close()
		{
			this._icon.Close();
			base.Close();
		}

		// Token: 0x0400A39C RID: 41884
		[SerializeField]
		private EntityIcon _icon;

		// Token: 0x0400A39D RID: 41885
		[SerializeField]
		private Image _background;

		// Token: 0x0400A39E RID: 41886
		[SerializeField]
		private GameObject _newNodeObject;

		// Token: 0x0400A39F RID: 41887
		[SerializeField]
		private TextMeshProUGUI _name;

		// Token: 0x0400A3A0 RID: 41888
		[SerializeField]
		private TextMeshProUGUI _itemCategory;

		// Token: 0x0400A3A1 RID: 41889
		[SerializeField]
		private Color32 _defaultTextColor = new Color32(197, 195, 178, byte.MaxValue);

		// Token: 0x0400A3A2 RID: 41890
		[SerializeField]
		private Color32 _defaultCategoryColor = new Color32(166, 176, 181, byte.MaxValue);

		// Token: 0x0400A3A3 RID: 41891
		[SerializeField]
		private Color32 _hoverTextColor = Color.black;

		// Token: 0x0400A3A4 RID: 41892
		[SerializeField]
		private Color _selectedBackgroundColor = new Color32(197, 195, 178, byte.MaxValue);

		// Token: 0x0400A3A5 RID: 41893
		[SerializeField]
		private GameObject _wishlistPanel;

		// Token: 0x0400A3A6 RID: 41894
		[SerializeField]
		private Image _wishlistIcon;

		// Token: 0x0400A3A7 RID: 41895
		private EntityNodeClass entityNodeClass;

		// Token: 0x0400A3A8 RID: 41896
		private Action<EntityNodeClass> action_0;

		// Token: 0x0400A3A9 RID: 41897
		private GClass929 gclass929_0;

		// Token: 0x0400A3AA RID: 41898
		private GClass2067 gclass2067_0;

		// Token: 0x0400A3AB RID: 41899
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x02003242 RID: 12866
		[CompilerGenerated]
		[Serializable]
		public class Class2517
		{
			// Token: 0x060143E8 RID: 82920 RVA: 0x00254360 File Offset: 0x00252560
			public string method_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x04010E4F RID: 69199
			public static readonly EntityListElement.Class2517 class2517_0 = new EntityListElement.Class2517();

			// Token: 0x04010E50 RID: 69200
			public static Func<string, string> func_0;
		}

		// Token: 0x02003243 RID: 12867
		[CompilerGenerated]
		public class Class2518
		{
			// Token: 0x060143EA RID: 82922 RVA: 0x00254371 File Offset: 0x00252571
			public void method_0()
			{
				this.entityListElement_0.entityNodeClass.OnNewStatusUpdated -= this.entityListElement_0.method_0;
			}

			// Token: 0x060143EB RID: 82923 RVA: 0x006E7CDC File Offset: 0x006E5EDC
			public void method_1()
			{
				this.wishlist.OnAddInWishlist -= this.entityListElement_0.method_2;
				this.wishlist.OnRemoveFromWishlist -= this.entityListElement_0.method_3;
				this.wishlist.OnChangeGroup -= this.entityListElement_0.method_4;
			}

			// Token: 0x04010E51 RID: 69201
			public EntityListElement entityListElement_0;

			// Token: 0x04010E52 RID: 69202
			public GClass2067 wishlist;
		}
	}
}
