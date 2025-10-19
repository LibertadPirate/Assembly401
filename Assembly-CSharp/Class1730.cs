using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InputSystem;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020012C0 RID: 4800
public class Class1730 : GInterface232
{
	// Token: 0x17001705 RID: 5893
	// (get) Token: 0x06009A9E RID: 39582 RVA: 0x001DEAD3 File Offset: 0x001DCCD3
	// (set) Token: 0x06009A9F RID: 39583 RVA: 0x001DEAF1 File Offset: 0x001DCCF1
	public bool Boolean_0
	{
		get
		{
			return Singleton<SharedGameSettingsClass>.Instance.Game.Settings.TacticalInputMode == GClass1085.ETacticalInputMode.Press;
		}
		set
		{
			SharedGameSettingsClass.GClass2390<GClass1085, GClass1076> game = Singleton<SharedGameSettingsClass>.Instance.Game;
			game.Settings.TacticalInputMode.SetValue(value ? GClass1085.ETacticalInputMode.Press : GClass1085.ETacticalInputMode.Hold);
			game.Save().HandleExceptions();
		}
	}

	// Token: 0x17001706 RID: 5894
	// (get) Token: 0x06009AA0 RID: 39584 RVA: 0x001DEB1F File Offset: 0x001DCD1F
	public bool Boolean_1
	{
		get
		{
			return this.IfirearmHandsController_0.FirearmsAnimator != null && this.IfirearmHandsController_0.FirearmsAnimator.IsIdling();
		}
	}

	// Token: 0x06009AA1 RID: 39585 RVA: 0x001DEB40 File Offset: 0x001DCD40
	public Class1730(Player player, IFirearmHandsController controller)
	{
		this.Player_0 = player;
		this.InventoryController_0 = player.InventoryController;
		this.IfirearmHandsController_0 = controller;
	}

	// Token: 0x06009AA2 RID: 39586 RVA: 0x004CC9F0 File Offset: 0x004CABF0
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		if (command <= ECommand.CheckChamber)
		{
			if (command <= ECommand.ForceAutoWeaponMode)
			{
				switch (command)
				{
				case ECommand.ToggleShooting:
					this.Bool_0 = !this.Bool_0;
					this.IfirearmHandsController_0.SetTriggerPressed(this.Bool_0);
					break;
				case ECommand.EndShooting:
					if (this.Bool_0)
					{
						this.Bool_0 = false;
						this.IfirearmHandsController_0.SetTriggerPressed(false);
					}
					break;
				case ECommand.ToggleAlternativeShooting:
					this.IfirearmHandsController_0.ToggleAim();
					break;
				case ECommand.ToggleSpeed:
					break;
				case ECommand.ChangeScope:
					this.IfirearmHandsController_0.ChangeAimingMode();
					break;
				case ECommand.ChangeScopeMagnification:
					this.IfirearmHandsController_0.SetScopeMode(this.method_1());
					break;
				case ECommand.CheckFireMode:
					this.IfirearmHandsController_0.CheckFireMode();
					break;
				default:
					switch (command)
					{
					case ECommand.ReloadWeapon:
						this.method_13();
						break;
					case ECommand.QuickReloadWeapon:
						if (this.Boolean_1)
						{
							this.method_6();
						}
						break;
					case ECommand.ChangeWeaponMode:
						if (this.IfirearmHandsController_0.Item.MalfState.State != Weapon.EMalfunctionState.None)
						{
							this.IfirearmHandsController_0.FirearmsAnimator.MisfireSlideUnknown(false);
							this.InventoryController_0.ExamineMalfunction(this.IfirearmHandsController_0.Item, false);
						}
						else
						{
							Weapon.EFireMode nextFireMode = this.IfirearmHandsController_0.Item.FireMode.GetNextFireMode();
							this.IfirearmHandsController_0.ChangeFireMode(nextFireMode);
						}
						break;
					case ECommand.ForceAutoWeaponMode:
					{
						FireModeComponent fireMode = this.IfirearmHandsController_0.Item.FireMode;
						if (fireMode.AvailableEFireModes.Length > 1)
						{
							Weapon.EFireMode forceAutoFireMode = fireMode.GetForceAutoFireMode();
							if (forceAutoFireMode != fireMode.FireMode)
							{
								if (this.IfirearmHandsController_0.Item.MalfState.State != Weapon.EMalfunctionState.None)
								{
									this.IfirearmHandsController_0.FirearmsAnimator.MisfireSlideUnknown(false);
									this.InventoryController_0.ExamineMalfunction(this.IfirearmHandsController_0.Item, false);
								}
								else
								{
									this.IfirearmHandsController_0.ChangeFireMode(forceAutoFireMode);
								}
							}
						}
						break;
					}
					}
					break;
				}
			}
			else
			{
				switch (command)
				{
				case ECommand.ExamineWeapon:
					this.IfirearmHandsController_0.ExamineWeapon();
					break;
				case ECommand.ToggleInventory:
				case ECommand.SelectKnife:
				case ECommand.Jump:
					break;
				case ECommand.ToggleTacticalDevice:
				{
					FirearmLightStateStruct[] array = this.method_0();
					if (!array.IsNullOrEmpty<FirearmLightStateStruct>())
					{
						if (!this.Boolean_0)
						{
							if (array.All(new Func<FirearmLightStateStruct, bool>(Class1730.Class1731.class1731_0.method_0)))
							{
								break;
							}
						}
						for (int i = 0; i < array.Length; i++)
						{
							array[i].IsActive = (!this.Boolean_0 || !array[i].IsActive);
						}
						bool flag = this.IfirearmHandsController_0.SetLightsState(array, false, this.Boolean_0);
						if (!this.Boolean_0 && flag)
						{
							this.Player_0.PlayTacticalSound();
						}
					}
					break;
				}
				case ECommand.SelectFirstPrimaryWeapon:
					this.method_4(ECommand.SelectFirstPrimaryWeapon);
					break;
				case ECommand.SelectSecondPrimaryWeapon:
					this.method_4(ECommand.SelectSecondPrimaryWeapon);
					break;
				case ECommand.SelectSecondaryWeapon:
				case ECommand.QuickSelectSecondaryWeapon:
					this.method_4(ECommand.SelectSecondaryWeapon);
					break;
				case ECommand.LeftStanceToggle:
					this.method_3();
					break;
				default:
					switch (command)
					{
					case ECommand.FoldStock:
					{
						FoldableComponent foldableComponent;
						if (InteractionsHandlerClass.CanFold(this.IfirearmHandsController_0.Item, out foldableComponent))
						{
							if (this.Player_0.MovementContext.IsInMountedState)
							{
								this.Player_0.MovementContext.ExitMountedState();
							}
							GStruct154<GClass3428> value = InteractionsHandlerClass.Fold(foldableComponent, !foldableComponent.Folded, true);
							this.InventoryController_0.TryRunNetworkTransaction(value, null);
						}
						break;
					}
					case ECommand.ChangePointOfView:
					case ECommand.Escape:
					case ECommand.Enter:
						break;
					case ECommand.CheckAmmo:
						this.IfirearmHandsController_0.CheckAmmo();
						break;
					case ECommand.EndAlternativeShooting:
						this.IfirearmHandsController_0.SetAim(false);
						break;
					case ECommand.NextTacticalDevice:
					{
						FirearmLightStateStruct[] array2 = this.method_0();
						for (int j = 0; j < array2.Length; j++)
						{
							FirearmLightStateStruct[] array3 = array2;
							int num = j;
							array3[num].LightMode = array3[num].LightMode + 1;
						}
						this.IfirearmHandsController_0.SetLightsState(array2, false, true);
						break;
					}
					default:
						if (command == ECommand.CheckChamber)
						{
							this.IfirearmHandsController_0.CheckChamber();
						}
						break;
					}
					break;
				}
			}
		}
		else if (command <= ECommand.OpticCalibrationSwitchDown)
		{
			if (command != ECommand.OpticCalibrationSwitchUp)
			{
				if (command == ECommand.OpticCalibrationSwitchDown)
				{
					if (this.IfirearmHandsController_0.IsInLauncherMode())
					{
						this.IfirearmHandsController_0.UnderbarrelSightingRangeDown();
					}
					else
					{
						this.IfirearmHandsController_0.OpticCalibrationSwitchDown(this.method_2(false));
					}
				}
			}
			else if (this.IfirearmHandsController_0.IsInLauncherMode())
			{
				this.IfirearmHandsController_0.UnderbarrelSightingRangeUp();
			}
			else
			{
				this.IfirearmHandsController_0.OpticCalibrationSwitchUp(this.method_2(true));
			}
		}
		else if (command != ECommand.ChamberUnload)
		{
			if (command != ECommand.UnloadMagazine)
			{
				switch (command)
				{
				case ECommand.ToggleBipods:
					this.IfirearmHandsController_0.ToggleBipod();
					break;
				case ECommand.ReleaseTactical:
					if (!this.Boolean_0)
					{
						FirearmLightStateStruct[] array4 = this.method_0();
						if (!array4.IsNullOrEmpty<FirearmLightStateStruct>())
						{
							if (array4.Any(new Func<FirearmLightStateStruct, bool>(Class1730.Class1731.class1731_0.method_1)))
							{
								for (int k = 0; k < array4.Length; k++)
								{
									array4[k].IsActive = false;
								}
								this.IfirearmHandsController_0.SetLightsState(array4, !this.Boolean_0, false);
								this.Player_0.PlayTacticalSound();
							}
						}
					}
					break;
				case ECommand.ToggleTacticalInteraction:
					this.Boolean_0 = !this.Boolean_0;
					this.Player_0.RaiseTacticalInteractionChangedEvent(this.Boolean_0);
					break;
				}
			}
			else
			{
				this.method_7();
			}
		}
		else
		{
			this.method_10();
		}
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x06009AA3 RID: 39587 RVA: 0x004CCFAC File Offset: 0x004CB1AC
	public FirearmLightStateStruct[] method_0()
	{
		return this.IfirearmHandsController_0.Item.AllSlots.Select(new Func<Slot, Item>(Class1730.Class1731.class1731_0.method_2)).GetComponents<LightComponent>().Select(new Func<LightComponent, FirearmLightStateStruct>(Class1730.Class1731.class1731_0.method_3)).ToArray<FirearmLightStateStruct>();
	}

	// Token: 0x06009AA4 RID: 39588 RVA: 0x004CD01C File Offset: 0x004CB21C
	public FirearmScopeStateStruct[] method_1()
	{
		IEnumerable<SightComponent> enumerable = this.IfirearmHandsController_0.Item.AllSlots.Select(new Func<Slot, Item>(Class1730.Class1731.class1731_0.method_4)).GetComponents<SightComponent>().OrderBy(new Func<SightComponent, string>(Class1730.Class1731.class1731_0.method_5));
		List<FirearmScopeStateStruct> list = new List<FirearmScopeStateStruct>();
		int value = this.IfirearmHandsController_0.Item.AimIndex.Value;
		int num = 0;
		foreach (SightComponent sightComponent in enumerable)
		{
			if (this.IfirearmHandsController_0.HasScopeAimBone(sightComponent))
			{
				for (int i = 0; i < sightComponent.ScopesCount; i++)
				{
					int num2 = (sightComponent.ScopesSelectedModes.Length != sightComponent.ScopesCount) ? 0 : sightComponent.ScopesSelectedModes[i];
					int scopeCalibrationIndex = (sightComponent.ScopesCurrentCalibPointIndexes.Length != sightComponent.ScopesCount) ? 0 : sightComponent.ScopesCurrentCalibPointIndexes[i];
					list.Add(new FirearmScopeStateStruct
					{
						Id = sightComponent.Item.Id,
						ScopeIndexInsideSight = i,
						ScopeMode = ((num == value) ? (num2 + 1) : num2),
						ScopeCalibrationIndex = scopeCalibrationIndex
					});
					num++;
				}
			}
		}
		return list.ToArray();
	}

	// Token: 0x06009AA5 RID: 39589 RVA: 0x004CD1A4 File Offset: 0x004CB3A4
	public FirearmScopeStateStruct[] method_2(bool increase)
	{
		IEnumerable<SightComponent> enumerable = this.IfirearmHandsController_0.Item.AllSlots.Select(new Func<Slot, Item>(Class1730.Class1731.class1731_0.method_6)).GetComponents<SightComponent>().OrderBy(new Func<SightComponent, string>(Class1730.Class1731.class1731_0.method_7));
		List<FirearmScopeStateStruct> list = new List<FirearmScopeStateStruct>();
		int value = this.IfirearmHandsController_0.Item.AimIndex.Value;
		int num = 0;
		foreach (SightComponent sightComponent in enumerable)
		{
			if (this.IfirearmHandsController_0.HasScopeAimBone(sightComponent))
			{
				for (int i = 0; i < sightComponent.ScopesCount; i++)
				{
					int scopeMode = (sightComponent.ScopesSelectedModes.Length != sightComponent.ScopesCount) ? 0 : sightComponent.ScopesSelectedModes[i];
					int num2 = (sightComponent.ScopesCurrentCalibPointIndexes.Length != sightComponent.ScopesCount) ? 0 : sightComponent.ScopesCurrentCalibPointIndexes[i];
					int scopeCalibrationIndex = (num == value) ? Mathf.Max(num2 + (increase ? 1 : -1), 0) : num2;
					list.Add(new FirearmScopeStateStruct
					{
						Id = sightComponent.Item.Id,
						ScopeIndexInsideSight = i,
						ScopeMode = scopeMode,
						ScopeCalibrationIndex = scopeCalibrationIndex
					});
					num++;
				}
			}
		}
		return list.ToArray();
	}

	// Token: 0x06009AA6 RID: 39590 RVA: 0x001DEB62 File Offset: 0x001DCD62
	public void method_3()
	{
		this.IfirearmHandsController_0.ChangeLeftStance();
	}

	// Token: 0x06009AA7 RID: 39591 RVA: 0x004CD33C File Offset: 0x004CB53C
	public void method_4(ECommand command)
	{
		EquipmentSlot slotName = EquipmentSlot.Pockets;
		if (command == ECommand.SelectFirstPrimaryWeapon)
		{
			slotName = EquipmentSlot.FirstPrimaryWeapon;
		}
		else if (command == ECommand.SelectSecondPrimaryWeapon)
		{
			slotName = EquipmentSlot.SecondPrimaryWeapon;
		}
		else if (command == ECommand.SelectSecondaryWeapon || command == ECommand.QuickSelectSecondaryWeapon)
		{
			slotName = EquipmentSlot.Holster;
		}
		Item containedItem = this.InventoryController_0.Inventory.Equipment.GetSlot(slotName).ContainedItem;
		if (this.IfirearmHandsController_0.Item == containedItem)
		{
			this.IfirearmHandsController_0.ToggleLauncher(new Action(this.method_18));
		}
	}

	// Token: 0x06009AA8 RID: 39592 RVA: 0x001DEB6F File Offset: 0x001DCD6F
	public void method_5()
	{
	}

	// Token: 0x06009AA9 RID: 39593 RVA: 0x001DEB71 File Offset: 0x001DCD71
	public void TranslateAxes(ref float[] axes)
	{
	}

	// Token: 0x06009AAA RID: 39594 RVA: 0x004CD3AC File Offset: 0x004CB5AC
	public void method_6()
	{
		Weapon item = this.IfirearmHandsController_0.Item;
		if (item.IsOneOff)
		{
			return;
		}
		if (this.Player_0.MovementContext.IsInMountedState)
		{
			this.Player_0.MovementContext.StartExitingMountedState();
		}
		if (item.ReloadMode == Weapon.EReloadMode.ExternalMagazine)
		{
			this.method_17(item, true);
			return;
		}
		if (item.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport)
		{
			if (!this.method_17(item, true))
			{
				this.method_16(item);
				return;
			}
		}
		else if (item.ReloadMode == Weapon.EReloadMode.InternalMagazine)
		{
			if (item is RevolverItemClass)
			{
				this.method_15(item, true);
				return;
			}
			this.method_16(item);
			return;
		}
		else if (item.ReloadMode == Weapon.EReloadMode.OnlyBarrel && item.IsMultiBarrel)
		{
			this.method_14(item);
		}
	}

	// Token: 0x06009AAB RID: 39595 RVA: 0x004CD45C File Offset: 0x004CB65C
	public bool method_7()
	{
		Class1730.Class1732 @class = new Class1730.Class1732();
		Weapon item = this.IfirearmHandsController_0.Item;
		if (item.ReloadMode != Weapon.EReloadMode.ExternalMagazine && item.ReloadMode != Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport)
		{
			return false;
		}
		if (this.Player_0.MovementContext.IsInMountedState)
		{
			this.Player_0.MovementContext.StartExitingMountedState();
		}
		@class.currentMagazine = item.GetCurrentMagazine();
		if (@class.currentMagazine == null)
		{
			return false;
		}
		if (item.MalfState.State == Weapon.EMalfunctionState.Feed)
		{
			this.IfirearmHandsController_0.FirearmsAnimator.MisfireSlideUnknown(false);
			this.InventoryController_0.ExamineMalfunction(item, false);
			return false;
		}
		GClass3393 gclass = this.InventoryController_0.Inventory.Equipment.GetPrioritizedGridsForUnloadedObject(false).Select(new Func<StashGridClass, GClass3393>(@class.method_0)).Where(new Func<GClass3393, bool>(Class1730.Class1731.class1731_0.method_8)).OrderBy(new Func<GClass3393, int>(Class1730.Class1731.class1731_0.method_9)).FirstOrDefault<GClass3393>();
		if (gclass == null)
		{
			return false;
		}
		if (Singleton<GameWorld>.Instance.FindStationaryWeaponByItemId(item.Id) != null)
		{
			return false;
		}
		GStruct154<GClass3411> gstruct = InteractionsHandlerClass.Move(@class.currentMagazine, gclass, this.InventoryController_0, true);
		if (gstruct.Failed)
		{
			return false;
		}
		if (!gstruct.Value.CanExecute(this.InventoryController_0))
		{
			return false;
		}
		this.InventoryController_0.TryRunNetworkTransaction(gstruct, null);
		return true;
	}

	// Token: 0x06009AAC RID: 39596 RVA: 0x001DEB73 File Offset: 0x001DCD73
	public bool method_8()
	{
		if (!(this.IfirearmHandsController_0.Item is RevolverItemClass))
		{
			return false;
		}
		this.IfirearmHandsController_0.RollCylinder(false);
		return true;
	}

	// Token: 0x06009AAD RID: 39597 RVA: 0x004CD5D0 File Offset: 0x004CB7D0
	public bool method_9()
	{
		Weapon item = this.IfirearmHandsController_0.Item;
		if (!item.HasChambers)
		{
			return false;
		}
		if (item.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
		{
			return false;
		}
		Slot firstLoadedChamberSlot = item.FirstLoadedChamberSlot;
		if (((firstLoadedChamberSlot != null) ? firstLoadedChamberSlot.ContainedItem : null) == null)
		{
			return false;
		}
		this.InventoryController_0.RechamberWeapon(item, null);
		return true;
	}

	// Token: 0x06009AAE RID: 39598 RVA: 0x004CD624 File Offset: 0x004CB824
	public bool method_10()
	{
		Class1730.Class1733 @class = new Class1730.Class1733();
		Weapon item = this.IfirearmHandsController_0.Item;
		MagazineItemClass currentMagazine = item.GetCurrentMagazine();
		if (!item.CanUnloadAmmoByPlayer)
		{
			return false;
		}
		if (!item.HasChambers && !(item is RevolverItemClass))
		{
			return false;
		}
		if (this.Player_0.MovementContext.IsInMountedState)
		{
			this.Player_0.MovementContext.StartExitingMountedState();
		}
		if (this.IfirearmHandsController_0.IsInLauncherMode())
		{
			this.method_11();
			return true;
		}
		if (Singleton<GameWorld>.Instance.FindStationaryWeaponByItemId(item.Id) != null)
		{
			return false;
		}
		if (item.MalfState.State != Weapon.EMalfunctionState.None)
		{
			if (item.MalfState.State == Weapon.EMalfunctionState.Misfire && item.MalfState.IsKnownMalfType(this.Player_0.ProfileId))
			{
				this.IfirearmHandsController_0.CheckChamber();
				return false;
			}
			this.IfirearmHandsController_0.FirearmsAnimator.MisfireSlideUnknown(false);
			this.InventoryController_0.ExamineMalfunction(item, false);
			return false;
		}
		else
		{
			if (item is RevolverItemClass)
			{
				return this.method_8();
			}
			Class1730.Class1733 class2 = @class;
			Slot firstLoadedChamberSlot = item.FirstLoadedChamberSlot;
			class2.ammoInChamber = ((firstLoadedChamberSlot != null) ? firstLoadedChamberSlot.ContainedItem : null);
			if (@class.ammoInChamber == null)
			{
				return false;
			}
			if (currentMagazine != null)
			{
				return this.method_9();
			}
			GClass3393 gclass = this.InventoryController_0.Inventory.Equipment.GetPrioritizedGridsForUnloadedObject(false).Select(new Func<StashGridClass, GClass3393>(@class.method_0)).Where(new Func<GClass3393, bool>(Class1730.Class1731.class1731_0.method_10)).OrderBy(new Func<GClass3393, int>(Class1730.Class1731.class1731_0.method_11)).FirstOrDefault<GClass3393>();
			if (gclass == null)
			{
				return false;
			}
			Weapon.EMalfunctionState state = item.MalfState.State;
			item.MalfState.ChangeStateSilent(Weapon.EMalfunctionState.None);
			GStruct154<GClass3411> gstruct = InteractionsHandlerClass.Move(@class.ammoInChamber, gclass, this.InventoryController_0, true);
			item.MalfState.ChangeStateSilent(state);
			if (gstruct.Failed)
			{
				return false;
			}
			if (!gstruct.Value.CanExecute(this.InventoryController_0))
			{
				return false;
			}
			this.InventoryController_0.TryRunNetworkTransaction(gstruct, null);
			return true;
		}
	}

	// Token: 0x06009AAF RID: 39599 RVA: 0x004CD840 File Offset: 0x004CBA40
	public void method_11()
	{
		Class1730.Class1734 @class = new Class1730.Class1734();
		LauncherItemClass underbarrelWeapon = this.IfirearmHandsController_0.Item.GetUnderbarrelWeapon();
		@class.ammo = (underbarrelWeapon.Chamber.ContainedItem as AmmoItemClass);
		if (@class.ammo == null)
		{
			return;
		}
		GClass3393 gclass = this.InventoryController_0.Inventory.Equipment.GetPrioritizedGridsForUnloadedObject(false).Select(new Func<StashGridClass, GClass3393>(@class.method_0)).Where(new Func<GClass3393, bool>(Class1730.Class1731.class1731_0.method_12)).OrderBy(new Func<GClass3393, int>(Class1730.Class1731.class1731_0.method_13)).FirstOrDefault<GClass3393>();
		if (gclass == null)
		{
			return;
		}
		GStruct154<GClass3411> gstruct = InteractionsHandlerClass.Move(@class.ammo, gclass, this.InventoryController_0, true);
		if (gstruct.Failed)
		{
			return;
		}
		if (!gstruct.Value.CanExecute(this.InventoryController_0))
		{
			return;
		}
		this.InventoryController_0.TryRunNetworkTransaction(gstruct, null);
	}

	// Token: 0x06009AB0 RID: 39600 RVA: 0x004CD944 File Offset: 0x004CBB44
	public bool method_12()
	{
		Class1730.Class1735 @class = new Class1730.Class1735();
		@class.class1730_0 = this;
		@class.weapon = this.IfirearmHandsController_0.Item;
		if (!@class.weapon.HasChambers)
		{
			return false;
		}
		if (@class.weapon.Chambers[0].ContainedItem != null)
		{
			return false;
		}
		@class.currentMagazine = @class.weapon.GetCurrentMagazine();
		Class1730.List_1.Clear();
		@class.method_0(Class1730.List_1, @class.weapon);
		if (Class1730.List_1.Count == 0)
		{
			return false;
		}
		Weapon weapon = this.Player_0.TryGetItemInHands<Weapon>();
		if (weapon.MalfState.State != Weapon.EMalfunctionState.None)
		{
			this.Player_0.HandsController.FirearmsAnimator.MisfireSlideUnknown(false);
			this.InventoryController_0.ExamineMalfunction(weapon, false);
			return false;
		}
		if (@class.currentMagazine == null)
		{
			return @class.method_1(@class.weapon);
		}
		if (@class.currentMagazine.Count == 0)
		{
			GClass3393 gclass = this.InventoryController_0.Inventory.Equipment.GetPrioritizedGridsForUnloadedObject(false).Select(new Func<StashGridClass, GClass3393>(@class.method_2)).Where(new Func<GClass3393, bool>(Class1730.Class1731.class1731_0.method_14)).OrderBy(new Func<GClass3393, int>(Class1730.Class1731.class1731_0.method_15)).FirstOrDefault<GClass3393>();
			if (gclass != null)
			{
				GStruct154<GClass3411> gstruct = InteractionsHandlerClass.Move(@class.currentMagazine, gclass, this.InventoryController_0, true);
				if (gstruct.Failed)
				{
					return false;
				}
				if (!gstruct.Value.CanExecute(this.InventoryController_0))
				{
					return false;
				}
				this.InventoryController_0.TryRunNetworkTransaction(gstruct, new Callback(@class.method_3));
				return true;
			}
		}
		return false;
	}

	// Token: 0x06009AB1 RID: 39601 RVA: 0x004CDB00 File Offset: 0x004CBD00
	public void method_13()
	{
		Weapon item = this.IfirearmHandsController_0.Item;
		if (item.IsOneOff)
		{
			return;
		}
		if (this.Player_0.MovementContext.IsInMountedState)
		{
			this.Player_0.MovementContext.StartExitingMountedState();
		}
		bool quickReload = this.IfirearmHandsController_0.ShouldForceQuickReload();
		if (!this.IfirearmHandsController_0.IsInLauncherMode())
		{
			if (item.ReloadMode == Weapon.EReloadMode.ExternalMagazine)
			{
				if (!this.method_17(item, quickReload))
				{
					this.method_12();
					return;
				}
			}
			else if (item.ReloadMode != Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport && (item.ReloadMode != Weapon.EReloadMode.InternalMagazine || item.GetCurrentMagazine() != null))
			{
				if (item.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
				{
					this.method_14(item);
					return;
				}
				if (item is RevolverItemClass)
				{
					this.method_15(item, false);
					return;
				}
				this.method_16(item);
			}
			else if (!(this.method_17(item, quickReload) ?? this.method_16(item)))
			{
				this.method_12();
				return;
			}
			return;
		}
		Class1730.Class1737 @class = new Class1730.Class1737();
		@class.launcher = item.GetUnderbarrelWeapon();
		List<AmmoItemClass> list = this.InventoryController_0.GetReachableItemsOfType<AmmoItemClass>(null).Where(new Func<AmmoItemClass, bool>(@class.method_0)).Where(new Func<AmmoItemClass, bool>(Class1730.Class1731.class1731_0.method_16)).ToList<AmmoItemClass>();
		if (list.Count > 0 && this.IfirearmHandsController_0.CanStartReload())
		{
			this.IfirearmHandsController_0.ReloadGrenadeLauncher(new AmmoPackReloadingClass(list), null);
			return;
		}
		this.IfirearmHandsController_0.ReloadMagNotFound();
	}

	// Token: 0x06009AB2 RID: 39602 RVA: 0x004CDC70 File Offset: 0x004CBE70
	public void method_14(Weapon weapon)
	{
		Class1730.Class1738 @class = new Class1730.Class1738();
		@class.class1730_0 = this;
		if (weapon.IsMultiBarrel && weapon.FreeChamberSlotsCount == 0)
		{
			return;
		}
		@class.chamber = (weapon.IsMultiBarrel ? weapon.FirstFreeChamberSlot : weapon.Chambers[0]);
		int num = weapon.IsMultiBarrel ? weapon.FreeChamberSlotsCount : 1;
		Class1730.List_1.Clear();
		this.InventoryController_0.GetReachableItemsOfTypeNonAlloc<AmmoItemClass>(Class1730.List_1, new Predicate<AmmoItemClass>(@class.method_0));
		if (Class1730.List_1.Count == 0)
		{
			this.IfirearmHandsController_0.ReloadMagNotFound();
			return;
		}
		List<AmmoItemClass> list = new List<AmmoItemClass>();
		int num2 = 0;
		int num3 = 0;
		while (num2 < num && num3 < Class1730.List_1.Count)
		{
			AmmoItemClass ammoItemClass = Class1730.List_1[num3];
			num2 += ammoItemClass.StackObjectsCount;
			list.Add(ammoItemClass);
			num3++;
		}
		if (list.Count == 0)
		{
			return;
		}
		Item containedItem = @class.chamber.ContainedItem;
		@class.containedAmmo = (containedItem as AmmoItemClass);
		GClass3393 gclass;
		if (@class.containedAmmo != null && !@class.containedAmmo.IsUsed)
		{
			gclass = this.InventoryController_0.Inventory.Equipment.GetPrioritizedGridsForUnloadedObject(false).Select(new Func<StashGridClass, GClass3393>(@class.method_1)).Where(new Func<GClass3393, bool>(Class1730.Class1731.class1731_0.method_17)).OrderBy(new Func<GClass3393, int>(Class1730.Class1731.class1731_0.method_18)).FirstOrDefault(new Func<GClass3393, bool>(Class1730.Class1731.class1731_0.method_19));
		}
		else
		{
			gclass = null;
		}
		GClass3393 placeToPutContainedAmmoMagazine = gclass;
		if (this.IfirearmHandsController_0.CanStartReload())
		{
			this.IfirearmHandsController_0.ReloadBarrels(new AmmoPackReloadingClass(list), placeToPutContainedAmmoMagazine, null);
		}
	}

	// Token: 0x06009AB3 RID: 39603 RVA: 0x004CDE48 File Offset: 0x004CC048
	public void method_15(Weapon weapon, bool quickReload = false)
	{
		Class1730.Class1739 @class = new Class1730.Class1739();
		@class.class1730_0 = this;
		@class.currentMagazine = (weapon.GetCurrentMagazine() as CylinderMagazineItemClass);
		if (weapon.GetCurrentMagazine() == null)
		{
			return;
		}
		Class1730.List_1.Clear();
		this.InventoryController_0.GetReachableItemsOfTypeNonAlloc<AmmoItemClass>(Class1730.List_1, new Predicate<AmmoItemClass>(@class.method_0));
		int num = quickReload ? @class.currentMagazine.MaxCount : (@class.currentMagazine.MaxCount - @class.currentMagazine.Count);
		List<AmmoItemClass> list = new List<AmmoItemClass>();
		for (int i = 0; i < Class1730.List_1.Count; i++)
		{
			AmmoItemClass ammoItemClass = Class1730.List_1[i];
			if (num > 0)
			{
				list.Add(ammoItemClass);
				num -= ammoItemClass.StackObjectsCount;
				if (num <= 0)
				{
					break;
				}
			}
		}
		if (list.Count == 0 && @class.currentMagazine.CanRollCylinderInsteadOfReload())
		{
			this.IfirearmHandsController_0.RollCylinder(true);
			return;
		}
		if (Class1730.List_1.Count > 0)
		{
			if (this.IfirearmHandsController_0.CanStartReload())
			{
				this.IfirearmHandsController_0.ReloadCylinderMagazine(new AmmoPackReloadingClass(list), null, quickReload);
				return;
			}
		}
		else
		{
			this.IfirearmHandsController_0.ReloadMagNotFound();
		}
	}

	// Token: 0x06009AB4 RID: 39604 RVA: 0x004CDF68 File Offset: 0x004CC168
	public bool method_16(Weapon weapon)
	{
		Class1730.Class1740 @class = new Class1730.Class1740();
		@class.weapon = weapon;
		@class.class1730_0 = this;
		MagazineItemClass currentMagazine = @class.weapon.GetCurrentMagazine();
		if (@class.weapon.GetCurrentMagazine() == null)
		{
			return false;
		}
		bool flag = @class.weapon.MalfState.State == Weapon.EMalfunctionState.Misfire && !@class.weapon.MustBoltBeOpennedForExternalReload && !@class.weapon.MustBoltBeOpennedForInternalReload;
		if (@class.weapon.MalfState.State != Weapon.EMalfunctionState.None && !flag)
		{
			this.Player_0.HandsController.FirearmsAnimator.MisfireSlideUnknown(false);
			this.InventoryController_0.ExamineMalfunction(@class.weapon, false);
			return false;
		}
		Class1730.List_1.Clear();
		this.InventoryController_0.GetReachableItemsOfTypeNonAlloc<AmmoItemClass>(Class1730.List_1, new Predicate<AmmoItemClass>(@class.method_0));
		int num = (@class.weapon.ChamberAmmoCount == 0) ? 1 : 0;
		num += currentMagazine.MaxCount - currentMagazine.Count;
		List<AmmoItemClass> list = new List<AmmoItemClass>();
		foreach (AmmoItemClass ammoItemClass in Class1730.List_1)
		{
			if (num > 0)
			{
				list.Add(ammoItemClass);
				num -= ammoItemClass.StackObjectsCount;
				if (num <= 0)
				{
					break;
				}
			}
		}
		if (Class1730.List_1.Count > 0)
		{
			if (this.IfirearmHandsController_0.CanStartReload())
			{
				this.IfirearmHandsController_0.ReloadWithAmmo(new AmmoPackReloadingClass(list), null);
				return true;
			}
		}
		else
		{
			this.IfirearmHandsController_0.ReloadMagNotFound();
		}
		return false;
	}

	// Token: 0x06009AB5 RID: 39605 RVA: 0x004CE100 File Offset: 0x004CC300
	public bool method_17(Weapon weapon, bool quickReload)
	{
		Class1730.Class1741 @class = new Class1730.Class1741();
		Slot magazineSlot = weapon.GetMagazineSlot();
		if (weapon.GetCurrentMagazine() != null && weapon.MalfState.State == Weapon.EMalfunctionState.Feed)
		{
			this.InventoryController_0.ExamineMalfunction(weapon, false);
			return false;
		}
		Class1730.List_0.Clear();
		this.InventoryController_0.GetReachableItemsOfTypeNonAlloc<MagazineItemClass>(Class1730.List_0, new Predicate<MagazineItemClass>(Class1730.Class1731.class1731_0.method_20));
		Class1730.List_0.Sort(new Comparison<MagazineItemClass>(Class1730.Class1731.class1731_0.method_21));
		MagazineItemClass magazineItemClass = null;
		foreach (MagazineItemClass magazineItemClass2 in Class1730.List_0)
		{
			if (InteractionsHandlerClass.CheckMoveIgnoringTargetItem(magazineItemClass2, magazineSlot, this.InventoryController_0).Succeeded)
			{
				magazineItemClass = magazineItemClass2;
				break;
			}
		}
		if (magazineItemClass == null)
		{
			this.IfirearmHandsController_0.ReloadMagNotFound();
			return false;
		}
		if (!this.IfirearmHandsController_0.CanStartReload())
		{
			return false;
		}
		@class.currentMagazine = weapon.GetCurrentMagazine();
		if (quickReload && @class.currentMagazine != null && weapon.CanReloadFast)
		{
			this.IfirearmHandsController_0.QuickReloadMag(magazineItemClass, null);
		}
		else
		{
			GClass3393 gclass;
			if (@class.currentMagazine == null)
			{
				gclass = null;
			}
			else
			{
				gclass = this.InventoryController_0.Inventory.Equipment.GetPrioritizedGridsForUnloadedObject(false).Select(new Func<StashGridClass, GClass3393>(@class.method_0)).Where(new Func<GClass3393, bool>(Class1730.Class1731.class1731_0.method_22)).OrderBy(new Func<GClass3393, int>(Class1730.Class1731.class1731_0.method_23)).FirstOrDefault(new Func<GClass3393, bool>(Class1730.Class1731.class1731_0.method_24));
			}
			GClass3393 itemAddress = gclass;
			this.IfirearmHandsController_0.ReloadMag(magazineItemClass, itemAddress, null);
		}
		return true;
	}

	// Token: 0x06009AB7 RID: 39607 RVA: 0x001DEBB0 File Offset: 0x001DCDB0
	[CompilerGenerated]
	public void method_18()
	{
		this.method_5();
	}

	// Token: 0x04007DAF RID: 32175
	[NonSerialized]
	public static List<MagazineItemClass> List_0 = new List<MagazineItemClass>(10);

	// Token: 0x04007DB0 RID: 32176
	[NonSerialized]
	public static List<AmmoItemClass> List_1 = new List<AmmoItemClass>(10);

	// Token: 0x04007DB1 RID: 32177
	[NonSerialized]
	public IFirearmHandsController IfirearmHandsController_0;

	// Token: 0x04007DB2 RID: 32178
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04007DB3 RID: 32179
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x04007DB4 RID: 32180
	[NonSerialized]
	public Player Player_0;

	// Token: 0x02002C54 RID: 11348
	[CompilerGenerated]
	[Serializable]
	public class Class1731
	{
		// Token: 0x0601306E RID: 77934 RVA: 0x00246BC6 File Offset: 0x00244DC6
		public bool method_0(FirearmLightStateStruct x)
		{
			return x.IsActive;
		}

		// Token: 0x0601306F RID: 77935 RVA: 0x00246BCE File Offset: 0x00244DCE
		public bool method_1(FirearmLightStateStruct x)
		{
			return x.IsActive;
		}

		// Token: 0x06013070 RID: 77936 RVA: 0x00246BD6 File Offset: 0x00244DD6
		public Item method_2(Slot x)
		{
			return x.ContainedItem;
		}

		// Token: 0x06013071 RID: 77937 RVA: 0x006AEEE4 File Offset: 0x006AD0E4
		public FirearmLightStateStruct method_3(LightComponent x)
		{
			return new FirearmLightStateStruct
			{
				Id = x.Item.Id,
				IsActive = x.IsActive,
				LightMode = x.SelectedMode
			};
		}

		// Token: 0x06013072 RID: 77938 RVA: 0x00246BDE File Offset: 0x00244DDE
		public Item method_4(Slot x)
		{
			return x.ContainedItem;
		}

		// Token: 0x06013073 RID: 77939 RVA: 0x00246BE6 File Offset: 0x00244DE6
		public string method_5(SightComponent x)
		{
			return x.Item.Name;
		}

		// Token: 0x06013074 RID: 77940 RVA: 0x00246BF3 File Offset: 0x00244DF3
		public Item method_6(Slot x)
		{
			return x.ContainedItem;
		}

		// Token: 0x06013075 RID: 77941 RVA: 0x00246BFB File Offset: 0x00244DFB
		public string method_7(SightComponent x)
		{
			return x.Item.Name;
		}

		// Token: 0x06013076 RID: 77942 RVA: 0x00246C08 File Offset: 0x00244E08
		public bool method_8(GClass3393 g)
		{
			return g != null;
		}

		// Token: 0x06013077 RID: 77943 RVA: 0x00246C0E File Offset: 0x00244E0E
		public int method_9(GClass3393 g)
		{
			return g.Grid.GridWidth * g.Grid.GridHeight;
		}

		// Token: 0x06013078 RID: 77944 RVA: 0x00246C27 File Offset: 0x00244E27
		public bool method_10(GClass3393 g)
		{
			return g != null;
		}

		// Token: 0x06013079 RID: 77945 RVA: 0x00246C2D File Offset: 0x00244E2D
		public int method_11(GClass3393 g)
		{
			return g.Grid.GridWidth * g.Grid.GridHeight;
		}

		// Token: 0x0601307A RID: 77946 RVA: 0x00246C46 File Offset: 0x00244E46
		public bool method_12(GClass3393 g)
		{
			return g != null;
		}

		// Token: 0x0601307B RID: 77947 RVA: 0x00246C4C File Offset: 0x00244E4C
		public int method_13(GClass3393 g)
		{
			return g.Grid.GridWidth * g.Grid.GridHeight;
		}

		// Token: 0x0601307C RID: 77948 RVA: 0x00246C65 File Offset: 0x00244E65
		public bool method_14(GClass3393 g)
		{
			return g != null;
		}

		// Token: 0x0601307D RID: 77949 RVA: 0x00246C6B File Offset: 0x00244E6B
		public int method_15(GClass3393 g)
		{
			return g.Grid.GridWidth * g.Grid.GridHeight;
		}

		// Token: 0x0601307E RID: 77950 RVA: 0x006AEF28 File Offset: 0x006AD128
		public bool method_16(AmmoItemClass ammo)
		{
			return ammo.CheckAction(null).Succeeded;
		}

		// Token: 0x0601307F RID: 77951 RVA: 0x00246C84 File Offset: 0x00244E84
		public bool method_17(GClass3393 g)
		{
			return g != null;
		}

		// Token: 0x06013080 RID: 77952 RVA: 0x00246C8A File Offset: 0x00244E8A
		public int method_18(GClass3393 g)
		{
			return g.Grid.GridWidth * g.Grid.GridHeight;
		}

		// Token: 0x06013081 RID: 77953 RVA: 0x00246CA3 File Offset: 0x00244EA3
		public bool method_19(GClass3393 x)
		{
			return x != null;
		}

		// Token: 0x06013082 RID: 77954 RVA: 0x00246CA9 File Offset: 0x00244EA9
		public bool method_20(MagazineItemClass mag)
		{
			return mag.Count > 0;
		}

		// Token: 0x06013083 RID: 77955 RVA: 0x006AEF44 File Offset: 0x006AD144
		public int method_21(MagazineItemClass m1, MagazineItemClass m2)
		{
			return m2.Count.CompareTo(m1.Count);
		}

		// Token: 0x06013084 RID: 77956 RVA: 0x00246CB4 File Offset: 0x00244EB4
		public bool method_22(GClass3393 g)
		{
			return g != null;
		}

		// Token: 0x06013085 RID: 77957 RVA: 0x00246CBA File Offset: 0x00244EBA
		public int method_23(GClass3393 g)
		{
			return g.Grid.GridWidth * g.Grid.GridHeight;
		}

		// Token: 0x06013086 RID: 77958 RVA: 0x00246CD3 File Offset: 0x00244ED3
		public bool method_24(GClass3393 x)
		{
			return x != null;
		}

		// Token: 0x0400F9DB RID: 63963
		public static readonly Class1730.Class1731 class1731_0 = new Class1730.Class1731();

		// Token: 0x0400F9DC RID: 63964
		public static Func<FirearmLightStateStruct, bool> func_0;

		// Token: 0x0400F9DD RID: 63965
		public static Func<FirearmLightStateStruct, bool> func_1;

		// Token: 0x0400F9DE RID: 63966
		public static Func<Slot, Item> func_2;

		// Token: 0x0400F9DF RID: 63967
		public static Func<LightComponent, FirearmLightStateStruct> func_3;

		// Token: 0x0400F9E0 RID: 63968
		public static Func<Slot, Item> func_4;

		// Token: 0x0400F9E1 RID: 63969
		public static Func<SightComponent, string> func_5;

		// Token: 0x0400F9E2 RID: 63970
		public static Func<Slot, Item> func_6;

		// Token: 0x0400F9E3 RID: 63971
		public static Func<SightComponent, string> func_7;

		// Token: 0x0400F9E4 RID: 63972
		public static Func<GClass3393, bool> func_8;

		// Token: 0x0400F9E5 RID: 63973
		public static Func<GClass3393, int> func_9;

		// Token: 0x0400F9E6 RID: 63974
		public static Func<GClass3393, bool> func_10;

		// Token: 0x0400F9E7 RID: 63975
		public static Func<GClass3393, int> func_11;

		// Token: 0x0400F9E8 RID: 63976
		public static Func<GClass3393, bool> func_12;

		// Token: 0x0400F9E9 RID: 63977
		public static Func<GClass3393, int> func_13;

		// Token: 0x0400F9EA RID: 63978
		public static Func<GClass3393, bool> func_14;

		// Token: 0x0400F9EB RID: 63979
		public static Func<GClass3393, int> func_15;

		// Token: 0x0400F9EC RID: 63980
		public static Func<AmmoItemClass, bool> func_16;

		// Token: 0x0400F9ED RID: 63981
		public static Func<GClass3393, bool> func_17;

		// Token: 0x0400F9EE RID: 63982
		public static Func<GClass3393, int> func_18;

		// Token: 0x0400F9EF RID: 63983
		public static Func<GClass3393, bool> func_19;

		// Token: 0x0400F9F0 RID: 63984
		public static Predicate<MagazineItemClass> predicate_0;

		// Token: 0x0400F9F1 RID: 63985
		public static Comparison<MagazineItemClass> comparison_0;

		// Token: 0x0400F9F2 RID: 63986
		public static Func<GClass3393, bool> func_20;

		// Token: 0x0400F9F3 RID: 63987
		public static Func<GClass3393, int> func_21;

		// Token: 0x0400F9F4 RID: 63988
		public static Func<GClass3393, bool> func_22;
	}

	// Token: 0x02002C55 RID: 11349
	[CompilerGenerated]
	public class Class1732
	{
		// Token: 0x06013088 RID: 77960 RVA: 0x00246CE1 File Offset: 0x00244EE1
		public GClass3393 method_0(StashGridClass grid)
		{
			return grid.FindLocationForItem(this.currentMagazine);
		}

		// Token: 0x0400F9F5 RID: 63989
		public MagazineItemClass currentMagazine;
	}

	// Token: 0x02002C56 RID: 11350
	[CompilerGenerated]
	public class Class1733
	{
		// Token: 0x0601308A RID: 77962 RVA: 0x00246CF7 File Offset: 0x00244EF7
		public GClass3393 method_0(StashGridClass grid)
		{
			return grid.FindLocationForItem(this.ammoInChamber);
		}

		// Token: 0x0400F9F6 RID: 63990
		public Item ammoInChamber;
	}

	// Token: 0x02002C57 RID: 11351
	[CompilerGenerated]
	public class Class1734
	{
		// Token: 0x0601308C RID: 77964 RVA: 0x00246D0D File Offset: 0x00244F0D
		public GClass3393 method_0(StashGridClass grid)
		{
			return grid.FindLocationForItem(this.ammo);
		}

		// Token: 0x0400F9F7 RID: 63991
		public AmmoItemClass ammo;
	}

	// Token: 0x02002C58 RID: 11352
	[CompilerGenerated]
	public class Class1735
	{
		// Token: 0x0601308E RID: 77966 RVA: 0x006AEF68 File Offset: 0x006AD168
		public void method_0(List<AmmoItemClass> ammoList, Weapon weapon2)
		{
			Class1730.Class1736 @class = new Class1730.Class1736();
			@class.weapon2 = weapon2;
			this.class1730_0.InventoryController_0.GetReachableItemsOfTypeNonAlloc<AmmoItemClass>(ammoList, new Predicate<AmmoItemClass>(@class.method_0));
		}

		// Token: 0x0601308F RID: 77967 RVA: 0x006AEFA0 File Offset: 0x006AD1A0
		public bool method_1(Weapon weapon1)
		{
			Class1730.List_1.Clear();
			this.method_0(Class1730.List_1, weapon1);
			if (Class1730.List_1.Count == 0)
			{
				return false;
			}
			GStruct153 gstruct = weapon1.Apply(this.class1730_0.InventoryController_0, Class1730.List_1[0], 1, true);
			if (gstruct.Failed)
			{
				return false;
			}
			if (!gstruct.Value.CanExecute(this.class1730_0.InventoryController_0))
			{
				return false;
			}
			this.class1730_0.InventoryController_0.TryRunNetworkTransaction(gstruct, null);
			return true;
		}

		// Token: 0x06013090 RID: 77968 RVA: 0x00246D23 File Offset: 0x00244F23
		public GClass3393 method_2(StashGridClass grid)
		{
			return grid.FindLocationForItem(this.currentMagazine);
		}

		// Token: 0x06013091 RID: 77969 RVA: 0x00246D31 File Offset: 0x00244F31
		public void method_3(IResult error)
		{
			this.method_1(this.weapon);
		}

		// Token: 0x0400F9F8 RID: 63992
		public Class1730 class1730_0;

		// Token: 0x0400F9F9 RID: 63993
		public MagazineItemClass currentMagazine;

		// Token: 0x0400F9FA RID: 63994
		public Weapon weapon;
	}

	// Token: 0x02002C59 RID: 11353
	[CompilerGenerated]
	public class Class1736
	{
		// Token: 0x06013093 RID: 77971 RVA: 0x006AF02C File Offset: 0x006AD22C
		public bool method_0(AmmoItemClass ammo)
		{
			return ammo.StackObjectsCount > 0 && this.weapon2.Chambers[0].CanAccept(ammo) && ammo.CheckAction(this.weapon2.Chambers[0].CreateItemAddress()).Succeeded;
		}

		// Token: 0x0400F9FB RID: 63995
		public Weapon weapon2;
	}

	// Token: 0x02002C5A RID: 11354
	[CompilerGenerated]
	public class Class1737
	{
		// Token: 0x06013095 RID: 77973 RVA: 0x00246D50 File Offset: 0x00244F50
		public bool method_0(AmmoItemClass ammo)
		{
			return ammo.StackObjectsCount > 0 && this.launcher.Chamber.CanAccept(ammo);
		}

		// Token: 0x0400F9FC RID: 63996
		public LauncherItemClass launcher;
	}

	// Token: 0x02002C5B RID: 11355
	[CompilerGenerated]
	public class Class1738
	{
		// Token: 0x06013097 RID: 77975 RVA: 0x006AF07C File Offset: 0x006AD27C
		public bool method_0(AmmoItemClass ammo)
		{
			return ammo.StackObjectsCount > 0 && this.chamber.CanAccept(ammo) && this.class1730_0.InventoryController_0.Examined(ammo) && ammo.CheckAction(null).Succeeded;
		}

		// Token: 0x06013098 RID: 77976 RVA: 0x00246D76 File Offset: 0x00244F76
		public GClass3393 method_1(StashGridClass grid)
		{
			return grid.FindLocationForItem(this.containedAmmo);
		}

		// Token: 0x0400F9FD RID: 63997
		public Slot chamber;

		// Token: 0x0400F9FE RID: 63998
		public Class1730 class1730_0;

		// Token: 0x0400F9FF RID: 63999
		public AmmoItemClass containedAmmo;
	}

	// Token: 0x02002C5C RID: 11356
	[CompilerGenerated]
	public class Class1739
	{
		// Token: 0x0601309A RID: 77978 RVA: 0x006AF0C4 File Offset: 0x006AD2C4
		public bool method_0(AmmoItemClass ammo)
		{
			return ammo.StackObjectsCount > 0 && this.class1730_0.InventoryController_0.Examined(ammo) && ammo.CheckAction(null).Succeeded && this.currentMagazine.CheckCompatibility(ammo);
		}

		// Token: 0x0400FA00 RID: 64000
		public Class1730 class1730_0;

		// Token: 0x0400FA01 RID: 64001
		public CylinderMagazineItemClass currentMagazine;
	}

	// Token: 0x02002C5D RID: 11357
	[CompilerGenerated]
	public class Class1740
	{
		// Token: 0x0601309C RID: 77980 RVA: 0x006AF10C File Offset: 0x006AD30C
		public bool method_0(AmmoItemClass ammo)
		{
			return ammo.StackObjectsCount > 0 && this.weapon.Chambers[0].CanAccept(ammo) && this.class1730_0.InventoryController_0.Examined(ammo) && ammo.CheckAction(null).Succeeded;
		}

		// Token: 0x0400FA02 RID: 64002
		public Weapon weapon;

		// Token: 0x0400FA03 RID: 64003
		public Class1730 class1730_0;
	}

	// Token: 0x02002C5E RID: 11358
	[CompilerGenerated]
	public class Class1741
	{
		// Token: 0x0601309E RID: 77982 RVA: 0x00246D9C File Offset: 0x00244F9C
		public GClass3393 method_0(StashGridClass grid)
		{
			return grid.FindLocationForItem(this.currentMagazine);
		}

		// Token: 0x0400FA04 RID: 64004
		public MagazineItemClass currentMagazine;
	}
}
