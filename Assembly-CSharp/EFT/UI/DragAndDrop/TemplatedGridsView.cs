using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200203C RID: 8252
	public class TemplatedGridsView : ContainedGridsView
	{
		// Token: 0x14000440 RID: 1088
		// (add) Token: 0x060100C2 RID: 65730 RVA: 0x00610078 File Offset: 0x0060E278
		// (remove) Token: 0x060100C3 RID: 65731 RVA: 0x006100B0 File Offset: 0x0060E2B0
		public event Action<EFT.InventoryLogic.IContainer, string> OnItemFilter
		{
			[CompilerGenerated]
			add
			{
				Action<EFT.InventoryLogic.IContainer, string> action = this.action_0;
				Action<EFT.InventoryLogic.IContainer, string> action2;
				do
				{
					action2 = action;
					Action<EFT.InventoryLogic.IContainer, string> value2 = (Action<EFT.InventoryLogic.IContainer, string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EFT.InventoryLogic.IContainer, string>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EFT.InventoryLogic.IContainer, string> action = this.action_0;
				Action<EFT.InventoryLogic.IContainer, string> action2;
				do
				{
					action2 = action;
					Action<EFT.InventoryLogic.IContainer, string> value2 = (Action<EFT.InventoryLogic.IContainer, string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EFT.InventoryLogic.IContainer, string>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000441 RID: 1089
		// (add) Token: 0x060100C4 RID: 65732 RVA: 0x006100E8 File Offset: 0x0060E2E8
		// (remove) Token: 0x060100C5 RID: 65733 RVA: 0x00610120 File Offset: 0x0060E320
		public event Action<string> OnAllItemFilter
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.action_1;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.action_1;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x060100C6 RID: 65734 RVA: 0x00610158 File Offset: 0x0060E358
		public override void Show(CompoundItem compoundItem, ItemContextAbstractClass itemContext, TraderControllerClass itemController, FilterPanel filterPanel, ItemUiContext itemUiContext, bool magnify = false)
		{
			base.Show(compoundItem, itemContext, this._presetGridViews, this._presetSlotViews, itemController, filterPanel, itemUiContext, magnify);
			if (this._generalSortButton != null)
			{
				this.UI.SubscribeEvent(this._generalSortButton.OnClick, new UnityAction(this.method_0));
			}
			if (this._gridButtons != null)
			{
				using (Dictionary<GridView, LocalizedFilterButton>.Enumerator enumerator = this._gridButtons.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TemplatedGridsView.Class3363 @class = new TemplatedGridsView.Class3363();
						@class.templatedGridsView_0 = this;
						KeyValuePair<GridView, LocalizedFilterButton> keyValuePair = enumerator.Current;
						GridView view;
						LocalizedFilterButton button;
						keyValuePair.Deconstruct(out view, out button);
						@class.view = view;
						@class.button = button;
						this.UI.SubscribeEvent(@class.button.OnClick, new UnityAction(@class.method_0));
					}
				}
			}
			if (this._slotButtons != null)
			{
				using (Dictionary<SlotView, LocalizedFilterButton>.Enumerator enumerator2 = this._slotButtons.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						TemplatedGridsView.Class3364 class2 = new TemplatedGridsView.Class3364();
						class2.templatedGridsView_0 = this;
						KeyValuePair<SlotView, LocalizedFilterButton> keyValuePair2 = enumerator2.Current;
						LocalizedFilterButton button;
						SlotView view2;
						keyValuePair2.Deconstruct(out view2, out button);
						class2.view = view2;
						class2.button = button;
						this.UI.SubscribeEvent(class2.button.OnClick, new UnityAction(class2.method_0));
					}
				}
			}
		}

		// Token: 0x060100C8 RID: 65736 RVA: 0x0022618B File Offset: 0x0022438B
		[CompilerGenerated]
		public void method_0()
		{
			Action<string> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(this._generalSortButton.LocalizationKey);
		}

		// Token: 0x0400C497 RID: 50327
		[SerializeField]
		private GridView[] _presetGridViews;

		// Token: 0x0400C498 RID: 50328
		[SerializeField]
		private SlotView[] _presetSlotViews;

		// Token: 0x0400C499 RID: 50329
		[SerializeField]
		private Dictionary<GridView, LocalizedFilterButton> _gridButtons;

		// Token: 0x0400C49A RID: 50330
		[SerializeField]
		private Dictionary<SlotView, LocalizedFilterButton> _slotButtons;

		// Token: 0x0400C49B RID: 50331
		[SerializeField]
		private LocalizedFilterButton _generalSortButton;

		// Token: 0x0400C49C RID: 50332
		[SerializeField]
		public Transform SwitchZoneTabsPosition;

		// Token: 0x0400C49D RID: 50333
		[SerializeField]
		public TMP_Text MaxItemsText;

		// Token: 0x0400C49E RID: 50334
		[CompilerGenerated]
		private Action<EFT.InventoryLogic.IContainer, string> action_0;

		// Token: 0x0400C49F RID: 50335
		[CompilerGenerated]
		private Action<string> action_1;

		// Token: 0x02003788 RID: 14216
		[CompilerGenerated]
		public class Class3363
		{
			// Token: 0x06015529 RID: 87337 RVA: 0x0025FEDF File Offset: 0x0025E0DF
			public void method_0()
			{
				Action<EFT.InventoryLogic.IContainer, string> action_ = this.templatedGridsView_0.action_0;
				if (action_ == null)
				{
					return;
				}
				action_(this.view.Grid, this.button.LocalizationKey);
			}

			// Token: 0x040120EC RID: 73964
			public GridView view;

			// Token: 0x040120ED RID: 73965
			public LocalizedFilterButton button;

			// Token: 0x040120EE RID: 73966
			public TemplatedGridsView templatedGridsView_0;
		}

		// Token: 0x02003789 RID: 14217
		[CompilerGenerated]
		public class Class3364
		{
			// Token: 0x0601552B RID: 87339 RVA: 0x0025FF14 File Offset: 0x0025E114
			public void method_0()
			{
				Action<EFT.InventoryLogic.IContainer, string> action_ = this.templatedGridsView_0.action_0;
				if (action_ == null)
				{
					return;
				}
				action_(this.view.Slot, this.button.LocalizationKey);
			}

			// Token: 0x040120EF RID: 73967
			public SlotView view;

			// Token: 0x040120F0 RID: 73968
			public LocalizedFilterButton button;

			// Token: 0x040120F1 RID: 73969
			public TemplatedGridsView templatedGridsView_0;
		}
	}
}
