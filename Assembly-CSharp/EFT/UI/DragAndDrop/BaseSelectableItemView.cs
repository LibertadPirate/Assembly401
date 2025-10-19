using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200201A RID: 8218
	public abstract class BaseSelectableItemView : StaticGridItemView
	{
		// Token: 0x17002A4B RID: 10827
		// (get) Token: 0x0600FF03 RID: 65283 RVA: 0x00224A9D File Offset: 0x00222C9D
		// (set) Token: 0x0600FF04 RID: 65284 RVA: 0x00224AA5 File Offset: 0x00222CA5
		public GClass3455 SelectableContext { get; set; }

		// Token: 0x0600FF05 RID: 65285 RVA: 0x00609930 File Offset: 0x00607B30
		public void NewBaseSelectableItemView(Item item, GClass3455 sourceItemContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, ItemUiContext itemUiContext, InsuranceCompanyClass insurance)
		{
			base.NewGridItemView(item, sourceItemContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, itemUiContext.WishlistManager);
			this.SelectableContext = (GClass3455)base.ItemContext;
			this.SelectableContext.OnSelected += this.SetItemSelected;
			this.CompositeDisposable.AddDisposable(new Action(this.method_37));
			string tooltip;
			this.SetAvailability(this.SelectableContext.IsActive(out tooltip), tooltip);
			this.SetItemSelected(this.SelectableContext.IsSelected);
		}

		// Token: 0x0600FF06 RID: 65286
		public abstract void SetAvailability(bool available, string tooltip);

		// Token: 0x0600FF07 RID: 65287 RVA: 0x00224AAE File Offset: 0x00222CAE
		public virtual void SetItemSelected(bool selected)
		{
			this._selectedMark.SetActive(selected);
			this._selectedBackground.SetActive(selected);
		}

		// Token: 0x0600FF08 RID: 65288 RVA: 0x006099C0 File Offset: 0x00607BC0
		public override void OnRefreshItem(GEventArgs18 eventArgs)
		{
			base.OnRefreshItem(eventArgs);
			string tooltip;
			this.SetAvailability(this.SelectableContext.IsActive(out tooltip), tooltip);
		}

		// Token: 0x0600FF09 RID: 65289 RVA: 0x00224AC8 File Offset: 0x00222CC8
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			switch (button)
			{
			case PointerEventData.InputButton.Left:
				this.SelectableContext.ToggleSelection();
				return;
			case PointerEventData.InputButton.Right:
				base.ShowContextMenu(position);
				return;
			case PointerEventData.InputButton.Middle:
				if (!base.ExecuteMiddleClick())
				{
					base.NewContextInteractions.ExecuteInteraction(EItemInfoButton.CheckMagazine);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x0600FF0A RID: 65290 RVA: 0x00224B07 File Offset: 0x00222D07
		public override void UpdateRemoveError(bool ignoreMalfunctions = true)
		{
		}

		// Token: 0x0600FF0B RID: 65291 RVA: 0x00224B09 File Offset: 0x00222D09
		public override void Kill()
		{
			base.Kill();
			this.SelectableContext = null;
		}

		// Token: 0x0600FF0C RID: 65292 RVA: 0x00224B18 File Offset: 0x00222D18
		public BaseSelectableItemView()
		{
		}

		// Token: 0x0600FF0D RID: 65293 RVA: 0x00224B20 File Offset: 0x00222D20
		[CompilerGenerated]
		public void method_37()
		{
			this.SelectableContext.OnSelected -= this.SetItemSelected;
		}

		// Token: 0x0400C3B5 RID: 50101
		[SerializeField]
		private GameObject _selectedMark;

		// Token: 0x0400C3B6 RID: 50102
		[SerializeField]
		private GameObject _selectedBackground;

		// Token: 0x0400C3B7 RID: 50103
		[CompilerGenerated]
		private GClass3455 gclass3455_1;
	}
}
