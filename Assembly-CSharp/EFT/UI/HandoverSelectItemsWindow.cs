using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E02 RID: 7682
	public abstract class HandoverSelectItemsWindow : HandoverItemsWindow, GClass3455.ISelectionContext
	{
		// Token: 0x140003D1 RID: 977
		// (add) Token: 0x0600EB86 RID: 60294 RVA: 0x005BEAE8 File Offset: 0x005BCCE8
		// (remove) Token: 0x0600EB87 RID: 60295 RVA: 0x005BEB20 File Offset: 0x005BCD20
		public event Action<Item, bool> OnItemSelected
		{
			[CompilerGenerated]
			add
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600EB88 RID: 60296 RVA: 0x00215641 File Offset: 0x00213841
		public override void Awake()
		{
			base.Awake();
			if (this._autoSelectButton != null)
			{
				this._autoSelectButton.onClick.AddListener(new UnityAction(this.AutoSelectButtonPressedHandler));
			}
		}

		// Token: 0x0600EB89 RID: 60297 RVA: 0x005BEB58 File Offset: 0x005BCD58
		public GClass3834 Show(string title, string message, Profile profile, TraderControllerClass itemController, GClass3455 itemContext, bool canShowCloseButton)
		{
			GClass3455 itemContext2 = itemContext.CreateSelectableChild(this._stashUpdate);
			GClass3834 result = base.Show(title, message, profile, itemController, itemContext2, canShowCloseButton);
			this.ClearSelectedList();
			return result;
		}

		// Token: 0x0600EB8A RID: 60298 RVA: 0x005BEB88 File Offset: 0x005BCD88
		public virtual void AutoSelectButtonPressedHandler()
		{
			this.ClearSelectedList();
			foreach (Item item in this._stashUpdate.Grid.Items)
			{
				this.TrySelectItemToHandover(item);
			}
		}

		// Token: 0x0600EB8B RID: 60299
		public abstract void TrySelectItemToHandover(Item item);

		// Token: 0x0600EB8C RID: 60300
		public abstract bool IsSelected(Item item);

		// Token: 0x0600EB8D RID: 60301 RVA: 0x00215674 File Offset: 0x00213874
		public void ToggleSelection(GClass3455 context)
		{
			this.TrySelectItemToHandover(context.Item);
		}

		// Token: 0x0600EB8E RID: 60302 RVA: 0x00215682 File Offset: 0x00213882
		public bool IsSelected_1(Item item)
		{
			return this.IsSelected(item);
		}

		// Token: 0x0600EB8F RID: 60303
		public abstract bool IsActive(Item item, out string tooltip);

		// Token: 0x0600EB90 RID: 60304 RVA: 0x0021568B File Offset: 0x0021388B
		public bool IsActive_1(ItemContextAbstractClass context, out string tooltip)
		{
			return this.IsActive(context.Item, out tooltip);
		}

		// Token: 0x0600EB91 RID: 60305 RVA: 0x0021569A File Offset: 0x0021389A
		public void SelectView(Item item)
		{
			Action<Item, bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(item, true);
		}

		// Token: 0x0600EB92 RID: 60306 RVA: 0x002156AE File Offset: 0x002138AE
		public void DeselectView(Item item)
		{
			Action<Item, bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(item, false);
		}

		// Token: 0x0600EB93 RID: 60307 RVA: 0x002156C2 File Offset: 0x002138C2
		public virtual void ClearSelectedList()
		{
			this.ItemsList.Clear();
			this.SetAcceptActive(false);
		}

		// Token: 0x0600EB94 RID: 60308 RVA: 0x002156D6 File Offset: 0x002138D6
		public override void Clear()
		{
			this.ClearSelectedList();
			base.Clear();
		}

		// Token: 0x0600EB95 RID: 60309 RVA: 0x002156E4 File Offset: 0x002138E4
		public HandoverSelectItemsWindow()
		{
		}

		// Token: 0x0400B344 RID: 45892
		[SerializeField]
		private Button _autoSelectButton;

		// Token: 0x0400B345 RID: 45893
		protected double CurrentValue;

		// Token: 0x0400B346 RID: 45894
		[CompilerGenerated]
		private Action<Item, bool> action_0;
	}
}
