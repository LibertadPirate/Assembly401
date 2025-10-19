using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x020013CA RID: 5066
	[UsedImplicitly]
	public class HideoutItemViewFactory : UIElement
	{
		// Token: 0x170017F7 RID: 6135
		// (get) Token: 0x0600A249 RID: 41545 RVA: 0x001E3E71 File Offset: 0x001E2071
		// (set) Token: 0x0600A24A RID: 41546 RVA: 0x001E3E79 File Offset: 0x001E2079
		public ItemView ItemView_0 { get; set; }

		// Token: 0x0600A24B RID: 41547 RVA: 0x004E8744 File Offset: 0x004E6944
		public void Show(Item item, InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			this.Close();
			GClass3453 gclass = new GClass3453(item, EItemViewType.Hideout);
			this.UI.AddDisposable(new Action(gclass.CloseDependentWindows));
			this.UI.AddDisposable<GClass3453>(gclass);
			this.ItemView_0 = itemUiContext.CreateItemView(item, gclass, ItemRotation.Horizontal, inventoryController, null, null, null, false, false);
			Transform transform = this.ItemView_0.transform;
			transform.localPosition = Vector3.zero;
			transform.rotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			transform.SetParent(this._itemViewContainer, false);
			transform.SetAsFirstSibling();
			this.ShowInfo(this._showCounter, this._showFulfilledStatus);
			this.SetError(null);
			this.method_0(this._layout);
			base.ShowGameObject();
		}

		// Token: 0x170017F8 RID: 6136
		// (set) Token: 0x0600A24C RID: 41548 RVA: 0x001E3E82 File Offset: 0x001E2082
		public bool FulfilledStatus
		{
			set
			{
				this._fulfilledStatus.Show(value);
			}
		}

		// Token: 0x0600A24D RID: 41549 RVA: 0x001E3E90 File Offset: 0x001E2090
		public void SetBorderColor(in Color color)
		{
			this.ItemView_0.BorderColor = color;
		}

		// Token: 0x0600A24E RID: 41550 RVA: 0x001E3EA3 File Offset: 0x001E20A3
		public void SetCounterText(string text)
		{
			this._counterField.text = text;
		}

		// Token: 0x0600A24F RID: 41551 RVA: 0x001E3EB1 File Offset: 0x001E20B1
		public void ShowInfo(bool showCounter, bool showFulfilledStatus)
		{
			this._counterContainer.gameObject.SetActive(showCounter);
			this._fulfilledStatusContainer.gameObject.SetActive(showFulfilledStatus);
		}

		// Token: 0x0600A250 RID: 41552 RVA: 0x001E3ED5 File Offset: 0x001E20D5
		public void ValidateFavorite()
		{
			this.ItemView_0.ValidateWishlistView();
		}

		// Token: 0x0600A251 RID: 41553 RVA: 0x001E3EE2 File Offset: 0x001E20E2
		public void SetError([CanBeNull] InventoryError error)
		{
			this._hoverTooltipArea.enabled = (error != null);
			this._errorBlock.SetActive(error != null);
			if (error == null)
			{
				return;
			}
			this._hoverTooltipArea.SetMessageText(string.Format("<color=red>{0}</color>", error.GetLocalizedDescription()), false);
		}

		// Token: 0x0600A252 RID: 41554 RVA: 0x004E8804 File Offset: 0x004E6A04
		public void method_0(GridLayoutGroup.Axis layoutType)
		{
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = null;
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup2 = null;
			UnityEngine.Object.DestroyImmediate(this._infoContainer.GetComponent<HorizontalOrVerticalLayoutGroup>());
			if (layoutType != GridLayoutGroup.Axis.Horizontal)
			{
				if (layoutType == GridLayoutGroup.Axis.Vertical)
				{
					horizontalOrVerticalLayoutGroup = this._infoContainer.AddComponent<VerticalLayoutGroup>();
					horizontalOrVerticalLayoutGroup2 = this._verticalLayout;
				}
			}
			else
			{
				horizontalOrVerticalLayoutGroup = this._infoContainer.AddComponent<HorizontalLayoutGroup>();
				horizontalOrVerticalLayoutGroup2 = this._horizontalLayout;
			}
			horizontalOrVerticalLayoutGroup.padding = horizontalOrVerticalLayoutGroup2.padding;
			horizontalOrVerticalLayoutGroup.spacing = horizontalOrVerticalLayoutGroup2.spacing;
			horizontalOrVerticalLayoutGroup.childControlWidth = horizontalOrVerticalLayoutGroup2.childControlWidth;
			horizontalOrVerticalLayoutGroup.childControlHeight = horizontalOrVerticalLayoutGroup2.childControlHeight;
			horizontalOrVerticalLayoutGroup.childForceExpandWidth = horizontalOrVerticalLayoutGroup2.childForceExpandWidth;
			horizontalOrVerticalLayoutGroup.childForceExpandHeight = horizontalOrVerticalLayoutGroup2.childForceExpandHeight;
			horizontalOrVerticalLayoutGroup.childAlignment = horizontalOrVerticalLayoutGroup2.childAlignment;
		}

		// Token: 0x0600A253 RID: 41555 RVA: 0x001E3F22 File Offset: 0x001E2122
		public override void Close()
		{
			base.Close();
			if (this.ItemView_0 != null)
			{
				this.ItemView_0.Kill();
				this.ItemView_0 = null;
			}
		}

		// Token: 0x04008430 RID: 33840
		[SerializeField]
		private TextMeshProUGUI _counterField;

		// Token: 0x04008431 RID: 33841
		[SerializeField]
		private GameObject _counterContainer;

		// Token: 0x04008432 RID: 33842
		[SerializeField]
		private RequirementFulfilledStatus _fulfilledStatus;

		// Token: 0x04008433 RID: 33843
		[SerializeField]
		private GameObject _fulfilledStatusContainer;

		// Token: 0x04008434 RID: 33844
		[SerializeField]
		private HorizontalOrVerticalLayoutGroup _horizontalLayout;

		// Token: 0x04008435 RID: 33845
		[SerializeField]
		private HorizontalOrVerticalLayoutGroup _verticalLayout;

		// Token: 0x04008436 RID: 33846
		[SerializeField]
		private Transform _itemViewContainer;

		// Token: 0x04008437 RID: 33847
		[SerializeField]
		private GameObject _infoContainer;

		// Token: 0x04008438 RID: 33848
		[SerializeField]
		private bool _showCounter;

		// Token: 0x04008439 RID: 33849
		[SerializeField]
		private bool _showFulfilledStatus;

		// Token: 0x0400843A RID: 33850
		[SerializeField]
		private GridLayoutGroup.Axis _layout;

		// Token: 0x0400843B RID: 33851
		[SerializeField]
		private HoverTooltipArea _hoverTooltipArea;

		// Token: 0x0400843C RID: 33852
		[SerializeField]
		private GameObject _errorBlock;

		// Token: 0x0400843D RID: 33853
		[CompilerGenerated]
		private ItemView itemView_0;
	}
}
