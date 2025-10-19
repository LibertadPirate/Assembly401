using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x0200146F RID: 5231
	public class HideoutProductionRequirementView : UIElement
	{
		// Token: 0x17001933 RID: 6451
		// (get) Token: 0x0600A79A RID: 42906 RVA: 0x001E75FF File Offset: 0x001E57FF
		// (set) Token: 0x0600A79B RID: 42907 RVA: 0x001E7607 File Offset: 0x001E5807
		public bool IsFulfilled { get; set; }

		// Token: 0x17001934 RID: 6452
		// (get) Token: 0x0600A79C RID: 42908 RVA: 0x001E7610 File Offset: 0x001E5810
		public Color Color_0
		{
			get
			{
				if (!this.IsFulfilled)
				{
					return this._notFilledColor;
				}
				return this._fullFilledColor;
			}
		}

		// Token: 0x0600A79D RID: 42909 RVA: 0x001E7627 File Offset: 0x001E5827
		public void Awake()
		{
			if (this._toolMarker != null)
			{
				this._toolMarker.gameObject.SetActive(false);
			}
		}

		// Token: 0x0600A79E RID: 42910 RVA: 0x004F6BE4 File Offset: 0x004F4DE4
		public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, ItemRequirement requirement, ProductionBuildAbstractClass scheme, IEnumerable<Item> allItems, bool canStartProduction)
		{
			base.ShowGameObject();
			Item hideoutSchemeItem = Singleton<ItemFactoryClass>.Instance.GetHideoutSchemeItem(requirement.TemplateId, scheme._id, scheme.SchemeOwnerType, requirement.IsSpawnedInSession);
			if (hideoutSchemeItem is GInterface412)
			{
				RecodableComponent recodableComponent = hideoutSchemeItem.GetItemComponentsInChildren(true).First<RecodableComponent>();
				if (recodableComponent != null)
				{
					recodableComponent.SetEncoded(requirement.IsEncoded);
				}
			}
			this._itemViewFactory.Show(hideoutSchemeItem, inventoryController, itemUiContext);
			this.UI.AddDisposable<HideoutItemViewFactory>(this._itemViewFactory);
			requirement.Test(allItems);
			int num = canStartProduction ? Mathf.Min(requirement.UserItemsCount, requirement.IntCount) : requirement.IntCount;
			this.IsFulfilled = (num >= requirement.IntCount && requirement.Error == null);
			this._itemViewFactory.FulfilledStatus = this.IsFulfilled;
			this._itemViewFactory.ShowInfo(canStartProduction, canStartProduction);
			this.method_0(requirement is ToolRequirement);
			if (canStartProduction)
			{
				this._itemViewFactory.SetError(requirement.Error);
			}
			this._itemViewFactory.SetCounterText(string.Format("<color=#{2}><b>{0}</b></color>/{1}", num.ToString("0.##"), requirement.IntCount.ToString("0.##"), "C5C3B2"));
		}

		// Token: 0x0600A79F RID: 42911 RVA: 0x001E7648 File Offset: 0x001E5848
		public void ValidateFavorite()
		{
			this._itemViewFactory.ValidateFavorite();
		}

		// Token: 0x0600A7A0 RID: 42912 RVA: 0x004F6D24 File Offset: 0x004F4F24
		public void method_0(bool isTool)
		{
			if (this._toolMarker == null)
			{
				return;
			}
			this._toolMarker.gameObject.SetActive(isTool);
			this._toolMarker.color = this.Color_0;
			if (isTool)
			{
				HideoutItemViewFactory itemViewFactory = this._itemViewFactory;
				Color color_ = this.Color_0;
				itemViewFactory.SetBorderColor(color_);
			}
		}

		// Token: 0x04008779 RID: 34681
		[SerializeField]
		private HideoutItemViewFactory _itemViewFactory;

		// Token: 0x0400877A RID: 34682
		[SerializeField]
		private Image _toolMarker;

		// Token: 0x0400877B RID: 34683
		[SerializeField]
		private Color _fullFilledColor = Color.HSVToRGB(0.542f, 0.96f, 66f);

		// Token: 0x0400877C RID: 34684
		[SerializeField]
		private Color _notFilledColor = Color.HSVToRGB(0f, 0.96f, 66f);

		// Token: 0x0400877D RID: 34685
		[CompilerGenerated]
		private bool bool_0;
	}
}
