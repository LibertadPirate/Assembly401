using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HandBook;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x02002091 RID: 8337
	public class CategoryView : NodeBaseView
	{
		// Token: 0x17002AFD RID: 11005
		// (get) Token: 0x06010405 RID: 66565 RVA: 0x00228CB7 File Offset: 0x00226EB7
		public GameObject ToggleObject
		{
			get
			{
				return this._toggleImage.gameObject;
			}
		}

		// Token: 0x17002AFE RID: 11006
		// (get) Token: 0x06010406 RID: 66566 RVA: 0x00228CC4 File Offset: 0x00226EC4
		public override Color DefaultBackgroundColor
		{
			get
			{
				return new Color32(70, 70, 70, 80);
			}
		}

		// Token: 0x06010407 RID: 66567 RVA: 0x00228CD8 File Offset: 0x00226ED8
		public void Awake()
		{
			this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_5));
		}

		// Token: 0x06010408 RID: 66568 RVA: 0x0061E90C File Offset: 0x0061CB0C
		public override void Show(RagFairClass ragfair, NodeBaseView categoryView, NodeBaseView subcategoryView, EntityNodeClass node, EViewListType viewListType, EWindowType windowType, Dictionary<string, NodeBaseView> viewNodes, string forbiddenItem, Action<NodeBaseView, string> onCategorySelected, Action<NodeBaseView, string> onCategoryConfirmed = null)
		{
			base.Show(ragfair, categoryView, subcategoryView, node, viewListType, windowType, viewNodes, forbiddenItem, onCategorySelected, onCategoryConfirmed);
			this._toggleImage.sprite = this._closeSprite;
			this.CloseCategory();
		}

		// Token: 0x06010409 RID: 66569 RVA: 0x00228CF6 File Offset: 0x00226EF6
		public override void PointerEnterHandler(PointerEventData eventData)
		{
			this._toggleImage.sprite = this._openSprite;
			base.PointerEnterHandler(eventData);
		}

		// Token: 0x0601040A RID: 66570 RVA: 0x00228D10 File Offset: 0x00226F10
		public override void PointerExitHandler(PointerEventData eventData)
		{
			if (!this.bool_3)
			{
				this._toggleImage.sprite = this._closeSprite;
			}
			base.PointerExitHandler(eventData);
		}

		// Token: 0x0601040B RID: 66571 RVA: 0x0061E948 File Offset: 0x0061CB48
		[CanBeNull]
		public IEnumerable<NodeBaseView> OpenCategory()
		{
			if (this.ViewListType == EViewListType.Handbook && base.CanBeSelected && !base.CanBeExpanded)
			{
				return null;
			}
			if (this.bool_3)
			{
				return this._views;
			}
			this.bool_3 = true;
			this._toggle.isOn = true;
			this.gclass3824_0 = this.UI.AddDisposable<GClass3824<EntityNodeClass, NodeBaseView>>(new GClass3824<EntityNodeClass, NodeBaseView>(new GClass1628<EntityNodeClass>(this.Node.Children), GClass3814.Instance, new Func<EntityNodeClass, NodeBaseView>(this.method_6), new Func<EntityNodeClass, Transform>(this.method_7), new Action<EntityNodeClass, NodeBaseView>(this.method_8)));
			return this._views;
		}

		// Token: 0x0601040C RID: 66572 RVA: 0x00228D32 File Offset: 0x00226F32
		public NodeBaseView method_4(ENodeType type)
		{
			if (type != ENodeType.Category)
			{
				return base.SubcategoryView;
			}
			return base.CategoryView;
		}

		// Token: 0x0601040D RID: 66573 RVA: 0x00228D44 File Offset: 0x00226F44
		public virtual RectTransform GetSubcategoryContainer()
		{
			return (RectTransform)this._subcategoryContainer;
		}

		// Token: 0x0601040E RID: 66574 RVA: 0x0061E9E8 File Offset: 0x0061CBE8
		public void CloseCategory()
		{
			if (!this.bool_3)
			{
				return;
			}
			this.bool_3 = false;
			this._toggle.isOn = false;
			this._toggleImage.sprite = this._closeSprite;
			foreach (NodeBaseView nodeBaseView in this._views)
			{
				if (base.ViewNodes.ContainsKey(nodeBaseView.Node.Data.Id))
				{
					base.ViewNodes.Remove(nodeBaseView.Node.Data.Id);
				}
			}
			this._views.Clear();
			this.gclass3824_0.Dispose();
		}

		// Token: 0x0601040F RID: 66575 RVA: 0x00228D51 File Offset: 0x00226F51
		public override void OffersCountUpdatedHandler(EntityNodeClass node)
		{
			if (!(this == null) && !(base.gameObject == null))
			{
				base.OffersCountUpdatedHandler(node);
				this._toggle.gameObject.SetActive(node.Count > 0);
				return;
			}
		}

		// Token: 0x06010410 RID: 66576 RVA: 0x00228D8B File Offset: 0x00226F8B
		public override void Close()
		{
			this.CloseCategory();
			this.bool_3 = false;
			base.Close();
		}

		// Token: 0x06010412 RID: 66578 RVA: 0x00228DB3 File Offset: 0x00226FB3
		[CompilerGenerated]
		public void method_5(bool value)
		{
			if (value)
			{
				this.OpenCategory();
				return;
			}
			this.CloseCategory();
		}

		// Token: 0x06010413 RID: 66579 RVA: 0x00228DC6 File Offset: 0x00226FC6
		[CompilerGenerated]
		public NodeBaseView method_6(EntityNodeClass x)
		{
			return this.method_4(x.Data.Type);
		}

		// Token: 0x06010414 RID: 66580 RVA: 0x00228DD9 File Offset: 0x00226FD9
		[CompilerGenerated]
		public Transform method_7(EntityNodeClass x)
		{
			return this.GetSubcategoryContainer();
		}

		// Token: 0x06010415 RID: 66581 RVA: 0x0061EAB4 File Offset: 0x0061CCB4
		[CompilerGenerated]
		public void method_8(EntityNodeClass item, NodeBaseView view)
		{
			view.Show(base.Ragfair, base.CategoryView, base.SubcategoryView, item, this.ViewListType, this.WindowType, base.ViewNodes, base.ForbiddenItemId, base.OnCategorySelected, base.OnCategoryConfirmed);
			this._views.Add(view);
			if (!base.ViewNodes.ContainsKey(item.Data.Id))
			{
				base.ViewNodes.Add(item.Data.Id, view);
			}
		}

		// Token: 0x0400C7C9 RID: 51145
		[SerializeField]
		private Toggle _toggle;

		// Token: 0x0400C7CA RID: 51146
		[SerializeField]
		private Transform _subcategoryContainer;

		// Token: 0x0400C7CB RID: 51147
		[SerializeField]
		private Image _toggleImage;

		// Token: 0x0400C7CC RID: 51148
		[SerializeField]
		private Sprite _closeSprite;

		// Token: 0x0400C7CD RID: 51149
		[SerializeField]
		private Sprite _openSprite;

		// Token: 0x0400C7CE RID: 51150
		[SerializeField]
		private List<NodeBaseView> _views = new List<NodeBaseView>();

		// Token: 0x0400C7CF RID: 51151
		private bool bool_3;

		// Token: 0x0400C7D0 RID: 51152
		private GClass3824<EntityNodeClass, NodeBaseView> gclass3824_0;
	}
}
