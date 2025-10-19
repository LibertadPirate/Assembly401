using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Settings;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E44 RID: 7748
	public class InventoryScreenQuickAccessPanel : UIInputNode
	{
		// Token: 0x170028A2 RID: 10402
		// (get) Token: 0x0600EDEA RID: 60906 RVA: 0x00217824 File Offset: 0x00215A24
		// (set) Token: 0x0600EDEB RID: 60907 RVA: 0x0021782C File Offset: 0x00215A2C
		public bool IsDisabled { get; set; }

		// Token: 0x0600EDEC RID: 60908 RVA: 0x005C88A8 File Offset: 0x005C6AA8
		public void method_0()
		{
			this._grenadeSlot.TryShowSelectorCommand = new Func<EBoundItem, Item, bool>(this.method_2);
			foreach (KeyValuePair<EBoundItem, BoundSlotView> keyValuePair in this._boundSlots)
			{
				EBoundItem eboundItem;
				BoundSlotView boundSlotView;
				keyValuePair.Deconstruct(out eboundItem, out boundSlotView);
				EBoundItem boundIndex = eboundItem;
				BoundSlotView boundSlotView2 = boundSlotView;
				boundSlotView2.SetBoundIndex(boundIndex);
				boundSlotView2.TryShowSelectorCommand = new Func<EBoundItem, Item, bool>(this.method_2);
			}
			foreach (KeyValuePair<EBoundItem, BoundItemView> keyValuePair2 in this._boundItems)
			{
				EBoundItem eboundItem;
				BoundItemView boundItemView;
				keyValuePair2.Deconstruct(out eboundItem, out boundItemView);
				EBoundItem boundIndex2 = eboundItem;
				BoundItemView boundItemView2 = boundItemView;
				boundItemView2.SetBoundIndex(boundIndex2);
				boundItemView2.TryShowSelectorCommand = new Func<EBoundItem, Item, bool>(this.method_2);
			}
		}

		// Token: 0x0600EDED RID: 60909 RVA: 0x00217835 File Offset: 0x00215A35
		public void Show(InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			this.Show(inventoryController, itemUiContext, null, null);
		}

		// Token: 0x0600EDEE RID: 60910 RVA: 0x005C899C File Offset: 0x005C6B9C
		public void Show(InventoryController inventoryController, ItemUiContext itemUiContext, GamePlayerOwner owner, InsuranceCompanyClass insurance)
		{
			this.gamePlayerOwner_0 = owner;
			this.insuranceCompanyClass = insurance;
			this.method_0();
			this.ShowGameObject(false);
			Dictionary<EBoundItem, Slot> boundCells = inventoryController.Inventory.FastAccess.BoundCells;
			if (this.battleUIComponentAnimation_0 == null)
			{
				this.battleUIComponentAnimation_0 = base.gameObject.GetComponent<BattleUIComponentAnimation>();
			}
			foreach (KeyValuePair<EBoundItem, BoundSlotView> keyValuePair in this._boundSlots)
			{
				keyValuePair.Value.Show(boundCells[keyValuePair.Key], inventoryController, itemUiContext);
			}
			foreach (KeyValuePair<EBoundItem, BoundItemView> keyValuePair2 in this._boundItems)
			{
				keyValuePair2.Value.Show(inventoryController, itemUiContext);
			}
			this._grenadeSlot.Show(inventoryController, itemUiContext);
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Close();
			}
		}

		// Token: 0x0600EDEF RID: 60911 RVA: 0x005C8AC4 File Offset: 0x005C6CC4
		public void RefreshSelection(Item itemInHands)
		{
			foreach (KeyValuePair<EBoundItem, BoundSlotView> keyValuePair in this._boundSlots)
			{
				keyValuePair.Value.RefreshSelection(itemInHands);
			}
			foreach (KeyValuePair<EBoundItem, BoundItemView> keyValuePair2 in this._boundItems)
			{
				keyValuePair2.Value.RefreshSelection(itemInHands);
			}
		}

		// Token: 0x0600EDF0 RID: 60912 RVA: 0x005C8B68 File Offset: 0x005C6D68
		public void RefreshBoundSlotSelectView(Item itemInHads)
		{
			foreach (KeyValuePair<EBoundItem, BoundSlotView> keyValuePair in this._boundSlots)
			{
				keyValuePair.Value.RefreshSelectView(itemInHads);
			}
		}

		// Token: 0x0600EDF1 RID: 60913 RVA: 0x00217841 File Offset: 0x00215A41
		public void AnimatedShow(bool autohide)
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Show(autohide, 0f).HandleExceptions();
			}
		}

		// Token: 0x0600EDF2 RID: 60914 RVA: 0x00217867 File Offset: 0x00215A67
		public void AnimatedHide(float delaySeconds = 0f)
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Hide(delaySeconds).HandleExceptions();
			}
		}

		// Token: 0x0600EDF3 RID: 60915 RVA: 0x005C8BC4 File Offset: 0x005C6DC4
		public void Hide()
		{
			if (!(this == null) && this._boundSlots != null && this._boundItems != null)
			{
				this._grenadeSlot.Hide();
				foreach (KeyValuePair<EBoundItem, BoundSlotView> keyValuePair in this._boundSlots)
				{
					keyValuePair.Value.Hide();
				}
				foreach (KeyValuePair<EBoundItem, BoundItemView> keyValuePair2 in this._boundItems)
				{
					keyValuePair2.Value.Hide();
				}
				if (this.healingSelector != null)
				{
					this.healingSelector.Close();
				}
				if (this.ammoSelector != null)
				{
					this.ammoSelector.Close();
				}
				if (this.grenadeSelector != null)
				{
					this.grenadeSelector.Close();
				}
				if (this.battleUIComponentAnimation_0 != null)
				{
					this.battleUIComponentAnimation_0.StopAnimation();
				}
				return;
			}
		}

		// Token: 0x0600EDF4 RID: 60916 RVA: 0x005C8CF8 File Offset: 0x005C6EF8
		public bool method_1(Item item, out EBoundItem result)
		{
			foreach (KeyValuePair<EBoundItem, BoundSlotView> keyValuePair in this._boundSlots)
			{
				EBoundItem eboundItem;
				BoundSlotView boundSlotView;
				keyValuePair.Deconstruct(out eboundItem, out boundSlotView);
				EBoundItem eboundItem2 = eboundItem;
				BoundSlotView boundSlotView2 = boundSlotView;
				result = eboundItem2;
				Slot slot = boundSlotView2.GetSlot();
				if (slot != null && slot.ContainedItem == item)
				{
					return true;
				}
			}
			result = EBoundItem.Item1;
			return false;
		}

		// Token: 0x0600EDF5 RID: 60917 RVA: 0x005C8D7C File Offset: 0x005C6F7C
		public void SetItemSelected(EBoundItem slot, bool isSelected)
		{
			BoundItemView boundItemView;
			if (!this._boundItems.TryGetValue(slot, out boundItemView))
			{
				Debug.LogError(string.Format("Cant find item {0} in items collection", slot));
				return;
			}
			boundItemView.SwitchVisualSelection(isSelected);
		}

		// Token: 0x0600EDF6 RID: 60918 RVA: 0x005C8DB8 File Offset: 0x005C6FB8
		public void ShowQuickdrawGlowForPistols(bool show, float duration)
		{
			foreach (BoundSlotView boundSlotView in this._boundSlots.Values)
			{
				Slot slot = boundSlotView.GetSlot();
				if (slot != null)
				{
					Weapon weapon = slot.ContainedItem as Weapon;
					if (weapon != null && weapon.WeapClass.Equals("pistol"))
					{
						boundSlotView.ShowQuickdrawGlow(show, duration);
					}
				}
			}
		}

		// Token: 0x0600EDF7 RID: 60919 RVA: 0x005C8E40 File Offset: 0x005C7040
		public bool method_2(EBoundItem boundIndex, Item item)
		{
			if (this.gamePlayerOwner_0 == null || !this.gamePlayerOwner_0.CanUseMeds() || this.healingSelector.IsActive || this.grenadeSelector.IsShown)
			{
				return false;
			}
			ThrowWeapItemClass throwWeapItemClass = item as ThrowWeapItemClass;
			if (throwWeapItemClass != null)
			{
				this.method_3(boundIndex, this.gamePlayerOwner_0.Player.InventoryController, throwWeapItemClass).HandleExceptions();
				return true;
			}
			IHealthController healthController = this.gamePlayerOwner_0.Player.HealthController;
			List<EBodyPart> limbs;
			if (!HealingLimbSelector.TryGetLimbsToHealByItem(item, healthController, out limbs))
			{
				return false;
			}
			this.method_4(boundIndex, item, healthController, limbs).HandleExceptions();
			return true;
		}

		// Token: 0x0600EDF8 RID: 60920 RVA: 0x005C8EDC File Offset: 0x005C70DC
		public Task method_3(EBoundItem slot, InventoryController controller, ThrowWeapItemClass grenade)
		{
			InventoryScreenQuickAccessPanel.Struct1067 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.inventoryScreenQuickAccessPanel_0 = this;
			@struct.slot = slot;
			@struct.controller = controller;
			@struct.grenade = grenade;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<InventoryScreenQuickAccessPanel.Struct1067>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EDF9 RID: 60921 RVA: 0x005C8F38 File Offset: 0x005C7138
		public Task method_4(EBoundItem boundIndex, Item item, IHealthController healthController, List<EBodyPart> limbs)
		{
			InventoryScreenQuickAccessPanel.Struct1068 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.inventoryScreenQuickAccessPanel_0 = this;
			@struct.boundIndex = boundIndex;
			@struct.item = item;
			@struct.healthController = healthController;
			@struct.limbs = limbs;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<InventoryScreenQuickAccessPanel.Struct1068>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EDFA RID: 60922 RVA: 0x005C8F9C File Offset: 0x005C719C
		public void method_5(bool visible)
		{
			GameSetting<EVisibilityMode> quickSlotsVisibility = Singleton<SharedGameSettingsClass>.Instance.Game.Settings.QuickSlotsVisibility;
			bool flag;
			if (!visible)
			{
				if (quickSlotsVisibility != EVisibilityMode.Always)
				{
					flag = false;
					goto IL_2F;
				}
			}
			flag = !this.IsDisabled;
			IL_2F:
			visible = flag;
			if (visible)
			{
				this.AnimatedShow(false);
				return;
			}
			this.AnimatedHide(0f);
		}

		// Token: 0x0600EDFB RID: 60923 RVA: 0x005C8FF4 File Offset: 0x005C71F4
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			EBoundItem eboundItem;
			if (GClass3744.SlotBySelectCommandDictionary.TryGetValue(command, out eboundItem))
			{
				this.method_5(true);
				return InputNode.ETranslateResult.Block;
			}
			if (command.IsCommand(new ECommand[]
			{
				ECommand.NextMagazine,
				ECommand.PreviousMagazine
			}) && !this.healingSelector.IsActive && this.method_6())
			{
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600EDFC RID: 60924 RVA: 0x00217888 File Offset: 0x00215A88
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600EDFD RID: 60925 RVA: 0x0021788B File Offset: 0x00215A8B
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600EDFE RID: 60926 RVA: 0x005C904C File Offset: 0x005C724C
		public bool method_6()
		{
			if (this.ammoSelector.IsShown || !this.gamePlayerOwner_0.CanSwitchMagazine())
			{
				return false;
			}
			Weapon currentWeapon = this.gamePlayerOwner_0.GetCurrentWeapon();
			InventoryController inventoryController = this.gamePlayerOwner_0.Player.InventoryController;
			EBoundItem slot;
			IEnumerable<Item> ammo;
			if (this.method_1(currentWeapon, out slot) && AmmoSelector.TryFindAmmoForWeapon(inventoryController, currentWeapon, out ammo))
			{
				this.method_7(slot, inventoryController, ammo, currentWeapon).HandleExceptions();
				return true;
			}
			return false;
		}

		// Token: 0x0600EDFF RID: 60927 RVA: 0x005C90BC File Offset: 0x005C72BC
		public Task method_7(EBoundItem slot, InventoryController controller, IEnumerable<Item> ammo, Weapon weapon)
		{
			InventoryScreenQuickAccessPanel.Struct1066 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.inventoryScreenQuickAccessPanel_0 = this;
			@struct.slot = slot;
			@struct.controller = controller;
			@struct.ammo = ammo;
			@struct.weapon = weapon;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<InventoryScreenQuickAccessPanel.Struct1066>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400B512 RID: 46354
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400B513 RID: 46355
		[SerializeField]
		private FastAccessGrenadeItemView _grenadeSlot;

		// Token: 0x0400B514 RID: 46356
		[SerializeField]
		private InventoryScreenQuickAccessPanel.BoundSlotViewDictionary _boundSlots;

		// Token: 0x0400B515 RID: 46357
		[SerializeField]
		private InventoryScreenQuickAccessPanel.BoundItemViewDictionary _boundItems;

		// Token: 0x0400B516 RID: 46358
		[SerializeField]
		private HealingLimbSelector healingSelector;

		// Token: 0x0400B517 RID: 46359
		[SerializeField]
		private AmmoSelector ammoSelector;

		// Token: 0x0400B518 RID: 46360
		[SerializeField]
		private GrenadeSelector grenadeSelector;

		// Token: 0x0400B519 RID: 46361
		private BattleUIComponentAnimation battleUIComponentAnimation_0;

		// Token: 0x0400B51A RID: 46362
		private GamePlayerOwner gamePlayerOwner_0;

		// Token: 0x0400B51B RID: 46363
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x020034E3 RID: 13539
		[Serializable]
		public class BoundSlotViewDictionary : SerializableEnumDictionary<EBoundItem, BoundSlotView>
		{
		}

		// Token: 0x020034E4 RID: 13540
		[Serializable]
		public class BoundItemViewDictionary : SerializableEnumDictionary<EBoundItem, BoundItemView>
		{
		}

		// Token: 0x020034E5 RID: 13541
		[CompilerGenerated]
		[Serializable]
		public class Class2916
		{
			// Token: 0x06014D11 RID: 85265 RVA: 0x00259F65 File Offset: 0x00258165
			public void method_0(Result<IHandsThrowController> callback)
			{
			}

			// Token: 0x040117F9 RID: 71673
			public static readonly InventoryScreenQuickAccessPanel.Class2916 class2916_0 = new InventoryScreenQuickAccessPanel.Class2916();

			// Token: 0x040117FA RID: 71674
			public static Callback<IHandsThrowController> callback_0;
		}
	}
}
