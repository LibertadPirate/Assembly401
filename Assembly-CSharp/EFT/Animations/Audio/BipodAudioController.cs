using System;
using System.Collections;
using Audio.Data;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT.Ballistics;
using EFT.WeaponMounting;
using UnityEngine;

namespace EFT.Animations.Audio
{
	// Token: 0x020016E6 RID: 5862
	public class BipodAudioController : MonoBehaviour, GInterface73, IActorEvents
	{
		// Token: 0x0600B8BE RID: 47294 RVA: 0x001F180F File Offset: 0x001EFA0F
		public void Init(string playerProfileID, FirearmsAnimator firearmsAnimator)
		{
			this.iPlayerOwner = Singleton<GameWorld>.Instance.GetEverExistedBridgeByProfileID(playerProfileID);
			this.firearmsAnimator_0 = firearmsAnimator;
			this.method_0();
		}

		// Token: 0x0600B8BF RID: 47295 RVA: 0x001F182F File Offset: 0x001EFA2F
		public void method_0()
		{
			this.method_1();
		}

		// Token: 0x0600B8C0 RID: 47296 RVA: 0x001F1837 File Offset: 0x001EFA37
		public void method_1()
		{
			this.method_2();
			this.iPlayerOwner.MovementContextAdapter.EnterMountedState += this.method_6;
			this.iPlayerOwner.MovementContextAdapter.ExitMountedState += this.method_7;
		}

		// Token: 0x0600B8C1 RID: 47297 RVA: 0x001F1877 File Offset: 0x001EFA77
		public void method_2()
		{
			FirearmsAnimator firearmsAnimator = this.firearmsAnimator_0;
			if (firearmsAnimator == null)
			{
				return;
			}
			firearmsAnimator.AddEventsConsumer(this);
		}

		// Token: 0x0600B8C2 RID: 47298 RVA: 0x001F188A File Offset: 0x001EFA8A
		public void method_3()
		{
			FirearmsAnimator firearmsAnimator = this.firearmsAnimator_0;
			if (firearmsAnimator == null)
			{
				return;
			}
			firearmsAnimator.RemoveEventsConsumer(this);
		}

		// Token: 0x0600B8C3 RID: 47299 RVA: 0x001F189D File Offset: 0x001EFA9D
		public void method_4()
		{
			this.method_9(this._bipodOpenSounds);
		}

		// Token: 0x0600B8C4 RID: 47300 RVA: 0x001F18AB File Offset: 0x001EFAAB
		public void method_5()
		{
			this.method_9(this._bipodCloseSounds);
		}

		// Token: 0x0600B8C5 RID: 47301 RVA: 0x001F18B9 File Offset: 0x001EFAB9
		public void method_6(float timeToMount)
		{
			if (this.iPlayerOwner.MovementContextAdapter.MountSideDirection != EMountSideDirection.Forward)
			{
				return;
			}
			this.StopBehaviourTimer(ref this.ienumerator_0);
			this.ienumerator_0 = this.StartBehaviourTimer(timeToMount, new Action(this.method_8));
		}

		// Token: 0x0600B8C6 RID: 47302 RVA: 0x001F18F3 File Offset: 0x001EFAF3
		public void method_7(float timeToUnmount)
		{
			if (this.iPlayerOwner.MovementContextAdapter.MountSideDirection != EMountSideDirection.Forward)
			{
				return;
			}
			this.StopBehaviourTimer(ref this.ienumerator_0);
		}

		// Token: 0x0600B8C7 RID: 47303 RVA: 0x0052B090 File Offset: 0x00529290
		public void method_8()
		{
			Vector3 mountingPoint = this.iPlayerOwner.MovementContextAdapter.MountingPoint;
			BaseBallistic.ESurfaceSound key = BaseBallistic.ESurfaceSound.Concrete;
			BallisticCollider ballisticCollider;
			if (GClass943.TryGetComponentFromRaycast<BallisticCollider>(base.transform.position, mountingPoint, 1f, LayerMaskClass.AudioControllerStepLayerMask, out ballisticCollider))
			{
				key = ballisticCollider.SurfaceSound;
			}
			AudioMultipleClipContainer clipContainer;
			if (!this._bipodMountSurfaceSounds.TryGetValue(key, out clipContainer))
			{
				return;
			}
			this.method_9(clipContainer);
		}

		// Token: 0x0600B8C8 RID: 47304 RVA: 0x0052B0F4 File Offset: 0x005292F4
		public void method_9(IAudioClipContainer clipContainer)
		{
			if (!MonoBehaviourSingleton<BetterAudio>.Instantiated)
			{
				Debug.LogError("Can't play sound, BetterAudio not exist!");
				return;
			}
			bool flag;
			if (!(flag = (this.iPlayerOwner.PointOfView == EPointOfView.FirstPerson)) && !GClass2313.IsInRange(base.transform.position, (float)clipContainer.GetMaxDistance()))
			{
				return;
			}
			BetterSource source = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, clipContainer.GetClip(), 0f, BetterAudio.AudioSourceGroupType.Weaponry, clipContainer.GetMaxDistance(), clipContainer.GetVolume(), EOcclusionTest.None, null, flag);
			if (!flag && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.iPlayerOwner.iPlayer, source, false);
			}
		}

		// Token: 0x0600B8C9 RID: 47305 RVA: 0x001F1914 File Offset: 0x001EFB14
		public void Clear()
		{
			this.method_10();
			this.StopBehaviourTimer(ref this.ienumerator_0);
			this.iPlayerOwner = null;
		}

		// Token: 0x0600B8CA RID: 47306 RVA: 0x0052B194 File Offset: 0x00529394
		public void method_10()
		{
			IPlayerOwner playerOwner = this.iPlayerOwner;
			if (((playerOwner != null) ? playerOwner.MovementContextAdapter : null) != null)
			{
				this.iPlayerOwner.MovementContextAdapter.EnterMountedState -= this.method_6;
				this.iPlayerOwner.MovementContextAdapter.ExitMountedState -= this.method_7;
			}
		}

		// Token: 0x0600B8CB RID: 47307 RVA: 0x001F192F File Offset: 0x001EFB2F
		public void OnDestroy()
		{
			this.Clear();
		}

		// Token: 0x0600B8CC RID: 47308 RVA: 0x001F1937 File Offset: 0x001EFB37
		public void OnUseProp(bool boolParam)
		{
		}

		// Token: 0x0600B8CD RID: 47309 RVA: 0x001F1939 File Offset: 0x001EFB39
		public void OnAddAmmoInChamber()
		{
		}

		// Token: 0x0600B8CE RID: 47310 RVA: 0x001F193B File Offset: 0x001EFB3B
		public void OnAddAmmoInMag()
		{
		}

		// Token: 0x0600B8CF RID: 47311 RVA: 0x001F193D File Offset: 0x001EFB3D
		public void OnArm()
		{
		}

		// Token: 0x0600B8D0 RID: 47312 RVA: 0x001F193F File Offset: 0x001EFB3F
		public void OnCook()
		{
		}

		// Token: 0x0600B8D1 RID: 47313 RVA: 0x001F1941 File Offset: 0x001EFB41
		public void OnDelAmmoChamber()
		{
		}

		// Token: 0x0600B8D2 RID: 47314 RVA: 0x001F1943 File Offset: 0x001EFB43
		public void OnDelAmmoFromMag()
		{
		}

		// Token: 0x0600B8D3 RID: 47315 RVA: 0x001F1945 File Offset: 0x001EFB45
		public void OnDisarm()
		{
		}

		// Token: 0x0600B8D4 RID: 47316 RVA: 0x001F1947 File Offset: 0x001EFB47
		public void OnFireEnd()
		{
		}

		// Token: 0x0600B8D5 RID: 47317 RVA: 0x001F1949 File Offset: 0x001EFB49
		public void OnFiringBullet()
		{
		}

		// Token: 0x0600B8D6 RID: 47318 RVA: 0x001F194B File Offset: 0x001EFB4B
		public void OnFoldOff()
		{
		}

		// Token: 0x0600B8D7 RID: 47319 RVA: 0x001F194D File Offset: 0x001EFB4D
		public void OnFoldOn()
		{
		}

		// Token: 0x0600B8D8 RID: 47320 RVA: 0x001F194F File Offset: 0x001EFB4F
		public void OnIdleStart()
		{
		}

		// Token: 0x0600B8D9 RID: 47321 RVA: 0x001F1951 File Offset: 0x001EFB51
		public void OnMalfunctionOff()
		{
		}

		// Token: 0x0600B8DA RID: 47322 RVA: 0x001F1953 File Offset: 0x001EFB53
		public void OnMagHide()
		{
		}

		// Token: 0x0600B8DB RID: 47323 RVA: 0x001F1955 File Offset: 0x001EFB55
		public void OnMagIn()
		{
		}

		// Token: 0x0600B8DC RID: 47324 RVA: 0x001F1957 File Offset: 0x001EFB57
		public void OnMagOut()
		{
		}

		// Token: 0x0600B8DD RID: 47325 RVA: 0x001F1959 File Offset: 0x001EFB59
		public void OnMagShow()
		{
		}

		// Token: 0x0600B8DE RID: 47326 RVA: 0x001F195B File Offset: 0x001EFB5B
		public void OnMessageName()
		{
		}

		// Token: 0x0600B8DF RID: 47327 RVA: 0x001F195D File Offset: 0x001EFB5D
		public void OnModChanged()
		{
		}

		// Token: 0x0600B8E0 RID: 47328 RVA: 0x001F195F File Offset: 0x001EFB5F
		public void OnOffBoltCatch()
		{
		}

		// Token: 0x0600B8E1 RID: 47329 RVA: 0x001F1961 File Offset: 0x001EFB61
		public void OnOnBoltCatch()
		{
		}

		// Token: 0x0600B8E2 RID: 47330 RVA: 0x001F1963 File Offset: 0x001EFB63
		public void OnPutMagToRig()
		{
		}

		// Token: 0x0600B8E3 RID: 47331 RVA: 0x001F1965 File Offset: 0x001EFB65
		public void OnRemoveShell()
		{
		}

		// Token: 0x0600B8E4 RID: 47332 RVA: 0x001F1967 File Offset: 0x001EFB67
		public void OnReplaceSecondMag()
		{
		}

		// Token: 0x0600B8E5 RID: 47333 RVA: 0x001F1969 File Offset: 0x001EFB69
		public void OnShellEject()
		{
		}

		// Token: 0x0600B8E6 RID: 47334 RVA: 0x001F196B File Offset: 0x001EFB6B
		public void OnShowAmmo(bool BoolParam)
		{
		}

		// Token: 0x0600B8E7 RID: 47335 RVA: 0x001F196D File Offset: 0x001EFB6D
		public void OnSliderOut()
		{
		}

		// Token: 0x0600B8E8 RID: 47336 RVA: 0x001F196F File Offset: 0x001EFB6F
		public void OnSound(string StringParam)
		{
		}

		// Token: 0x0600B8E9 RID: 47337 RVA: 0x001F1971 File Offset: 0x001EFB71
		public void OnSoundAtPoint(string StringParam)
		{
		}

		// Token: 0x0600B8EA RID: 47338 RVA: 0x001F1973 File Offset: 0x001EFB73
		public void OnStartUtilityOperation()
		{
		}

		// Token: 0x0600B8EB RID: 47339 RVA: 0x001F1975 File Offset: 0x001EFB75
		public void OnThirdAction(int IntParam)
		{
		}

		// Token: 0x0600B8EC RID: 47340 RVA: 0x001F1977 File Offset: 0x001EFB77
		public void OnUseSecondMagForReload()
		{
		}

		// Token: 0x0600B8ED RID: 47341 RVA: 0x001F1979 File Offset: 0x001EFB79
		public void OnWeapIn()
		{
		}

		// Token: 0x0600B8EE RID: 47342 RVA: 0x001F197B File Offset: 0x001EFB7B
		public void OnWeapOut()
		{
		}

		// Token: 0x0600B8EF RID: 47343 RVA: 0x001F197D File Offset: 0x001EFB7D
		public void OnBackpackDrop()
		{
		}

		// Token: 0x0600B8F0 RID: 47344 RVA: 0x001F197F File Offset: 0x001EFB7F
		public void OnComboPlanning()
		{
		}

		// Token: 0x0600B8F1 RID: 47345 RVA: 0x001F1981 File Offset: 0x001EFB81
		public void OnLauncherAppeared()
		{
		}

		// Token: 0x0600B8F2 RID: 47346 RVA: 0x001F1983 File Offset: 0x001EFB83
		public void OnLauncherDisappeared()
		{
		}

		// Token: 0x0600B8F3 RID: 47347 RVA: 0x001F1985 File Offset: 0x001EFB85
		public void OnShowMag()
		{
		}

		// Token: 0x0600B8F4 RID: 47348 RVA: 0x001F1987 File Offset: 0x001EFB87
		public void OnCurrentAnimStateEnded()
		{
		}

		// Token: 0x0600B8F5 RID: 47349 RVA: 0x001F1989 File Offset: 0x001EFB89
		public void OnSetActiveObject(int objectID)
		{
		}

		// Token: 0x0600B8F6 RID: 47350 RVA: 0x001F198B File Offset: 0x001EFB8B
		public void OnDeactivateObject(int objectID)
		{
		}

		// Token: 0x0600B8F7 RID: 47351 RVA: 0x001F198D File Offset: 0x001EFB8D
		public void ReloadTest()
		{
		}

		// Token: 0x0600B8F8 RID: 47352 RVA: 0x001F198F File Offset: 0x001EFB8F
		public void BipodOpen()
		{
			this.method_4();
		}

		// Token: 0x0600B8F9 RID: 47353 RVA: 0x001F1997 File Offset: 0x001EFB97
		public void BipodClose()
		{
			this.method_5();
		}

		// Token: 0x0600B8FA RID: 47354 RVA: 0x001F199F File Offset: 0x001EFB9F
		public void OutUse()
		{
		}

		// Token: 0x0600B8FB RID: 47355 RVA: 0x001F19A1 File Offset: 0x001EFBA1
		public void AimReady()
		{
		}

		// Token: 0x0600B8FC RID: 47356 RVA: 0x001F19A3 File Offset: 0x001EFBA3
		public void IdleReady()
		{
		}

		// Token: 0x0600B8FD RID: 47357 RVA: 0x001F19A5 File Offset: 0x001EFBA5
		public void DropWeapon()
		{
		}

		// Token: 0x04009482 RID: 38018
		private const float float_0 = 1f;

		// Token: 0x04009483 RID: 38019
		[SerializeField]
		private AudioMultipleClipContainer _bipodOpenSounds;

		// Token: 0x04009484 RID: 38020
		[SerializeField]
		private AudioMultipleClipContainer _bipodCloseSounds;

		// Token: 0x04009485 RID: 38021
		[SerializeField]
		private SurfaceSoundContainers _bipodMountSurfaceSounds;

		// Token: 0x04009486 RID: 38022
		private IPlayerOwner iPlayerOwner;

		// Token: 0x04009487 RID: 38023
		private FirearmsAnimator firearmsAnimator_0;

		// Token: 0x04009488 RID: 38024
		private IEnumerator ienumerator_0;
	}
}
