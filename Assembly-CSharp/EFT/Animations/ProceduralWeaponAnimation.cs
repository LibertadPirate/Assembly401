using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Animations.NewRecoil;
using EFT.CameraControl;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016DB RID: 5851
	public class ProceduralWeaponAnimation : MonoBehaviour
	{
		// Token: 0x17001D4D RID: 7501
		// (get) Token: 0x0600B7D5 RID: 47061 RVA: 0x001F0EA0 File Offset: 0x001EF0A0
		public bool Boolean_0
		{
			get
			{
				return this._leftStanceCurrentCurveValue > 0f;
			}
		}

		// Token: 0x17001D4E RID: 7502
		// (get) Token: 0x0600B7D6 RID: 47062 RVA: 0x001F0EAF File Offset: 0x001EF0AF
		public Vector3 VCameraTarget
		{
			get
			{
				return this._vCameraTarget;
			}
		}

		// Token: 0x17001D4F RID: 7503
		// (get) Token: 0x0600B7D7 RID: 47063 RVA: 0x001F0EB7 File Offset: 0x001EF0B7
		public float Single_0
		{
			get
			{
				return this.HandsContainer.FarPlane.Depth;
			}
		}

		// Token: 0x17001D50 RID: 7504
		// (get) Token: 0x0600B7D8 RID: 47064 RVA: 0x001F0EC9 File Offset: 0x001EF0C9
		public Vector3 ShotDirection
		{
			get
			{
				return this._shotDirection;
			}
		}

		// Token: 0x17001D51 RID: 7505
		// (get) Token: 0x0600B7D9 RID: 47065 RVA: 0x001F0ED1 File Offset: 0x001EF0D1
		public float Single_1
		{
			get
			{
				return Singleton<SharedGameSettingsClass>.Instance.Game.Settings.HeadBobbing;
			}
		}

		// Token: 0x140002F3 RID: 755
		// (add) Token: 0x0600B7DA RID: 47066 RVA: 0x005258D8 File Offset: 0x00523AD8
		// (remove) Token: 0x0600B7DB RID: 47067 RVA: 0x00525910 File Offset: 0x00523B10
		public event Action OnPreCollision;

		// Token: 0x17001D52 RID: 7506
		// (get) Token: 0x0600B7DC RID: 47068 RVA: 0x001F0EEC File Offset: 0x001EF0EC
		[CanBeNull]
		public SightComponent CurrentAimingMod
		{
			get
			{
				if (this.ScopeAimTransforms.Count <= 0)
				{
					return null;
				}
				return this.CurrentScope.Mod;
			}
		}

		// Token: 0x17001D53 RID: 7507
		// (get) Token: 0x0600B7DD RID: 47069 RVA: 0x001F0F09 File Offset: 0x001EF109
		public int AimIndex
		{
			get
			{
				if (this._firearmAnimationData == null)
				{
					return 0;
				}
				return this._firearmAnimationData.Weapon.AimIndex.Value;
			}
		}

		// Token: 0x17001D54 RID: 7508
		// (get) Token: 0x0600B7DE RID: 47070 RVA: 0x001F0F2A File Offset: 0x001EF12A
		public Transform AimPointParent
		{
			get
			{
				if (!this._crankRecoil)
				{
					return this.HandsContainer.WeaponRootAnim;
				}
				return this.HandsContainer.WeaponRoot;
			}
		}

		// Token: 0x17001D55 RID: 7509
		// (get) Token: 0x0600B7DF RID: 47071 RVA: 0x001F0F4B File Offset: 0x001EF14B
		public float AimingSpeed
		{
			get
			{
				return this._aimingSpeed;
			}
		}

		// Token: 0x17001D56 RID: 7510
		// (get) Token: 0x0600B7E0 RID: 47072 RVA: 0x001F0F53 File Offset: 0x001EF153
		public float AimSwayStrength
		{
			get
			{
				return this._aimSwayStrength;
			}
		}

		// Token: 0x17001D57 RID: 7511
		// (get) Token: 0x0600B7E1 RID: 47073 RVA: 0x001F0F5B File Offset: 0x001EF15B
		// (set) Token: 0x0600B7E2 RID: 47074 RVA: 0x001F0F63 File Offset: 0x001EF163
		public bool CrankRecoil
		{
			get
			{
				return this._crankRecoil;
			}
			set
			{
				this._crankRecoil = value;
			}
		}

		// Token: 0x17001D58 RID: 7512
		// (set) Token: 0x0600B7E3 RID: 47075 RVA: 0x001F0F6C File Offset: 0x001EF16C
		public bool WalkEffectorEnabled
		{
			set
			{
				if (value)
				{
					this.Mask |= EProceduralAnimationMask.Walking;
					return;
				}
				this.Mask &= ~EProceduralAnimationMask.Walking;
				this.Walk.OnStop();
			}
		}

		// Token: 0x17001D59 RID: 7513
		// (set) Token: 0x0600B7E4 RID: 47076 RVA: 0x001F0F9A File Offset: 0x001EF19A
		public bool DrawEffectorEnabled
		{
			set
			{
				if (value)
				{
					this.Mask |= EProceduralAnimationMask.DrawDown;
					return;
				}
				this.Mask &= ~EProceduralAnimationMask.DrawDown;
			}
		}

		// Token: 0x17001D5A RID: 7514
		// (set) Token: 0x0600B7E5 RID: 47077 RVA: 0x001F0FBE File Offset: 0x001EF1BE
		public bool HandShakeEffectorEnabled
		{
			set
			{
				if (value)
				{
					this.Mask |= EProceduralAnimationMask.HandShake;
					return;
				}
				this.Mask &= ~EProceduralAnimationMask.HandShake;
				this.HandShakeEffector.OnStop();
			}
		}

		// Token: 0x17001D5B RID: 7515
		// (get) Token: 0x0600B7E6 RID: 47078 RVA: 0x001F0FF3 File Offset: 0x001EF1F3
		public Vector3 Vector3_0
		{
			get
			{
				return new Vector3(1f, this._compensatoryScale, 1f);
			}
		}

		// Token: 0x17001D5C RID: 7516
		// (get) Token: 0x0600B7E7 RID: 47079 RVA: 0x001F100A File Offset: 0x001EF20A
		public float Single_2
		{
			get
			{
				return (float)Singleton<SharedGameSettingsClass>.Instance.Game.Settings.FieldOfView.Value;
			}
		}

		// Token: 0x17001D5D RID: 7517
		// (get) Token: 0x0600B7E8 RID: 47080 RVA: 0x001F1026 File Offset: 0x001EF226
		public BackendConfigSettingsClass.AimingConfiguration Aiming
		{
			get
			{
				return Singleton<BackendConfigSettingsClass>.Instance.Aiming;
			}
		}

		// Token: 0x17001D5E RID: 7518
		// (get) Token: 0x0600B7E9 RID: 47081 RVA: 0x001F1032 File Offset: 0x001EF232
		// (set) Token: 0x0600B7EA RID: 47082 RVA: 0x00525948 File Offset: 0x00523B48
		public bool Sprint
		{
			get
			{
				return this._sprinting;
			}
			set
			{
				this._sprinting = value;
				if (this.PointOfView == EPointOfView.FirstPerson)
				{
					CameraClass.Instance.SetFov(this._sprinting ? (this.Single_2 - 10f) : this.Single_2, (float)(this._sprinting ? 15 : 6), true);
				}
			}
		}

		// Token: 0x17001D5F RID: 7519
		// (get) Token: 0x0600B7EB RID: 47083 RVA: 0x001F103A File Offset: 0x001EF23A
		// (set) Token: 0x0600B7EC RID: 47084 RVA: 0x0052599C File Offset: 0x00523B9C
		public bool IsAiming
		{
			get
			{
				return this._isAiming && Mathf.Abs(this.BlindfireBlender.Target) < 1f;
			}
			set
			{
				this._isAiming = value;
				this.CameraSmoothBlender.ChangeValue(this.CameraSmoothSteady, 0f);
				if (this._aimSwayStrength > 0f)
				{
					this._aimSwayBlender.Value = 1f;
					this._aimSwayDirection = this._aimSwayStrength * this.IntensityByPoseLevel * new Vector3(UnityEngine.Random.Range(this.AimSwayMin.x, this.AimSwayMax.x), UnityEngine.Random.Range(this.AimSwayMin.y, this.AimSwayMax.y), UnityEngine.Random.Range(this.AimSwayMin.z, this.AimSwayMax.z));
				}
				if (this._isAiming && this._buffInfo.StiffDraw)
				{
					this.Breath.StiffUntill = Time.time + 3f;
				}
				this.method_23(false);
				if (this._isAiming)
				{
					this.method_13();
					this.method_14();
					this.method_2();
					return;
				}
				this.method_12();
			}
		}

		// Token: 0x17001D60 RID: 7520
		// (get) Token: 0x0600B7EE RID: 47086 RVA: 0x001F106D File Offset: 0x001EF26D
		// (set) Token: 0x0600B7ED RID: 47085 RVA: 0x001F105D File Offset: 0x001EF25D
		public int Pose
		{
			get
			{
				return this._pose;
			}
			set
			{
				this._pose = value;
				this.method_23(false);
			}
		}

		// Token: 0x17001D61 RID: 7521
		// (get) Token: 0x0600B7F0 RID: 47088 RVA: 0x001F107E File Offset: 0x001EF27E
		// (set) Token: 0x0600B7EF RID: 47087 RVA: 0x001F1075 File Offset: 0x001EF275
		public bool LeftStance
		{
			get
			{
				return this._isLeftStance;
			}
			set
			{
				this._isLeftStance = value;
			}
		}

		// Token: 0x17001D62 RID: 7522
		// (get) Token: 0x0600B7F2 RID: 47090 RVA: 0x001F108F File Offset: 0x001EF28F
		// (set) Token: 0x0600B7F1 RID: 47089 RVA: 0x001F1086 File Offset: 0x001EF286
		public bool IsMountedState { get; set; }

		// Token: 0x17001D63 RID: 7523
		// (get) Token: 0x0600B7F4 RID: 47092 RVA: 0x001F10A0 File Offset: 0x001EF2A0
		// (set) Token: 0x0600B7F3 RID: 47091 RVA: 0x001F1097 File Offset: 0x001EF297
		public bool IsVerticalMounting { get; set; }

		// Token: 0x17001D64 RID: 7524
		// (get) Token: 0x0600B7F6 RID: 47094 RVA: 0x001F10A8 File Offset: 0x001EF2A8
		// (set) Token: 0x0600B7F5 RID: 47093 RVA: 0x00525AA4 File Offset: 0x00523CA4
		public bool IsBipodUsed
		{
			get
			{
				return this._isBipodState;
			}
			set
			{
				this._isBipodState = value;
				NewRecoilShotEffect newRecoilShotEffect = this.Shootingg.CurrentRecoilEffect as NewRecoilShotEffect;
				if (newRecoilShotEffect != null)
				{
					newRecoilShotEffect.HandRotationRecoil.SetBipodMode(this._isBipodState);
				}
				BreathEffector breath = this.Breath;
				if (breath != null)
				{
					breath.SetBipod(value);
				}
				MotionEffector motionReact = this.MotionReact;
				if (motionReact == null)
				{
					return;
				}
				motionReact.SetBipod(value);
			}
		}

		// Token: 0x17001D65 RID: 7525
		// (get) Token: 0x0600B7F7 RID: 47095 RVA: 0x001F10B0 File Offset: 0x001EF2B0
		public float ExternalHeadRotation
		{
			get
			{
				return this.CustomEffector.PoseBlender.Value;
			}
		}

		// Token: 0x17001D66 RID: 7526
		// (get) Token: 0x0600B7F8 RID: 47096 RVA: 0x001F10C2 File Offset: 0x001EF2C2
		public float IntensityByPoseLevel
		{
			get
			{
				return this.Aiming.ProceduralIntensityByPose[this.Pose];
			}
		}

		// Token: 0x17001D67 RID: 7527
		// (get) Token: 0x0600B7F9 RID: 47097 RVA: 0x001F10DA File Offset: 0x001EF2DA
		public float IntensityByAiming
		{
			get
			{
				if (!this.IsAiming)
				{
					return 1f;
				}
				return this.Aiming.AimProceduralIntensity;
			}
		}

		// Token: 0x17001D68 RID: 7528
		// (get) Token: 0x0600B7FA RID: 47098 RVA: 0x001F10F5 File Offset: 0x001EF2F5
		// (set) Token: 0x0600B7FB RID: 47099 RVA: 0x001F10FD File Offset: 0x001EF2FD
		public EPointOfView PointOfView
		{
			get
			{
				return this._pointOfView;
			}
			set
			{
				this._pointOfView = value;
				this.TurnAway.PointOfView = value;
				this.method_1();
				if (!(this._strategy is GClass911) && !(this._strategy is GClass912))
				{
					this.SetStrategy(value);
				}
			}
		}

		// Token: 0x17001D69 RID: 7529
		// (get) Token: 0x0600B7FC RID: 47100 RVA: 0x001F1139 File Offset: 0x001EF339
		public bool FirstPersonPointOfView
		{
			get
			{
				return this.PointOfView.IsFirstPerson();
			}
		}

		// Token: 0x17001D6A RID: 7530
		// (get) Token: 0x0600B7FE RID: 47102 RVA: 0x001F1179 File Offset: 0x001EF379
		// (set) Token: 0x0600B7FD RID: 47101 RVA: 0x001F1146 File Offset: 0x001EF346
		public bool IsGrenadeLauncher
		{
			get
			{
				return this._isGrenadeMode;
			}
			set
			{
				if (this._isGrenadeMode == value)
				{
					return;
				}
				this._grenadeLauncherBlender.Target = (float)(value ? 1 : 0);
				this._isGrenadeMode = value;
				this.FindAimTransforms();
				this.method_23(false);
			}
		}

		// Token: 0x17001D6B RID: 7531
		// (get) Token: 0x0600B7FF RID: 47103 RVA: 0x001F1181 File Offset: 0x001EF381
		// (set) Token: 0x0600B800 RID: 47104 RVA: 0x001F1189 File Offset: 0x001EF389
		public bool OverlappingAllowsBlindfire { get; set; }

		// Token: 0x17001D6C RID: 7532
		// (get) Token: 0x0600B801 RID: 47105 RVA: 0x001F1192 File Offset: 0x001EF392
		public float Single_3
		{
			get
			{
				return (float)(this.OverlappingAllowsBlindfire ? 1 : 0);
			}
		}

		// Token: 0x17001D6D RID: 7533
		// (get) Token: 0x0600B802 RID: 47106 RVA: 0x001F11A1 File Offset: 0x001EF3A1
		public ProceduralWeaponAnimation.SightNBone CurrentScope
		{
			get
			{
				return this.ScopeAimTransforms[(this.ScopeAimTransforms.Count < 1) ? 0 : (this.AimIndex % this.ScopeAimTransforms.Count)];
			}
		}

		// Token: 0x17001D6E RID: 7534
		// (get) Token: 0x0600B803 RID: 47107 RVA: 0x001F11D1 File Offset: 0x001EF3D1
		// (set) Token: 0x0600B804 RID: 47108 RVA: 0x00525B00 File Offset: 0x00523D00
		public float Overweight
		{
			get
			{
				return this._overweight;
			}
			set
			{
				this._overweight = value;
				this.Breath.Overweight = value;
				this._overweightAimingMultiplier = Mathf.Lerp(1f, Singleton<BackendConfigSettingsClass>.Instance.Stamina.AimingSpeedMultiplier, value);
				this.Walk.Overweight = Mathf.Lerp(0f, Singleton<BackendConfigSettingsClass>.Instance.Stamina.WalkVisualEffectMultiplier, value);
			}
		}

		// Token: 0x17001D6F RID: 7535
		// (get) Token: 0x0600B806 RID: 47110 RVA: 0x001F11E8 File Offset: 0x001EF3E8
		// (set) Token: 0x0600B805 RID: 47109 RVA: 0x001F11D9 File Offset: 0x001EF3D9
		public bool TacticalReload
		{
			get
			{
				return this._tacticalReloadAvailable;
			}
			set
			{
				this._tacticalReloadAvailable = value;
				this.UpdateTacticalReload();
			}
		}

		// Token: 0x17001D70 RID: 7536
		// (get) Token: 0x0600B807 RID: 47111 RVA: 0x001F11F0 File Offset: 0x001EF3F0
		public float VisorStepFrequency
		{
			get
			{
				if (!(this._strategy is GClass911))
				{
					return this.Walk.StepFrequency;
				}
				return 0f;
			}
		}

		// Token: 0x17001D71 RID: 7537
		// (get) Token: 0x0600B808 RID: 47112 RVA: 0x001F1210 File Offset: 0x001EF410
		// (set) Token: 0x0600B809 RID: 47113 RVA: 0x001F1218 File Offset: 0x001EF418
		public bool ShotNeedsFovAdjustments { get; set; } = true;

		// Token: 0x0600B80A RID: 47114 RVA: 0x00525B68 File Offset: 0x00523D68
		public void Start()
		{
			SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
			this._fovEvent = instance.Game.Settings.FieldOfView.Subscribe(new Action<int>(this.method_0));
		}

		// Token: 0x0600B80B RID: 47115 RVA: 0x00525BA4 File Offset: 0x00523DA4
		public void method_0(int fov)
		{
			if (this.PointOfView == EPointOfView.FirstPerson && this._firearmAnimationData != null)
			{
				if (this.AimIndex < this.ScopeAimTransforms.Count && !this._firearmAnimationData.MouseLookControl)
				{
					float x = this.Single_2;
					if (this.IsAiming)
					{
						x = (this.CurrentScope.IsOptic ? 35f : (this.Single_2 - 15f));
					}
					CameraClass.Instance.SetFov(x, 1f, !this._isAiming);
				}
				this.method_1();
				return;
			}
		}

		// Token: 0x0600B80C RID: 47116 RVA: 0x001F1221 File Offset: 0x001EF421
		public void OnDestroy()
		{
			Action fovEvent = this._fovEvent;
			if (fovEvent == null)
			{
				return;
			}
			fovEvent();
		}

		// Token: 0x0600B80D RID: 47117 RVA: 0x00525C34 File Offset: 0x00523E34
		public void SetMountingData(bool isMounting, bool isVerticalMounting = false)
		{
			this.IsMountedState = isMounting;
			this.IsVerticalMounting = isVerticalMounting;
			NewRecoilShotEffect newRecoilShotEffect = this.Shootingg.CurrentRecoilEffect as NewRecoilShotEffect;
			if (newRecoilShotEffect != null)
			{
				newRecoilShotEffect.HandRotationRecoil.SetMountedMode(this.IsMountedState, isVerticalMounting);
			}
			this.Breath.SetMounting(isMounting, isVerticalMounting);
			this.MotionReact.SetMounting(isMounting && !isVerticalMounting);
			this.UpdateTacticalReload();
			this.UpdateWeaponVariables();
		}

		// Token: 0x0600B80E RID: 47118 RVA: 0x00525CA4 File Offset: 0x00523EA4
		public void method_1()
		{
			if (this.HandsContainer.WeaponRootAnim == null)
			{
				return;
			}
			if (this._optics == null || this._optics.Count == 0)
			{
				return;
			}
			bool flag = false;
			foreach (ProceduralWeaponAnimation.SightNBone sightNBone in this._optics)
			{
				if (this.IsAiming && this.FirstPersonPointOfView)
				{
					if (this.CurrentScope == sightNBone)
					{
						if (this.CurrentScope == sightNBone && this.CurrentScope.ScopePrefabCache != null)
						{
							for (int num = 0; num != this.CurrentScope.ScopePrefabCache.ModesCount; num++)
							{
								bool flag2 = this.CurrentScope.ScopePrefabCache.CurrentModeId == num;
								OpticSight opticSight = this.CurrentScope.ScopePrefabCache.GetOpticSight(num);
								if (!(opticSight == null))
								{
									opticSight.enabled = flag2;
									flag = (flag || flag2);
									opticSight.LensFade(!flag2);
								}
							}
							continue;
						}
						continue;
					}
				}
				ScopePrefabCache scopePrefabCache = sightNBone.ScopePrefabCache;
				for (int num2 = 0; num2 != scopePrefabCache.ModesCount; num2++)
				{
					OpticSight opticSight2 = scopePrefabCache.GetOpticSight(num2);
					if (!(opticSight2 == null))
					{
						bool flag3 = this.IsAiming && this.CurrentScope.ScopePrefabCache != null && this.CurrentScope.ScopePrefabCache.CurrentModOpticSight == opticSight2 && sightNBone.ScopePrefabCache == this.CurrentScope.ScopePrefabCache && num2 == this.CurrentScope.ScopePrefabCache.CurrentModeId;
						opticSight2.enabled = flag3;
						opticSight2.LensFade(!flag3);
					}
				}
			}
			if (flag)
			{
				return;
			}
			foreach (ProceduralWeaponAnimation.SightNBone sightNBone2 in this._optics)
			{
				if (sightNBone2.ScopePrefabCache.CurrentModIgnoreOpticsForCameraPlane)
				{
					sightNBone2.ScopePrefabCache.CurrentModOpticSight.enabled = true;
					sightNBone2.ScopePrefabCache.CurrentModOpticSight.LensFade(false);
				}
			}
		}

		// Token: 0x0600B80F RID: 47119 RVA: 0x001F1233 File Offset: 0x001EF433
		public void method_2()
		{
			this._updateCalibration = true;
		}

		// Token: 0x0600B810 RID: 47120 RVA: 0x001F123C File Offset: 0x001EF43C
		public void PreCalibrate()
		{
			if (this._updateCalibration)
			{
				this.CalculateLocalSightTarget();
			}
		}

		// Token: 0x0600B811 RID: 47121 RVA: 0x00525F1C File Offset: 0x0052411C
		public void Calibrate()
		{
			if (this._updateCalibration || (this._isAiming && this._compensatoryScale < 1f))
			{
				if (!this._adjustCollimatorsToTrajectory)
				{
					this.method_5(this._localCalibratePoint);
				}
				this.method_7(this._localCalibratePoint);
				this._updateCalibration = false;
			}
		}

		// Token: 0x0600B812 RID: 47122 RVA: 0x00525F70 File Offset: 0x00524170
		public void CalculateLocalSightTarget()
		{
			if (this._firearmAnimationData == null || this._firearmAnimationData.Weapon == null)
			{
				return;
			}
			SightComponent currentAimingMod = this.CurrentAimingMod;
			if (currentAimingMod == null)
			{
				return;
			}
			this._firearmAnimationData.Weapon.CreateOpticCalibrationPoints(currentAimingMod);
			if (currentAimingMod.HasOpticCalibrationPoints(currentAimingMod.SelectedScopeIndex))
			{
				this._localCalibratePoint = currentAimingMod.GetCurrentOpticCalibrationPoint();
				if (GamePlayerOwner.MyPlayer != null)
				{
					GamePlayerOwner.MyPlayer.ShowAmmoCountZeroingPanel(currentAimingMod.GetCurrentOpticCalibrationDistance().ToString() ?? "");
				}
				this.method_13();
				this.method_3((float)currentAimingMod.GetCurrentOpticCalibrationDistance());
			}
		}

		// Token: 0x0600B813 RID: 47123 RVA: 0x001F124C File Offset: 0x001EF44C
		public void method_3(float distance)
		{
			if (this.CurrentScope != null && !(this.CurrentScope.ScopePrefabCache == null))
			{
				this.CurrentScope.ScopePrefabCache.RotateToAngleByDistance(distance);
				return;
			}
		}

		// Token: 0x0600B814 RID: 47124 RVA: 0x00526010 File Offset: 0x00524210
		public Vector3 method_4(Vector3 point)
		{
			Quaternion rotation = Quaternion.Euler(90f, -this._targetScopeRotationDeg, 0f);
			Vector3 localScale = this.HandsContainer.Fireport.localScale;
			return this.HandsContainer.Fireport.position + this.HandsContainer.Fireport.TransformDirection(rotation * point);
		}

		// Token: 0x0600B815 RID: 47125 RVA: 0x00526074 File Offset: 0x00524274
		public void method_5(Vector3 point)
		{
			ScopePrefabCache scopePrefabCache = this.CurrentScope.ScopePrefabCache;
			if (!(scopePrefabCache == null) && scopePrefabCache.HasOptics)
			{
				point = this.method_4(point);
				scopePrefabCache.LookAt(point, this.HandsContainer.Fireport.forward);
				this.ShotNeedsFovAdjustments = false;
				return;
			}
		}

		// Token: 0x0600B816 RID: 47126 RVA: 0x005260C8 File Offset: 0x005242C8
		public void method_6(Vector3 point)
		{
			ProceduralWeaponAnimation.SightNBone currentScope = this.CurrentScope;
			ScopePrefabCache scopePrefabCache = currentScope.ScopePrefabCache;
			if (!(scopePrefabCache == null) && scopePrefabCache.HasOptics)
			{
				Vector3 position = currentScope.Bone.position;
				Vector3 localOpticCameraTarget = scopePrefabCache.GetLocalOpticCameraTarget(position);
				scopePrefabCache.LookAt(point, this.HandsContainer.Fireport.forward);
				Vector3 opticsWorldCameraPosition = scopePrefabCache.GetOpticsWorldCameraPosition(localOpticCameraTarget);
				this.ScopeAimTransforms[this.AimIndex].Bone.position = opticsWorldCameraPosition;
				this.ShotNeedsFovAdjustments = false;
				return;
			}
		}

		// Token: 0x0600B817 RID: 47127 RVA: 0x00526150 File Offset: 0x00524350
		public void method_7(Vector3 point)
		{
			ScopePrefabCache scopePrefabCache = this.CurrentScope.ScopePrefabCache;
			if (!(scopePrefabCache == null) && scopePrefabCache.HasCollimators)
			{
				point = this.method_4(point);
				if (scopePrefabCache.HasCollimators)
				{
					scopePrefabCache.LookAtCollimatorOnly(point, scopePrefabCache.GetLensTransformForward());
				}
				return;
			}
		}

		// Token: 0x0600B818 RID: 47128 RVA: 0x001F127B File Offset: 0x001EF47B
		public void OpticCalibrationSwitchUp()
		{
			this._strategy.OpticCalibration(this, true);
		}

		// Token: 0x0600B819 RID: 47129 RVA: 0x001F128A File Offset: 0x001EF48A
		public void OpticCalibrationSwitchDown()
		{
			this._strategy.OpticCalibration(this, false);
		}

		// Token: 0x0600B81A RID: 47130 RVA: 0x0052619C File Offset: 0x0052439C
		public void OpticCalibrationSwitch(bool isUp)
		{
			if (!this.IsAiming)
			{
				return;
			}
			if (this._firearmAnimationData.Weapon == null)
			{
				return;
			}
			SightComponent currentAimingMod = this.CurrentAimingMod;
			if (currentAimingMod == null || !currentAimingMod.HasOpticCalibrationPoints(currentAimingMod.SelectedScopeIndex))
			{
				return;
			}
			bool flag;
			if (isUp)
			{
				flag = currentAimingMod.OpticCalibrationPointUp();
			}
			else
			{
				flag = currentAimingMod.OpticCalibrationPointDown();
			}
			if (!flag)
			{
				return;
			}
			this.method_2();
		}

		// Token: 0x0600B81B RID: 47131 RVA: 0x001F1299 File Offset: 0x001EF499
		public void OnScopesModeUpdated()
		{
			this.method_23(false);
			this.method_2();
			this.method_22();
			this.method_20();
			this.method_12();
			this.method_13();
			this.method_14();
		}

		// Token: 0x0600B81C RID: 47132 RVA: 0x005261F8 File Offset: 0x005243F8
		public void ClearPreviousWeapon()
		{
			this.method_12();
			this._firearmAnimationData = null;
			this._shouldMoveWeaponCloser = false;
			this._swayStrength = 0.5f;
			this._displacementStr = 0.5f;
			this._updateCalibration = false;
			this.ShotNeedsFovAdjustments = true;
			this._adjustCollimatorsToTrajectory = false;
			this._hasPairOfIronSightTransforms = false;
			Action unbindScopeCycle = this._unbindScopeCycle;
			if (unbindScopeCycle == null)
			{
				return;
			}
			unbindScopeCycle();
		}

		// Token: 0x0600B81D RID: 47133 RVA: 0x0052625C File Offset: 0x0052445C
		public void method_8(GInterface200 firearms, IWeapon weapon, WeaponPrefab wp, SkillManager.GClass2250 buffInfo)
		{
			this._firearmAnimationData = firearms;
			this._firearmController = (firearms as Player.FirearmController);
			this._buffInfo = buffInfo;
			WeaponTemplate weaponTemplate = weapon.WeaponTemplate;
			this.Shootingg.method_0(weapon, buffInfo, firearms.Weapon, this._firearmController);
			this.Shootingg.NewShotRecoil.WeaponRecoil = new WeaponRecoil(weaponTemplate.WeaponRecoilSettings.Enable);
			this.Shootingg.NewShotRecoil.WeaponRecoil.Initialize(weaponTemplate.WeaponRecoilSettings.Values);
			OldRotationRecoilProcess oldRotationRecoilProcess = this.Shootingg.CurrentRecoilEffect.HandRotationRecoilEffect as OldRotationRecoilProcess;
			if (oldRotationRecoilProcess != null)
			{
				oldRotationRecoilProcess.ReturnSpeed = weaponTemplate.RecoilReturnSpeedHandRotation * this.Aiming.RecoilConvergenceMult;
				oldRotationRecoilProcess.Damping = this.Aiming.RecoilDamping;
			}
			else
			{
				NewRotationRecoilProcess newRotationRecoilProcess = this.Shootingg.CurrentRecoilEffect.HandRotationRecoilEffect as NewRotationRecoilProcess;
				if (newRotationRecoilProcess != null)
				{
					newRotationRecoilProcess.ReturnSpeed = weaponTemplate.RecoilReturnSpeedHandRotation * this.Aiming.RecoilConvergenceMult;
					newRotationRecoilProcess.Damping = weaponTemplate.RecoilDampingHandRotation;
					newRotationRecoilProcess.MountingReturnHandSpeedMultiplier = weaponTemplate.MountReturnSpeedHandMultiplier;
					if (this._firearmController != null && this._firearmController.HasBipod)
					{
						newRotationRecoilProcess.BipodReturnHandSpeedMultiplier = this._firearmController.Bipod.BipodReturnHandSpeedMultiplier;
					}
				}
			}
			this.HandsContainer.HandsPosition.Damping = this.Aiming.RecoilHandDamping;
			this.CrankRecoil = this.Aiming.RecoilCrank;
			if (this.Shootingg.CurrentRecoilEffect is OldRecoilShotEffect)
			{
				OldRecoilShotEffect oldRecoilShotEffect = this.Shootingg.CurrentRecoilEffect as OldRecoilShotEffect;
				oldRecoilShotEffect.HandRotationRecoil.SaveOriginalReturnSpeedCurveValues();
				oldRecoilShotEffect.HandRotationRecoil.SetReturnSpeedCurveScale(this.Aiming.RecoilScaling);
			}
			this.TacticalReloadStiffnes = weaponTemplate.TacticalReloadStiffnes;
			this.TacticalReloadPosition = weaponTemplate.TacticalReloadFixation;
			this.Breath.Delay = weaponTemplate.HipAccuracyRestorationDelay;
			this.Breath.AmplitudeGain.Speed = weaponTemplate.HipAccuracyRestorationSpeed;
			this.Breath.AmplitudeGainPerShot = weaponTemplate.HipInnaccuracyGain;
			this.Breath.MountingHorizontalOutOfBreathMultiplier = weaponTemplate.MountingHorizontalOutOfBreathMultiplier;
			this.Breath.MountingVerticalOutOfBreathMultiplier = weaponTemplate.MountingVerticalOutOfBreathMultiplier;
			this.MotionReact.BipodModifier = Singleton<BackendConfigSettingsClass>.Instance.MountingSettings.MovementSettings.MountingSwayFactorModifier;
			if (weaponTemplate.CameraSnap > 0f)
			{
				this.CameraSmoothRecoil = weaponTemplate.CameraSnap;
			}
			this.MountingCameraSmoothRecoilMultiplier = weaponTemplate.MountCameraSnapMultiplier;
			this.MountingCameraSpeed = Singleton<BackendConfigSettingsClass>.Instance.MountingSettings.MovementSettings.MountingCameraSpeed;
			this.UpdateBipodData();
			this.CameraSmoothBlender.Target = this.CameraSmoothSteady;
			if (wp != null)
			{
				this.HandsContainer.RotationCenter = weaponTemplate.RotationCenter;
				this.HandsContainer.RecoilPivot = weaponTemplate.RecoilCenter;
				this.HandsContainer.RotationCenterWoStock = weaponTemplate.RotationCenterNoStock;
				if (!(weapon is LauncherItemClass))
				{
					this.HandsContainer.MountingRotationCenter = weaponTemplate.MountingPosition;
				}
				this.IsBipodUsed = false;
				this.method_9(wp);
			}
			this.UpdateWeaponVariables();
			this.TurnAway.IsPistol = (firearms.Weapon is PistolItemClass);
			firearms.Weapon.RecalculateOpticCalibrationPoints();
		}

		// Token: 0x0600B81E RID: 47134 RVA: 0x00526588 File Offset: 0x00524788
		public void method_9(WeaponPrefab wp)
		{
			if (wp == null)
			{
				return;
			}
			this.HandsContainer.DefaultAimPlane = wp.DefaultAimPlane;
			this.HandsContainer.FarPlane = wp.FarPlane;
			this.HandsContainer.CustomAimPlanes = new WeaponPrefab.AimPlane[wp.CustomAimPlanes.Length + 1];
			this.HandsContainer.CustomAimPlanes[0] = wp.DefaultAimPlane;
			if (this.HandsContainer.CustomAimPlanes.Length > 1)
			{
				Array.Copy(wp.CustomAimPlanes, 0, this.HandsContainer.CustomAimPlanes, 1, wp.CustomAimPlanes.Length);
			}
		}

		// Token: 0x0600B81F RID: 47135 RVA: 0x00526620 File Offset: 0x00524820
		public void UpdateSwaySettings()
		{
			this.HandsContainer.SwaySpring._dampingRatio = Mathf.Lerp(EFTHardSettings.Instance.SWAY_DAMPING_NORMAL_DAMAGED.x, EFTHardSettings.Instance.SWAY_DAMPING_NORMAL_DAMAGED.y, this._swayFactor + this.Overweight);
			this.HandsContainer.SwaySpring._angularFrequency = Mathf.Lerp(EFTHardSettings.Instance.SWAY_FREQ_NORMAL_DAMAGED.x, EFTHardSettings.Instance.SWAY_FREQ_NORMAL_DAMAGED.y, this._swayFactor + this.Overweight);
		}

		// Token: 0x0600B820 RID: 47136 RVA: 0x005266B0 File Offset: 0x005248B0
		public void PhysicalConditionUpdated(EPhysicalCondition updated, EPhysicalCondition full)
		{
			bool flag = (full & EPhysicalCondition.LeftArmDamaged) > EPhysicalCondition.None;
			bool flag2 = (full & EPhysicalCondition.RightArmDamaged) > EPhysicalCondition.None;
			this._swayFactor = ((flag && flag2) ? 1f : ((flag || flag2) ? 0.5f : 0f));
			this.UpdateSwaySettings();
			this.Breath.Fracture = (flag || flag2);
			if ((full & EPhysicalCondition.OnPainkillers) != EPhysicalCondition.None)
			{
				this.Walk.CurrentWalkPreset = WalkEffector.EWalkPreset.normal;
				this.Breath.TremorOn = false;
				return;
			}
			this.Breath.TremorOn = ((full & EPhysicalCondition.Tremor) > EPhysicalCondition.None);
			this.Walk.CurrentWalkPreset = (((full & EPhysicalCondition.LeftLegDamaged) != EPhysicalCondition.None || (full & EPhysicalCondition.RightLegDamaged) != EPhysicalCondition.None) ? WalkEffector.EWalkPreset.lame : WalkEffector.EWalkPreset.normal);
		}

		// Token: 0x0600B821 RID: 47137 RVA: 0x00526750 File Offset: 0x00524950
		public void UpdateWeaponVariables()
		{
			this._shouldMoveWeaponCloser = false;
			if (this._firearmAnimationData != null && this._firearmAnimationData.Weapon != null)
			{
				this._firearmAnimationData.RecalculateErgonomic();
				Weapon weapon = this._firearmAnimationData.Weapon;
				this._adjustCollimatorsToTrajectory = weapon.Template.AdjustCollimatorsToTrajectory;
				this._ergonomicWeight = this._firearmAnimationData.ErgonomicWeight;
				float totalWeight = this._firearmAnimationData.Weapon.TotalWeight;
				float num = Mathf.Clamp01(this._firearmAnimationData.TotalErgonomics / 100f);
				float t = Mathf.InverseLerp(this.Aiming.LightWeight, this.Aiming.HeavyWeight, totalWeight);
				float a = Mathf.Lerp(this.Aiming.MaxTimeLight, this.Aiming.MaxTimeHeavy, t);
				float b = Mathf.Lerp(this.Aiming.MinTimeLight, this.Aiming.MinTimeHeavy, t);
				float t2 = (num < 0.25f) ? (0.25f + 3f * num * num) : (2f * num - num * num);
				this._aimingSpeed = 1f / Mathf.Lerp(a, b, t2) * (1f + this._buffInfo.AimSpeed);
				this._aimSwayBlender.Speed = this.SwayFalloff / this._aimingSpeed;
				this._aimSwayStrength = Mathf.InverseLerp(this.AimSwayStartsThreshold, this.AimSwayMaxThreshold, totalWeight * (1f - num));
				this.UpdateSwayFactors();
				this.CheckShouldMoveWeaponCloser();
				weapon.RecalculateOpticCalibrationPoints();
				this.Shootingg.OnWeaponParametersChanged();
				this.CameraToWeaponAngleSpeedRange = weapon.Template.CameraToWeaponAngleSpeedRange;
				this.CameraToWeaponAngleStep = weapon.Template.CameraToWeaponAngleStep;
				return;
			}
		}

		// Token: 0x0600B822 RID: 47138 RVA: 0x00526900 File Offset: 0x00524B00
		public void CheckShouldMoveWeaponCloser()
		{
			Weapon weapon = (this._firearmAnimationData != null) ? this._firearmAnimationData.Weapon : null;
			if (!this._isAiming && weapon != null && weapon.CompactHandling)
			{
				bool flag = false;
				IEnumerable<ProtrudableComponent> enumerable = Enumerable.Empty<ProtrudableComponent>();
				FoldableComponent foldableComponent;
				if (InteractionsHandlerClass.CanFold(weapon, out foldableComponent))
				{
					if (foldableComponent.FoldedSlot == null)
					{
						flag |= !foldableComponent.Folded;
					}
					else if (foldableComponent.FoldedSlot.ContainedItem != null)
					{
						enumerable = foldableComponent.FoldedSlot.ContainedItem.GetItemComponentsInChildren(true).ToArray<ProtrudableComponent>();
						bool flag2 = flag;
						bool flag3;
						if (!foldableComponent.Folded)
						{
							flag3 = enumerable.Any(new Func<ProtrudableComponent, bool>(ProceduralWeaponAnimation.Class2153.class2153_0.method_0));
						}
						else
						{
							flag3 = false;
						}
						flag = (flag2 || flag3);
					}
				}
				IEnumerable<ProtrudableComponent> source = weapon.GetItemComponentsInChildren(true).Except(enumerable);
				flag |= source.Any(new Func<ProtrudableComponent, bool>(ProceduralWeaponAnimation.Class2153.class2153_0.method_1));
				this._shouldMoveWeaponCloser = !flag;
				if (!EFTHardSettings.Instance.OFFSET_FOLDED_WEAPON)
				{
					this._shouldMoveWeaponCloser = false;
				}
				return;
			}
			this._shouldMoveWeaponCloser = false;
		}

		// Token: 0x0600B823 RID: 47139 RVA: 0x001F12C6 File Offset: 0x001EF4C6
		public void ManualSetVariables(float aimingSpeed, float aimSwayStrength, float overweight, float ergonomicWeight)
		{
			this._aimingSpeed = aimingSpeed;
			this._aimSwayBlender.Speed = this.SwayFalloff / this._aimingSpeed;
			this._aimSwayStrength = aimSwayStrength;
			this._overweight = overweight;
			this._ergonomicWeight = ergonomicWeight;
		}

		// Token: 0x0600B824 RID: 47140 RVA: 0x001F12FD File Offset: 0x001EF4FD
		public void SetLauncherWeaponBone(Transform weaponRoot, Transform propBone)
		{
			this._launcherWeaponRootBone = weaponRoot;
			this._launcherPropBone = propBone;
			this._launcherScope = TransformHelperClass.FindTransformRecursive(this._launcherWeaponRootBone, "weapon_sight", false);
			this._cachedUnderbarrelSightAngle = -85f;
		}

		// Token: 0x0600B825 RID: 47141 RVA: 0x00526A1C File Offset: 0x00524C1C
		public void UpdateWeaponBoneByLauncherWeaponBone()
		{
			this.HandsContainer.Weapon.transform.position = this._launcherPropBone.position;
			this.HandsContainer.Weapon.transform.rotation = this._launcherPropBone.rotation;
		}

		// Token: 0x0600B826 RID: 47142 RVA: 0x00526A6C File Offset: 0x00524C6C
		public void InitTransforms(TransformLinks hierarchy, GClass768 ccv = null)
		{
			Action unbindScopeCycle = this._unbindScopeCycle;
			if (unbindScopeCycle != null)
			{
				unbindScopeCycle();
			}
			if (this.FirstPersonPointOfView && !this.Sprint && CameraClass.Instance.Camera != null)
			{
				CameraClass.Instance.SetFov(this.Single_2, 2f, true);
			}
			this._rotationOffset = Quaternion.Euler(this.RotationCameraOffset);
			this._ccv = ccv;
			this.HandsContainer.TrackingTransform = hierarchy.Self;
			this.HandsContainer.CameraTransform = TransformHelperClass.FindTransformRecursive(this.CameraContainer.transform, "Cam", false);
			this.HandsContainer.WeaponRootAnim = hierarchy.GetTransform(ECharacterWeaponBones.Weapon_root_anim);
			this.HandsContainer.CameraAnimatedFP = hierarchy.GetTransform(ECharacterWeaponBones.Camera_animated);
			this.HandsContainer.WeaponRoot = hierarchy.GetTransform(ECharacterWeaponBones.Weapon_root);
			this.HandsContainer.Weapon = hierarchy.GetTransform(ECharacterWeaponBones.weapon);
			this.HandsContainer.Fireport = TransformHelperClass.FindTransformRecursive(this.HandsContainer.WeaponRootAnim, "fireport", false);
			this.MotionReact.Initialize(this.HandsContainer);
			this.ForceReact.Initialize(this.HandsContainer);
			this.Breath.SetShotEffector(this.Shootingg);
			this.Breath.Initialize(this.HandsContainer);
			this.Walk.Initialize(this.HandsContainer);
			this.Shootingg.Initialize(this.HandsContainer);
			this.TurnAway.Initialize(this.HandsContainer);
			this.CustomEffector.Initialize(this.HandsContainer);
			this.HandShakeEffector.SetShotEffector(this.Shootingg);
			this.HandShakeEffector.Initialize(this.HandsContainer);
			this.FindAimTransforms();
			if (this._firearmAnimationData != null)
			{
				this._unbindScopeCycle = this._firearmAnimationData.Weapon.AimIndex.Bind(new Action<int>(this.method_25));
			}
			this.HandsContainer.CameraTransform.localPosition = this.HandsContainer.CameraOffset + this._cameraByFOVOffset;
			this.Reset();
		}

		// Token: 0x0600B827 RID: 47143 RVA: 0x00526C84 File Offset: 0x00524E84
		public void FindMountingPoint(TransformLinks hierarchy)
		{
			if (!this.HandsContainer.MountingRotationCenter.Equals(Vector3.zero))
			{
				return;
			}
			Vector3 b = new Vector3(0.05f, -0.18f, 0.025f);
			Transform transform = hierarchy.GetTransform(ECharacterWeaponBones.weapon_L_hand_marker);
			this.HandsContainer.MountingRotationCenter = ((transform != null) ? (transform.localPosition + this.HandsContainer.WeaponRootAnim.localPosition + b) : Vector3.zero);
		}

		// Token: 0x0600B828 RID: 47144 RVA: 0x00526D04 File Offset: 0x00524F04
		public void FindBipodMountingPoint()
		{
			Transform transform = TransformHelperClass.FindTransformRecursive(this.HandsContainer.WeaponRootAnim, "bipod_ground", false);
			if (transform == null)
			{
				this.HandsContainer.MountingRotationCenterBipods = Vector3.zero;
				return;
			}
			Vector3 vector = transform.localPosition;
			Transform parent = transform.parent;
			while (parent != null && parent.parent != this.HandsContainer.WeaponRootAnim)
			{
				vector = parent.localRotation * vector + parent.localPosition;
				parent = parent.parent;
			}
			this.HandsContainer.MountingRotationCenterBipods = vector;
		}

		// Token: 0x0600B829 RID: 47145 RVA: 0x00526DA0 File Offset: 0x00524FA0
		public void UpdateBipodData()
		{
			if (this._firearmController != null && this._firearmController.HasBipod)
			{
				this.BipodCameraSmoothRecoilMultiplier = this._firearmController.Bipod.BipodCameraSnapMultiplier;
				this.Breath.BipodOutOfBreathMultiplier = this._firearmController.Bipod.BipodOutOfStaminaBreathMultiplier;
			}
		}

		// Token: 0x0600B82A RID: 47146 RVA: 0x00526DFC File Offset: 0x00524FFC
		public void FindAimTransformsWithoutSights()
		{
			Transform transform = TransformHelperClass.FindTransformRecursive(this.HandsContainer.WeaponRootAnim, "aim_camera", false);
			if (transform)
			{
				this.ScopeAimTransforms.Add(new ProceduralWeaponAnimation.SightNBone
				{
					Bone = transform,
					Mod = null,
					AlignIfAvailable = true
				});
			}
			this.method_22();
			this.method_20();
		}

		// Token: 0x0600B82B RID: 47147 RVA: 0x00526E5C File Offset: 0x0052505C
		public void FindUnderbarrelWeaponSight()
		{
			if (this._launcherWeaponRootBone == null)
			{
				return;
			}
			Transform transform = TransformHelperClass.FindTransformRecursive(this._launcherWeaponRootBone, "mod_aim_camera", false);
			if (transform)
			{
				this.ScopeAimTransforms.Add(new ProceduralWeaponAnimation.SightNBone
				{
					Bone = transform,
					Mod = null,
					AlignIfAvailable = true
				});
			}
		}

		// Token: 0x0600B82C RID: 47148 RVA: 0x001F132F File Offset: 0x001EF52F
		public void ResetScopeRotation()
		{
			this._targetScopeRotation = Quaternion.identity;
			this._targetScopeRotationDeg = 0f;
		}

		// Token: 0x0600B82D RID: 47149 RVA: 0x00526EB8 File Offset: 0x005250B8
		public void FindAimTransforms()
		{
			this.ScopeAimTransforms.Clear();
			this._bone0 = (this._bone1 = null);
			this.method_12();
			if (this._ccv == null)
			{
				return;
			}
			Slot[] array = this._ccv.ContainerBones.Keys.OfType<Slot>().Where(new Func<Slot, bool>(ProceduralWeaponAnimation.Class2153.class2153_0.method_2)).OrderBy(new Func<Slot, string>(ProceduralWeaponAnimation.Class2153.class2153_0.method_3)).ToArray<Slot>();
			bool flag = false;
			AutoFoldableSight[] componentsInChildren = this.HandsContainer.Weapon.GetComponentsInChildren<AutoFoldableSight>(true);
			if (this._isGrenadeMode)
			{
				this.method_10();
				return;
			}
			foreach (Slot slot in array)
			{
				if (!(slot.ContainedItem is IronSightItemClass) || slot.ParentItem is SightsItemClass)
				{
					Transform boneForSlot = this._ccv.GetBoneForSlot(slot);
					List<Transform> list = TransformHelperClass.smethod_4(boneForSlot, "mod_aim_camera", true, new string[]
					{
						"mod_scope"
					});
					ScopePrefabCache scopePrefabCache = null;
					try
					{
						scopePrefabCache = boneForSlot.GetChild(0).GetComponent<ScopePrefabCache>();
						goto IL_350;
					}
					catch (Exception)
					{
						Debug.LogError(string.Format("Failed find child bone for sight: {0}, weapon {1}, modBone: {2}, modeBoneParent: {3}", new object[]
						{
							slot,
							this._firearmAnimationData.Weapon.ShortName.Localized(null),
							boneForSlot.name,
							boneForSlot.parent.name
						}));
						goto IL_350;
					}
					goto IL_17C;
					IL_337:
					int num;
					if (num >= list.Count)
					{
						goto IL_345;
					}
					goto IL_17C;
					IL_350:
					num = 0;
					goto IL_337;
					IL_17C:
					ProceduralWeaponAnimation.Class2154 @class = new ProceduralWeaponAnimation.Class2154();
					@class.scope = list[num];
					ProceduralWeaponAnimation.SightNBone sightNBone = this.ScopeAimTransforms.FirstOrDefault(new Func<ProceduralWeaponAnimation.SightNBone, bool>(@class.method_0));
					if (sightNBone != null)
					{
						if (HandPoser.NumParents(@class.scope, boneForSlot, 0) < sightNBone.Depth)
						{
							sightNBone.Mod = slot.ContainedItem.GetItemComponent<SightComponent>();
						}
					}
					else if (@class.scope != null && this.method_16(@class.scope))
					{
						float num2 = 180f - TransformHelperClass.GetRotationRelativeToParent(this.HandsContainer.Weapon, @class.scope).eulerAngles.y;
						float leftStanceRotation = 190f - TransformHelperClass.GetRotationRelativeToParent(this.HandsContainer.Weapon, @class.scope).eulerAngles.y;
						if (Mathf.Abs(num2) < EFTHardSettings.Instance.SCOPE_ROTATION_THRESHOLD)
						{
							flag = true;
						}
						bool flag2 = scopePrefabCache != null && scopePrefabCache.IsOpticBone(@class.scope);
						float eyeGuardShift = 0f;
						if (flag2)
						{
							EyeGuardComponent eyeGuardComponent = slot.ContainedItem.GetItemComponentsInChildren(false).FirstOrDefault<EyeGuardComponent>();
							if (eyeGuardComponent != null)
							{
								eyeGuardShift = eyeGuardComponent.Template.ShiftsAimCamera;
							}
						}
						this.ScopeAimTransforms.Add(new ProceduralWeaponAnimation.SightNBone
						{
							Bone = @class.scope,
							Mod = slot.ContainedItem.GetItemComponent<SightComponent>(),
							Depth = HandPoser.NumParents(@class.scope, boneForSlot, 0),
							ScopePrefabCache = scopePrefabCache,
							Rotation = num2,
							LeftStanceRotation = leftStanceRotation,
							EyeGuardShift = eyeGuardShift,
							BoneRelatesToOptics = flag2
						});
					}
					num++;
					goto IL_337;
				}
				IL_345:;
			}
			foreach (AutoFoldableSight autoFoldableSight in componentsInChildren)
			{
				autoFoldableSight.gameObject.SetActive(autoFoldableSight.Mode == EAutoFoldableSightMode.On ^ flag);
			}
			if (!flag)
			{
				foreach (Slot slot2 in array.Where(new Func<Slot, bool>(ProceduralWeaponAnimation.Class2153.class2153_0.method_4)))
				{
					Transform transform = this._ccv.GetBoneForSlot(slot2).FindTransform("mod_aim_camera");
					if (!(transform == null) && this.method_16(transform))
					{
						this.ScopeAimTransforms.Add(new ProceduralWeaponAnimation.SightNBone
						{
							Bone = transform,
							Mod = slot2.ContainedItem.GetItemComponent<SightComponent>(),
							AlignIfAvailable = true
						});
						break;
					}
				}
				if (this.FirstPersonPointOfView)
				{
					this.method_15();
				}
			}
			if (this.ScopeAimTransforms.Count == 0)
			{
				Transform transform2 = TransformHelperClass.FindTransformRecursive(this.HandsContainer.WeaponRootAnim, "mod_aim_camera", false);
				if (transform2 && this.method_16(transform2))
				{
					this.ScopeAimTransforms.Add(new ProceduralWeaponAnimation.SightNBone
					{
						Bone = transform2,
						Mod = null,
						AlignIfAvailable = true
					});
				}
			}
			if (this.ScopeAimTransforms.Count == 0)
			{
				Transform transform3 = TransformHelperClass.FindTransformRecursive(this.HandsContainer.WeaponRootAnim, "aim_camera", false);
				if (transform3)
				{
					this.ScopeAimTransforms.Add(new ProceduralWeaponAnimation.SightNBone
					{
						Bone = transform3,
						Mod = null,
						AlignIfAvailable = true
					});
				}
			}
			if (this.ScopeAimTransforms.Count < 1)
			{
				string format = "{0} has zero available aim points ({1})";
				object[] array4 = new object[2];
				array4[0] = ((this._firearmAnimationData != null) ? this._firearmAnimationData.Weapon.ShortName.Localized(null) : "-");
				int num3 = 1;
				object obj;
				if (this._firearmAnimationData == null)
				{
					obj = "-";
				}
				else
				{
					obj = string.Join(", ", this._firearmAnimationData.Weapon.Mods.Select(new Func<Mod, string>(ProceduralWeaponAnimation.Class2153.class2153_0.method_5)).ToArray<string>());
				}
				array4[num3] = obj;
				Debug.LogErrorFormat(format, array4);
			}
			this.method_11();
		}

		// Token: 0x0600B82E RID: 47150 RVA: 0x001F1347 File Offset: 0x001EF547
		public void method_10()
		{
			this.FindUnderbarrelWeaponSight();
			this.method_11();
		}

		// Token: 0x0600B82F RID: 47151 RVA: 0x00527484 File Offset: 0x00525684
		public void method_11()
		{
			if (this.FirstPersonPointOfView)
			{
				this.method_22();
				this._optics.Clear();
				if (this.ScopeAimTransforms != null)
				{
					this._optics.AddRange(this.ScopeAimTransforms.Where(new Func<ProceduralWeaponAnimation.SightNBone, bool>(ProceduralWeaponAnimation.Class2153.class2153_0.method_6)));
				}
				this.method_20();
				this.method_1();
			}
			this.method_24();
			Action availableScopesChanged = this.AvailableScopesChanged;
			if (availableScopesChanged == null)
			{
				return;
			}
			availableScopesChanged();
		}

		// Token: 0x0600B830 RID: 47152 RVA: 0x001F1355 File Offset: 0x001EF555
		public void method_12()
		{
			this.ShotNeedsFovAdjustments = true;
			this._shotDirection = Vector3.down;
			this._cameraShiftToLineOfSight = Vector2.zero;
			this._lineOfSightDeltaAngle = 0f;
		}

		// Token: 0x0600B831 RID: 47153 RVA: 0x0052750C File Offset: 0x0052570C
		[ContextMenu("align collimator")]
		public void method_13()
		{
			if (!this._adjustCollimatorsToTrajectory)
			{
				return;
			}
			ProceduralWeaponAnimation.SightNBone currentScope = this.CurrentScope;
			if (currentScope == null || currentScope.IsOptic || currentScope.ScopePrefabCache == null || !currentScope.ScopePrefabCache.HasCollimators)
			{
				return;
			}
			Transform lensCenter = currentScope.ScopePrefabCache.GetLensCenter();
			Vector3 position = this.method_4(this._localCalibratePoint);
			Transform weapon = this.HandsContainer.Weapon;
			Vector3 vector = weapon.InverseTransformPoint(lensCenter.position);
			Vector3 vector2 = weapon.InverseTransformPoint(position);
			Vector3 vector3 = weapon.InverseTransformPoint(currentScope.Bone.position);
			Vector2 vector4 = new Vector2(-vector.y, vector.z);
			Vector2 vector5 = new Vector2(-vector2.y, vector2.z);
			Vector2 vector6 = new Vector2(-vector3.y, vector3.z);
			float num = vector5.y - vector4.y;
			float num2 = vector5.x - vector4.x;
			float num3 = Mathf.Atan(num / num2);
			this._lineOfSightDeltaAngle = num3 * 57.29578f;
			if (!this.FirstPersonPointOfView)
			{
				return;
			}
			Vector2 normalized = (vector4 - vector5).normalized;
			float d = vector4.x - vector6.x;
			Vector2 cameraShiftToLineOfSight = vector4 + normalized * d - vector6;
			this._cameraShiftToLineOfSight = cameraShiftToLineOfSight;
		}

		// Token: 0x0600B832 RID: 47154 RVA: 0x00527670 File Offset: 0x00525870
		public void method_14()
		{
			if (!this.CurrentScope.AlignIfAvailable)
			{
				return;
			}
			if (!(this._bone0 == null) && !(this._bone1 == null))
			{
				Transform weapon = this.HandsContainer.Weapon;
				Vector3 vector = weapon.InverseTransformPoint(this._bone0.position);
				Vector3 vector2 = weapon.InverseTransformPoint(this._bone1.position);
				Vector3 b = weapon.InverseTransformPoint(this._firearmAnimationData.CurrentFireport.position);
				Vector3 vector3 = weapon.InverseTransformPoint(this.CurrentScope.Bone.position);
				Vector2 vector4 = new Vector2(-vector.y, vector.z);
				Vector2 vector5 = new Vector2(-vector2.y, vector2.z);
				Vector2 vector6 = new Vector2(-vector3.y, vector3.z);
				float num = vector5.y - vector4.y;
				float num2 = vector5.x - vector4.x;
				float num3 = Mathf.Atan(num / num2);
				this._lineOfSightDeltaAngle = num3 * 57.29578f;
				Vector3 normalized = new Vector3(0f, num, num2).normalized;
				Vector3 localPosition = vector2 + normalized * (float)Mathf.Max(25, this._firearmAnimationData.Weapon.Template.IronSightRange) - b;
				Vector2 normalized2 = (vector4 - vector5).normalized;
				float d = vector4.x - vector6.x;
				Vector2 cameraShiftToLineOfSight = vector4 + normalized2 * d - vector6;
				this._cameraShiftToLineOfSight = cameraShiftToLineOfSight;
				this._shotDirection = this._firearmAnimationData.Weapon.CalculateShotDirectionForIron(localPosition, this._firearmAnimationData.Weapon.SpeedFactor, this._firearmAnimationData.Weapon.Template.IronSightRange);
				this.ShotNeedsFovAdjustments = true;
				return;
			}
		}

		// Token: 0x0600B833 RID: 47155 RVA: 0x00527858 File Offset: 0x00525A58
		[ContextMenu("Align")]
		public void method_15()
		{
			ProceduralWeaponAnimation.Class2155 @class = new ProceduralWeaponAnimation.Class2155();
			@class.c = this.HandsContainer.Weapon;
			this._bone0 = TransformHelperClass.smethod_4(@class.c, "mod_align_rear", true, Array.Empty<string>()).OrderByDescending(new Func<Transform, int>(@class.method_0)).FirstOrDefault<Transform>();
			this._bone1 = TransformHelperClass.smethod_4(@class.c, "mod_align_front", true, Array.Empty<string>()).OrderByDescending(new Func<Transform, int>(@class.method_1)).FirstOrDefault<Transform>();
			this._hasPairOfIronSightTransforms = (this._bone0 != null && this._bone1 != null);
		}

		// Token: 0x0600B834 RID: 47156 RVA: 0x00527904 File Offset: 0x00525B04
		public bool method_16(Transform t)
		{
			return Mathf.Abs(180f - TransformHelperClass.GetRotationRelativeToParent(this.HandsContainer.Weapon, t).eulerAngles.y) < 55f;
		}

		// Token: 0x0600B835 RID: 47157 RVA: 0x00527944 File Offset: 0x00525B44
		public void UpdateTacticalReload()
		{
			bool flag = (this.IsAiming && this.TacticalReload) || (this.IsMountedState && !this.IsVerticalMounting && this.IsBipodUsed);
			if (this._isT == flag)
			{
				return;
			}
			this._isT = flag;
			this._tacticalReload.Delay = (flag ? 0f : 0.2f);
			this._tacticalReload.Speed = (float)(flag ? 4 : 2);
			this._tacticalReload.Target = (float)(flag ? 1 : 0);
		}

		// Token: 0x0600B836 RID: 47158 RVA: 0x005279D0 File Offset: 0x00525BD0
		public void ZeroAdjustments()
		{
			this.PositionZeroSum.y = (this._shouldMoveWeaponCloser ? 0.05f : 0f);
			this.RotationZeroSum.y = this.SmoothedTilt * this.PossibleTilt;
			float value = this.BlindfireBlender.Value;
			if (Mathf.Abs(value) > 0f)
			{
				this._blindfireStrength = ((Mathf.Abs(this.Pitch) < 45f) ? 1f : ((90f - Mathf.Abs(this.Pitch)) / 45f));
				this.BlindFireEndPosition = ((value > 0f) ? this.BlindFireOffset : this.SideFireOffset);
				this.BlindFireEndPosition *= this._blindfireStrength;
			}
			else
			{
				this._blindFireRotation = Vector3.zero;
				this._blindFirePosition = Vector3.zero;
			}
			this.HandsContainer.HandsPosition.Zero = this.PositionZeroSum + this._blindfireStrength * this.Single_3 * this._blindFirePosition;
			this.HandsContainer.HandsRotation.Zero = this.RotationZeroSum;
		}

		// Token: 0x0600B837 RID: 47159 RVA: 0x00527AF8 File Offset: 0x00525CF8
		public void BlendAnimatorPose(float dt)
		{
			for (int i = this.ActiveBlends.Count - 1; i >= 0; i--)
			{
				ValueTuple<AnimatorPose, float, bool> valueTuple = this.ActiveBlends[i];
				AnimatorPose item = valueTuple.Item1;
				float num = valueTuple.Item2;
				bool item2 = valueTuple.Item3;
				dt *= this.WeaponFlipSpeed;
				num += (item2 ? dt : (-dt));
				if (num < 0f)
				{
					this.ActiveBlends.RemoveAt(i);
					this.method_17();
				}
				else
				{
					float d = item.Blend.Evaluate(num);
					this.HandsContainer.HandsPosition.Zero += item.Position * d;
					this.HandsContainer.HandsRotation.Zero += item.Rotation * d;
					this.ActiveBlends[i] = new ValueTuple<AnimatorPose, float, bool>(item, Mathf.Min(num, item.Blend.GetDuration()), item2);
				}
			}
		}

		// Token: 0x0600B838 RID: 47160 RVA: 0x001F137F File Offset: 0x001EF57F
		public void method_17()
		{
			this.CustomEffector.Aim = (this.IsAiming && this.ActiveBlends.Count < 1);
		}

		// Token: 0x0600B839 RID: 47161 RVA: 0x00527BFC File Offset: 0x00525DFC
		public void ApplyPosition()
		{
			this.HandsContainer.WeaponRootAnim.localPosition = this.HandsContainer.HandsPosition.Get() + this.Shootingg.CurrentRecoilEffect.GetHandPositionRecoil() + this.Shootingg.CurrentRecoilEffect.WeaponRecoilEffect.GetPositionRecoil();
			if (this.IsGrenadeLauncher)
			{
				this.UpdateWeaponBoneByLauncherWeaponBone();
			}
		}

		// Token: 0x0600B83A RID: 47162 RVA: 0x00527C68 File Offset: 0x00525E68
		public void ApplyStationaryWeaponPosition()
		{
			this.HandsContainer.WeaponRootAnim.localPosition += this.HandsContainer.HandsPosition.Get() + this.Shootingg.CurrentRecoilEffect.GetHandPositionRecoil();
		}

		// Token: 0x0600B83B RID: 47163 RVA: 0x00527CB8 File Offset: 0x00525EB8
		public void RotateAround(Transform t, Vector3 worldPivot, Vector3 rotation)
		{
			Quaternion rhs = Quaternion.Euler(0f, rotation.y, 0f);
			Quaternion rhs2 = Quaternion.Euler(rotation.x, 0f, rotation.z);
			Quaternion quaternion = this.HandsContainer.WeaponRootAnim.parent.rotation * rhs2 * rhs * t.localRotation;
			Quaternion rotation2 = quaternion * Quaternion.Inverse(t.rotation);
			Vector3 vector = t.position - worldPivot;
			vector = rotation2 * vector;
			t.SetPositionAndRotation(worldPivot + vector, quaternion);
		}

		// Token: 0x0600B83C RID: 47164 RVA: 0x00527D54 File Offset: 0x00525F54
		public void DeferredRotateWithCustomOrder(Transform t, Vector3 worldPivot, Vector3 rotation)
		{
			this._local = Quaternion.Euler(rotation.x, 0f, rotation.z) * Quaternion.Euler(0f, rotation.y, 0f) * this._local;
			Quaternion quaternion = this.HandsContainer.WeaponRootAnim.parent.rotation * this._local;
			Quaternion rotation2 = quaternion * Quaternion.Inverse(this._temporaryRotation);
			Vector3 vector = this._temporaryPosition - worldPivot;
			vector = rotation2 * vector;
			this._temporaryRotation = quaternion;
			this._temporaryPosition = worldPivot + vector;
		}

		// Token: 0x0600B83D RID: 47165 RVA: 0x00527DFC File Offset: 0x00525FFC
		public void DeferredRotate(Transform t, Vector3 worldPivot, Vector3 rotation)
		{
			Quaternion quaternion = Quaternion.Euler(rotation);
			Quaternion temporaryRotation = quaternion * this._temporaryRotation;
			Vector3 vector = this._temporaryPosition - worldPivot;
			vector = quaternion * vector;
			this._temporaryRotation = temporaryRotation;
			this._temporaryPosition = worldPivot + vector;
		}

		// Token: 0x0600B83E RID: 47166 RVA: 0x00527E44 File Offset: 0x00526044
		public void ApplyComplexRotation(float dt)
		{
			Vector3 vector = this.HandsContainer.HandsRotation.Get();
			Vector3 value = this.HandsContainer.SwaySpring.Value;
			vector += this._displacementStr * (this._isAiming ? this.AimingDisplacementStr : 1f) * new Vector3(value.x, 0f, value.z);
			vector += value;
			Vector3 position = this.IsMountedState ? ((!this.IsBipodUsed || this.IsVerticalMounting) ? this.HandsContainer.MountingRotationCenter : this.HandsContainer.MountingRotationCenterBipods) : (this._shouldMoveWeaponCloser ? this.HandsContainer.RotationCenterWoStock : this.HandsContainer.RotationCenter);
			Vector3 worldPivot = this.HandsContainer.WeaponRootAnim.TransformPoint(position);
			this._temporaryPosition = this.HandsContainer.WeaponRootAnim.position;
			this._local = this.HandsContainer.WeaponRootAnim.localRotation;
			this._temporaryRotation = this.HandsContainer.WeaponRootAnim.rotation;
			this.DeferredRotateWithCustomOrder(this.HandsContainer.WeaponRootAnim, worldPivot, vector);
			Vector3 vector2 = this.Shootingg.CurrentRecoilEffect.GetHandRotationRecoil();
			vector2 += this.Shootingg.CurrentRecoilEffect.WeaponRecoilEffect.GetRotationRecoil();
			if (vector2.magnitude > 1E-45f)
			{
				if (this._compensatoryScale < 1f && this.ShotNeedsFovAdjustments)
				{
					vector2.x = Mathf.Atan(Mathf.Tan(vector2.x * 0.017453292f) * this._compensatoryScale) * 57.29578f;
					vector2.z = Mathf.Atan(Mathf.Tan(vector2.z * 0.017453292f) * this._compensatoryScale) * 57.29578f;
				}
				Vector3 worldPivot2 = this._temporaryPosition + this._temporaryRotation * (this.IsMountedState ? ((!this.IsBipodUsed || this.IsVerticalMounting) ? this.HandsContainer.MountingRotationCenter : this.HandsContainer.MountingRotationCenterBipods) : this.HandsContainer.RecoilPivot);
				this.DeferredRotate(this.HandsContainer.WeaponRootAnim, worldPivot2, this._temporaryRotation * vector2);
			}
			this.ApplyAimingAlignment(dt);
			this._scopeRotation = Quaternion.Lerp(this._scopeRotation, this.IsAiming ? this._targetScopeRotation : Quaternion.identity, this.CameraSmoothTime * this._aimingSpeed * dt);
			this.HandsContainer.WeaponRootAnim.SetPositionAndRotation(this._temporaryPosition, this._temporaryRotation * this._scopeRotation);
		}

		// Token: 0x0600B83F RID: 47167 RVA: 0x005280F8 File Offset: 0x005262F8
		public void ApplyAimingAlignment(float dt)
		{
			if (this._adjustCollimatorsToTrajectory || this._hasPairOfIronSightTransforms)
			{
				this._currentLineOfSightDeltaAngle = Mathf.Lerp(this._currentLineOfSightDeltaAngle, this._isAiming ? this._lineOfSightDeltaAngle : 0f, dt * 5f);
				if (Mathf.Abs(this._currentLineOfSightDeltaAngle) > 0.002f)
				{
					this.DeferredRotate(this.HandsContainer.WeaponRootAnim, this.HandsContainer.Fireport.position, this._temporaryRotation * new Vector3(this._currentLineOfSightDeltaAngle, 0f, 0f));
				}
			}
		}

		// Token: 0x0600B840 RID: 47168 RVA: 0x00528198 File Offset: 0x00526398
		public void ApplySimpleRotation(float dt)
		{
			this._temporaryPosition = this.HandsContainer.WeaponRootAnim.position;
			this._local = this.HandsContainer.WeaponRootAnim.localRotation;
			this._temporaryRotation = this.HandsContainer.WeaponRootAnim.rotation;
			Vector3 worldPivot = this.HandsContainer.WeaponRootAnim.TransformPoint(this.IsMountedState ? ((!this.IsBipodUsed || this.IsVerticalMounting) ? this.HandsContainer.MountingRotationCenter : this.HandsContainer.MountingRotationCenterBipods) : this.HandsContainer.RecoilPivot);
			Vector3 rotation = this.HandsContainer.HandsRotation.Get();
			this.DeferredRotateWithCustomOrder(this.HandsContainer.WeaponRootAnim, worldPivot, rotation);
			this.ApplyAimingAlignment(dt);
			this._scopeRotation = Quaternion.Lerp(this._scopeRotation, this.IsAiming ? this._targetScopeRotation : Quaternion.identity, this.CameraSmoothTime * this._aimingSpeed * dt);
			this.HandsContainer.WeaponRootAnim.SetPositionAndRotation(this._temporaryPosition, this._temporaryRotation * this._scopeRotation);
		}

		// Token: 0x0600B841 RID: 47169 RVA: 0x005282BC File Offset: 0x005264BC
		public void ApplyTacticalReloadTransformations()
		{
			float value = this._tacticalReload.Value;
			if (value <= Mathf.Epsilon)
			{
				return;
			}
			Transform weapon = this.HandsContainer.Weapon;
			Quaternion localRotation = weapon.localRotation;
			Vector3 vector = weapon.localPosition;
			Vector3 a = vector;
			float x = Mathf.Lerp((localRotation.eulerAngles.x > 180f) ? (localRotation.eulerAngles.x - 360f) : localRotation.eulerAngles.x, 0f, this.TacticalReloadStiffnes.x * value);
			float angle = Mathf.Lerp((localRotation.eulerAngles.y > 180f) ? (localRotation.eulerAngles.y - 360f) : localRotation.eulerAngles.y, 0f, this.TacticalReloadStiffnes.y * value);
			float z = Mathf.Lerp((localRotation.eulerAngles.z > 180f) ? (localRotation.eulerAngles.z - 360f) : localRotation.eulerAngles.z, 0f, this.TacticalReloadStiffnes.z * value);
			weapon.localRotation = Quaternion.Euler(x, 0f, z);
			vector = Vector3.Lerp(vector, Vector3.zero, this.TacticalReloadPosition * value);
			weapon.localPosition = vector;
			Vector3 point = this.HandsContainer.WeaponRootAnim.TransformPoint(new Vector3(0f, 0f, (this.IsMountedState ? ((!this.IsBipodUsed || this.IsVerticalMounting) ? this.HandsContainer.MountingRotationCenter.z : this.HandsContainer.MountingRotationCenterBipods.z) : this.HandsContainer.RecoilPivot.z) * value));
			weapon.RotateAround(point, weapon.parent.transform.up, angle);
			weapon.localPosition = Vector3.Lerp(a, weapon.localPosition, value);
		}

		// Token: 0x0600B842 RID: 47170 RVA: 0x005284AC File Offset: 0x005266AC
		public void AvoidObstacles()
		{
			Action onPreCollision = this.OnPreCollision;
			if (onPreCollision != null)
			{
				onPreCollision();
			}
			if (this.TurnAway.IsDirty)
			{
				this.HandsContainer.WeaponRootAnim.localPosition += this.TurnAway.Position;
				if (!this.IsMountedState)
				{
					this.HandsContainer.WeaponRootAnim.RotateAround(this.HandsContainer.WeaponRootAnim.TransformPoint(new Vector3(0f, -0.2f, 0f)), this.TurnAway.Rotation);
				}
			}
			this.Offset = this.HandsContainer.WeaponRootAnim.localPosition;
		}

		// Token: 0x0600B843 RID: 47171 RVA: 0x0052855C File Offset: 0x0052675C
		public void SetStrategy(EPointOfView pointOfView)
		{
			GInterface38 strategy;
			if (!pointOfView.IsFirstPerson())
			{
				GInterface38 ginterface = new GClass910();
				strategy = ginterface;
			}
			else
			{
				GInterface38 ginterface = new GClass909();
				strategy = ginterface;
			}
			this.SetStrategy(strategy);
		}

		// Token: 0x0600B844 RID: 47172 RVA: 0x001F13A5 File Offset: 0x001EF5A5
		public void SetStrategy(GInterface38 strategy)
		{
			this._strategy = strategy;
		}

		// Token: 0x0600B845 RID: 47173 RVA: 0x001F13AE File Offset: 0x001EF5AE
		public void SetHeadRotation(Vector3 headRot)
		{
			this._headRotationVec = headRot;
		}

		// Token: 0x0600B846 RID: 47174 RVA: 0x001F13B7 File Offset: 0x001EF5B7
		public Vector3 GetHeadRotation()
		{
			return new Vector3(this._headRotationVec.y, 0f, -this._headRotationVec.x);
		}

		// Token: 0x0600B847 RID: 47175 RVA: 0x00528588 File Offset: 0x00526788
		public void StationaryCamera(float dt)
		{
			if (!this.HandsContainer.WeaponRootAnim)
			{
				return;
			}
			if (this.IsAiming)
			{
				this._vCameraTarget = this.HandsContainer.CameraTransform.parent.InverseTransformPoint(this.CurrentScope.Bone.position);
				this._vCameraTarget.z = this._vCameraTarget.z + this._cameraShiftToLineOfSight.x;
				this._vCameraTarget.y = this._vCameraTarget.y + this._cameraShiftToLineOfSight.y;
			}
			else
			{
				Vector3 position = this.HandsContainer.WeaponRoot.parent.TransformPoint(this.HandsContainer.CameraOffset);
				this._vCameraTarget = this.HandsContainer.CameraTransform.parent.InverseTransformPoint(position);
			}
			Vector3 localPosition = this.HandsContainer.CameraTransform.localPosition;
			Vector2 a = new Vector2(localPosition.x, localPosition.y);
			Vector2 b = new Vector2(this._vCameraTarget.x, this._vCameraTarget.y);
			float num = this._aimingSpeed * this.CameraSmoothBlender.Value * dt;
			Vector2 vector = Vector2.Lerp(a, b, num);
			float z = Mathf.Lerp(localPosition.z, this._vCameraTarget.z, num / 4f);
			Vector3 localPosition2 = new Vector3(vector.x, vector.y, z) + this.HandsContainer.CameraPosition.GetRelative();
			this.HandsContainer.CameraTransform.localPosition = localPosition2;
			Quaternion lhs = this.HandsContainer.CameraAnimatedFP.localRotation * this.HandsContainer.CameraAnimatedTP.localRotation;
			this.HandsContainer.CameraTransform.localRotation = lhs * Quaternion.Euler(this.HandsContainer.CameraRotation.Get() + this._headRotationVec) * this._rotationOffset;
		}

		// Token: 0x0600B848 RID: 47176 RVA: 0x00528770 File Offset: 0x00526970
		public void MountedWeaponCamera(float dt)
		{
			if (!this.HandsContainer.WeaponRootAnim)
			{
				return;
			}
			this.HandsContainer.CameraRotation.Zero = new Vector3(0f, 0f, this.SmoothedTilt * this.PossibleTilt);
			Vector3 vector = this.HandsContainer.WeaponRoot.parent.TransformPoint(this.HandsContainer.CameraOffset);
			vector = this.HandsContainer.CameraTransform.parent.InverseTransformPoint(vector);
			Vector3 vector2 = this.HandsContainer.CameraTransform.parent.InverseTransformPoint(this._currentTargetScopeBonePos);
			if (this._currentAimingPlane != null)
			{
				Transform aimPointParent = this.AimPointParent;
				Matrix4x4 matrix4x = Matrix4x4.TRS(aimPointParent.position, aimPointParent.rotation, this.Vector3_0);
				float num = Mathf.Min(this._currentAimingPlane.Depth, this._farPlane.Depth - this.HandsContainer.Weapon.localPosition.y);
				this._localAimShift.y = (this._crankRecoil ? (-num + this.PositionZeroSum.y * 2f) : (-num));
				Vector3 point = matrix4x.MultiplyPoint3x4(this._localAimShift);
				Transform parent = this.HandsContainer.CameraTransform.parent;
				matrix4x = Matrix4x4.TRS(parent.position, parent.rotation, this.Vector3_0).inverse;
				if (this.method_18())
				{
					Vector3 direction = this.CurrentScope.Bone.forward * -1f;
					if (this.CurrentScope.Bone.name == "aim_camera")
					{
						direction = this.CurrentScope.Bone.up * -1f;
					}
					Vector3 vector3 = this.HandsContainer.WeaponRoot.parent.InverseTransformDirection(direction);
					float num2 = matrix4x.MultiplyPoint3x4(point).z + this._fovCompensatoryDistance + this._cameraShiftToLineOfSight.x;
					if (!this.IsMountedState)
					{
						num2 -= this.TurnAway.Position.y;
					}
					float d = num2 - vector2.z;
					vector2 += vector3.normalized * d;
				}
				else
				{
					vector2.z = matrix4x.MultiplyPoint3x4(point).z + this._fovCompensatoryDistance + this._cameraShiftToLineOfSight.x;
					if (!this.IsMountedState)
					{
						vector2.z -= this.TurnAway.Position.y;
					}
				}
			}
			vector2.y += this._cameraShiftToLineOfSight.y;
			this._vCameraTarget = Vector3.Lerp(vector, vector2, this._aimingWeight);
			Vector3 localPosition = this.HandsContainer.CameraTransform.localPosition;
			Vector2 a = new Vector2(localPosition.x, localPosition.y);
			Vector2 b = new Vector2(this._vCameraTarget.x, this._vCameraTarget.y);
			float mountingCameraSpeed = this.MountingCameraSpeed;
			Vector2 vector4 = Vector2.Lerp(a, b, dt * mountingCameraSpeed);
			float num3 = this.IsAiming ? (1f + this.HandsContainer.HandsPosition.GetRelative().y * 100f + this.TurnAway.Position.y * 10f) : this.CameraSmoothOut;
			float num4 = this.CameraSmoothTime * dt;
			float z = Mathf.Lerp(localPosition.z, this._vCameraTarget.z, num4 * num3 * mountingCameraSpeed);
			Vector3 localPosition2 = new Vector3(vector4.x, vector4.y, z) + this.HandsContainer.CameraPosition.GetRelative();
			if (this._aimSwayStrength > 0f)
			{
				float value = this._aimSwayBlender.Value;
				if (this.IsAiming && value > 0f)
				{
					this.HandsContainer.SwaySpring.ApplyVelocity(this._aimSwayDirection * value);
				}
			}
			this.HandsContainer.CameraTransform.localPosition = localPosition2;
			Quaternion lhs = this.HandsContainer.CameraAnimatedFP.localRotation * this.HandsContainer.CameraAnimatedTP.localRotation;
			this.HandsContainer.CameraTransform.localRotation = lhs * Quaternion.Euler(this.HandsContainer.CameraRotation.Get() + this._headRotationVec) * this._rotationOffset;
			this.method_19(dt);
			this.HandsContainer.CameraTransform.localEulerAngles += this.Shootingg.CurrentRecoilEffect.GetCameraRotationRecoil() + this.Shootingg.CurrentRecoilEffect.WeaponRecoilEffect.GetCameraRotationRecoil();
		}

		// Token: 0x0600B849 RID: 47177 RVA: 0x00528C34 File Offset: 0x00526E34
		public void AdjustOpticsPAG17()
		{
			if (Math.Abs(this.Pitch - this._previousPitch) > 0.1f)
			{
				GamePlayerOwner.MyPlayer.ShowAmmoCountZeroingPanel(string.Format("{0:F1} | {1:F1}M", -this.Pitch, this._agsDeltaHeight));
				this._previousPitch = this.Pitch;
			}
			if (!this.IsAiming)
			{
				return;
			}
			float num = this.HandsContainer.Fireport.position.y - this.HandsContainer.RootJoint.position.y;
			float num2 = 0f;
			Vector3 prediction = this._firearmAnimationData.Weapon.ZeroLevelPosition(-this.HandsContainer.Fireport.up, this.HandsContainer.Fireport.position, num + this._agsDeltaHeight, out num2);
			if (num2 > 0f)
			{
				this._prediction = prediction;
				this.method_6(this._prediction);
			}
		}

		// Token: 0x0600B84A RID: 47178 RVA: 0x00528D28 File Offset: 0x00526F28
		public void CalculateCameraPosition()
		{
			if (!this.HandsContainer.WeaponRootAnim)
			{
				return;
			}
			Vector3 a = (this.BlindfireBlender.Value > 0f) ? (this.BlindFireCamera * Mathf.Abs(this.BlindfireBlender.Value / 2f)) : (this.SideFireCamera * Mathf.Abs(this.BlindfireBlender.Value / 2f));
			this.HandsContainer.CameraRotation.Zero = new Vector3(0f, 0f, this.SmoothedTilt * this.PossibleTilt) + a * this._blindfireStrength;
			Vector3 vector = Vector3.zero;
			foreach (ValueTuple<AnimatorPose, float, bool> valueTuple in this.ActiveBlends)
			{
				float d = valueTuple.Item1.Blend.Evaluate(valueTuple.Item2);
				vector += valueTuple.Item1.CameraPosition * d;
				this.HandsContainer.CameraRotation.Zero += valueTuple.Item1.CameraRotation * d;
			}
			if (this.IsAiming && Mathf.Approximately(this.BlindfireBlender.Value, 0f) && this.ScopeAimTransforms.Count > 0)
			{
				if (this._tacticalReload.Value > Mathf.Epsilon)
				{
					this._vCameraTarget = this._rotation90deg * TransformHelperClass.GetPositionRelativeToParent(this.HandsContainer.Weapon, this.CurrentScope.Bone) + this.HandsContainer.WeaponRoot.localPosition + this._rotation90deg * this.HandsContainer.WeaponRootAnim.localPosition;
				}
				else
				{
					this._vCameraTarget = this.HandsContainer.WeaponRoot.parent.InverseTransformPoint(this.CurrentScope.Bone.position);
				}
				if (this._currentAimingPlane != null)
				{
					Transform aimPointParent = this.AimPointParent;
					Matrix4x4 matrix4x = Matrix4x4.TRS(aimPointParent.position, aimPointParent.rotation, this.Vector3_0);
					float num = Mathf.Min(this._currentAimingPlane.Depth, this._farPlane.Depth - this.HandsContainer.Weapon.localPosition.y);
					this._localAimShift.y = (this._crankRecoil ? (-num + this.PositionZeroSum.y * 2f) : (-num));
					Vector3 point = matrix4x.MultiplyPoint3x4(this._localAimShift);
					Transform parent = this.HandsContainer.WeaponRoot.parent;
					if (this._firearmAnimationData != null && this._leftStanceCurrentCurveValue > 0f)
					{
						parent = this.HandsContainer.CameraTransform.parent;
					}
					matrix4x = Matrix4x4.TRS(parent.position, parent.rotation, this.Vector3_0).inverse;
					if (this.method_18())
					{
						Vector3 direction = this.CurrentScope.Bone.forward * -1f;
						if (this.CurrentScope.Bone.name == "aim_camera")
						{
							direction = this.CurrentScope.Bone.up * -1f;
						}
						Vector3 vector2 = this.HandsContainer.WeaponRoot.parent.InverseTransformDirection(direction);
						float d2 = matrix4x.MultiplyPoint3x4(point).z + this._fovCompensatoryDistance - this.TurnAway.Position.y + this._cameraShiftToLineOfSight.x - this._vCameraTarget.z;
						Vector3 vCameraTarget = this._vCameraTarget + vector2.normalized * d2;
						this._vCameraTarget = vCameraTarget;
					}
					else
					{
						this._vCameraTarget.z = matrix4x.MultiplyPoint3x4(point).z + this._fovCompensatoryDistance - this.TurnAway.Position.y + this._cameraShiftToLineOfSight.x;
					}
				}
				this._vCameraTarget.y = this._vCameraTarget.y + this._cameraShiftToLineOfSight.y;
				if (this.Boolean_0)
				{
					this._vCameraTarget.z = this._vCameraTarget.z + this._aimLeftStanceAdditionalOffset * (1f - this._compensatoryScale);
				}
				this._vCameraTarget += this.vector;
				return;
			}
			this._vCameraTarget = this.HandsContainer.CameraOffset + this._cameraByFOVOffset + this.TurnAway.CameraShift;
			this._vCameraTarget = ((this._animatorPoseBlend > 0f) ? (this._vCameraTarget + vector) : this._vCameraTarget);
		}

		// Token: 0x0600B84B RID: 47179 RVA: 0x001F13DA File Offset: 0x001EF5DA
		public bool method_18()
		{
			return this._firearmController != null && this._firearmController.autoFireOn;
		}

		// Token: 0x0600B84C RID: 47180 RVA: 0x0052921C File Offset: 0x0052741C
		public void LerpCamera(float dt)
		{
			Vector3 localPosition = this.HandsContainer.CameraTransform.localPosition;
			Vector2 a = new Vector2(localPosition.x, localPosition.y);
			Vector2 b = new Vector2(this._vCameraTarget.x, this._vCameraTarget.y);
			float num = this.IsAiming ? (this._aimingSpeed * this.CameraSmoothBlender.Value * this._overweightAimingMultiplier) : this.CameraSmoothOut;
			Vector2 vector = Vector2.Lerp(a, b, dt * num);
			float num2 = localPosition.z;
			float num3 = this.CameraSmoothTime * dt;
			float num4 = this.IsAiming ? (1f + this.HandsContainer.HandsPosition.GetRelative().y * 100f + this.TurnAway.Position.y * 10f) : this.CameraSmoothOut;
			num2 = Mathf.Lerp(num2, this._vCameraTarget.z, num3 * num4);
			Vector3 localPosition2 = new Vector3(vector.x, vector.y, num2) + this.HandsContainer.CameraPosition.GetRelative();
			if (this._aimSwayStrength > 0f)
			{
				float value = this._aimSwayBlender.Value;
				if (this.IsAiming && value > 0f)
				{
					this.HandsContainer.SwaySpring.ApplyVelocity(this._aimSwayDirection * value);
				}
			}
			this.HandsContainer.CameraTransform.localPosition = localPosition2;
			Quaternion b2 = this.HandsContainer.CameraAnimatedFP.localRotation * this.HandsContainer.CameraAnimatedTP.localRotation;
			this.HandsContainer.CameraTransform.localRotation = Quaternion.Lerp(this._cameraIdenity, b2, this.Single_1 * (1f - this._tacticalReload.Value)) * Quaternion.Euler(this.HandsContainer.CameraRotation.Get() + this._headRotationVec) * this._rotationOffset;
			this.method_19(dt);
			this.HandsContainer.CameraTransform.localEulerAngles += this.Shootingg.CurrentRecoilEffect.GetCameraRotationRecoil() + this.Shootingg.CurrentRecoilEffect.WeaponRecoilEffect.GetCameraRotationRecoil();
		}

		// Token: 0x0600B84D RID: 47181 RVA: 0x001F13F7 File Offset: 0x001EF5F7
		public void ResetCameraRotation()
		{
			this.HandsContainer.CameraTransform.localRotation = this._cameraIdenity;
		}

		// Token: 0x0600B84E RID: 47182 RVA: 0x00529470 File Offset: 0x00527670
		public void method_19(float deltaTime)
		{
			if (this._headRotationVec != Vector3.zero)
			{
				return;
			}
			Vector3 current = this.Shootingg.CurrentRecoilEffect.HandRotationRecoilEffect.Current;
			bool autoFireOn;
			if (((autoFireOn = (this.Shootingg.CurrentRecoilEffect.HandRotationRecoilEffect as NewRotationRecoilProcess).AutoFireOn) & this.IsAiming) && current != Vector3.zero)
			{
				if (!this.Shootingg.CurrentRecoilEffect.HandRotationRecoilEffect.StableOn)
				{
					Quaternion localRotation = this.HandsContainer.CameraTransform.localRotation;
					localRotation.y = 0f;
					Quaternion rhs = Quaternion.Euler(current);
					Quaternion quaternion = localRotation * rhs;
					this._cameraRecoilLerpTempSpeed = Mathf.Clamp(this._cameraRecoilLerpTempSpeed + this.CameraToWeaponAngleStep * deltaTime, this.CameraToWeaponAngleSpeedRange.x, this.CameraToWeaponAngleSpeedRange.y);
					Quaternion quaternion2 = Quaternion.Lerp(this._currentRecoilCameraRotate, quaternion, this._cameraRecoilLerpTempSpeed);
					this.HandsContainer.CameraTransform.localRotation = quaternion2;
					this._previousCameraTargetRotation = quaternion;
					this._currentRecoilCameraRotate = quaternion2;
					return;
				}
				Quaternion previousCameraTargetRotation = this._previousCameraTargetRotation;
				previousCameraTargetRotation.z = this.HandsContainer.CameraTransform.localRotation.z;
				this._cameraRecoilLerpTempSpeed = Mathf.Clamp(this._cameraRecoilLerpTempSpeed + this.CameraToWeaponAngleStep * deltaTime, this.CameraToWeaponAngleSpeedRange.x, this.CameraToWeaponAngleSpeedRange.y);
				Quaternion quaternion3 = Quaternion.Lerp(this._currentRecoilCameraRotate, previousCameraTargetRotation, this._cameraRecoilLerpTempSpeed);
				this.HandsContainer.CameraTransform.localRotation = quaternion3;
				this._currentRecoilCameraRotate = quaternion3;
				return;
			}
			else
			{
				if (!autoFireOn & this.IsAiming)
				{
					Quaternion localRotation2 = this.HandsContainer.CameraTransform.localRotation;
					localRotation2.y = 0f;
					Quaternion rhs2 = Quaternion.Euler(current);
					Quaternion quaternion4 = localRotation2 * rhs2;
					this._cameraRecoilLerpTempSpeed = Mathf.Clamp(this._cameraRecoilLerpTempSpeed - this.CameraToWeaponAngleStep * deltaTime, this.CameraToWeaponAngleSpeedRange.x, this.CameraToWeaponAngleSpeedRange.y);
					Quaternion quaternion5 = Quaternion.Lerp(this._currentRecoilCameraRotate, quaternion4, this._cameraRecoilLerpTempSpeed);
					this.HandsContainer.CameraTransform.localRotation = quaternion5;
					this._previousCameraTargetRotation = quaternion4;
					this._currentRecoilCameraRotate = quaternion5;
					return;
				}
				if (!this.IsAiming)
				{
					Quaternion localRotation3 = this.HandsContainer.CameraTransform.localRotation;
					this._cameraRecoilLerpTempSpeed = Mathf.Clamp(this._cameraRecoilLerpTempSpeed - this.CameraToWeaponAngleStep * deltaTime, this.CameraToWeaponAngleSpeedRange.x, this.CameraToWeaponAngleSpeedRange.y);
					Quaternion quaternion6 = Quaternion.Lerp(this._currentRecoilCameraRotate, localRotation3, this.CameraToWeaponAngleSpeedRange.y);
					this.HandsContainer.CameraTransform.localRotation = quaternion6;
					this._previousCameraTargetRotation = localRotation3;
					this._currentRecoilCameraRotate = quaternion6;
				}
				return;
			}
		}

		// Token: 0x0600B84F RID: 47183 RVA: 0x00529740 File Offset: 0x00527940
		public void method_20()
		{
			ProceduralWeaponAnimation.Class2156 @class = new ProceduralWeaponAnimation.Class2156();
			if (this.ScopeAimTransforms.Count < 1)
			{
				return;
			}
			this._currentAimingPlane = null;
			@class.scope = this.CurrentScope;
			if (@class.scope.Mod != null && !string.IsNullOrEmpty(@class.scope.Mod.CustomAimPlane))
			{
				this._currentAimingPlane = this.HandsContainer.CustomAimPlanes.FirstOrDefault(new Func<WeaponPrefab.AimPlane, bool>(@class.method_0));
			}
			if (this._currentAimingPlane == null)
			{
				this._currentAimingPlane = (@class.scope.IsOptic ? this.HandsContainer.FarPlane : this.HandsContainer.DefaultAimPlane);
			}
			ScopePrefabCache scopePrefabCache = this.CurrentScope.ScopePrefabCache;
			if (!this.CurrentScope.IsOptic)
			{
				this._fovCompensatoryDistance = (1f - this._compensatoryScale) * 0.075f;
				return;
			}
			this._fovCompensatoryDistance = (scopePrefabCache.GetAnyOpticsDistanceToCamera() + this._maxScopeDepthAndAimPlaneDelta) * (this._compensatoryScale - 1f);
		}

		// Token: 0x0600B850 RID: 47184 RVA: 0x001F140F File Offset: 0x001EF60F
		public float method_21(Transform t)
		{
			if (t == null)
			{
				return 0f;
			}
			return -this.HandsContainer.Weapon.InverseTransformPoint(t.position).y;
		}

		// Token: 0x0600B851 RID: 47185 RVA: 0x00529840 File Offset: 0x00527A40
		public void method_22()
		{
			if (this.ScopeAimTransforms.Count < 1)
			{
				this._farPlane = this.HandsContainer.FarPlane;
				return;
			}
			float num = float.PositiveInfinity;
			this._maxScopeDepthAndAimPlaneDelta = 0f;
			foreach (ProceduralWeaponAnimation.SightNBone sightNBone in this.ScopeAimTransforms)
			{
				if (!(sightNBone.ScopePrefabCache == null) && sightNBone.IsOptic)
				{
					float num2 = this.method_21(sightNBone.Bone);
					num = Mathf.Min(num, num2 - sightNBone.EyeGuardShift);
					this._maxScopeDepthAndAimPlaneDelta = Mathf.Max(0f, num - this.HandsContainer.FarPlane.Depth);
				}
			}
			this._farPlane = new WeaponPrefab.AimPlane
			{
				Depth = Mathf.Min(num, this.HandsContainer.FarPlane.Depth),
				Name = "scopePlane"
			};
		}

		// Token: 0x0600B852 RID: 47186 RVA: 0x001F143C File Offset: 0x001EF63C
		public void UpdateCameraFovForced()
		{
			this.method_23(true);
		}

		// Token: 0x0600B853 RID: 47187 RVA: 0x00529944 File Offset: 0x00527B44
		public void method_23(bool forced = false)
		{
			this.UpdateTacticalReload();
			this.method_17();
			if (this.FirstPersonPointOfView)
			{
				if (!this.Sprint && this.AimIndex < this.ScopeAimTransforms.Count)
				{
					float x = this.IsAiming ? (this.CurrentScope.IsOptic ? 35f : (this.Single_2 - 15f)) : this.Single_2;
					if (this._firearmAnimationData != null && !this._firearmAnimationData.MouseLookControl)
					{
						CameraClass.Instance.SetFov(x, 1f, !this._isAiming);
					}
				}
				this.method_1();
			}
			this.Shootingg.Pose = this.Pose;
			this.Shootingg.CurrentRecoilEffect.HandRotationRecoilEffect.Intensity = this.IntensityByAiming;
			this.Breath.Intensity = this.IntensityByPoseLevel * this.IntensityByAiming;
			this.UpdateSwayFactors();
			this.Breath.IsAiming = this.IsAiming;
			this.HandShakeEffector.IsAiming = this.IsAiming;
			this.HandsContainer.HandsRotation.InputIntensity = (this.HandsContainer.HandsPosition.InputIntensity = this.IntensityByAiming * this.IntensityByAiming);
			this.TurnAway.IsInPronePose = (this._pose == 0);
			this.Walk.AdjustPose();
		}

		// Token: 0x0600B854 RID: 47188 RVA: 0x00529AA4 File Offset: 0x00527CA4
		public void UpdateSwayFactors()
		{
			this._swayStrength = EFTHardSettings.Instance.SWAY_STRENGTH_PER_KG.Evaluate(this._ergonomicWeight * (1f + this.Overweight));
			this._displacementStr = EFTHardSettings.Instance.DISPLACEMENT_STRENGTH_PER_KG.Evaluate(this._ergonomicWeight * (1f + this.Overweight));
			this.MotionReact.SwayFactors = new Vector3(this._swayStrength, this.IsAiming ? (this._swayStrength * 0.3f) : this._swayStrength, this._swayStrength) * this.IntensityByAiming;
		}

		// Token: 0x0600B855 RID: 47189 RVA: 0x00529B44 File Offset: 0x00527D44
		public void ProcessEffectors(float deltaTime, int nFixedFrames, Vector3 motion, Vector3 velocity)
		{
			this.MotionReact.Motion = motion;
			this.MotionReact.Velocity = velocity;
			this._strategy.ProcessEffectors(this, deltaTime, nFixedFrames);
			this._strategy.ApplyTransformations(this, deltaTime);
			if ((this._firearmAnimationData != null && (this._leftStanceCurrentCurveValue <= 0f || this.BlindfireBlender.Value != 0f)) || this._firearmAnimationData == null)
			{
				this._strategy.ApplyCameraTransformations(this, deltaTime);
			}
		}

		// Token: 0x0600B856 RID: 47190 RVA: 0x00529BC4 File Offset: 0x00527DC4
		public void LateTransformations(float dt)
		{
			this._strategy.LateTransformations(this, dt);
			if (this._firearmAnimationData != null && (this._leftStanceCurrentCurveValue > 0f || this.BlindfireBlender.Value != 0f))
			{
				this._strategy.ApplyCameraTransformations(this, dt);
			}
		}

		// Token: 0x0600B857 RID: 47191 RVA: 0x001F1445 File Offset: 0x001EF645
		public void GetLeftStanceCurrentCurveValue(float value)
		{
			this._leftStanceCurrentCurveValue = value;
		}

		// Token: 0x0600B858 RID: 47192 RVA: 0x00529C14 File Offset: 0x00527E14
		public void Shoot(float str = 1f)
		{
			if ((this.Mask & EProceduralAnimationMask.Shooting) != (EProceduralAnimationMask)0)
			{
				float num = this.CameraSmoothRecoil * this.Aiming.CameraSnapGlobalMult;
				if (this.IsMountedState)
				{
					num *= ((!this.IsBipodUsed || this.IsVerticalMounting) ? this.MountingCameraSmoothRecoilMultiplier : this.BipodCameraSmoothRecoilMultiplier);
				}
				this.CameraSmoothBlender.ChangeValue(num, 0.2f);
				this.Shootingg.Process(str);
				if (this.FirstPersonPointOfView)
				{
					this.Breath.OnShot();
				}
			}
		}

		// Token: 0x0600B859 RID: 47193 RVA: 0x001F144E File Offset: 0x001EF64E
		public void Clear()
		{
			this.Reset();
			this._firearmAnimationData = null;
			this.WalkEffectorEnabled = false;
			this.SmoothedTilt = 0f;
			this.StartBlindFire(0);
		}

		// Token: 0x0600B85A RID: 47194 RVA: 0x001F1476 File Offset: 0x001EF676
		public void Reset()
		{
			this.ResetSpring();
			this.TurnAway.OverlapDepth = 0f;
			this.IsGrenadeLauncher = false;
			this.ShotNeedsFovAdjustments = true;
			this.MotionReact.Reset();
		}

		// Token: 0x0600B85B RID: 47195 RVA: 0x00529C98 File Offset: 0x00527E98
		public void ResetSpring()
		{
			this.HandsContainer.HandsRotation.Reset();
			this.HandsContainer.HandsPosition.Reset();
			this.HandsContainer.CameraRotation.Reset();
			this.HandsContainer.CameraPosition.Reset();
		}

		// Token: 0x0600B85C RID: 47196 RVA: 0x00529CE8 File Offset: 0x00527EE8
		public void method_24()
		{
			if (this.ScopeAimTransforms.Count < 1)
			{
				this._targetScopeRotation = Quaternion.identity;
				this._targetScopeRotationDeg = 0f;
				return;
			}
			ProceduralWeaponAnimation.SightNBone currentScope = this.CurrentScope;
			float rotation = currentScope.Rotation;
			if (currentScope.Bone && Mathf.Abs(rotation) >= EFTHardSettings.Instance.SCOPE_ROTATION_THRESHOLD)
			{
				this._targetScopeRotation = Quaternion.Euler(0f, rotation, 0f);
				this._targetScopeRotationDeg = rotation;
				return;
			}
			this._targetScopeRotation = Quaternion.identity;
			this._targetScopeRotationDeg = 0f;
		}

		// Token: 0x0600B85D RID: 47197 RVA: 0x001F14A7 File Offset: 0x001EF6A7
		public void SetFovParams(float scale)
		{
			this._compensatoryScale = scale;
			this.TurnAway.FovScale = scale;
			this.method_22();
			this.method_20();
		}

		// Token: 0x0600B85E RID: 47198 RVA: 0x00529D7C File Offset: 0x00527F7C
		public void method_25(int currentScopeIndex)
		{
			if (currentScopeIndex >= this.ScopeAimTransforms.Count)
			{
				return;
			}
			this._currentScopeWeight = 0f;
			this._lastScopePos = this._currentTargetScopeBonePos;
			IEnumerable<SightComponent> components = this._firearmAnimationData.Weapon.AllSlots.Select(new Func<Slot, Item>(ProceduralWeaponAnimation.Class2153.class2153_0.method_7)).GetComponents<SightComponent>();
			int num = 0;
			foreach (SightComponent sightComponent in components)
			{
				if (currentScopeIndex == num)
				{
					if (this.ScopeAimTransforms[num].Mod == null)
					{
						sightComponent.SelectedScopeIndex = 0;
						break;
					}
					this.ScopeAimTransforms[num].Mod.SelectedScopeIndex = 0;
					break;
				}
				else if (currentScopeIndex <= num || currentScopeIndex >= num + sightComponent.ScopesCount)
				{
					num += sightComponent.ScopesCount;
				}
				else
				{
					if (this.ScopeAimTransforms[num].Mod == null)
					{
						sightComponent.SelectedScopeIndex = currentScopeIndex - num;
						break;
					}
					this.ScopeAimTransforms[num].Mod.SelectedScopeIndex = currentScopeIndex - num;
					break;
				}
			}
			this.method_13();
			this.method_14();
			this.method_24();
			this.method_20();
			this.method_23(false);
			this.method_2();
		}

		// Token: 0x0600B85F RID: 47199 RVA: 0x001F14C8 File Offset: 0x001EF6C8
		public void StartBlindFire(int blindfire)
		{
			this.BlindfireBlender.Target = (float)blindfire;
		}

		// Token: 0x0600B860 RID: 47200 RVA: 0x001F14D7 File Offset: 0x001EF6D7
		public IEnumerator ApplyFovAdjustments(Player player)
		{
			ProceduralWeaponAnimation.Class2157 @class = new ProceduralWeaponAnimation.Class2157(0);
			@class.proceduralWeaponAnimation_0 = this;
			@class.player = player;
			return @class;
		}

		// Token: 0x0600B861 RID: 47201 RVA: 0x001F14ED File Offset: 0x001EF6ED
		public void ResetFovAdjustments(Player player)
		{
			this._strategy.ResetFovAdjustments(this, player);
		}

		// Token: 0x0600B862 RID: 47202 RVA: 0x00529ED0 File Offset: 0x005280D0
		public void AgsCalibrate(bool calibrate)
		{
			ProceduralWeaponAnimation.SightNBone currentScope = this.CurrentScope;
			if (!(currentScope.ScopePrefabCache == null) && currentScope.ScopePrefabCache.HasOptics)
			{
				this._agsDeltaHeight = Mathf.Clamp(calibrate ? (this._agsDeltaHeight + 0.5f) : (this._agsDeltaHeight - 0.5f), this.AgsDeltaHeightRange.x, this.AgsDeltaHeightRange.y);
				GamePlayerOwner.MyPlayer.ShowAmmoCountZeroingPanel(string.Format("{0:F1} | {1:F1}", -this.Pitch, this._agsDeltaHeight));
				return;
			}
		}

		// Token: 0x0600B863 RID: 47203 RVA: 0x001F14FC File Offset: 0x001EF6FC
		public void UpdatePossibleTilt(float smoothedCharacterMovementSpeed, float smoothedPoseLevel)
		{
			this.PossibleTilt = this._strategy.UpdatePossibleTilt(this, smoothedCharacterMovementSpeed, smoothedPoseLevel);
		}

		// Token: 0x0600B864 RID: 47204 RVA: 0x00529F6C File Offset: 0x0052816C
		public void UpdateAimWeight(float deltaTime)
		{
			float num = this.IsAiming ? (this._aimingSpeed * this.CameraSmoothBlender.Value * this._overweightAimingMultiplier) : this.CameraSmoothOut;
			int num2 = this.IsAiming ? 1 : 0;
			this._aimingWeight = Mathf.Lerp(this._aimingWeight, (float)num2, num * deltaTime);
			this._currentScopeWeight = Mathf.Lerp(this._currentScopeWeight, 1f, num * deltaTime);
		}

		// Token: 0x0600B865 RID: 47205 RVA: 0x001F1512 File Offset: 0x001EF712
		public void UpdateCurrentScopeBoneTarget()
		{
			if (this.ScopeAimTransforms.Count > 0)
			{
				this._currentTargetScopeBonePos = Vector3.Lerp(this._lastScopePos, this.CurrentScope.Bone.position, this._currentScopeWeight);
			}
		}

		// Token: 0x0600B866 RID: 47206 RVA: 0x00529FE0 File Offset: 0x005281E0
		public void AssignAnimatorPose(AnimatorPose animatorPose)
		{
			bool flag = animatorPose == null;
			for (int i = 0; i < this.ActiveBlends.Count; i++)
			{
				bool flag2 = this.ActiveBlends[i].Item1 == animatorPose;
				flag = (flag || flag2);
				this.ActiveBlends[i] = new ValueTuple<AnimatorPose, float, bool>(this.ActiveBlends[i].Item1, this.ActiveBlends[i].Item2, flag2);
			}
			if (!flag)
			{
				this.ActiveBlends.Add(new ValueTuple<AnimatorPose, float, bool>(animatorPose, 0f, true));
				this.CustomEffector.Aim = false;
			}
		}

		// Token: 0x0600B867 RID: 47207 RVA: 0x0052A084 File Offset: 0x00528284
		public void ObservedCalibration()
		{
			if (!this._adjustCollimatorsToTrajectory)
			{
				return;
			}
			if (this._firearmAnimationData == null || this._firearmAnimationData.Weapon == null)
			{
				return;
			}
			SightComponent currentAimingMod = this.CurrentAimingMod;
			if (currentAimingMod == null)
			{
				return;
			}
			this._firearmAnimationData.Weapon.CreateOpticCalibrationPoints(currentAimingMod);
			if (currentAimingMod.HasOpticCalibrationPoints(currentAimingMod.SelectedScopeIndex))
			{
				this._localCalibratePoint = currentAimingMod.GetCurrentOpticCalibrationPoint();
				this.method_13();
			}
		}

		// Token: 0x0600B868 RID: 47208 RVA: 0x001F1549 File Offset: 0x001EF749
		public void StartFovCoroutine(Player player)
		{
			base.StartCoroutine(this.ApplyFovAdjustments(player));
		}

		// Token: 0x0600B869 RID: 47209 RVA: 0x0052A0EC File Offset: 0x005282EC
		public void StartHandShake(float lackOfStamina, float fullStaminaCost)
		{
			BackendConfigSettingsClass.GClass1750 weaponFastDrawGlobalSettings = Singleton<BackendConfigSettingsClass>.Instance.WeaponFastDrawGlobalSettings;
			float duration = weaponFastDrawGlobalSettings.HandShakeMaxDuration * (lackOfStamina / fullStaminaCost);
			float handShakeTremorIntensity = weaponFastDrawGlobalSettings.HandShakeTremorIntensity;
			float handShakeCurveFrequency = weaponFastDrawGlobalSettings.HandShakeCurveFrequency;
			float handShakeCurveIntensity = weaponFastDrawGlobalSettings.HandShakeCurveIntensity;
			if (this._handShakeCoroutine != null)
			{
				base.StopCoroutine(this._handShakeCoroutine);
			}
			this._handShakeCoroutine = base.StartCoroutine(this.method_26(duration, handShakeTremorIntensity, handShakeCurveFrequency, handShakeCurveIntensity));
		}

		// Token: 0x0600B86A RID: 47210 RVA: 0x001F1559 File Offset: 0x001EF759
		public IEnumerator method_26(float duration, float tremorIntensity, float curveFrequency, float curveIntensity)
		{
			ProceduralWeaponAnimation.Class2158 @class = new ProceduralWeaponAnimation.Class2158(0);
			@class.proceduralWeaponAnimation_0 = this;
			@class.duration = duration;
			@class.tremorIntensity = tremorIntensity;
			@class.curveFrequency = curveFrequency;
			@class.curveIntensity = curveIntensity;
			return @class;
		}

		// Token: 0x040093A0 RID: 37792
		private static readonly WaitForEndOfFrame _waitForEndOfFrame = new WaitForEndOfFrame();

		// Token: 0x040093A1 RID: 37793
		private const float PITCH_TOLERANCE = 0.1f;

		// Token: 0x040093A2 RID: 37794
		public const string MOD_CAMERA_BONE = "mod_aim_camera";

		// Token: 0x040093A3 RID: 37795
		public const string LAUNCHER_CAMERA_BONE = "launcher_0_aim_camera";

		// Token: 0x040093A4 RID: 37796
		public const string LINE_OF_SIGHT_P0 = "mod_align_rear";

		// Token: 0x040093A5 RID: 37797
		public const string LINE_OF_SIGHT_P1 = "mod_align_front";

		// Token: 0x040093A6 RID: 37798
		public const string CAMERA_BONE = "aim_camera";

		// Token: 0x040093A7 RID: 37799
		private const string BIPOD_GROUND_BONE = "bipod_ground";

		// Token: 0x040093A8 RID: 37800
		private const int SCOPE_ROTATION_RANGE = 55;

		// Token: 0x040093A9 RID: 37801
		private const float AGS_HEIGHT_STEP = 0.5f;

		// Token: 0x040093AA RID: 37802
		public PlayerSpring HandsContainer;

		// Token: 0x040093AB RID: 37803
		public GameObject CameraContainer;

		// Token: 0x040093AC RID: 37804
		[GAttribute10(typeof(EProceduralAnimationMask))]
		public EProceduralAnimationMask Mask;

		// Token: 0x040093AD RID: 37805
		public BreathEffector Breath;

		// Token: 0x040093AE RID: 37806
		public WalkEffector Walk;

		// Token: 0x040093AF RID: 37807
		public MotionEffector MotionReact;

		// Token: 0x040093B0 RID: 37808
		public ForceEffector ForceReact;

		// Token: 0x040093B1 RID: 37809
		public ShotEffector Shootingg;

		// Token: 0x040093B2 RID: 37810
		public TurnAwayEffector TurnAway;

		// Token: 0x040093B3 RID: 37811
		public CustomEffector CustomEffector;

		// Token: 0x040093B4 RID: 37812
		public HandShakeEffector HandShakeEffector;

		// Token: 0x040093B5 RID: 37813
		public Vector3 Offset;

		// Token: 0x040093B6 RID: 37814
		public Vector2 AgsDeltaHeightRange = new Vector2(-10f, 10f);

		// Token: 0x040093B7 RID: 37815
		private float _overweight;

		// Token: 0x040093B8 RID: 37816
		private readonly Quaternion _rotation90deg = Quaternion.Euler(-90f, 0f, 0f);

		// Token: 0x040093B9 RID: 37817
		private GClass768 _ccv;

		// Token: 0x040093BA RID: 37818
		private Transform _launcherWeaponRootBone;

		// Token: 0x040093BB RID: 37819
		private Transform _launcherPropBone;

		// Token: 0x040093BC RID: 37820
		private Transform _launcherScope;

		// Token: 0x040093BD RID: 37821
		private float _cachedUnderbarrelSightAngle;

		// Token: 0x040093BE RID: 37822
		private float _cachedUnderbarrelSightPosition;

		// Token: 0x040093BF RID: 37823
		private float _lineOfSightDeltaAngle;

		// Token: 0x040093C0 RID: 37824
		private float _currentLineOfSightDeltaAngle;

		// Token: 0x040093C1 RID: 37825
		public Vector2 _cameraShiftToLineOfSight;

		// Token: 0x040093C2 RID: 37826
		private Transform _bone0;

		// Token: 0x040093C3 RID: 37827
		private Transform _bone1;

		// Token: 0x040093C4 RID: 37828
		private bool _hasPairOfIronSightTransforms;

		// Token: 0x040093C5 RID: 37829
		private const float NoButtShift = 0.05f;

		// Token: 0x040093C6 RID: 37830
		public List<ProceduralWeaponAnimation.SightNBone> ScopeAimTransforms = new List<ProceduralWeaponAnimation.SightNBone>();

		// Token: 0x040093C7 RID: 37831
		public float WeaponFlipSpeed = 1f;

		// Token: 0x040093C8 RID: 37832
		public float CameraSmoothTime = 8f;

		// Token: 0x040093C9 RID: 37833
		private Vector3 vel;

		// Token: 0x040093CA RID: 37834
		private Quaternion _scopeRotation = Quaternion.identity;

		// Token: 0x040093CB RID: 37835
		private Quaternion _targetScopeRotation;

		// Token: 0x040093CC RID: 37836
		private float _targetScopeRotationDeg;

		// Token: 0x040093CD RID: 37837
		private GInterface200 _firearmAnimationData;

		// Token: 0x040093CE RID: 37838
		private Player.FirearmController _firearmController;

		// Token: 0x040093CF RID: 37839
		private float _leftStanceCurrentCurveValue;

		// Token: 0x040093D0 RID: 37840
		[SerializeField]
		private bool _crankRecoil;

		// Token: 0x040093D1 RID: 37841
		private bool _isAiming;

		// Token: 0x040093D2 RID: 37842
		private bool _sprinting;

		// Token: 0x040093D3 RID: 37843
		public bool _shouldMoveWeaponCloser;

		// Token: 0x040093D4 RID: 37844
		[SerializeField]
		private Vector3 _vCameraTarget;

		// Token: 0x040093D5 RID: 37845
		public Vector3 RotationCameraOffset;

		// Token: 0x040093D6 RID: 37846
		public EPointOfView _pointOfView = EPointOfView.ThirdPerson;

		// Token: 0x040093D7 RID: 37847
		private float _aimingSpeed;

		// Token: 0x040093D8 RID: 37848
		private float _overweightAimingMultiplier;

		// Token: 0x040093D9 RID: 37849
		public WeaponPrefab.AimPlane _currentAimingPlane;

		// Token: 0x040093DA RID: 37850
		public WeaponPrefab.AimPlane _farPlane;

		// Token: 0x040093DB RID: 37851
		private readonly List<ProceduralWeaponAnimation.SightNBone> _optics = new List<ProceduralWeaponAnimation.SightNBone>(5);

		// Token: 0x040093DC RID: 37852
		private Vector3 _cameraByFOVOffset = Vector3.zero;

		// Token: 0x040093DD RID: 37853
		public float _fovCompensatoryDistance;

		// Token: 0x040093DE RID: 37854
		private float _maxScopeDepthAndAimPlaneDelta;

		// Token: 0x040093DF RID: 37855
		private float _previousPitch;

		// Token: 0x040093E0 RID: 37856
		public float _agsDeltaHeight;

		// Token: 0x040093E1 RID: 37857
		private Quaternion _cameraIdenity = Quaternion.Euler(-180f, 0f, 0f);

		// Token: 0x040093E2 RID: 37858
		private Quaternion _rotationOffset;

		// Token: 0x040093E3 RID: 37859
		private float _compensatoryScale = 1f;

		// Token: 0x040093E4 RID: 37860
		public Vector3 _shotDirection = Vector3.down;

		// Token: 0x040093E5 RID: 37861
		private float _blindfireStrength = 1f;

		// Token: 0x040093E6 RID: 37862
		public Vector3 TacticalReloadStiffnes = new Vector3(0.95f, 0.3f, 0.95f);

		// Token: 0x040093E7 RID: 37863
		public float TacticalReloadPosition = 0.95f;

		// Token: 0x040093E8 RID: 37864
		private Player.ValueBlenderDelay _tacticalReload = new Player.ValueBlenderDelay
		{
			Speed = 4f,
			Target = 0f
		};

		// Token: 0x040093E9 RID: 37865
		[Tooltip("Диапазон возможной скорости, с которой камера будет доворачиваться до угла задирания оружия, активизируется при автоматическом огне")]
		public Vector2 CameraToWeaponAngleSpeedRange = new Vector2(0.01f, 0.1f);

		// Token: 0x040093EA RID: 37866
		[Tooltip("Шаг роста скорости, с которой камера будет доворачиваться до угла задирания оружия, активизируется при автоматическом огне")]
		public float CameraToWeaponAngleStep = 0.01f;

		// Token: 0x040093EB RID: 37867
		public float CameraSmoothSteady = 8f;

		// Token: 0x040093EC RID: 37868
		public float CameraSmoothRecoil = 3f;

		// Token: 0x040093ED RID: 37869
		public float MountingCameraSmoothRecoilMultiplier = 1f;

		// Token: 0x040093EE RID: 37870
		public float BipodCameraSmoothRecoilMultiplier = 1f;

		// Token: 0x040093EF RID: 37871
		private const float CameraSmoothTransitionDelay = 0.2f;

		// Token: 0x040093F0 RID: 37872
		public float CameraSmoothOut = 6f;

		// Token: 0x040093F1 RID: 37873
		public float MountingCameraSpeed = 20f;

		// Token: 0x040093F2 RID: 37874
		public Action AvailableScopesChanged;

		// Token: 0x040093F3 RID: 37875
		private float _cameraRecoilLerpTempSpeed;

		// Token: 0x040093F4 RID: 37876
		private Quaternion _previousCameraTargetRotation;

		// Token: 0x040093F5 RID: 37877
		private Quaternion _currentRecoilCameraRotate;

		// Token: 0x040093F6 RID: 37878
		private const float ScopeDefaultStateAngleRotation = 180f;

		// Token: 0x040093F7 RID: 37879
		public Player.BetterValueBlender CameraSmoothBlender = new Player.BetterValueBlender
		{
			Speed = 5f
		};

		// Token: 0x040093F8 RID: 37880
		public Vector3 AimSwayMax = new Vector3(-1f, 3f, -3f);

		// Token: 0x040093F9 RID: 37881
		public Vector3 AimSwayMin = new Vector3(-0.2f, -1f, -1f);

		// Token: 0x040093FA RID: 37882
		public float SwayFalloff = 1f;

		// Token: 0x040093FB RID: 37883
		public float AimSwayStartsThreshold = 3f;

		// Token: 0x040093FC RID: 37884
		public float AimSwayMaxThreshold = 7f;

		// Token: 0x040093FD RID: 37885
		private float _aimSwayStrength;

		// Token: 0x040093FE RID: 37886
		private Vector3 _aimSwayDirection;

		// Token: 0x040093FF RID: 37887
		private Player.ValueBlender _aimSwayBlender = new Player.ValueBlender(0)
		{
			Target = 0f
		};

		// Token: 0x04009400 RID: 37888
		public Vector3 PlayerBonesThirdRootOffset;

		// Token: 0x04009401 RID: 37889
		public Quaternion PlayerBonesThirdRootRotationOffset;

		// Token: 0x04009402 RID: 37890
		private Vector3 _prediction;

		// Token: 0x04009403 RID: 37891
		private Quaternion _local;

		// Token: 0x04009404 RID: 37892
		private Quaternion _temporaryRotation;

		// Token: 0x04009405 RID: 37893
		private Vector3 _temporaryPosition;

		// Token: 0x04009406 RID: 37894
		private float _animatorPoseBlend;

		// Token: 0x04009407 RID: 37895
		private int _pose = 2;

		// Token: 0x04009408 RID: 37896
		private bool _isGrenadeMode;

		// Token: 0x04009409 RID: 37897
		private bool _isLeftStance;

		// Token: 0x0400940A RID: 37898
		private bool _isBipodState;

		// Token: 0x0400940B RID: 37899
		private readonly Player.ValueBlender _grenadeLauncherBlender = new Player.ValueBlender(0)
		{
			Speed = 4f,
			Target = 0f
		};

		// Token: 0x0400940C RID: 37900
		public float SmoothedTilt;

		// Token: 0x0400940D RID: 37901
		public float PossibleTilt;

		// Token: 0x0400940E RID: 37902
		public float _launcherZeroZ = -0.01f;

		// Token: 0x0400940F RID: 37903
		public float _launcherRotationZeroX = -5f;

		// Token: 0x04009410 RID: 37904
		public Vector3 RotationZeroSum = Vector3.zero;

		// Token: 0x04009411 RID: 37905
		public Vector3 PositionZeroSum = Vector3.zero;

		// Token: 0x04009412 RID: 37906
		public Player.BetterValueBlender BlindfireBlender = new Player.BetterValueBlender
		{
			Speed = 5f,
			Target = 0f
		};

		// Token: 0x04009413 RID: 37907
		public Player.ValueBlender TiltBlender = new Player.BetterValueBlender
		{
			Speed = 5f,
			Target = 0f
		};

		// Token: 0x04009414 RID: 37908
		public Vector3 BlindFireOffset = new Vector3(0.02f, 0.07f, 0.15f);

		// Token: 0x04009415 RID: 37909
		public Vector3 BlindFireRotation = new Vector3(2f, -20f, -1f);

		// Token: 0x04009416 RID: 37910
		public Vector3 BlindFireCamera;

		// Token: 0x04009417 RID: 37911
		public Vector3 SideFireOffset = new Vector3(0.08f, 0.02f, 0f);

		// Token: 0x04009418 RID: 37912
		public Vector3 SideFireRotation = new Vector3(0f, 10f, 1f);

		// Token: 0x04009419 RID: 37913
		public Vector3 SideFireCamera = new Vector3(-2f, -18f, 0f);

		// Token: 0x0400941A RID: 37914
		public float Pitch;

		// Token: 0x0400941B RID: 37915
		public float AimingDisplacementStr = 0.25f;

		// Token: 0x0400941C RID: 37916
		private float _weight;

		// Token: 0x0400941D RID: 37917
		private float _ergonomicWeight;

		// Token: 0x0400941E RID: 37918
		private float _swayStrength;

		// Token: 0x0400941F RID: 37919
		private float _displacementStr;

		// Token: 0x04009420 RID: 37920
		private float _aimingWeight;

		// Token: 0x04009421 RID: 37921
		private float _currentScopeWeight;

		// Token: 0x04009422 RID: 37922
		private Vector3 _currentTargetScopeBonePos;

		// Token: 0x04009423 RID: 37923
		private Vector3 _lastScopePos;

		// Token: 0x04009424 RID: 37924
		public Vector3 BlindFireEndPosition;

		// Token: 0x04009425 RID: 37925
		private bool _tacticalReloadAvailable;

		// Token: 0x04009426 RID: 37926
		private bool _updateCalibration;

		// Token: 0x04009428 RID: 37928
		private Vector3 _headRotationVec;

		// Token: 0x04009429 RID: 37929
		private SkillManager.GClass2250 _buffInfo = new SkillManager.GClass2250();

		// Token: 0x0400942A RID: 37930
		private Vector3 _localCalibratePoint;

		// Token: 0x0400942B RID: 37931
		private GInterface38 _strategy;

		// Token: 0x0400942C RID: 37932
		private bool _adjustCollimatorsToTrajectory;

		// Token: 0x0400942D RID: 37933
		private Action _unbindScopeCycle;

		// Token: 0x0400942E RID: 37934
		private Vector3 _localAimShift = Vector3.zero;

		// Token: 0x0400942F RID: 37935
		private readonly float _aimLeftStanceAdditionalOffset = -0.06f;

		// Token: 0x04009430 RID: 37936
		private Action _fovEvent;

		// Token: 0x04009431 RID: 37937
		private Coroutine _handShakeCoroutine;

		// Token: 0x04009436 RID: 37942
		private float _swayFactor;

		// Token: 0x04009437 RID: 37943
		private bool _isT;

		// Token: 0x04009438 RID: 37944
		private Vector3 _blindFireRotation;

		// Token: 0x04009439 RID: 37945
		private Vector3 _blindFirePosition;

		// Token: 0x0400943A RID: 37946
		[TupleElementNames(new string[]
		{
			"Pose",
			"Time",
			"Active"
		})]
		public List<ValueTuple<AnimatorPose, float, bool>> ActiveBlends = new List<ValueTuple<AnimatorPose, float, bool>>(3);

		// Token: 0x0400943B RID: 37947
		[SerializeField]
		private Vector3 vector = Vector3.zero;

		// Token: 0x02002F3A RID: 12090
		public class GClass2791
		{
			// Token: 0x06013872 RID: 79986 RVA: 0x0024C04D File Offset: 0x0024A24D
			public static float GetValue(float speed, float height)
			{
				return Mathf.Clamp01((ProceduralWeaponAnimation.GClass2791.Float_3 - speed * ProceduralWeaponAnimation.GClass2791.Vector3_3.x - height * ProceduralWeaponAnimation.GClass2791.Vector3_3.y) / ProceduralWeaponAnimation.GClass2791.Vector3_3.z);
			}

			// Token: 0x040104B9 RID: 66745
			[NonSerialized]
			public const float Float_0 = 0.3f;

			// Token: 0x040104BA RID: 66746
			[NonSerialized]
			public const float Float_1 = 0.1f;

			// Token: 0x040104BB RID: 66747
			[NonSerialized]
			public const float Float_2 = 1f;

			// Token: 0x040104BC RID: 66748
			[NonSerialized]
			public static Vector3 Vector3_0 = new Vector3(0.3f, 1f, 1f);

			// Token: 0x040104BD RID: 66749
			[NonSerialized]
			public static Vector3 Vector3_1 = new Vector3(1f, 0.1f, 1f);

			// Token: 0x040104BE RID: 66750
			[NonSerialized]
			public static Vector3 Vector3_2 = new Vector3(1f, 1f, 0f);

			// Token: 0x040104BF RID: 66751
			[NonSerialized]
			public static Vector3 Vector3_3 = Vector3.Cross(ProceduralWeaponAnimation.GClass2791.Vector3_0 - ProceduralWeaponAnimation.GClass2791.Vector3_1, ProceduralWeaponAnimation.GClass2791.Vector3_2 - ProceduralWeaponAnimation.GClass2791.Vector3_1);

			// Token: 0x040104C0 RID: 66752
			[NonSerialized]
			public static float Float_3 = Vector3.Dot(ProceduralWeaponAnimation.GClass2791.Vector3_3, ProceduralWeaponAnimation.GClass2791.Vector3_0);
		}

		// Token: 0x02002F3B RID: 12091
		public class SightNBone
		{
			// Token: 0x170030F0 RID: 12528
			// (get) Token: 0x06013875 RID: 79989 RVA: 0x0024C086 File Offset: 0x0024A286
			public bool IsOptic
			{
				get
				{
					return this.ScopePrefabCache != null && this.ScopePrefabCache.CurrentModHasOptics && this.BoneRelatesToOptics && string.IsNullOrEmpty(this.Mod.CustomAimPlane);
				}
			}

			// Token: 0x040104C1 RID: 66753
			public SightComponent Mod;

			// Token: 0x040104C2 RID: 66754
			public Transform Bone;

			// Token: 0x040104C3 RID: 66755
			public ScopePrefabCache ScopePrefabCache;

			// Token: 0x040104C4 RID: 66756
			public int Depth;

			// Token: 0x040104C5 RID: 66757
			public float Rotation;

			// Token: 0x040104C6 RID: 66758
			public float LeftStanceRotation;

			// Token: 0x040104C7 RID: 66759
			public bool AlignIfAvailable;

			// Token: 0x040104C8 RID: 66760
			public bool BoneRelatesToOptics;

			// Token: 0x040104C9 RID: 66761
			public float EyeGuardShift;
		}

		// Token: 0x02002F3C RID: 12092
		[CompilerGenerated]
		[Serializable]
		public class Class2153
		{
			// Token: 0x06013879 RID: 79993 RVA: 0x0024C0D9 File Offset: 0x0024A2D9
			public bool method_0(ProtrudableComponent x)
			{
				return x.IsProtruding();
			}

			// Token: 0x0601387A RID: 79994 RVA: 0x0024C0E1 File Offset: 0x0024A2E1
			public bool method_1(ProtrudableComponent x)
			{
				return x.IsProtruding();
			}

			// Token: 0x0601387B RID: 79995 RVA: 0x0024C0E9 File Offset: 0x0024A2E9
			public bool method_2(Slot x)
			{
				return x.ContainedItem != null && x.ContainedItem.GetItemComponent<SightComponent>() != null;
			}

			// Token: 0x0601387C RID: 79996 RVA: 0x0024C103 File Offset: 0x0024A303
			public string method_3(Slot x)
			{
				return x.ContainedItem.Name;
			}

			// Token: 0x0601387D RID: 79997 RVA: 0x0024C110 File Offset: 0x0024A310
			public bool method_4(Slot slot)
			{
				return slot.ContainedItem is IronSightItemClass;
			}

			// Token: 0x0601387E RID: 79998 RVA: 0x0024C120 File Offset: 0x0024A320
			public string method_5(Mod x)
			{
				return x.ShortName.Localized(null);
			}

			// Token: 0x0601387F RID: 79999 RVA: 0x0024C12E File Offset: 0x0024A32E
			public bool method_6(ProceduralWeaponAnimation.SightNBone sat)
			{
				return sat.ScopePrefabCache != null && sat.ScopePrefabCache.HasOptics;
			}

			// Token: 0x06013880 RID: 80000 RVA: 0x0024C14B File Offset: 0x0024A34B
			public Item method_7(Slot x)
			{
				return x.ContainedItem;
			}

			// Token: 0x040104CA RID: 66762
			public static readonly ProceduralWeaponAnimation.Class2153 class2153_0 = new ProceduralWeaponAnimation.Class2153();

			// Token: 0x040104CB RID: 66763
			public static Func<ProtrudableComponent, bool> func_0;

			// Token: 0x040104CC RID: 66764
			public static Func<ProtrudableComponent, bool> func_1;

			// Token: 0x040104CD RID: 66765
			public static Func<Slot, bool> func_2;

			// Token: 0x040104CE RID: 66766
			public static Func<Slot, string> func_3;

			// Token: 0x040104CF RID: 66767
			public static Func<Slot, bool> func_4;

			// Token: 0x040104D0 RID: 66768
			public static Func<Mod, string> func_5;

			// Token: 0x040104D1 RID: 66769
			public static Func<ProceduralWeaponAnimation.SightNBone, bool> func_6;

			// Token: 0x040104D2 RID: 66770
			public static Func<Slot, Item> func_7;
		}

		// Token: 0x02002F3D RID: 12093
		[CompilerGenerated]
		public class Class2154
		{
			// Token: 0x06013882 RID: 80002 RVA: 0x0024C15B File Offset: 0x0024A35B
			public bool method_0(ProceduralWeaponAnimation.SightNBone x)
			{
				return x.Bone == this.scope;
			}

			// Token: 0x040104D3 RID: 66771
			public Transform scope;
		}

		// Token: 0x02002F3E RID: 12094
		[CompilerGenerated]
		public class Class2155
		{
			// Token: 0x06013884 RID: 80004 RVA: 0x0024C176 File Offset: 0x0024A376
			public int method_0(Transform x)
			{
				return HandPoser.NumParents(x, this.c, 0);
			}

			// Token: 0x06013885 RID: 80005 RVA: 0x0024C185 File Offset: 0x0024A385
			public int method_1(Transform x)
			{
				return HandPoser.NumParents(x, this.c, 0);
			}

			// Token: 0x040104D4 RID: 66772
			public Transform c;
		}

		// Token: 0x02002F3F RID: 12095
		[CompilerGenerated]
		public class Class2156
		{
			// Token: 0x06013887 RID: 80007 RVA: 0x0024C19C File Offset: 0x0024A39C
			public bool method_0(WeaponPrefab.AimPlane x)
			{
				return x.Name == this.scope.Mod.CustomAimPlane;
			}

			// Token: 0x040104D5 RID: 66773
			public ProceduralWeaponAnimation.SightNBone scope;
		}
	}
}
