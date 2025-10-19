using System;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;

namespace EFT
{
	// Token: 0x020010C5 RID: 4293
	public interface IFirearmHandsController : GInterface199, IHandsController, GInterface197
	{
		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x0600864E RID: 34382
		bool IsOverlap { get; }

		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x0600864F RID: 34383
		Weapon Item { get; }

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x06008650 RID: 34384
		BindableStateClass<bool> CompassState { get; }

		// Token: 0x06008651 RID: 34385
		void SetTriggerPressed(bool pressed);

		// Token: 0x06008652 RID: 34386
		bool ChangeFireMode(Weapon.EFireMode fireMode);

		// Token: 0x06008653 RID: 34387
		bool CheckFireMode();

		// Token: 0x06008654 RID: 34388
		void ChangeAimingMode();

		// Token: 0x06008655 RID: 34389
		void ToggleAim();

		// Token: 0x06008656 RID: 34390
		void SetAim(bool value);

		// Token: 0x06008657 RID: 34391
		void ReloadMag(MagazineItemClass foundItem, [CanBeNull] ItemAddress itemAddress, [CanBeNull] Callback callback);

		// Token: 0x06008658 RID: 34392
		bool ExamineWeapon();

		// Token: 0x06008659 RID: 34393
		void RollCylinder(bool rollToZeroCamora);

		// Token: 0x0600865A RID: 34394
		void QuickReloadMag(MagazineItemClass foundItem, [CanBeNull] Callback callback);

		// Token: 0x0600865B RID: 34395
		void ReloadWithAmmo(AmmoPackReloadingClass foundItem, [CanBeNull] Callback callback);

		// Token: 0x0600865C RID: 34396
		void ReloadCylinderMagazine(AmmoPackReloadingClass ammoPack, [CanBeNull] Callback callback, bool quickReload);

		// Token: 0x0600865D RID: 34397
		void ReloadBarrels(AmmoPackReloadingClass ammoPack, ItemAddress placeToPutContainedAmmoMagazine, [CanBeNull] Callback callback);

		// Token: 0x0600865E RID: 34398
		void ReloadGrenadeLauncher(AmmoPackReloadingClass foundItem, [CanBeNull] Callback callback);

		// Token: 0x0600865F RID: 34399
		bool CheckAmmo();

		// Token: 0x06008660 RID: 34400
		bool CheckChamber();

		// Token: 0x06008661 RID: 34401
		bool SetLightsState(FirearmLightStateStruct[] lightsStates, bool force = false, bool animated = true);

		// Token: 0x06008662 RID: 34402
		bool ToggleLauncher(Action callback = null);

		// Token: 0x06008663 RID: 34403
		bool CanStartReload();

		// Token: 0x06008664 RID: 34404
		bool ShouldForceQuickReload();

		// Token: 0x06008665 RID: 34405
		bool CanPressTrigger();

		// Token: 0x06008666 RID: 34406
		bool IsInLauncherMode();

		// Token: 0x06008667 RID: 34407
		void SetScopeMode(FirearmScopeStateStruct[] scopeStates);

		// Token: 0x06008668 RID: 34408
		void ReloadMagNotFound();

		// Token: 0x06008669 RID: 34409
		void OpticCalibrationSwitchUp(FirearmScopeStateStruct[] scopeStates);

		// Token: 0x0600866A RID: 34410
		void OpticCalibrationSwitchDown(FirearmScopeStateStruct[] scopeStates);

		// Token: 0x0600866B RID: 34411
		void UnderbarrelSightingRangeUp();

		// Token: 0x0600866C RID: 34412
		void UnderbarrelSightingRangeDown();

		// Token: 0x0600866D RID: 34413
		bool HasScopeAimBone(SightComponent sightComp);

		// Token: 0x0600866E RID: 34414
		void ChangeLeftStance();

		// Token: 0x0600866F RID: 34415
		bool ToggleBipod();
	}
}
