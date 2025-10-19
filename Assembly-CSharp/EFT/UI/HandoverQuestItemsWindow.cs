using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E01 RID: 7681
	public class HandoverQuestItemsWindow : HandoverSelectItemsWindow
	{
		// Token: 0x17002840 RID: 10304
		// (get) Token: 0x0600EB7E RID: 60286 RVA: 0x002155BE File Offset: 0x002137BE
		public int Int32_0
		{
			get
			{
				return this.ItemsList.Sum(new Func<Item, int>(HandoverQuestItemsWindow.Class2859.class2859_0.method_0));
			}
		}

		// Token: 0x0600EB7F RID: 60287 RVA: 0x005BE8EC File Offset: 0x005BCAEC
		public GClass3834 Show(Condition condition, double currentValue, Item[] items, Profile profile, TraderControllerClass controller, Action<Item[]> acceptAction, bool canShowCloseButton)
		{
			this.condition_0 = condition;
			this.double_0 = (double)this.condition_0.value;
			this.CurrentValue = currentValue;
			this.action_1 = acceptAction;
			this._count.text = ((!condition.IsHiddenValue) ? string.Format("0 / {0}", this.double_0 - this.CurrentValue) : "0");
			base.Show("Handover items to trader".Localized(null) + " (" + items[0].ShortName.Localized(null) + ")", "Items in stash selected:".Localized(null), profile, controller, new GClass3455(EItemViewType.Quest, this), canShowCloseButton);
			this.UpdateItems(items);
			return base.WindowContext;
		}

		// Token: 0x0600EB80 RID: 60288 RVA: 0x002155EA File Offset: 0x002137EA
		public override bool IsSelected(Item item)
		{
			return this.ItemsList.Contains(item);
		}

		// Token: 0x0600EB81 RID: 60289 RVA: 0x002155F8 File Offset: 0x002137F8
		public override bool IsActive(Item item, out string tooltip)
		{
			if (item.PinLockState == EItemPinLockState.Locked)
			{
				tooltip = new InteractionsHandlerClass.GClass1606(item).GetLocalizedDescription();
				return false;
			}
			tooltip = string.Empty;
			return true;
		}

		// Token: 0x0600EB82 RID: 60290 RVA: 0x0021561A File Offset: 0x0021381A
		public override void Accept()
		{
			Action<Item[]> action = this.action_1;
			if (action != null)
			{
				action(base.ItemsToHandover);
			}
			base.Accept();
		}

		// Token: 0x0600EB83 RID: 60291 RVA: 0x005BE9AC File Offset: 0x005BCBAC
		public override void TrySelectItemToHandover(Item item)
		{
			if (!item.IsNotEmpty())
			{
				if (item.PinLockState != EItemPinLockState.Locked)
				{
					int num = (int)(this.double_0 - this.CurrentValue);
					if (this.ItemsList.Contains(item))
					{
						this.ItemsList.Remove(item);
						base.DeselectView(item);
					}
					else if (this.Int32_0 < num)
					{
						this.ItemsList.Add(item);
						base.SelectView(item);
					}
					this._count.text = ((!this.condition_0.IsHiddenValue) ? string.Format("{0} / {1}", Mathf.Min(this.Int32_0, num), num) : string.Format("{0}", Mathf.Min(this.Int32_0, num)));
					this.SetAcceptActive(this.ItemsList.Count > 0);
					return;
				}
			}
		}

		// Token: 0x0600EB84 RID: 60292 RVA: 0x005BEA8C File Offset: 0x005BCC8C
		public override void ClearSelectedList()
		{
			foreach (Item item in this.ItemsList)
			{
				base.DeselectView(item);
			}
			base.ClearSelectedList();
		}

		// Token: 0x0400B340 RID: 45888
		[SerializeField]
		private TextMeshProUGUI _count;

		// Token: 0x0400B341 RID: 45889
		private double double_0;

		// Token: 0x0400B342 RID: 45890
		private Action<Item[]> action_1;

		// Token: 0x0400B343 RID: 45891
		private Condition condition_0;

		// Token: 0x02003488 RID: 13448
		[CompilerGenerated]
		[Serializable]
		public class Class2859
		{
			// Token: 0x06014BE7 RID: 84967 RVA: 0x002592A8 File Offset: 0x002574A8
			public int method_0(Item x)
			{
				return x.StackObjectsCount;
			}

			// Token: 0x040116F5 RID: 71413
			public static readonly HandoverQuestItemsWindow.Class2859 class2859_0 = new HandoverQuestItemsWindow.Class2859();

			// Token: 0x040116F6 RID: 71414
			public static Func<Item, int> func_0;
		}
	}
}
