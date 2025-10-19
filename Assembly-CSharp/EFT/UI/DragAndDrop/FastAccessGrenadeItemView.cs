using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002007 RID: 8199
	public class FastAccessGrenadeItemView : QuickSlotView, IOnSetInHands, GInterface179, GInterface191
	{
		// Token: 0x17002A41 RID: 10817
		// (get) Token: 0x0600FE08 RID: 65032 RVA: 0x00223EE2 File Offset: 0x002220E2
		// (set) Token: 0x0600FE09 RID: 65033 RVA: 0x00223EF9 File Offset: 0x002220F9
		public ThrowWeapItemClass ThrowWeapItemClass
		{
			get
			{
				return this.InventoryController.Inventory.Equipment.TopPriorityGrenade;
			}
			set
			{
				this.InventoryController.Inventory.Equipment.TopPriorityGrenade = value;
			}
		}

		// Token: 0x0600FE0A RID: 65034 RVA: 0x00604F5C File Offset: 0x0060315C
		public void Show(InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			CompositeDisposableClass compositeDisposableClass = this.compositeDisposableClass;
			if (compositeDisposableClass != null)
			{
				compositeDisposableClass.Dispose();
			}
			this.compositeDisposableClass = new CompositeDisposableClass();
			InventoryController inventoryController2 = this.InventoryController;
			if (inventoryController2 != null)
			{
				inventoryController2.UnregisterView(this);
			}
			this.InventoryController = inventoryController;
			this.ItemUiContext = itemUiContext;
			this.InventoryController.RegisterView(this);
			this.list_1.Clear();
			this.InventoryController.AddItemEvent += this.OnItemAdded;
			this.compositeDisposableClass.AddDisposable(new Action(this.method_3));
			this.InventoryController.RemoveItemEvent += this.OnItemRemoved;
			this.compositeDisposableClass.AddDisposable(new Action(this.method_4));
			this.list_1 = this.InventoryController.GetThrowablePriorityGrenadesList();
			this.ThrowWeapItemClass = (this.InventoryController.Inventory.Equipment.TopPriorityGrenade ?? this.list_1.FirstOrDefault<ThrowWeapItemClass>());
			base.RemoveItemView();
			if (!this.list_1.IsNullOrEmpty<ThrowWeapItemClass>() && this.ThrowWeapItemClass != null)
			{
				if (this.ItemView == null)
				{
					this.SetItem(this.ThrowWeapItemClass, this.InventoryController, this.ItemUiContext);
				}
			}
			else
			{
				base.SwitchVisualSelection(false);
			}
			this.Item = null;
			if (this.ThrowWeapItemClass != null)
			{
				this.Item = this.ThrowWeapItemClass;
				base.ShowInfoPanel(this.ThrowWeapItemClass);
			}
			this.HotKey.text = Singleton<SharedGameSettingsClass>.Instance.Control.Settings.GetBoundItemNames(EBoundItem.ItemG);
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600FE0B RID: 65035 RVA: 0x006050F0 File Offset: 0x006032F0
		public void method_2()
		{
			this.ThrowWeapItemClass = this.list_1.FirstOrDefault<ThrowWeapItemClass>();
			if (this.ThrowWeapItemClass != null)
			{
				base.RemoveItemView();
				this.SetItem(this.ThrowWeapItemClass, this.InventoryController, this.ItemUiContext);
				base.ShowInfoPanel(this.ThrowWeapItemClass);
				this.Item = this.ThrowWeapItemClass;
				return;
			}
			this.ThrowWeapItemClass = null;
			base.RemoveItemView();
			this.Item = null;
		}

		// Token: 0x0600FE0C RID: 65036 RVA: 0x00223F11 File Offset: 0x00222111
		public override bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation)
		{
			operation = default(GStruct153);
			return false;
		}

		// Token: 0x0600FE0D RID: 65037 RVA: 0x00223F1B File Offset: 0x0022211B
		public override bool CanDrag(ItemContextAbstractClass itemContext)
		{
			return false;
		}

		// Token: 0x0600FE0E RID: 65038 RVA: 0x00605164 File Offset: 0x00603364
		public void OnItemAdded(GEventArgs2 obj)
		{
			FastAccessGrenadeItemView.Class3330 @class = new FastAccessGrenadeItemView.Class3330();
			@class.obj = obj;
			if (!(this.InventoryController.ID != @class.obj.OwnerId))
			{
				if (@class.obj.Status == CommandStatus.Succeed)
				{
					ThrowWeapItemClass throwWeapItemClass = @class.obj.Item as ThrowWeapItemClass;
					if (throwWeapItemClass != null && this.InventoryController.ID == @class.obj.OwnerId && this.InventoryController.Inventory.Equipment.GrenadeThrowingSlots.Any(new Func<Slot, bool>(@class.method_0)) && @class.obj.Status == CommandStatus.Succeed && !this.list_1.Contains(throwWeapItemClass))
					{
						this.list_1.Add(throwWeapItemClass);
					}
					CompoundItem compoundItem = @class.obj.Item as CompoundItem;
					if (compoundItem != null)
					{
						GClass3391 gclass = @class.obj.To as GClass3391;
						if (gclass != null && gclass.Slot == this.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.TacticalVest))
						{
							IEnumerable<ThrowWeapItemClass> collection = compoundItem.GetTopLevelItemsFromCollection().OfType<ThrowWeapItemClass>();
							this.list_1.AddRange(collection);
							this.list_1.Sort(new Comparison<ThrowWeapItemClass>(FastAccessGrenadeItemView.Class3328.class3328_0.method_0));
						}
					}
					if (this.ItemView == null)
					{
						this.method_2();
					}
					return;
				}
			}
		}

		// Token: 0x0600FE0F RID: 65039 RVA: 0x006052D4 File Offset: 0x006034D4
		public void OnItemRemoved(GEventArgs3 obj)
		{
			FastAccessGrenadeItemView.Class3329 @class = new FastAccessGrenadeItemView.Class3329();
			@class.obj = obj;
			if (!(this.InventoryController.ID != @class.obj.OwnerId))
			{
				if (@class.obj.Status == CommandStatus.Succeed)
				{
					ThrowWeapItemClass throwWeapItemClass = @class.obj.Item as ThrowWeapItemClass;
					if (throwWeapItemClass != null && this.InventoryController.Inventory.Equipment.GrenadeThrowingSlots.Any(new Func<Slot, bool>(@class.method_0)))
					{
						this.list_1.Remove(throwWeapItemClass);
						if (this.list_1.IsNullOrEmpty<ThrowWeapItemClass>())
						{
							this.ThrowWeapItemClass = null;
							base.RemoveItemView();
							this.Item = null;
							return;
						}
						if (throwWeapItemClass == this.ThrowWeapItemClass)
						{
							this.method_2();
						}
					}
					CompoundItem compoundItem = @class.obj.Item as CompoundItem;
					if (compoundItem != null)
					{
						GClass3391 gclass = @class.obj.From as GClass3391;
						if (gclass != null && gclass.Slot == this.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.TacticalVest))
						{
							foreach (ThrowWeapItemClass throwWeapItemClass2 in compoundItem.GetTopLevelItemsFromCollection().OfType<ThrowWeapItemClass>())
							{
								if (throwWeapItemClass2 == this.ThrowWeapItemClass)
								{
									this.ThrowWeapItemClass = null;
								}
								this.list_1.Remove(throwWeapItemClass2);
							}
							if (this.ThrowWeapItemClass == null)
							{
								this.method_2();
							}
						}
					}
					return;
				}
			}
		}

		// Token: 0x0600FE10 RID: 65040 RVA: 0x0060545C File Offset: 0x0060365C
		public void OnSetInHands(GEventArgs9 args)
		{
			ThrowWeapItemClass throwWeapItemClass = args.Item as ThrowWeapItemClass;
			if (throwWeapItemClass != null && this.InventoryController.ID == args.OwnerId && args.Status == CommandStatus.Succeed)
			{
				this.ThrowWeapItemClass = throwWeapItemClass;
				base.SwitchVisualSelection(true);
				base.RemoveItemView();
				this.SetItem(this.ThrowWeapItemClass, this.InventoryController, this.ItemUiContext);
				base.ShowInfoPanel(this.ThrowWeapItemClass);
				this.Item = this.ThrowWeapItemClass;
			}
		}

		// Token: 0x0600FE11 RID: 65041 RVA: 0x00223F1E File Offset: 0x0022211E
		public void OnRemoveFromHands(GEventArgs10 args)
		{
			if (args.Item is ThrowWeapItemClass && this.InventoryController.ID == args.OwnerId && args.Status == CommandStatus.Succeed)
			{
				base.SwitchVisualSelection(false);
			}
		}

		// Token: 0x0600FE12 RID: 65042 RVA: 0x00223F55 File Offset: 0x00222155
		public override void Hide()
		{
			CompositeDisposableClass compositeDisposableClass = this.compositeDisposableClass;
			if (compositeDisposableClass != null)
			{
				compositeDisposableClass.Dispose();
			}
			this.compositeDisposableClass = null;
			InventoryController inventoryController = this.InventoryController;
			if (inventoryController != null)
			{
				inventoryController.UnregisterView(this);
			}
			base.SwitchVisualSelection(false);
			base.Hide();
		}

		// Token: 0x0600FE14 RID: 65044 RVA: 0x00223FA1 File Offset: 0x002221A1
		[CompilerGenerated]
		public void method_3()
		{
			this.InventoryController.AddItemEvent -= this.OnItemAdded;
		}

		// Token: 0x0600FE15 RID: 65045 RVA: 0x00223FBA File Offset: 0x002221BA
		[CompilerGenerated]
		public void method_4()
		{
			this.InventoryController.RemoveItemEvent -= this.OnItemRemoved;
		}

		// Token: 0x0400C332 RID: 49970
		private List<ThrowWeapItemClass> list_1 = new List<ThrowWeapItemClass>();

		// Token: 0x0400C333 RID: 49971
		private CompositeDisposableClass compositeDisposableClass;

		// Token: 0x02003759 RID: 14169
		[CompilerGenerated]
		[Serializable]
		public class Class3328
		{
			// Token: 0x06015499 RID: 87193 RVA: 0x00711030 File Offset: 0x0070F230
			public int method_0(ThrowWeapItemClass x, ThrowWeapItemClass y)
			{
				return x.ThrowType.CompareTo(y.ThrowType);
			}

			// Token: 0x0401204E RID: 73806
			public static readonly FastAccessGrenadeItemView.Class3328 class3328_0 = new FastAccessGrenadeItemView.Class3328();

			// Token: 0x0401204F RID: 73807
			public static Comparison<ThrowWeapItemClass> comparison_0;
		}

		// Token: 0x0200375A RID: 14170
		[CompilerGenerated]
		public class Class3329
		{
			// Token: 0x0601549B RID: 87195 RVA: 0x0025F68F File Offset: 0x0025D88F
			public bool method_0(Slot slot)
			{
				return slot.ContainedItem == this.obj.From.Container.ParentItem;
			}

			// Token: 0x04012050 RID: 73808
			public GEventArgs3 obj;
		}

		// Token: 0x0200375B RID: 14171
		[CompilerGenerated]
		public class Class3330
		{
			// Token: 0x0601549D RID: 87197 RVA: 0x0025F6B6 File Offset: 0x0025D8B6
			public bool method_0(Slot slot)
			{
				return slot.ContainedItem == this.obj.To.Container.ParentItem;
			}

			// Token: 0x04012051 RID: 73809
			public GEventArgs2 obj;
		}
	}
}
