using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012CF RID: 4815
	public class ClientFirearmController : Player.FirearmController
	{
		// Token: 0x06009B4E RID: 39758 RVA: 0x001DF00D File Offset: 0x001DD20D
		public static ClientFirearmController smethod_9(ClientPlayer player, Weapon weapon)
		{
			return Player.FirearmController.smethod_6<ClientFirearmController>(player, weapon);
		}

		// Token: 0x06009B4F RID: 39759 RVA: 0x004D1814 File Offset: 0x004CFA14
		public static Task<ClientFirearmController> smethod_10(ClientPlayer player, string itemId, bool isStationaryWeapon)
		{
			if (string.IsNullOrEmpty(itemId))
			{
				throw new Exception("Invalid itemId");
			}
			Weapon weapon = isStationaryWeapon ? ((Weapon)Singleton<GameWorld>.Instance.FindStationaryWeaponByItemId(itemId).Item) : player.InventoryController.FindItem<Weapon>(itemId);
			return Player.FirearmController.smethod_7<ClientFirearmController>(player, weapon);
		}

		// Token: 0x06009B50 RID: 39760 RVA: 0x001DF016 File Offset: 0x001DD216
		public override void InitBallisticCalculator()
		{
			this.BallisticsCalculator = Singleton<GameWorld>.Instance.CreateClientBallisticsCalculator();
		}

		// Token: 0x06009B51 RID: 39761 RVA: 0x001DF028 File Offset: 0x001DD228
		public override void RemoveBallisticCalculator()
		{
			Singleton<GameWorld>.Instance.RemoveClientBallisticsCalculator();
		}

		// Token: 0x06009B52 RID: 39762 RVA: 0x004D1864 File Offset: 0x004CFA64
		public override bool ChangeFireMode(Weapon.EFireMode fireMode)
		{
			bool flag = base.ChangeFireMode(fireMode);
			if (flag)
			{
				this.FirearmPacket.ChangeFireMode = new GStruct236
				{
					ChangeFireMode = true,
					FireMode = fireMode
				};
				this.method_101(base.Item);
			}
			return flag;
		}

		// Token: 0x06009B53 RID: 39763 RVA: 0x001DF034 File Offset: 0x001DD234
		public override void ChangeAimingMode()
		{
			base.ChangeAimingMode();
			this.FirearmPacket.ToggleAim = true;
			this.FirearmPacket.AimingIndex = (this.IsAiming ? base.Item.AimIndex.Value : -1);
		}

		// Token: 0x06009B54 RID: 39764 RVA: 0x001DF06E File Offset: 0x001DD26E
		public override void ChangeAimingMode(int modeIndex)
		{
			base.ChangeAimingMode(modeIndex);
			this.FirearmPacket.ToggleAim = true;
			this.FirearmPacket.AimingIndex = (this.IsAiming ? base.Item.AimIndex.Value : -1);
		}

		// Token: 0x06009B55 RID: 39765 RVA: 0x001DF0A9 File Offset: 0x001DD2A9
		public override void CompassStateHandler(bool isActive)
		{
			this.FirearmPacket.CompassPacket = new GStruct367(isActive);
			base.CompassStateHandler(isActive);
		}

		// Token: 0x06009B56 RID: 39766 RVA: 0x004D18AC File Offset: 0x004CFAAC
		public override void SetInventoryOpened(bool opened)
		{
			this.FirearmPacket.EnableInventoryPacket = new GStruct372
			{
				EnableInventory = true,
				InventoryStatus = opened
			};
			base.SetInventoryOpened(opened);
		}

		// Token: 0x06009B57 RID: 39767 RVA: 0x004D18E4 File Offset: 0x004CFAE4
		public override void SetAim(bool value)
		{
			bool isAiming = this.IsAiming;
			bool aimingInterruptedByOverlap = this.AimingInterruptedByOverlap;
			base.SetAim(value);
			if (this.IsAiming != isAiming || aimingInterruptedByOverlap)
			{
				this.FirearmPacket.ToggleAim = true;
				this.FirearmPacket.AimingIndex = (this.IsAiming ? base.Item.AimIndex.Value : -1);
			}
		}

		// Token: 0x06009B58 RID: 39768 RVA: 0x001DF0C3 File Offset: 0x001DD2C3
		public override void AimingChanged(bool newValue)
		{
			base.AimingChanged(newValue);
			if (!this.IsAiming)
			{
				this.FirearmPacket.ToggleAim = true;
				this.FirearmPacket.AimingIndex = -1;
			}
		}

		// Token: 0x06009B59 RID: 39769 RVA: 0x004D1948 File Offset: 0x004CFB48
		public override void ReloadMag(MagazineItemClass magazine, [CanBeNull] ItemAddress itemAddress, [CanBeNull] Callback callback)
		{
			ClientFirearmController.Class1790 @class = new ClientFirearmController.Class1790();
			@class.itemAddress = itemAddress;
			@class.clientFirearmController_0 = this;
			@class.magazine = magazine;
			if (base.Blindfire)
			{
				return;
			}
			if (this.CanStartReload())
			{
				base.CurrentOperation.ReloadMag(@class.magazine, @class.itemAddress, callback, new Callback(@class.method_0));
			}
		}

		// Token: 0x06009B5A RID: 39770 RVA: 0x004D19A8 File Offset: 0x004CFBA8
		public override void QuickReloadMag(MagazineItemClass magazine, Callback callback)
		{
			if (!this.CanStartReload())
			{
				return;
			}
			base.QuickReloadMag(magazine, callback);
			this.FirearmPacket.QuickReloadMagPacket = new GStruct246
			{
				Reload = true,
				MagId = magazine.Id
			};
		}

		// Token: 0x06009B5B RID: 39771 RVA: 0x004D19F4 File Offset: 0x004CFBF4
		public override void ReloadCylinderMagazine(AmmoPackReloadingClass ammoPack, Callback callback, bool quickReload = false)
		{
			ClientFirearmController.Class1791 @class = new ClientFirearmController.Class1791();
			@class.clientFirearmController_0 = this;
			@class.quickReload = quickReload;
			if (base.Blindfire)
			{
				return;
			}
			if (base.Item.GetCurrentMagazine() == null)
			{
				return;
			}
			if (!this.CanStartReload())
			{
				return;
			}
			@class.ammoIds = ammoPack.GetReloadingAmmoIds();
			@class.cylinderMagazine = (base.Item.GetCurrentMagazine() as CylinderMagazineItemClass);
			@class.shellsIndexes = new List<int>();
			base.Weapon.GetShellsIndexes(@class.shellsIndexes);
			base.CurrentOperation.ReloadCylinderMagazine(ammoPack, callback, new Callback(@class.method_0), @class.quickReload);
		}

		// Token: 0x06009B5C RID: 39772 RVA: 0x004D1A94 File Offset: 0x004CFC94
		public override void ReloadBarrels(AmmoPackReloadingClass ammoPack, ItemAddress placeToPutContainedAmmoMagazine, Callback callback)
		{
			ClientFirearmController.Class1792 @class = new ClientFirearmController.Class1792();
			@class.placeToPutContainedAmmoMagazine = placeToPutContainedAmmoMagazine;
			@class.clientFirearmController_0 = this;
			@class.ammoPack = ammoPack;
			if (!this.CanStartReload())
			{
				return;
			}
			if (this.CanStartReload() && @class.ammoPack.AmmoCount > 0)
			{
				base.CurrentOperation.ReloadBarrels(@class.ammoPack, @class.placeToPutContainedAmmoMagazine, callback, new Callback(@class.method_0));
				return;
			}
			if (callback != null)
			{
				callback.Fail("Cant StartReload");
			}
		}

		// Token: 0x06009B5D RID: 39773 RVA: 0x004D1B10 File Offset: 0x004CFD10
		public override void ReloadWithAmmo(AmmoPackReloadingClass ammoPack, [CanBeNull] Callback callback)
		{
			ClientFirearmController.Class1793 @class = new ClientFirearmController.Class1793();
			@class.clientFirearmController_0 = this;
			if (base.Item.GetCurrentMagazine() == null)
			{
				return;
			}
			if (!this.CanStartReload())
			{
				return;
			}
			@class.ammoIds = ammoPack.GetReloadingAmmoIds();
			base.CurrentOperation.ReloadWithAmmo(ammoPack, callback, new Callback(@class.method_0));
		}

		// Token: 0x06009B5E RID: 39774 RVA: 0x004D1B68 File Offset: 0x004CFD68
		public override void ReloadGrenadeLauncher(AmmoPackReloadingClass ammoPack, [CanBeNull] Callback callback)
		{
			if (!this.CanStartReload())
			{
				return;
			}
			string[] reloadingAmmoIds = ammoPack.GetReloadingAmmoIds();
			this.FirearmPacket.LauncherReloadInfo = new GStruct381
			{
				Reload = true,
				AmmoIds = reloadingAmmoIds
			};
			base.CurrentOperation.ReloadGrenadeLauncher(ammoPack, callback);
		}

		// Token: 0x06009B5F RID: 39775 RVA: 0x001DF0EC File Offset: 0x001DD2EC
		public override bool ExamineWeapon()
		{
			bool flag = base.ExamineWeapon();
			if (flag)
			{
				this.FirearmPacket.ExamineWeapon = true;
			}
			return flag;
		}

		// Token: 0x06009B60 RID: 39776 RVA: 0x004D1BB8 File Offset: 0x004CFDB8
		public override void RollCylinder(bool rollToZeroCamora)
		{
			ClientFirearmController.Class1794 @class = new ClientFirearmController.Class1794();
			@class.clientFirearmController_0 = this;
			if (base.Blindfire)
			{
				return;
			}
			if (this.IsAiming || !(base.CurrentOperation is Player.FirearmController.GClass2037) || this._player.InventoryController.HasAnyHandsAction())
			{
				return;
			}
			if (!(base.Item is RevolverItemClass))
			{
				return;
			}
			this.FirearmPacket.RollCylinderPacket = new GStruct248
			{
				RollCylinder = true,
				RollToZeroCamora = rollToZeroCamora
			};
			@class.cylinderMagazine = (base.Item.GetCurrentMagazine() as CylinderMagazineItemClass);
			base.CurrentOperation.RollCylinder(new Callback(@class.method_0), rollToZeroCamora);
		}

		// Token: 0x06009B61 RID: 39777 RVA: 0x001DF103 File Offset: 0x001DD303
		public override void ShowGesture(EInteraction gesture)
		{
			this.FirearmPacket.Gesture = gesture;
			base.ShowGesture(gesture);
		}

		// Token: 0x06009B62 RID: 39778 RVA: 0x001DF118 File Offset: 0x001DD318
		public override bool CheckAmmo()
		{
			bool flag = base.CheckAmmo();
			if (flag)
			{
				this.FirearmPacket.CheckAmmo = true;
			}
			return flag;
		}

		// Token: 0x06009B63 RID: 39779 RVA: 0x001DF12F File Offset: 0x001DD32F
		public override bool CheckChamber()
		{
			bool flag = base.CheckChamber();
			if (flag)
			{
				this.FirearmPacket.CheckChamber = true;
			}
			return flag;
		}

		// Token: 0x06009B64 RID: 39780 RVA: 0x001DF146 File Offset: 0x001DD346
		public override bool CheckFireMode()
		{
			bool flag = base.CheckFireMode();
			if (flag)
			{
				this.FirearmPacket.CheckFireMode = true;
			}
			return flag;
		}

		// Token: 0x06009B65 RID: 39781 RVA: 0x004D1C68 File Offset: 0x004CFE68
		public override bool SetLightsState(FirearmLightStateStruct[] lightsStates, bool force = false, bool animated = true)
		{
			if (force || base.CurrentOperation.CanChangeLightState(lightsStates))
			{
				GStruct238 gstruct = new GStruct238
				{
					ToggleTacticalCombo = true,
					TacticalComboStatuses = new GStruct239[lightsStates.Length]
				};
				for (int i = 0; i < lightsStates.Length; i++)
				{
					FirearmLightStateStruct firearmLightStateStruct = lightsStates[i];
					gstruct.TacticalComboStatuses[i] = new GStruct239
					{
						Id = firearmLightStateStruct.Id,
						IsActive = firearmLightStateStruct.IsActive,
						SelectedMode = firearmLightStateStruct.LightMode
					};
				}
				this.FirearmPacket.ToggleTacticalCombo = gstruct;
			}
			return base.SetLightsState(lightsStates, force, animated);
		}

		// Token: 0x06009B66 RID: 39782 RVA: 0x001DF15D File Offset: 0x001DD35D
		public override void SetScopeMode(FirearmScopeStateStruct[] scopeStates)
		{
			this.method_100(scopeStates);
			base.SetScopeMode(scopeStates);
		}

		// Token: 0x06009B67 RID: 39783 RVA: 0x004D1D14 File Offset: 0x004CFF14
		public override void UnderbarrelSightingRangeUp()
		{
			base.UnderbarrelSightingRangeUp();
			GStruct240 launcherRangeStatePacket = new GStruct240
			{
				ChangeLauncherRange = true,
				RangeValue = this.UnderbarrelWeapon.RangeValue,
				LastRangeValue = this.UnderbarrelWeapon.LastRangeValue
			};
			this.FirearmPacket.LauncherRangeStatePacket = launcherRangeStatePacket;
		}

		// Token: 0x06009B68 RID: 39784 RVA: 0x004D1D6C File Offset: 0x004CFF6C
		public override void UnderbarrelSightingRangeDown()
		{
			base.UnderbarrelSightingRangeDown();
			GStruct240 launcherRangeStatePacket = new GStruct240
			{
				ChangeLauncherRange = true,
				RangeValue = this.UnderbarrelWeapon.RangeValue,
				LastRangeValue = this.UnderbarrelWeapon.LastRangeValue
			};
			this.FirearmPacket.LauncherRangeStatePacket = launcherRangeStatePacket;
		}

		// Token: 0x06009B69 RID: 39785 RVA: 0x001DF16D File Offset: 0x001DD36D
		public override void OpticCalibrationSwitchUp(FirearmScopeStateStruct[] scopeStates)
		{
			this.method_100(scopeStates);
			base.OpticCalibrationSwitchUp(scopeStates);
		}

		// Token: 0x06009B6A RID: 39786 RVA: 0x001DF17D File Offset: 0x001DD37D
		public override void OpticCalibrationSwitchDown(FirearmScopeStateStruct[] scopeStates)
		{
			this.method_100(scopeStates);
			base.OpticCalibrationSwitchDown(scopeStates);
		}

		// Token: 0x06009B6B RID: 39787 RVA: 0x004D1DC4 File Offset: 0x004CFFC4
		public void method_100(FirearmScopeStateStruct[] scopeStates)
		{
			if (!base.CurrentOperation.CanChangeScopeStates(scopeStates))
			{
				return;
			}
			GStruct241 gstruct = new GStruct241
			{
				ChangeSightMode = true,
				SightModeStatuses = new GStruct242[scopeStates.Length]
			};
			for (int i = 0; i < scopeStates.Length; i++)
			{
				FirearmScopeStateStruct firearmScopeStateStruct = scopeStates[i];
				gstruct.SightModeStatuses[i] = new GStruct242
				{
					Id = firearmScopeStateStruct.Id,
					SelectedMode = firearmScopeStateStruct.ScopeMode,
					ScopeIndexInsideSight = firearmScopeStateStruct.ScopeIndexInsideSight,
					ScopeCalibrationIndex = firearmScopeStateStruct.ScopeCalibrationIndex
				};
			}
			this.FirearmPacket.ChangeSightsMode = gstruct;
		}

		// Token: 0x06009B6C RID: 39788 RVA: 0x001DF18D File Offset: 0x001DD38D
		public override bool ToggleLauncher(Action callback)
		{
			bool flag = base.ToggleLauncher(callback);
			if (flag)
			{
				this.FirearmPacket.ToggleLauncher = true;
			}
			return flag;
		}

		// Token: 0x06009B6D RID: 39789 RVA: 0x001DF1A5 File Offset: 0x001DD3A5
		public override void ChangeLeftStance()
		{
			base.ChangeLeftStance();
			this.FirearmPacket.SetLeftStancePacket.HasNewValue = true;
			this.FirearmPacket.SetLeftStancePacket.LeftStanceState = this._player.MovementContext.LeftStanceEnabled;
		}

		// Token: 0x06009B6E RID: 39790 RVA: 0x004D1E70 File Offset: 0x004D0070
		public override void InitiateShot(IWeapon weapon, AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, Vector3 fireportPosition, int chamberIndex, float overheat)
		{
			this.byte_0 += 1;
			if (this.byte_0 == 0)
			{
				this.byte_0 += 1;
			}
			switch (weapon.MalfState.State)
			{
			case Weapon.EMalfunctionState.None:
				this.eshotType_0 = EShotType.RegularShot;
				break;
			case Weapon.EMalfunctionState.Misfire:
				this.eshotType_0 = EShotType.Misfire;
				break;
			case Weapon.EMalfunctionState.Jam:
				this.eshotType_0 = EShotType.JamedShot;
				break;
			case Weapon.EMalfunctionState.HardSlide:
				this.eshotType_0 = EShotType.HardSlidedShot;
				break;
			case Weapon.EMalfunctionState.SoftSlide:
				this.eshotType_0 = EShotType.SoftSlidedShot;
				break;
			case Weapon.EMalfunctionState.Feed:
				this.eshotType_0 = EShotType.Feed;
				break;
			}
			this.FirearmPacket.Add(new GStruct235
			{
				IsPrimaryActive = (weapon == base.Item),
				EShotType = this.eshotType_0,
				AmmoAfterShot = weapon.GetCurrentMagazineCount(),
				ShotPosition = shotPosition,
				ShotDirection = shotDirection,
				FireportPosition = fireportPosition,
				ChamberIndex = chamberIndex,
				Overheat = overheat,
				UnderbarrelShot = weapon.IsUnderbarrelWeapon
			});
			base.InitiateShot(weapon, ammo, shotPosition, shotDirection, fireportPosition, chamberIndex, overheat);
		}

		// Token: 0x06009B6F RID: 39791 RVA: 0x004D1F8C File Offset: 0x004D018C
		public void method_101(Weapon weapon)
		{
			if (!(weapon is RevolverItemClass))
			{
				return;
			}
			CylinderMagazineItemClass cylinderMagazineItemClass = weapon.GetCurrentMagazine() as CylinderMagazineItemClass;
			if (cylinderMagazineItemClass != null)
			{
				this.FirearmPacket.CylinderMagStatusPacket = new GStruct249
				{
					StatusChanged = true,
					CamoraIndex = cylinderMagazineItemClass.CurrentCamoraIndex,
					HammerClosed = weapon.CylinderHammerClosed
				};
			}
		}

		// Token: 0x06009B70 RID: 39792 RVA: 0x001DF1DE File Offset: 0x001DD3DE
		public override void SendStartOneShotFire()
		{
			this.FirearmPacket.FlareShotInfo.StartOneShotFire = true;
			this.FirearmPacket.FlareShotInfo.WasShot = false;
		}

		// Token: 0x06009B71 RID: 39793 RVA: 0x001DF202 File Offset: 0x001DD402
		public override void CreateFlareShot(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotForward)
		{
			this.FirearmPacket.FlareShotInfo.WasShot = true;
			this.FirearmPacket.FlareShotInfo.ShotPosition = shotPosition;
			this.FirearmPacket.FlareShotInfo.ShotForward = shotForward;
			base.CreateFlareShot(ammo, shotPosition, shotForward);
		}

		// Token: 0x06009B72 RID: 39794 RVA: 0x001DF240 File Offset: 0x001DD440
		public override void CreateRocketShot(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotForward, Transform smokeport = null)
		{
			this.FirearmPacket.RocketShotInfo.HasCriticalData = true;
			this.FirearmPacket.RocketShotInfo.ShotPosition = shotPosition;
			this.FirearmPacket.RocketShotInfo.ShotForward = shotForward;
			base.CreateRocketShot(ammo, shotPosition, shotForward, smokeport);
		}

		// Token: 0x06009B73 RID: 39795 RVA: 0x004D1FE8 File Offset: 0x004D01E8
		public override void ShotMisfired(AmmoItemClass ammo, Weapon.EMalfunctionState malfunctionState, float overheat)
		{
			this.byte_0 += 1;
			if (this.byte_0 == 0)
			{
				this.byte_0 += 1;
			}
			switch (malfunctionState)
			{
			case Weapon.EMalfunctionState.Misfire:
				this.eshotType_0 = EShotType.Misfire;
				break;
			case Weapon.EMalfunctionState.Jam:
				this.eshotType_0 = EShotType.JamedShot;
				break;
			case Weapon.EMalfunctionState.HardSlide:
				this.eshotType_0 = EShotType.HardSlidedShot;
				break;
			case Weapon.EMalfunctionState.SoftSlide:
				this.eshotType_0 = EShotType.SoftSlidedShot;
				break;
			case Weapon.EMalfunctionState.Feed:
				this.eshotType_0 = EShotType.Feed;
				break;
			default:
				this.eshotType_0 = EShotType.RegularShot;
				break;
			}
			this.FirearmPacket.Add(new GStruct235
			{
				IsPrimaryActive = true,
				EShotType = this.eshotType_0,
				AmmoAfterShot = base.Item.GetCurrentMagazineCount(),
				Overheat = overheat
			});
		}

		// Token: 0x06009B74 RID: 39796 RVA: 0x004D20B0 File Offset: 0x004D02B0
		public override void DryShot(int chamberIndex = 0, bool underbarrelShot = false)
		{
			base.DryShot(0, false);
			this.byte_0 += 1;
			if (this.byte_0 == 0)
			{
				this.byte_0 += 1;
			}
			this.eshotType_0 = EShotType.DryFire;
			this.FirearmPacket.Add(new GStruct235
			{
				IsPrimaryActive = true,
				EShotType = this.eshotType_0,
				AmmoAfterShot = (underbarrelShot ? 0 : base.Item.GetCurrentMagazineCount()),
				ChamberIndex = chamberIndex,
				UnderbarrelShot = underbarrelShot
			});
			this.method_101(base.Item);
		}

		// Token: 0x06009B75 RID: 39797 RVA: 0x001DF280 File Offset: 0x001DD480
		public override void BallisticUpdate(float deltaTime)
		{
			this.BallisticsCalculator.ManualUpdate(deltaTime);
			this.method_102();
		}

		// Token: 0x06009B76 RID: 39798 RVA: 0x001DF294 File Offset: 0x001DD494
		public override void RegisterShot(Item weapon, EftBulletClass shot)
		{
			base.RegisterShot(weapon, shot);
			this.list_3.Add(shot);
		}

		// Token: 0x06009B77 RID: 39799 RVA: 0x004D2150 File Offset: 0x004D0350
		public void method_102()
		{
			for (int i = 0; i < this.list_3.Count; i++)
			{
				EftBulletClass eftBulletClass = this.list_3[i];
				if (eftBulletClass.IsShotFinished)
				{
					this.list_4.Add(eftBulletClass);
				}
			}
			int count = this.list_4.Count;
			for (int j = 0; j < count; j++)
			{
				EftBulletClass eftBulletClass2 = this.list_4[j];
				this.list_3.Remove(eftBulletClass2);
				int allFragmentsRecursively = eftBulletClass2.GetAllFragmentsRecursively(this.gclass3734_0);
				for (int k = 0; k < allFragmentsRecursively; k++)
				{
					EftBulletClass eftBulletClass3 = this.gclass3734_0[k];
					if (eftBulletClass2 != eftBulletClass3)
					{
						if (eftBulletClass3.IsShotFinished)
						{
							this.list_4.Add(eftBulletClass3);
						}
						else
						{
							this.list_3.Add(eftBulletClass3);
						}
					}
				}
			}
			if (this.list_4.Count > 0)
			{
				GStruct382<GStruct444> shotsForApprovement = default(GStruct382<GStruct444>);
				for (int l = 0; l < this.list_4.Count; l++)
				{
					EftBulletClass eftBulletClass4 = this.list_4[l];
					GStruct444 shotInfo = eftBulletClass4.GetShotInfo();
					if (shotInfo.HasHitSomething && eftBulletClass4.IsForwardHit && (shotInfo.HittedId != this._player.OwnerId || eftBulletClass4.FragmentIndex > 0) && shotsForApprovement.Length < 12)
					{
						shotsForApprovement.Add(shotInfo);
					}
				}
				this.FirearmPacket.ShotsForApprovement = shotsForApprovement;
				this.list_4.Clear();
			}
		}

		// Token: 0x06009B78 RID: 39800 RVA: 0x004D22D0 File Offset: 0x004D04D0
		public void method_103(int ammoToLoadIntoMag)
		{
			this.FirearmPacket.ReloadWithAmmoPacket = new GStruct250
			{
				Reload = true,
				ReloadWithAmmoStatus = GStruct250.EReloadWithAmmoStatus.AbortReload,
				AmmoLoadedToMag = ammoToLoadIntoMag
			};
		}

		// Token: 0x06009B79 RID: 39801 RVA: 0x004D230C File Offset: 0x004D050C
		public void method_104(int ammoToLoadIntoMag)
		{
			this.FirearmPacket.ReloadWithAmmoPacket = new GStruct250
			{
				Reload = true,
				ReloadWithAmmoStatus = GStruct250.EReloadWithAmmoStatus.EndReload,
				AmmoLoadedToMag = ammoToLoadIntoMag
			};
		}

		// Token: 0x06009B7A RID: 39802 RVA: 0x001DF2AA File Offset: 0x001DD4AA
		public override bool CanStartReload()
		{
			return !((ClientPlayer)this._player).IsWaitingForNetworkCallback && base.CanStartReload();
		}

		// Token: 0x06009B7B RID: 39803 RVA: 0x001DF2C6 File Offset: 0x001DD4C6
		public override bool CanPressTrigger()
		{
			return !((ClientPlayer)this._player).IsWaitingForNetworkCallback && base.CanPressTrigger();
		}

		// Token: 0x06009B7C RID: 39804 RVA: 0x001DF2E2 File Offset: 0x001DD4E2
		public override bool ToggleBipod()
		{
			bool flag = base.ToggleBipod();
			if (flag)
			{
				this.FirearmPacket.ToggleBipod = true;
			}
			return flag;
		}

		// Token: 0x06009B7D RID: 39805 RVA: 0x001DF2F9 File Offset: 0x001DD4F9
		public override void LightAndSoundShot(Vector3 point, Vector3 direction, AmmoTemplate ammoTemplate)
		{
		}

		// Token: 0x06009B7E RID: 39806 RVA: 0x004D2348 File Offset: 0x004D0548
		public override Dictionary<Type, Player.ItemHandsController.OperationFactoryDelegate> GetOperationFactoryDelegates()
		{
			Dictionary<Type, Player.ItemHandsController.OperationFactoryDelegate> operationFactoryDelegates = base.GetOperationFactoryDelegates();
			operationFactoryDelegates[typeof(Player.FirearmController.AmmoPackReloadOperationClass)] = new Player.ItemHandsController.OperationFactoryDelegate(this.method_105);
			operationFactoryDelegates[typeof(Player.FirearmController.CylinderReloadOperationClass)] = new Player.ItemHandsController.OperationFactoryDelegate(this.method_106);
			operationFactoryDelegates[typeof(Player.FirearmController.GenericFireOperationClass)] = new Player.ItemHandsController.OperationFactoryDelegate(this.method_107);
			return operationFactoryDelegates;
		}

		// Token: 0x06009B80 RID: 39808 RVA: 0x001DF32A File Offset: 0x001DD52A
		[CompilerGenerated]
		public Player.BaseAnimationOperationClass method_105()
		{
			if (base.Item.ReloadMode == Weapon.EReloadMode.InternalMagazine && base.Item.Chambers.Length == 0)
			{
				return new ClientFirearmController.Class1266(this);
			}
			if (base.Item.MustBoltBeOpennedForInternalReload)
			{
				return new ClientFirearmController.Class1267(this);
			}
			return new ClientFirearmController.Class1266(this);
		}

		// Token: 0x06009B81 RID: 39809 RVA: 0x001DF369 File Offset: 0x001DD569
		[CompilerGenerated]
		public Player.BaseAnimationOperationClass method_106()
		{
			return new ClientFirearmController.Class1265(this);
		}

		// Token: 0x06009B82 RID: 39810 RVA: 0x004D23B0 File Offset: 0x004D05B0
		[CompilerGenerated]
		public Player.BaseAnimationOperationClass method_107()
		{
			if (base.Item is RocketLauncherItemClass)
			{
				return new Player.FirearmController.GClass2036(this);
			}
			if (base.Item.IsFlareGun)
			{
				return new Player.FirearmController.FlareGunFireOperationClass(this);
			}
			if (base.Item.IsOneOff)
			{
				return new Player.FirearmController.IsOneOffFireOperationClass(this);
			}
			if (base.Item.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
			{
				return new Player.FirearmController.FireOnlyBarrelFireOperation(this);
			}
			if (base.Item is RevolverItemClass)
			{
				return new Player.FirearmController.RevolverFireOperationClass(this);
			}
			if (!base.Item.BoltAction)
			{
				return new Player.FirearmController.GenericFireOperationClass(this);
			}
			return new ClientFirearmController.Class1268(this);
		}

		// Token: 0x04007DE7 RID: 32231
		private const int int_2 = 12;

		// Token: 0x04007DE8 RID: 32232
		public GStruct243 FirearmPacket;

		// Token: 0x04007DE9 RID: 32233
		private readonly List<EftBulletClass> list_3 = new List<EftBulletClass>(20);

		// Token: 0x04007DEA RID: 32234
		private readonly List<EftBulletClass> list_4 = new List<EftBulletClass>(20);

		// Token: 0x04007DEB RID: 32235
		private readonly EftBulletClass[] gclass3734_0 = new EftBulletClass[64];

		// Token: 0x04007DEC RID: 32236
		private byte byte_0;

		// Token: 0x04007DED RID: 32237
		private EShotType eshotType_0;

		// Token: 0x02002C8E RID: 11406
		public class Class1268 : Player.FirearmController.DefaultWeaponOperationClass
		{
			// Token: 0x0601313E RID: 78142 RVA: 0x00247455 File Offset: 0x00245655
			public Class1268(Player.FirearmController controller) : base(controller)
			{
				this.ClientFirearmController_0 = (controller as ClientFirearmController);
			}

			// Token: 0x0601313F RID: 78143 RVA: 0x0024746A File Offset: 0x0024566A
			public override void Start()
			{
				base.Start();
				this.method_14(!this.FirearmController_0.IsTriggerPressed);
			}

			// Token: 0x06013140 RID: 78144 RVA: 0x00247486 File Offset: 0x00245686
			public override void SetTriggerPressed(bool pressed)
			{
				base.SetTriggerPressed(pressed);
				this.method_14(!this.FirearmController_0.IsTriggerPressed);
			}

			// Token: 0x06013141 RID: 78145 RVA: 0x002474A3 File Offset: 0x002456A3
			public override void SetInventoryOpened(bool opened)
			{
				base.SetInventoryOpened(opened);
				this.method_14(true);
			}

			// Token: 0x06013142 RID: 78146 RVA: 0x002474B3 File Offset: 0x002456B3
			public override void ReloadMag(MagazineItemClass magazine, ItemAddress itemAddress, Callback finishCallback, Callback startCallback)
			{
				base.ReloadMag(magazine, itemAddress, finishCallback, startCallback);
				this.method_14(true);
			}

			// Token: 0x06013143 RID: 78147 RVA: 0x002474C7 File Offset: 0x002456C7
			public override void QuickReloadMag(MagazineItemClass magazine, Callback finishCallback, Callback startCallback)
			{
				base.QuickReloadMag(magazine, finishCallback, startCallback);
				this.method_14(true);
			}

			// Token: 0x06013144 RID: 78148 RVA: 0x002474D9 File Offset: 0x002456D9
			public override void ReloadWithAmmo(AmmoPackReloadingClass ammoPack, Callback finishCallback, Callback startCallback)
			{
				base.ReloadWithAmmo(ammoPack, finishCallback, startCallback);
				this.method_14(true);
			}

			// Token: 0x06013145 RID: 78149 RVA: 0x002474EB File Offset: 0x002456EB
			public void method_14(bool value)
			{
				if (!this.Bool_5 && value)
				{
					this.Bool_5 = true;
					this.ClientFirearmController_0.FirearmPacket.ReloadBoltAction = true;
					return;
				}
			}

			// Token: 0x06013146 RID: 78150 RVA: 0x00247511 File Offset: 0x00245711
			public override void Reset()
			{
				base.Reset();
				this.Bool_5 = false;
			}

			// Token: 0x0400FAD3 RID: 64211
			[NonSerialized]
			public ClientFirearmController ClientFirearmController_0;

			// Token: 0x0400FAD4 RID: 64212
			[NonSerialized]
			public bool Bool_5;
		}

		// Token: 0x02002C8F RID: 11407
		public class Class1265 : Player.FirearmController.CylinderReloadOperationClass
		{
			// Token: 0x06013147 RID: 78151 RVA: 0x00247520 File Offset: 0x00245720
			public Class1265(Player.FirearmController controller) : base(controller)
			{
				this.ClientFirearmController_0 = (controller as ClientFirearmController);
			}

			// Token: 0x06013148 RID: 78152 RVA: 0x006B19A8 File Offset: 0x006AFBA8
			public override void SetTriggerPressed(bool pressed)
			{
				bool bool_ = this.Bool_1;
				base.SetTriggerPressed(pressed);
				if (this.Bool_1 && !bool_)
				{
					this.ClientFirearmController_0.method_103(this.Int_0);
				}
			}

			// Token: 0x06013149 RID: 78153 RVA: 0x00247535 File Offset: 0x00245735
			public override void SwitchToIdle()
			{
				this.ClientFirearmController_0.method_104(this.Int_0);
				base.method_13();
				base.SwitchToIdle();
			}

			// Token: 0x0400FAD5 RID: 64213
			[NonSerialized]
			public ClientFirearmController ClientFirearmController_0;
		}

		// Token: 0x02002C90 RID: 11408
		public class Class1266 : Player.FirearmController.AmmoPackReloadInternalOneChamberOperationClass
		{
			// Token: 0x0601314A RID: 78154 RVA: 0x00247554 File Offset: 0x00245754
			public Class1266(Player.FirearmController controller) : base(controller)
			{
				this.ClientFirearmController_0 = (controller as ClientFirearmController);
			}

			// Token: 0x0601314B RID: 78155 RVA: 0x006B19E0 File Offset: 0x006AFBE0
			public override void SetTriggerPressed(bool pressed)
			{
				bool bool_ = this.Bool_1;
				base.SetTriggerPressed(pressed);
				if (this.Bool_1 && !bool_)
				{
					this.ClientFirearmController_0.method_103(this.Int_0);
				}
			}

			// Token: 0x0601314C RID: 78156 RVA: 0x00247569 File Offset: 0x00245769
			public override void SwitchToIdle()
			{
				this.ClientFirearmController_0.method_104(this.Int_0);
				base.SwitchToIdle();
			}

			// Token: 0x0400FAD6 RID: 64214
			[NonSerialized]
			public ClientFirearmController ClientFirearmController_0;
		}

		// Token: 0x02002C91 RID: 11409
		public class Class1267 : Player.FirearmController.AmmoPackReloadInternalBoltOpenOperationClass
		{
			// Token: 0x0601314D RID: 78157 RVA: 0x00247582 File Offset: 0x00245782
			public Class1267(Player.FirearmController controller) : base(controller)
			{
				this.ClientFirearmController_0 = (controller as ClientFirearmController);
			}

			// Token: 0x0601314E RID: 78158 RVA: 0x006B1A18 File Offset: 0x006AFC18
			public override void SetTriggerPressed(bool pressed)
			{
				bool bool_ = this.Bool_1;
				base.SetTriggerPressed(pressed);
				if (this.Bool_1 && !bool_)
				{
					this.ClientFirearmController_0.method_103(this.Int_0);
				}
			}

			// Token: 0x0601314F RID: 78159 RVA: 0x00247597 File Offset: 0x00245797
			public override void SwitchToIdle()
			{
				this.ClientFirearmController_0.method_104(this.Int_0);
				base.SwitchToIdle();
			}

			// Token: 0x0400FAD7 RID: 64215
			[NonSerialized]
			public ClientFirearmController ClientFirearmController_0;
		}

		// Token: 0x02002C92 RID: 11410
		[CompilerGenerated]
		public class Class1790
		{
			// Token: 0x06013151 RID: 78161 RVA: 0x006B1A50 File Offset: 0x006AFC50
			public void method_0(IResult error)
			{
				ItemAddress itemAddress = this.itemAddress;
				GClass1950 gclass = (itemAddress != null) ? itemAddress.ToDescriptor() : null;
				EFTWriterClass eftwriterClass = new EFTWriterClass();
				byte[] locationDescription;
				if (gclass != null)
				{
					eftwriterClass.WritePolymorph(gclass);
					locationDescription = eftwriterClass.ToArray();
				}
				else
				{
					locationDescription = Array.Empty<byte>();
				}
				this.clientFirearmController_0.FirearmPacket.ReloadMagPacket = new GStruct245
				{
					Reload = true,
					MagId = this.magazine.Id,
					LocationDescription = locationDescription
				};
			}

			// Token: 0x0400FAD8 RID: 64216
			public ItemAddress itemAddress;

			// Token: 0x0400FAD9 RID: 64217
			public ClientFirearmController clientFirearmController_0;

			// Token: 0x0400FADA RID: 64218
			public MagazineItemClass magazine;
		}

		// Token: 0x02002C93 RID: 11411
		[CompilerGenerated]
		public class Class1791
		{
			// Token: 0x06013153 RID: 78163 RVA: 0x006B1ACC File Offset: 0x006AFCCC
			public void method_0(IResult error)
			{
				this.clientFirearmController_0.FirearmPacket.ReloadWithAmmoPacket = new GStruct250
				{
					Reload = true,
					FastReload = this.quickReload,
					ReloadWithAmmoStatus = GStruct250.EReloadWithAmmoStatus.StartReload,
					AmmoIds = this.ammoIds,
					ShellsIds = this.shellsIndexes.ToArray()
				};
				this.clientFirearmController_0.FirearmPacket.CylinderMagStatusPacket = new GStruct249
				{
					StatusChanged = true,
					CamoraIndex = this.cylinderMagazine.CurrentCamoraIndex,
					HammerClosed = this.clientFirearmController_0.Item.CylinderHammerClosed
				};
			}

			// Token: 0x0400FADB RID: 64219
			public ClientFirearmController clientFirearmController_0;

			// Token: 0x0400FADC RID: 64220
			public bool quickReload;

			// Token: 0x0400FADD RID: 64221
			public string[] ammoIds;

			// Token: 0x0400FADE RID: 64222
			public List<int> shellsIndexes;

			// Token: 0x0400FADF RID: 64223
			public CylinderMagazineItemClass cylinderMagazine;
		}

		// Token: 0x02002C94 RID: 11412
		[CompilerGenerated]
		public class Class1792
		{
			// Token: 0x06013155 RID: 78165 RVA: 0x006B1B78 File Offset: 0x006AFD78
			public void method_0(IResult error)
			{
				ItemAddress itemAddress = this.placeToPutContainedAmmoMagazine;
				GClass1950 gclass = (itemAddress != null) ? itemAddress.ToDescriptor() : null;
				EFTWriterClass eftwriterClass = new EFTWriterClass();
				byte[] locationDescription;
				if (gclass != null)
				{
					eftwriterClass.WritePolymorph(gclass);
					locationDescription = eftwriterClass.ToArray();
				}
				else
				{
					locationDescription = Array.Empty<byte>();
				}
				this.clientFirearmController_0.FirearmPacket.ReloadBarrelsPacket = new GStruct247
				{
					Reload = true,
					AmmoIds = this.ammoPack.GetReloadingAmmoIds(),
					LocationDescription = locationDescription
				};
			}

			// Token: 0x0400FAE0 RID: 64224
			public ItemAddress placeToPutContainedAmmoMagazine;

			// Token: 0x0400FAE1 RID: 64225
			public ClientFirearmController clientFirearmController_0;

			// Token: 0x0400FAE2 RID: 64226
			public AmmoPackReloadingClass ammoPack;
		}

		// Token: 0x02002C95 RID: 11413
		[CompilerGenerated]
		public class Class1793
		{
			// Token: 0x06013157 RID: 78167 RVA: 0x006B1BF4 File Offset: 0x006AFDF4
			public void method_0(IResult error)
			{
				this.clientFirearmController_0.FirearmPacket.ReloadWithAmmoPacket = new GStruct250
				{
					Reload = true,
					ReloadWithAmmoStatus = GStruct250.EReloadWithAmmoStatus.StartReload,
					AmmoIds = this.ammoIds
				};
			}

			// Token: 0x0400FAE3 RID: 64227
			public ClientFirearmController clientFirearmController_0;

			// Token: 0x0400FAE4 RID: 64228
			public string[] ammoIds;
		}

		// Token: 0x02002C96 RID: 11414
		[CompilerGenerated]
		public class Class1794
		{
			// Token: 0x06013159 RID: 78169 RVA: 0x006B1C38 File Offset: 0x006AFE38
			public void method_0(IResult finishCallback)
			{
				this.clientFirearmController_0.FirearmPacket.CylinderMagStatusPacket = new GStruct249
				{
					StatusChanged = true,
					CamoraIndex = this.cylinderMagazine.CurrentCamoraIndex,
					HammerClosed = this.clientFirearmController_0.Item.CylinderHammerClosed
				};
			}

			// Token: 0x0400FAE5 RID: 64229
			public ClientFirearmController clientFirearmController_0;

			// Token: 0x0400FAE6 RID: 64230
			public CylinderMagazineItemClass cylinderMagazine;
		}
	}
}
