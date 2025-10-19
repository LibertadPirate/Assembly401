using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HandBook;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x02002094 RID: 8340
	public class NodeBaseView : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x17002B02 RID: 11010
		// (get) Token: 0x0601041D RID: 66589 RVA: 0x00228DF9 File Offset: 0x00226FF9
		public bool CanBeSelected
		{
			get
			{
				return this._canBeSelected;
			}
		}

		// Token: 0x17002B03 RID: 11011
		// (get) Token: 0x0601041E RID: 66590 RVA: 0x00228E01 File Offset: 0x00227001
		public bool CanBeExpanded
		{
			get
			{
				return this.bool_1;
			}
		}

		// Token: 0x17002B04 RID: 11012
		// (get) Token: 0x0601041F RID: 66591 RVA: 0x0061ED34 File Offset: 0x0061CF34
		public Color Color_0
		{
			get
			{
				Color backgroundColor = this.Node.Data.BackgroundColor;
				if (!(backgroundColor != Color.clear))
				{
					return this.DefaultBackgroundColor;
				}
				return new Color(backgroundColor.r, backgroundColor.g, backgroundColor.b, 0.35f);
			}
		}

		// Token: 0x17002B05 RID: 11013
		// (get) Token: 0x06010420 RID: 66592 RVA: 0x0061ED84 File Offset: 0x0061CF84
		public virtual Color HoverBackgroundColor
		{
			get
			{
				Color color_ = this.Color_0;
				return new Color(color_.r, color_.g, color_.b, 0.85f);
			}
		}

		// Token: 0x17002B06 RID: 11014
		// (get) Token: 0x06010421 RID: 66593 RVA: 0x00228E09 File Offset: 0x00227009
		public virtual Color DefaultBackgroundColor
		{
			get
			{
				return new Color32(30, 30, 30, 80);
			}
		}

		// Token: 0x17002B07 RID: 11015
		// (get) Token: 0x06010422 RID: 66594 RVA: 0x00228E1D File Offset: 0x0022701D
		// (set) Token: 0x06010423 RID: 66595 RVA: 0x00228E25 File Offset: 0x00227025
		public RagFairClass Ragfair { get; set; }

		// Token: 0x17002B08 RID: 11016
		// (get) Token: 0x06010424 RID: 66596 RVA: 0x00228E2E File Offset: 0x0022702E
		// (set) Token: 0x06010425 RID: 66597 RVA: 0x00228E36 File Offset: 0x00227036
		public Dictionary<string, NodeBaseView> ViewNodes { get; set; }

		// Token: 0x17002B09 RID: 11017
		// (get) Token: 0x06010426 RID: 66598 RVA: 0x00228E3F File Offset: 0x0022703F
		// (set) Token: 0x06010427 RID: 66599 RVA: 0x00228E47 File Offset: 0x00227047
		public Action<NodeBaseView, string> OnCategorySelected { get; set; }

		// Token: 0x17002B0A RID: 11018
		// (get) Token: 0x06010428 RID: 66600 RVA: 0x00228E50 File Offset: 0x00227050
		// (set) Token: 0x06010429 RID: 66601 RVA: 0x00228E58 File Offset: 0x00227058
		public Action<NodeBaseView, string> OnCategoryConfirmed { get; set; }

		// Token: 0x17002B0B RID: 11019
		// (get) Token: 0x0601042A RID: 66602 RVA: 0x00228E61 File Offset: 0x00227061
		// (set) Token: 0x0601042B RID: 66603 RVA: 0x00228E69 File Offset: 0x00227069
		public string ForbiddenItemId { get; set; }

		// Token: 0x17002B0C RID: 11020
		// (get) Token: 0x0601042C RID: 66604 RVA: 0x0061EDB4 File Offset: 0x0061CFB4
		public bool IsForbidden
		{
			get
			{
				if (this.ViewListType == EViewListType.WeaponBuild)
				{
					return false;
				}
				Item item = this.Node.Data.Item;
				if (item == null)
				{
					return this.ForbiddenItemId == this.Node.Data.Id;
				}
				return !item.CanRequireOnRagfair || this.ForbiddenItemId == item.TemplateId || this.ForbiddenItemId == this.Node.Data.Id;
			}
		}

		// Token: 0x17002B0D RID: 11021
		// (get) Token: 0x0601042D RID: 66605 RVA: 0x00228E72 File Offset: 0x00227072
		// (set) Token: 0x0601042E RID: 66606 RVA: 0x00228E7A File Offset: 0x0022707A
		public NodeBaseView CategoryView { get; set; }

		// Token: 0x17002B0E RID: 11022
		// (get) Token: 0x0601042F RID: 66607 RVA: 0x00228E83 File Offset: 0x00227083
		// (set) Token: 0x06010430 RID: 66608 RVA: 0x00228E8B File Offset: 0x0022708B
		public NodeBaseView SubcategoryView { get; set; }

		// Token: 0x17002B0F RID: 11023
		// (get) Token: 0x06010431 RID: 66609 RVA: 0x00228E94 File Offset: 0x00227094
		// (set) Token: 0x06010432 RID: 66610 RVA: 0x00228E9C File Offset: 0x0022709C
		public bool Boolean_0 { get; set; }

		// Token: 0x06010433 RID: 66611 RVA: 0x0061EE3C File Offset: 0x0061D03C
		public virtual void Show([CanBeNull] RagFairClass ragfair, NodeBaseView categoryView, NodeBaseView subcategoryView, EntityNodeClass node, EViewListType viewListType, EWindowType windowType, Dictionary<string, NodeBaseView> viewNodes, string forbiddenItem, Action<NodeBaseView, string> onCategorySelected, Action<NodeBaseView, string> onCategoryConfirmed = null)
		{
			this.Ragfair = ragfair;
			this.ViewListType = viewListType;
			this.WindowType = windowType;
			this.ViewNodes = viewNodes;
			this.CategoryView = categoryView;
			this.SubcategoryView = subcategoryView;
			this.Node = node;
			this.OnCategorySelected = onCategorySelected;
			this.OnCategoryConfirmed = onCategoryConfirmed;
			this.ForbiddenItemId = forbiddenItem;
			if (this.ViewListType == EViewListType.Handbook && this.Node.Data.Type == ENodeType.Item)
			{
				return;
			}
			string text = node.Data.FromBuild ? node.Data.Name : node.Data.Name.Localized(null);
			base.gameObject.name = text;
			Color backgroundColor = this.Node.BackgroundColor;
			this._iconBack.color = backgroundColor;
			this._defaultTextColor = this.Node.TextColor;
			if (this.hoverTrigger_0 == null)
			{
				this.hoverTrigger_0 = this._background.gameObject.AddComponent<HoverTrigger>();
			}
			this.hoverTrigger_0.Init(new Action<PointerEventData>(this.PointerEnterHandler), new Action<PointerEventData>(this.PointerExitHandler));
			this.CategoryElementName.text = text;
			this._layoutGroup.padding.left = this._layoutLeftPadding + 30 * this.Node.Depth;
			if (this.ViewListType.IsUpdateChildStatus())
			{
				this.Node.OnCountUpdated += this.OffersCountUpdatedHandler;
				this.UI.AddDisposable(new Action(this.method_1));
			}
			if (this.ViewListType == EViewListType.Handbook)
			{
				this._canBeSelected = false;
				this.bool_1 = false;
				foreach (EntityNodeClass entityNodeClass in this.Node.Children)
				{
					if (entityNodeClass != null)
					{
						if (entityNodeClass.Data.Type == ENodeType.Item)
						{
							this._canBeSelected = true;
						}
						if (entityNodeClass.Data.Type == ENodeType.Category)
						{
							this.bool_1 = true;
						}
					}
				}
				this.Node.OnNewStatusUpdated += this.method_0;
				this.UI.AddDisposable(new Action(this.method_2));
				this.method_0(this.Node.New);
			}
			this.OffersCountUpdatedHandler(this.Node);
			this.DeselectView();
			string icon = this.Node.Data.Icon;
			bool flag = !string.IsNullOrEmpty(icon) && icon != "/files/handbook/";
			this._icon.gameObject.SetActive(false);
			this._loader.gameObject.SetActive(flag);
			this._iconPanel.gameObject.SetActive(flag);
			if (RagFairClass.IconsLoader == null)
			{
				return;
			}
			if (flag && !this.bool_0)
			{
				RagFairClass.IconsLoader.GetIcon(icon, new Action<Sprite>(this.method_3));
			}
		}

		// Token: 0x06010434 RID: 66612 RVA: 0x00228EA5 File Offset: 0x002270A5
		public virtual void PointerEnterHandler([NotNull] PointerEventData eventData)
		{
			if (this.Boolean_0)
			{
				return;
			}
			this._background.color = this.HoverBackgroundColor;
		}

		// Token: 0x06010435 RID: 66613 RVA: 0x00228EC1 File Offset: 0x002270C1
		public virtual void PointerExitHandler([NotNull] PointerEventData eventData)
		{
			if (this.Boolean_0)
			{
				return;
			}
			this.DeselectView();
		}

		// Token: 0x06010436 RID: 66614 RVA: 0x00228ED2 File Offset: 0x002270D2
		public void OnPointerUp([NotNull] PointerEventData eventData)
		{
		}

		// Token: 0x06010437 RID: 66615 RVA: 0x00228ED4 File Offset: 0x002270D4
		public void OnPointerDown([NotNull] PointerEventData eventData)
		{
		}

		// Token: 0x06010438 RID: 66616 RVA: 0x0061F134 File Offset: 0x0061D334
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			if (!this.CanBeSelected)
			{
				return;
			}
			if (this.Ragfair != null && this.Ragfair.GettingOffers)
			{
				return;
			}
			if (!this.Boolean_0)
			{
				this.float_1 = Time.time;
				this.SelectView();
				this.OnCategorySelected(this, this.Node.Data.Id);
				return;
			}
			if (Time.time - this.float_1 <= 0.3f)
			{
				Action<NodeBaseView, string> onCategoryConfirmed = this.OnCategoryConfirmed;
				if (onCategoryConfirmed != null)
				{
					onCategoryConfirmed(this, this.Node.Data.Id);
				}
				this.float_1 = 0f;
				return;
			}
			this.float_1 = Time.time;
		}

		// Token: 0x06010439 RID: 66617 RVA: 0x0061F1E4 File Offset: 0x0061D3E4
		public void DeselectView()
		{
			this.Boolean_0 = false;
			this._background.color = this.Color_0;
			this.CategoryElementName.color = this._defaultTextColor;
			this.CategoryChildCount.color = this._defaultChildCountColor;
		}

		// Token: 0x0601043A RID: 66618 RVA: 0x0061F238 File Offset: 0x0061D438
		public void SelectView()
		{
			this.Boolean_0 = true;
			this._background.color = this._selectedBackgroundColor;
			this.CategoryElementName.color = this._hoverTextColor;
			this.CategoryChildCount.color = this._hoverTextColor;
		}

		// Token: 0x0601043B RID: 66619 RVA: 0x0061F28C File Offset: 0x0061D48C
		public virtual void OffersCountUpdatedHandler(EntityNodeClass node)
		{
			if (this == null || base.gameObject == null)
			{
				return;
			}
			int count = node.Count;
			this.CategoryChildCount.text = "(" + count.ToString() + ")";
			string handbookId = this.Ragfair.FilterRule.HandbookId;
			HandbookData data = node.Data;
			if (handbookId == ((data != null) ? data.Id : null))
			{
				base.gameObject.SetActive(true);
				return;
			}
			if (this.ViewListType != EViewListType.WishList)
			{
				this.CategoryChildCount.gameObject.SetActive(count > 0);
			}
			base.gameObject.SetActive(this.Node.CanShowNodeView(this.ViewListType));
		}

		// Token: 0x0601043C RID: 66620 RVA: 0x00228ED6 File Offset: 0x002270D6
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

		// Token: 0x0601043E RID: 66622 RVA: 0x00228EFD File Offset: 0x002270FD
		[CompilerGenerated]
		public void method_1()
		{
			this.Node.OnCountUpdated -= this.OffersCountUpdatedHandler;
		}

		// Token: 0x0601043F RID: 66623 RVA: 0x00228F17 File Offset: 0x00227117
		[CompilerGenerated]
		public void method_2()
		{
			this.Node.OnNewStatusUpdated -= this.method_0;
		}

		// Token: 0x06010440 RID: 66624 RVA: 0x0061F3E4 File Offset: 0x0061D5E4
		[CompilerGenerated]
		public void method_3(Sprite arg)
		{
			if (!(this == null) && !(base.gameObject == null))
			{
				this.bool_0 = true;
				this._icon.gameObject.SetActive(true);
				this._loader.gameObject.SetActive(false);
				this._icon.sprite = arg;
				this._icon.SetNativeSize();
				return;
			}
		}

		// Token: 0x0400C7D9 RID: 51161
		private const float float_0 = 0.3f;

		// Token: 0x0400C7DA RID: 51162
		[SerializeField]
		protected TextMeshProUGUI CategoryElementName;

		// Token: 0x0400C7DB RID: 51163
		[SerializeField]
		protected TextMeshProUGUI CategoryChildCount;

		// Token: 0x0400C7DC RID: 51164
		[SerializeField]
		private bool _canBeSelected;

		// Token: 0x0400C7DD RID: 51165
		[SerializeField]
		private GameObject _newNodeObject;

		// Token: 0x0400C7DE RID: 51166
		[SerializeField]
		private Image _background;

		// Token: 0x0400C7DF RID: 51167
		[SerializeField]
		private HorizontalLayoutGroup _layoutGroup;

		// Token: 0x0400C7E0 RID: 51168
		[SerializeField]
		private int _layoutLeftPadding = 30;

		// Token: 0x0400C7E1 RID: 51169
		[SerializeField]
		private Image _icon;

		// Token: 0x0400C7E2 RID: 51170
		[SerializeField]
		private Image _iconBack;

		// Token: 0x0400C7E3 RID: 51171
		[SerializeField]
		private GameObject _iconPanel;

		// Token: 0x0400C7E4 RID: 51172
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C7E5 RID: 51173
		[SerializeField]
		private Color _selectedBackgroundColor = new Color32(197, 195, 178, byte.MaxValue);

		// Token: 0x0400C7E6 RID: 51174
		[SerializeField]
		private Color32 _defaultTextColor = new Color32(197, 195, 178, byte.MaxValue);

		// Token: 0x0400C7E7 RID: 51175
		[SerializeField]
		private Color32 _defaultChildCountColor = new Color32(166, 176, 181, byte.MaxValue);

		// Token: 0x0400C7E8 RID: 51176
		[SerializeField]
		private Color32 _hoverTextColor = Color.black;

		// Token: 0x0400C7E9 RID: 51177
		public EntityNodeClass Node;

		// Token: 0x0400C7EA RID: 51178
		protected EViewListType ViewListType;

		// Token: 0x0400C7EB RID: 51179
		protected EWindowType WindowType;

		// Token: 0x0400C7EC RID: 51180
		private HoverTrigger hoverTrigger_0;

		// Token: 0x0400C7ED RID: 51181
		private bool bool_0;

		// Token: 0x0400C7EE RID: 51182
		private bool bool_1;

		// Token: 0x0400C7EF RID: 51183
		private float float_1;

		// Token: 0x0400C7F0 RID: 51184
		[CompilerGenerated]
		private RagFairClass ragFairClass;

		// Token: 0x0400C7F1 RID: 51185
		[CompilerGenerated]
		private Dictionary<string, NodeBaseView> dictionary_0;

		// Token: 0x0400C7F2 RID: 51186
		[CompilerGenerated]
		private Action<NodeBaseView, string> action_0;

		// Token: 0x0400C7F3 RID: 51187
		[CompilerGenerated]
		private Action<NodeBaseView, string> action_1;

		// Token: 0x0400C7F4 RID: 51188
		[CompilerGenerated]
		private string string_0;

		// Token: 0x0400C7F5 RID: 51189
		[CompilerGenerated]
		private NodeBaseView nodeBaseView_0;

		// Token: 0x0400C7F6 RID: 51190
		[CompilerGenerated]
		private NodeBaseView nodeBaseView_1;

		// Token: 0x0400C7F7 RID: 51191
		[CompilerGenerated]
		private bool bool_2;
	}
}
