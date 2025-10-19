using System;

// Token: 0x020005FA RID: 1530
public interface IActorEvents
{
	// Token: 0x060031E5 RID: 12773
	void OnAddAmmoInChamber();

	// Token: 0x060031E6 RID: 12774
	void OnAddAmmoInMag();

	// Token: 0x060031E7 RID: 12775
	void OnArm();

	// Token: 0x060031E8 RID: 12776
	void OnCook();

	// Token: 0x060031E9 RID: 12777
	void OnDelAmmoChamber();

	// Token: 0x060031EA RID: 12778
	void OnDelAmmoFromMag();

	// Token: 0x060031EB RID: 12779
	void OnDisarm();

	// Token: 0x060031EC RID: 12780
	void OnFireEnd();

	// Token: 0x060031ED RID: 12781
	void OnFiringBullet();

	// Token: 0x060031EE RID: 12782
	void OnFoldOff();

	// Token: 0x060031EF RID: 12783
	void OnFoldOn();

	// Token: 0x060031F0 RID: 12784
	void OnIdleStart();

	// Token: 0x060031F1 RID: 12785
	void OnLauncherAppeared();

	// Token: 0x060031F2 RID: 12786
	void OnLauncherDisappeared();

	// Token: 0x060031F3 RID: 12787
	void OnMagHide();

	// Token: 0x060031F4 RID: 12788
	void OnMagIn();

	// Token: 0x060031F5 RID: 12789
	void OnMagOut();

	// Token: 0x060031F6 RID: 12790
	void OnMagShow();

	// Token: 0x060031F7 RID: 12791
	void OnMessageName();

	// Token: 0x060031F8 RID: 12792
	void OnMalfunctionOff();

	// Token: 0x060031F9 RID: 12793
	void OnModChanged();

	// Token: 0x060031FA RID: 12794
	void OnOffBoltCatch();

	// Token: 0x060031FB RID: 12795
	void OnOnBoltCatch();

	// Token: 0x060031FC RID: 12796
	void OnPutMagToRig();

	// Token: 0x060031FD RID: 12797
	void OnRemoveShell();

	// Token: 0x060031FE RID: 12798
	void OnReplaceSecondMag();

	// Token: 0x060031FF RID: 12799
	void OnShellEject();

	// Token: 0x06003200 RID: 12800
	void OnShowAmmo(bool BoolParam);

	// Token: 0x06003201 RID: 12801
	void OnShowMag();

	// Token: 0x06003202 RID: 12802
	void OnSliderOut();

	// Token: 0x06003203 RID: 12803
	void OnSound(string StringParam);

	// Token: 0x06003204 RID: 12804
	void OnSoundAtPoint(string StringParam);

	// Token: 0x06003205 RID: 12805
	void OnStartUtilityOperation();

	// Token: 0x06003206 RID: 12806
	void OnThirdAction(int IntParam);

	// Token: 0x06003207 RID: 12807
	void OnUseProp(bool BoolParam);

	// Token: 0x06003208 RID: 12808
	void OnUseSecondMagForReload();

	// Token: 0x06003209 RID: 12809
	void OnWeapIn();

	// Token: 0x0600320A RID: 12810
	void OnWeapOut();

	// Token: 0x0600320B RID: 12811
	void OnBackpackDrop();

	// Token: 0x0600320C RID: 12812
	void OnComboPlanning();

	// Token: 0x0600320D RID: 12813
	void OnCurrentAnimStateEnded();

	// Token: 0x0600320E RID: 12814
	void OnSetActiveObject(int objectID);

	// Token: 0x0600320F RID: 12815
	void OnDeactivateObject(int objectID);

	// Token: 0x06003210 RID: 12816
	void ReloadTest();

	// Token: 0x06003211 RID: 12817
	void BipodOpen();

	// Token: 0x06003212 RID: 12818
	void BipodClose();

	// Token: 0x06003213 RID: 12819
	void OutUse();

	// Token: 0x06003214 RID: 12820
	void AimReady();

	// Token: 0x06003215 RID: 12821
	void IdleReady();

	// Token: 0x06003216 RID: 12822
	void DropWeapon();
}
