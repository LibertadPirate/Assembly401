using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;

namespace EFT.UI.WeaponModding
{
	// Token: 0x02001FD1 RID: 8145
	public class DropDownMenu : UIElement
	{
		// Token: 0x14000419 RID: 1049
		// (add) Token: 0x0600FB0E RID: 64270 RVA: 0x005FA950 File Offset: 0x005F8B50
		// (remove) Token: 0x0600FB0F RID: 64271 RVA: 0x005FA988 File Offset: 0x005F8B88
		public event Action<ModdingScreenSlotView> OnMenuOpen
		{
			[CompilerGenerated]
			add
			{
				Action<ModdingScreenSlotView> action = this.action_0;
				Action<ModdingScreenSlotView> action2;
				do
				{
					action2 = action;
					Action<ModdingScreenSlotView> value2 = (Action<ModdingScreenSlotView>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ModdingScreenSlotView>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ModdingScreenSlotView> action = this.action_0;
				Action<ModdingScreenSlotView> action2;
				do
				{
					action2 = action;
					Action<ModdingScreenSlotView> value2 = (Action<ModdingScreenSlotView>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ModdingScreenSlotView>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400041A RID: 1050
		// (add) Token: 0x0600FB10 RID: 64272 RVA: 0x005FA9C0 File Offset: 0x005F8BC0
		// (remove) Token: 0x0600FB11 RID: 64273 RVA: 0x005FA9F8 File Offset: 0x005F8BF8
		public event Action<ModdingScreenSlotView> OnMenuClosed
		{
			[CompilerGenerated]
			add
			{
				Action<ModdingScreenSlotView> action = this.action_1;
				Action<ModdingScreenSlotView> action2;
				do
				{
					action2 = action;
					Action<ModdingScreenSlotView> value2 = (Action<ModdingScreenSlotView>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ModdingScreenSlotView>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ModdingScreenSlotView> action = this.action_1;
				Action<ModdingScreenSlotView> action2;
				do
				{
					action2 = action;
					Action<ModdingScreenSlotView> value2 = (Action<ModdingScreenSlotView>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ModdingScreenSlotView>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170029E4 RID: 10724
		// (get) Token: 0x0600FB12 RID: 64274 RVA: 0x00221927 File Offset: 0x0021FB27
		// (set) Token: 0x0600FB13 RID: 64275 RVA: 0x0022192F File Offset: 0x0021FB2F
		public bool Open { get; set; }

		// Token: 0x170029E5 RID: 10725
		// (get) Token: 0x0600FB14 RID: 64276 RVA: 0x00221938 File Offset: 0x0021FB38
		// (set) Token: 0x0600FB15 RID: 64277 RVA: 0x00221940 File Offset: 0x0021FB40
		public GClass3456 ItemContext { get; set; }

		// Token: 0x0600FB16 RID: 64278 RVA: 0x005FAA30 File Offset: 0x005F8C30
		public void Show(GClass3456 itemContext, ModdingScreenSlotView slotView, TraderControllerClass itemController)
		{
			this.moddingScreenSlotView_0 = slotView;
			this.ItemContext = itemContext;
			this.itemUiContext_0 = ItemUiContext.Instance;
			IEnumerable<Item> allItems = itemContext.ModdingSelectionContext.GetAllItems(itemContext.Slot);
			this.list_0.Clear();
			foreach (Item item in allItems)
			{
				this.list_0.Add(item);
			}
			EmptyItemView emptyItemView = UnityEngine.Object.Instantiate<EmptyItemView>(this._emptyItemViewTemplate, this._noneItemContainer);
			emptyItemView.Show(itemContext);
			this.UI.AddDisposable<EmptyItemView>(emptyItemView);
			foreach (Item item2 in this.list_0)
			{
				this.method_0(itemContext, item2, itemController, this._itemsContainer);
			}
			Action<ModdingScreenSlotView> action = this.action_0;
			if (action != null)
			{
				action(slotView);
			}
			this.method_1();
			base.gameObject.SetActive(true);
			this.Open = true;
		}

		// Token: 0x0600FB17 RID: 64279 RVA: 0x005FAB50 File Offset: 0x005F8D50
		public void method_0(GClass3455 sourceContext, Item item, TraderControllerClass itemController, RectTransform container)
		{
			DropDownMenu.Class3265 @class = new DropDownMenu.Class3265();
			@class.itemView = this.itemUiContext_0.CreateItemView(item, sourceContext, ItemRotation.Horizontal, itemController, null, null, null, false, true);
			Transform transform = @class.itemView.transform;
			transform.localPosition = Vector3.zero;
			transform.rotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			transform.SetParent(container, false);
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600FB18 RID: 64280 RVA: 0x005FABC8 File Offset: 0x005F8DC8
		public void method_1()
		{
			base.transform.position = this.moddingScreenSlotView_0.MenuAnchor.position;
			this.CorrectPosition(new MarginsStruct
			{
				Bottom = this.float_0
			});
		}

		// Token: 0x0600FB19 RID: 64281 RVA: 0x00221949 File Offset: 0x0021FB49
		public void Update()
		{
			this.method_1();
		}

		// Token: 0x0600FB1A RID: 64282 RVA: 0x00221951 File Offset: 0x0021FB51
		public override void Close()
		{
			if (!this.Open)
			{
				return;
			}
			this.Open = false;
			Action<ModdingScreenSlotView> action = this.action_1;
			if (action != null)
			{
				action(this.moddingScreenSlotView_0);
			}
			this.moddingScreenSlotView_0 = null;
			base.Close();
		}

		// Token: 0x0400C107 RID: 49415
		[SerializeField]
		private RectTransform _noneItemContainer;

		// Token: 0x0400C108 RID: 49416
		[SerializeField]
		private EmptyItemView _emptyItemViewTemplate;

		// Token: 0x0400C109 RID: 49417
		[SerializeField]
		private RectTransform _itemsContainer;

		// Token: 0x0400C10A RID: 49418
		private float float_0 = 120f;

		// Token: 0x0400C10B RID: 49419
		[CompilerGenerated]
		private Action<ModdingScreenSlotView> action_0;

		// Token: 0x0400C10C RID: 49420
		[CompilerGenerated]
		private Action<ModdingScreenSlotView> action_1;

		// Token: 0x0400C10D RID: 49421
		private ModdingScreenSlotView moddingScreenSlotView_0;

		// Token: 0x0400C10E RID: 49422
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C10F RID: 49423
		private readonly List<Item> list_0 = new List<Item>();

		// Token: 0x0400C110 RID: 49424
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400C111 RID: 49425
		[CompilerGenerated]
		private GClass3456 gclass3456_0;

		// Token: 0x020036FC RID: 14076
		[CompilerGenerated]
		public class Class3265
		{
			// Token: 0x06015369 RID: 86889 RVA: 0x0025E7C0 File Offset: 0x0025C9C0
			public void method_0()
			{
				this.itemView.Kill();
			}

			// Token: 0x04011F12 RID: 73490
			public ItemView itemView;
		}
	}
}
