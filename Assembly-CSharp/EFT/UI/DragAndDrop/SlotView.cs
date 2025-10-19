using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002010 RID: 8208
	public class SlotView : UIElement, global::IContainer, IOnItemAdded, GInterface179, IOnItemRemoved, IOnSetInHands, GInterface191
	{
		// Token: 0x1400043B RID: 1083
		// (add) Token: 0x0600FE82 RID: 65154 RVA: 0x006076B8 File Offset: 0x006058B8
		// (remove) Token: 0x0600FE83 RID: 65155 RVA: 0x006076F0 File Offset: 0x006058F0
		public event Action<ItemContextClass> OnItemHover
		{
			[CompilerGenerated]
			add
			{
				Action<ItemContextClass> action = this.action_0;
				Action<ItemContextClass> action2;
				do
				{
					action2 = action;
					Action<ItemContextClass> value2 = (Action<ItemContextClass>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ItemContextClass>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ItemContextClass> action = this.action_0;
				Action<ItemContextClass> action2;
				do
				{
					action2 = action;
					Action<ItemContextClass> value2 = (Action<ItemContextClass>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ItemContextClass>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400043C RID: 1084
		// (add) Token: 0x0600FE84 RID: 65156 RVA: 0x00607728 File Offset: 0x00605928
		// (remove) Token: 0x0600FE85 RID: 65157 RVA: 0x00607760 File Offset: 0x00605960
		public event Action OnDragStarted
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400043D RID: 1085
		// (add) Token: 0x0600FE86 RID: 65158 RVA: 0x00607798 File Offset: 0x00605998
		// (remove) Token: 0x0600FE87 RID: 65159 RVA: 0x006077D0 File Offset: 0x006059D0
		public event Action OnDragCancelled
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002A47 RID: 10823
		// (get) Token: 0x0600FE88 RID: 65160 RVA: 0x002243E0 File Offset: 0x002225E0
		// (set) Token: 0x0600FE89 RID: 65161 RVA: 0x002243E8 File Offset: 0x002225E8
		public ItemContextAbstractClass ParentItemContext { get; set; }

		// Token: 0x17002A48 RID: 10824
		// (get) Token: 0x0600FE8A RID: 65162 RVA: 0x002243F1 File Offset: 0x002225F1
		// (set) Token: 0x0600FE8B RID: 65163 RVA: 0x002243F9 File Offset: 0x002225F9
		public Slot Slot { get; set; }

		// Token: 0x0600FE8C RID: 65164 RVA: 0x00607808 File Offset: 0x00605A08
		public void Start()
		{
			if (this._emptyBorder != null)
			{
				this.color_4 = this._emptyBorder.color;
			}
			if (this.FullBorder != null)
			{
				this.color_5 = this.FullBorder.color;
			}
			if (this._selectedBorder != null)
			{
				this.color_6 = this._selectedBorder.color;
			}
		}

		// Token: 0x0600FE8D RID: 65165 RVA: 0x00607874 File Offset: 0x00605A74
		public virtual void Show(Slot slot, ItemContextAbstractClass parentItemContext, TraderControllerClass itemController, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompanyClass insurance, bool canClickOnHeader = false)
		{
			this.bool_0 = true;
			base.ShowGameObject();
			this.Slot = slot;
			this.ParentItemContext = parentItemContext;
			this.Skills = skills;
			this.InsuranceCompany = insurance;
			this.ItemOwner = slot.ParentItem.Owner;
			this.ItemController = itemController;
			this.ItemUiContext = itemUiContext;
			this.HighlightedGlobally = false;
			if (this._headerText != null)
			{
				this._headerText.text = slot.ID.Localized(null).ToUpper();
			}
			base.name = slot.ID + " Slot";
			this.ParentItemContext.OnInventoryError += this.method_2;
			this.ParentItemContext.OnCheckAccept += this.method_1;
			this.action_3 = new Action(this.method_7);
			bool canBeSelected = canClickOnHeader && this.Slot.ID != EquipmentSlot.Pockets.ToStringNoBox<EquipmentSlot>();
			if (this._slotHeader != null)
			{
				this._slotHeader.Show(slot, canBeSelected);
				this._slotHeader.OnSelected += this.method_0;
				this.UI.AddDisposable(new Action(this.method_8));
			}
			if (this.Slot.ContainedItem != null)
			{
				this._slotPlace.gameObject.SetActive(!this.Slot.ContainedItem.NotShownInSlot);
				if (!this.Slot.ContainedItem.NotShownInSlot)
				{
					this.method_4(this.Slot.ContainedItem, null);
				}
			}
			else
			{
				this.SetSlotGraphics(false, false);
			}
			if (this.ItemOwner == null)
			{
				return;
			}
			this.ItemOwner.RegisterView(this);
			if (this.ItemController != this.ItemOwner)
			{
				TraderControllerClass itemController2 = this.ItemController;
				if (itemController2 != null)
				{
					itemController2.RegisterView(this);
				}
			}
			foreach (GEventArgs1 geventArgs in this.ItemOwner.SelectEvents(null))
			{
				GEventArgs2 geventArgs2 = geventArgs as GEventArgs2;
				if (geventArgs2 == null)
				{
					GEventArgs3 geventArgs3 = geventArgs as GEventArgs3;
					if (geventArgs3 == null)
					{
						GEventArgs13 geventArgs4 = geventArgs as GEventArgs13;
						if (geventArgs4 == null)
						{
							GEventArgs6 geventArgs5 = geventArgs as GEventArgs6;
							if (geventArgs5 == null)
							{
								GEventArgs7 geventArgs6 = geventArgs as GEventArgs7;
								if (geventArgs6 == null)
								{
									GEventArgs8 geventArgs7 = geventArgs as GEventArgs8;
									if (geventArgs7 != null && this.itemView_0 != null && geventArgs7.FromItem == this.itemView_0.Item)
									{
										this.itemView_0.SetUnloadMagazineStatus(geventArgs7);
									}
								}
								else if (!(this.itemView_0 == null))
								{
									GEventArgs7 geventArgs8 = geventArgs6;
									if (geventArgs8.TargetItem == this.itemView_0.Item)
									{
										this.itemView_0.SetLoadMagazineStatus(geventArgs8);
									}
									else
									{
										GEventArgs7 geventArgs9 = geventArgs6;
										if (geventArgs9.Item == this.itemView_0.Item)
										{
											this.itemView_0.SetLoadAmmoStatus(geventArgs9);
										}
									}
								}
							}
							else if (this.itemView_0 != null && geventArgs5.Item == this.itemView_0.Item)
							{
								this.itemView_0.SetBeingExaminedState(geventArgs5);
							}
						}
						else if (this.itemView_0 != null && geventArgs4.Item == this.itemView_0.Item)
						{
							this.itemView_0.IsBeingDrained.Value = true;
						}
					}
					else if (geventArgs3.From.Container == this.Slot)
					{
						GEventArgs3 geventArgs10 = geventArgs3;
						if (this.itemView_0 == null)
						{
							this.method_4(geventArgs10.Item, null);
						}
						this.itemView_0.IsBeingRemoved.Value = true;
					}
				}
				else if (geventArgs2.To.Container == this.Slot)
				{
					GEventArgs2 geventArgs11 = geventArgs2;
					if (this.itemView_0 == null)
					{
						this.method_4(geventArgs11.Item, geventArgs11.To.GetOwnerOrNull());
					}
					this.itemView_0.IsBeingAdded.Value = true;
				}
			}
		}

		// Token: 0x0600FE8E RID: 65166 RVA: 0x00607CA8 File Offset: 0x00605EA8
		public void method_0(bool selected)
		{
			GClass3829 gclass = this.gclass3829_0;
			if (gclass != null)
			{
				gclass.Close();
			}
			if (!selected)
			{
				return;
			}
			Vector2 v = this._slotPlace.RectTransform().GetGlobalBounds().max.Ceil();
			this.gclass3829_0 = this.ItemUiContext.ShowEquipItemWindow(this.Slot, v);
			if (this.gclass3829_0 != null)
			{
				this.gclass3829_0.OnClose += this.method_9;
				return;
			}
			this.method_9();
		}

		// Token: 0x0600FE8F RID: 65167 RVA: 0x00224402 File Offset: 0x00222602
		public virtual ItemView CreateItemViewKernel(Item item, IItemOwner itemOwner)
		{
			return this.ItemUiContext.CreateSlotItemView(item, this.ParentItemContext, this.ItemController, itemOwner, this.Skills);
		}

		// Token: 0x0600FE90 RID: 65168 RVA: 0x00224423 File Offset: 0x00222623
		public void SetSlotBackImage([CanBeNull] Sprite sprite)
		{
			this.CachedSprite = sprite;
			this.SlotBackImage.sprite = sprite;
			this.SlotBackImage.SetNativeSize();
		}

		// Token: 0x0600FE91 RID: 65169 RVA: 0x00607D2C File Offset: 0x00605F2C
		public void OnItemAdded(GEventArgs2 eventArgs)
		{
			GClass3391 gclass = eventArgs.To as GClass3391;
			if (gclass != null && gclass.Slot == this.Slot)
			{
				this.OnAddToSlot(eventArgs.Item, eventArgs);
			}
		}

		// Token: 0x0600FE92 RID: 65170 RVA: 0x00607D64 File Offset: 0x00605F64
		public void OnItemRemoved(GEventArgs3 eventArgs)
		{
			GClass3391 gclass = eventArgs.From as GClass3391;
			if (gclass != null && gclass.Slot == this.Slot)
			{
				this.OnRemoveFromSlot(eventArgs.Item, eventArgs);
			}
		}

		// Token: 0x0600FE93 RID: 65171 RVA: 0x00607D9C File Offset: 0x00605F9C
		public virtual void SetupItemView(Item item)
		{
			if (base.gameObject.activeInHierarchy)
			{
				base.StartCoroutine(this.method_3());
			}
			this.ScaleItem(this._slotPlace.rect.size);
			bool fullSlot = true;
			InventoryController inventoryController = this.ItemController as InventoryController;
			this.SetSlotGraphics(fullSlot, inventoryController != null && inventoryController.ItemInHands == item);
		}

		// Token: 0x0600FE94 RID: 65172 RVA: 0x00224443 File Offset: 0x00222643
		public void method_1(ItemContextClass dragItemContext)
		{
			if (this.Slot == null)
			{
				return;
			}
			if (dragItemContext == null)
			{
				if (this.HighlightedGlobally)
				{
					this.HighlightedGlobally = false;
					this.method_6();
					return;
				}
			}
			else if (this.Slot.ContainedItem == null)
			{
				this.HighlightItemViewPosition(dragItemContext, null, true);
			}
		}

		// Token: 0x0600FE95 RID: 65173 RVA: 0x00607E00 File Offset: 0x00606000
		public void method_2(InventoryError error)
		{
			Slot.GClass1573 gclass = error as Slot.GClass1573;
			List<Slot> list;
			if (gclass == null)
			{
				Slot.GClass1572 gclass2 = error as Slot.GClass1572;
				list = ((gclass2 != null) ? gclass2.Slot.BlockerSlots : null);
			}
			else
			{
				(list = new List<Slot>()).Add(gclass.ConflictingSlot);
			}
			List<Slot> list2 = list;
			if (this.itemView_0 == null)
			{
				return;
			}
			bool flag = list2 != null && list2.Contains(this.Slot);
			if (this.itemView_0.IsConflicting == flag)
			{
				return;
			}
			this.itemView_0.IsConflicting = flag;
			this.itemView_0.UpdateInfo();
		}

		// Token: 0x0600FE96 RID: 65174 RVA: 0x0022447D File Offset: 0x0022267D
		public IEnumerator method_3()
		{
			SlotView.Class3345 @class = new SlotView.Class3345(0);
			@class.slotView_0 = this;
			return @class;
		}

		// Token: 0x0600FE97 RID: 65175 RVA: 0x00607E8C File Offset: 0x0060608C
		public void method_4(Item item, IItemOwner itemOwner = null)
		{
			if (this.itemView_0 != null)
			{
				Debug.LogWarning("Something might've gone wrong. ItemView already exists in this SlotView and will be recreated.");
				this.itemView_0.Kill();
			}
			this.itemView_0 = this.CreateItemViewKernel(item, itemOwner);
			this.itemView_0.Container = this;
			this.itemView_0.transform.SetParent(this._slotPlace);
			if (this.SearchIcon != null)
			{
				this.SearchIcon.transform.SetAsLastSibling();
			}
			this.itemView_0.UpdateRemoveError(true);
			RectTransform rectTransform = (RectTransform)this.itemView_0.transform;
			rectTransform.localPosition = Vector3.zero;
			rectTransform.localScale = Vector3.one;
			rectTransform.anchorMin = new Vector2(0f, 0f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.pivot = Vector2.zero;
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.sizeDelta = Vector2.zero;
			this.SetupItemView(item);
		}

		// Token: 0x0600FE98 RID: 65176 RVA: 0x00607F98 File Offset: 0x00606198
		public virtual void OnAddToSlot(Item item, GEventArgs2 args)
		{
			switch (args.Status)
			{
			case CommandStatus.Begin:
				this.method_4(item, args.To.GetOwnerOrNull());
				this.itemView_0.IsBeingAdded.Value = true;
				return;
			case CommandStatus.Succeed:
				this.itemView_0.IsBeingAdded.Value = false;
				return;
			case CommandStatus.Failed:
				this.method_5();
				return;
			default:
				return;
			}
		}

		// Token: 0x0600FE99 RID: 65177 RVA: 0x0022448C File Offset: 0x0022268C
		public void method_5()
		{
			if (this.itemView_0 != null)
			{
				this.itemView_0.Kill();
				this.itemView_0 = null;
			}
			this.SetSlotGraphics(false, false);
		}

		// Token: 0x0600FE9A RID: 65178 RVA: 0x00607FFC File Offset: 0x006061FC
		public virtual void OnRemoveFromSlot(Item item, GEventArgs3 args)
		{
			switch (args.Status)
			{
			case CommandStatus.Begin:
				if (this.itemView_0 != null)
				{
					this.itemView_0.IsBeingRemoved.Value = true;
					return;
				}
				break;
			case CommandStatus.Succeed:
				this.method_5();
				return;
			case CommandStatus.Failed:
				this.itemView_0.IsBeingRemoved.Value = false;
				this.DragCancelled();
				break;
			default:
				return;
			}
		}

		// Token: 0x0600FE9B RID: 65179 RVA: 0x002244B6 File Offset: 0x002226B6
		public void OnSetInHands(GEventArgs9 eventArgs)
		{
			if (eventArgs.Item != this.Slot.ContainedItem)
			{
				return;
			}
			if (eventArgs.Status == CommandStatus.Succeed)
			{
				this.SetSlotGraphics(true, true);
			}
		}

		// Token: 0x0600FE9C RID: 65180 RVA: 0x002244DD File Offset: 0x002226DD
		public void OnRemoveFromHands(GEventArgs10 eventArgs)
		{
			if (eventArgs.Item != this.Slot.ContainedItem)
			{
				return;
			}
			if (eventArgs.Status == CommandStatus.Succeed)
			{
				this.SetSlotGraphics(true, false);
			}
		}

		// Token: 0x0600FE9D RID: 65181 RVA: 0x00224504 File Offset: 0x00222704
		public void ScaleItem(Vector2 size)
		{
			if (this.itemView_0 != null)
			{
				this.itemView_0.IconScale = new Vector2?(size);
			}
		}

		// Token: 0x0600FE9E RID: 65182 RVA: 0x00608064 File Offset: 0x00606264
		public void SetSlotGraphics(bool fullSlot, bool selected)
		{
			if (this._emptyBorder != null && this.FullBorder != null)
			{
				this._emptyBorder.gameObject.SetActive(!fullSlot);
				this.FullBorder.gameObject.SetActive(fullSlot && !selected);
				if (this._selectedBorder != null)
				{
					this._selectedBorder.gameObject.SetActive(fullSlot && selected);
				}
				if (this._selectedCorner != null)
				{
					this._selectedCorner.gameObject.SetActive(fullSlot && selected);
				}
			}
			if (this._slotBackground != null)
			{
				this._slotBackground.gameObject.SetActive(!fullSlot);
			}
			if (this.SlotBackImage != null)
			{
				this.SlotBackImage.gameObject.SetActive(!fullSlot);
			}
		}

		// Token: 0x0600FE9F RID: 65183 RVA: 0x00608144 File Offset: 0x00606344
		public bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation)
		{
			bool flag;
			if (targetItemContext == null)
			{
				ItemContextAbstractClass parentItemContext = this.ParentItemContext;
				flag = (parentItemContext == null || parentItemContext.ModificationAvailable);
			}
			else
			{
				flag = targetItemContext.ModificationAvailable;
			}
			if (!flag)
			{
				operation = new StashGridClass.GClass1547(this.Slot);
				return false;
			}
			return itemContext.CanAccept(this.Slot, this.ItemController, out operation, true);
		}

		// Token: 0x0600FEA0 RID: 65184 RVA: 0x0060819C File Offset: 0x0060639C
		public void HighlightItemViewPosition(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, bool preview)
		{
			if (this.Slot == null)
			{
				return;
			}
			if (preview && this.itemView_0 != null && !this.itemView_0.ItemContext.IsPreviewHighlightAvailable)
			{
				return;
			}
			GStruct153 gstruct;
			bool flag = this.CanAccept(itemContext, targetItemContext, out gstruct) || (preview && gstruct.Error is GClass1561);
			if (preview && !flag)
			{
				return;
			}
			InventoryError inventoryError = gstruct.Error as InventoryError;
			Color color = flag ? SlotView.color_1 : SlotView.smethod_0(gstruct);
			if (!preview)
			{
				Action<ItemContextClass> action = this.action_0;
				if (action != null)
				{
					action(itemContext);
				}
				if (inventoryError != null)
				{
					this.ParentItemContext.InventoryError = inventoryError;
				}
				if (!(inventoryError is GClass1553) && !(inventoryError is GClass1557) && !(inventoryError is InteractionsHandlerClass.GClass1592) && !(inventoryError is GClass1550))
				{
					InteractionsHandlerClass.GClass1591 gclass = inventoryError as InteractionsHandlerClass.GClass1591;
					if (gclass == null)
					{
						if (inventoryError != null)
						{
							InventoryError error = inventoryError;
							this.ItemUiContext.Tooltip.ShowInventoryError(error);
						}
					}
					else
					{
						GInterface415 ginterface = this.ItemController as GInterface415;
						if (ginterface != null && !ginterface.HasKnownMalfunction(gclass.Weapon))
						{
							ginterface.ExamineMalfunction(gclass.Weapon, false);
						}
						this.ItemUiContext.Tooltip.ShowInventoryError(gclass);
					}
				}
				else if (this.ItemUiContext.Tooltip.isActiveAndEnabled)
				{
					this.ItemUiContext.Tooltip.Close();
				}
			}
			if (gstruct.Succeeded)
			{
				GInterface427 ginterface2 = gstruct.Value as GInterface427;
				if (ginterface2 != null && ginterface2.ItemsDestroyRequired)
				{
					this.ItemUiContext.Tooltip.ShowWarning(new GClass1583(itemContext.Item, ginterface2.ItemsToDestroy));
				}
			}
			if (this._emptyBorder != null)
			{
				this._emptyBorder.color = color;
			}
			if (this.FullBorder != null)
			{
				this.FullBorder.color = color;
			}
			if (this._selectedBorder != null)
			{
				this._selectedBorder.color = color;
			}
			if (preview)
			{
				this.HighlightedGlobally = true;
				return;
			}
			AmmoItemClass ammoItemClass = itemContext.Item as AmmoItemClass;
			if (ammoItemClass == null)
			{
				return;
			}
			if (this.Slot.CanAccept(ammoItemClass))
			{
				if (!this.Slot.ID.StartsWith("patron_in_weapon"))
				{
					return;
				}
				Weapon weapon = this.Slot.ParentItem as Weapon;
				if (weapon == null)
				{
					return;
				}
				if (!this.ItemController.CheckedChamber(weapon))
				{
					this.ItemController.CheckChamber(weapon, true);
					return;
				}
			}
			else
			{
				if (!this.Slot.ID.Contains("Weapon"))
				{
					return;
				}
				Weapon weapon2 = this.Slot.ContainedItem as Weapon;
				if (weapon2 == null)
				{
					return;
				}
				if (!weapon2.HasChambers || !weapon2.Chambers[0].CanAccept(ammoItemClass))
				{
					return;
				}
				if (!this.ItemController.CheckedChamber(weapon2))
				{
					this.ItemController.CheckChamber(weapon2, true);
				}
			}
		}

		// Token: 0x0600FEA1 RID: 65185 RVA: 0x0060846C File Offset: 0x0060666C
		public static Color smethod_0(GStruct153 possibleAction)
		{
			if (possibleAction.Failed)
			{
				return SlotView.color_0;
			}
			if (possibleAction.Value is GClass3411 || possibleAction.Value is GClass3427)
			{
				return SlotView.color_1;
			}
			if (possibleAction.Value is GClass3417 || possibleAction.Value is GClass3424 || possibleAction.Value is GClass3425)
			{
				return SlotView.color_3;
			}
			if (possibleAction.Value is GClass3426)
			{
				return SlotView.color_2;
			}
			return SlotView.color_0;
		}

		// Token: 0x0600FEA2 RID: 65186 RVA: 0x006084F0 File Offset: 0x006066F0
		public void method_6()
		{
			if (this.ItemUiContext != null && this.ItemUiContext.Tooltip.isActiveAndEnabled)
			{
				this.ItemUiContext.Tooltip.Close();
			}
			if (this.HighlightedGlobally)
			{
				return;
			}
			if (this.ParentItemContext != null)
			{
				this.ParentItemContext.InventoryError = null;
			}
			if (this._emptyBorder != null)
			{
				this._emptyBorder.color = this.color_4;
			}
			if (this.FullBorder != null)
			{
				this.FullBorder.color = this.color_5;
			}
			if (this._selectedBorder != null)
			{
				this._selectedBorder.color = this.color_6;
			}
		}

		// Token: 0x0600FEA3 RID: 65187 RVA: 0x00224525 File Offset: 0x00222725
		public void DisableHighlight()
		{
			Action<ItemContextClass> action = this.action_0;
			if (action != null)
			{
				action(null);
			}
			this.method_6();
		}

		// Token: 0x0600FEA4 RID: 65188 RVA: 0x0022453F File Offset: 0x0022273F
		public virtual void DragStarted()
		{
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600FEA5 RID: 65189 RVA: 0x00224551 File Offset: 0x00222751
		public virtual void DragCancelled()
		{
			Action action = this.action_2;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600FEA6 RID: 65190 RVA: 0x006085A8 File Offset: 0x006067A8
		public virtual Task AcceptItem(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext)
		{
			SlotView.Struct1223 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.slotView_0 = this;
			@struct.itemContext = itemContext;
			@struct.targetItemContext = targetItemContext;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SlotView.Struct1223>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FEA7 RID: 65191 RVA: 0x006085FC File Offset: 0x006067FC
		public bool CanDrag(ItemContextAbstractClass itemContext)
		{
			return itemContext.DragAvailable && this.ItemOwner != null && !this.ItemOwner.Locked && itemContext.Item.CheckAction(null).Succeeded;
		}

		// Token: 0x0600FEA8 RID: 65192 RVA: 0x0060863C File Offset: 0x0060683C
		public override void Close()
		{
			if (!this.bool_0)
			{
				return;
			}
			base.Close();
			this.method_6();
			this.method_5();
			IItemOwner itemOwner = this.ItemOwner;
			if (itemOwner != null)
			{
				itemOwner.UnregisterView(this);
			}
			if (this.ItemController != this.ItemOwner)
			{
				TraderControllerClass itemController = this.ItemController;
				if (itemController != null)
				{
					itemController.UnregisterView(this);
				}
			}
			Action action = this.action_3;
			if (action != null)
			{
				action();
			}
			if (this.ItemUiContext.Tooltip.isActiveAndEnabled)
			{
				this.ItemUiContext.Tooltip.Close();
			}
			base.gameObject.SetActive(false);
			this.bool_0 = false;
			this.ItemController = null;
			this.action_3 = null;
			this.ParentItemContext = null;
			this.InsuranceCompany = null;
			this.ItemUiContext = null;
			this.ItemOwner = null;
			this.Skills = null;
			this.Slot = null;
		}

		// Token: 0x0600FEA9 RID: 65193 RVA: 0x00224563 File Offset: 0x00222763
		public static void smethod_1(IResult result)
		{
			if (result.Failed && result.ErrorCode == 1)
			{
				NotificationManagerClass.DisplayWarningNotification("Inventory/PlayerIsBusy".Localized(null), ENotificationDurationType.Default);
			}
		}

		// Token: 0x0600FEAC RID: 65196 RVA: 0x002245C3 File Offset: 0x002227C3
		[CompilerGenerated]
		public void method_7()
		{
			this.ParentItemContext.OnCheckAccept -= this.method_1;
			this.ParentItemContext.OnInventoryError -= this.method_2;
		}

		// Token: 0x0600FEAD RID: 65197 RVA: 0x002245F3 File Offset: 0x002227F3
		[CompilerGenerated]
		public void method_8()
		{
			this._slotHeader.OnSelected -= this.method_0;
		}

		// Token: 0x0600FEAE RID: 65198 RVA: 0x0022460C File Offset: 0x0022280C
		[CompilerGenerated]
		public void method_9()
		{
			if (this._slotHeader != null)
			{
				this._slotHeader.SetSelected(false, false);
			}
		}

		// Token: 0x0600FEAF RID: 65199 RVA: 0x00224629 File Offset: 0x00222829
		[CompilerGenerated]
		public void method_10()
		{
			this.ItemUiContext.SplitDialog.Hide();
		}

		// Token: 0x0600FEB0 RID: 65200 RVA: 0x0022463B File Offset: 0x0022283B
		[CompilerGenerated]
		public void method_11()
		{
			this.ItemUiContext.SplitDialog.Hide();
		}

		// Token: 0x0400C376 RID: 50038
		private static readonly WaitForEndOfFrame waitForEndOfFrame_0 = new WaitForEndOfFrame();

		// Token: 0x0400C377 RID: 50039
		[SerializeField]
		protected Image FullBorder;

		// Token: 0x0400C378 RID: 50040
		[SerializeField]
		protected GameObject SearchIcon;

		// Token: 0x0400C379 RID: 50041
		[SerializeField]
		protected Image SlotBackImage;

		// Token: 0x0400C37A RID: 50042
		[SerializeField]
		protected Image ActiveCamoraImage;

		// Token: 0x0400C37B RID: 50043
		[SerializeField]
		private RectTransform _slotPlace;

		// Token: 0x0400C37C RID: 50044
		[SerializeField]
		private Image _slotBackground;

		// Token: 0x0400C37D RID: 50045
		[SerializeField]
		private Image _emptyBorder;

		// Token: 0x0400C37E RID: 50046
		[SerializeField]
		private Image _selectedBorder;

		// Token: 0x0400C37F RID: 50047
		[SerializeField]
		private Image _selectedCorner;

		// Token: 0x0400C380 RID: 50048
		[SerializeField]
		private TextMeshProUGUI _headerText;

		// Token: 0x0400C381 RID: 50049
		[SerializeField]
		private SlotViewHeader _slotHeader;

		// Token: 0x0400C382 RID: 50050
		[CompilerGenerated]
		private Action<ItemContextClass> action_0;

		// Token: 0x0400C383 RID: 50051
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x0400C384 RID: 50052
		[CompilerGenerated]
		private Action action_2;

		// Token: 0x0400C385 RID: 50053
		private static readonly Color color_0 = Color.red;

		// Token: 0x0400C386 RID: 50054
		private static readonly Color color_1 = Color.green;

		// Token: 0x0400C387 RID: 50055
		private static readonly Color color_2 = Color.blue;

		// Token: 0x0400C388 RID: 50056
		private static readonly Color color_3 = Color.yellow;

		// Token: 0x0400C389 RID: 50057
		internal ItemView itemView_0;

		// Token: 0x0400C38A RID: 50058
		[CompilerGenerated]
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400C38B RID: 50059
		protected IItemOwner ItemOwner;

		// Token: 0x0400C38C RID: 50060
		protected TraderControllerClass ItemController;

		// Token: 0x0400C38D RID: 50061
		protected SkillManager Skills;

		// Token: 0x0400C38E RID: 50062
		protected InsuranceCompanyClass InsuranceCompany;

		// Token: 0x0400C38F RID: 50063
		protected Sprite CachedSprite;

		// Token: 0x0400C390 RID: 50064
		protected ItemUiContext ItemUiContext;

		// Token: 0x0400C391 RID: 50065
		protected bool HighlightedGlobally;

		// Token: 0x0400C392 RID: 50066
		private Color color_4;

		// Token: 0x0400C393 RID: 50067
		private Color color_5;

		// Token: 0x0400C394 RID: 50068
		private Color color_6;

		// Token: 0x0400C395 RID: 50069
		private bool bool_0;

		// Token: 0x0400C396 RID: 50070
		private Action action_3;

		// Token: 0x0400C397 RID: 50071
		private GClass3829 gclass3829_0;

		// Token: 0x0400C398 RID: 50072
		[CompilerGenerated]
		private Slot slot_0;

		// Token: 0x0200376D RID: 14189
		[CompilerGenerated]
		public class Class3344
		{
			// Token: 0x060154D0 RID: 87248 RVA: 0x0025F9FE File Offset: 0x0025DBFE
			public void method_0(int count)
			{
				this.slotView_0.ItemUiContext.SplitDialog.Hide();
				this.<splitResult>5__2.ExecuteWithNewCount(this.slotView_0.ItemController, count);
			}

			// Token: 0x060154D1 RID: 87249 RVA: 0x0025FA2C File Offset: 0x0025DC2C
			public void method_1(int count)
			{
				this.slotView_0.ItemUiContext.SplitDialog.Hide();
				this.slotView_0.ItemController.TryRunNetworkTransaction(this.<transferResult>5__3.ExecuteWithNewCount(count, true), null);
			}

			// Token: 0x04012093 RID: 73875
			public GClass3424 <splitResult>5__2;

			// Token: 0x04012094 RID: 73876
			public GClass3425 <transferResult>5__3;

			// Token: 0x04012095 RID: 73877
			public SlotView slotView_0;
		}
	}
}
