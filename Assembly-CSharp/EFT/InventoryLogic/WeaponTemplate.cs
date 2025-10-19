using System;
using Comfort.Common;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A31 RID: 6705
	public class WeaponTemplate : CompoundItemTemplateClass, GInterface402, GInterface389, GInterface388
	{
		// Token: 0x17002276 RID: 8822
		// (get) Token: 0x0600CC38 RID: 52280 RVA: 0x001FEBF7 File Offset: 0x001FCDF7
		public string MasteringLocalizationKey
		{
			get
			{
				return this.weapClass + " Mastering";
			}
		}

		// Token: 0x17002277 RID: 8823
		// (get) Token: 0x0600CC39 RID: 52281 RVA: 0x0055AA70 File Offset: 0x00558C70
		public AmmoTemplate DefAmmoTemplate
		{
			get
			{
				if (this.DefAmmoTemplate_1 == null && Singleton<ItemFactoryClass>.Instance.ItemTemplates.ContainsKey(this.defAmmo))
				{
					this.DefAmmoTemplate_1 = (Singleton<ItemFactoryClass>.Instance.ItemTemplates[this.defAmmo] as AmmoTemplate);
				}
				return this.DefAmmoTemplate_1;
			}
		}

		// Token: 0x17002278 RID: 8824
		// (get) Token: 0x0600CC3A RID: 52282 RVA: 0x001FEC09 File Offset: 0x001FCE09
		public int Durability
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x17002279 RID: 8825
		// (get) Token: 0x0600CC3B RID: 52283 RVA: 0x001FEC0D File Offset: 0x001FCE0D
		public int MaxDurability
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x1700227A RID: 8826
		// (get) Token: 0x0600CC3C RID: 52284 RVA: 0x001FEC11 File Offset: 0x001FCE11
		public float MinRepairDegradation
		{
			get
			{
				return this.MinRepairDegradation;
			}
		}

		// Token: 0x1700227B RID: 8827
		// (get) Token: 0x0600CC3D RID: 52285 RVA: 0x001FEC19 File Offset: 0x001FCE19
		public float MaxRepairDegradation
		{
			get
			{
				return this.MaxRepairDegradation;
			}
		}

		// Token: 0x1700227C RID: 8828
		// (get) Token: 0x0600CC3E RID: 52286 RVA: 0x001FEC21 File Offset: 0x001FCE21
		public float MinRepairKitDegradation
		{
			get
			{
				return this.MinRepairDegradation;
			}
		}

		// Token: 0x1700227D RID: 8829
		// (get) Token: 0x0600CC3F RID: 52287 RVA: 0x001FEC29 File Offset: 0x001FCE29
		public float MaxRepairKitDegradation
		{
			get
			{
				return this.MaxRepairDegradation;
			}
		}

		// Token: 0x1700227E RID: 8830
		// (get) Token: 0x0600CC40 RID: 52288 RVA: 0x001FEC31 File Offset: 0x001FCE31
		public int SizeReduceRight
		{
			get
			{
				return this.SizeReduceRight;
			}
		}

		// Token: 0x1700227F RID: 8831
		// (get) Token: 0x0600CC41 RID: 52289 RVA: 0x001FEC39 File Offset: 0x001FCE39
		public string FoldedSlot
		{
			get
			{
				return this.FoldedSlot;
			}
		}

		// Token: 0x17002280 RID: 8832
		// (get) Token: 0x0600CC42 RID: 52290 RVA: 0x001FEC41 File Offset: 0x001FCE41
		public Weapon.EFireMode[] AvailablEFireModes
		{
			get
			{
				return this.weapFireType;
			}
		}

		// Token: 0x17002281 RID: 8833
		// (get) Token: 0x0600CC43 RID: 52291 RVA: 0x001FEC49 File Offset: 0x001FCE49
		public int BurstShotsCount
		{
			get
			{
				return this.BurstShotsCount;
			}
		}

		// Token: 0x04009F3C RID: 40764
		public const int SINGLE_FIRE_RATE_DEFAULT = 240;

		// Token: 0x04009F3D RID: 40765
		public const bool CAN_QUEUE_SECOND_SHOT_DEFAULT = true;

		// Token: 0x04009F3E RID: 40766
		public Weapon.EReloadMode ReloadMode;

		// Token: 0x04009F3F RID: 40767
		public string weapClass;

		// Token: 0x04009F40 RID: 40768
		public string weapUseType;

		// Token: 0x04009F41 RID: 40769
		public string ammoCaliber;

		// Token: 0x04009F42 RID: 40770
		public bool AdjustCollimatorsToTrajectory;

		// Token: 0x04009F43 RID: 40771
		public object[] weapAmmoTypes;

		// Token: 0x04009F44 RID: 40772
		public float Durability;

		// Token: 0x04009F45 RID: 40773
		public float MaxDurability;

		// Token: 0x04009F46 RID: 40774
		public float RepairComplexity;

		// Token: 0x04009F47 RID: 40775
		public float OperatingResource;

		// Token: 0x04009F48 RID: 40776
		public float RecoilCategoryMultiplierHandRotation;

		// Token: 0x04009F49 RID: 40777
		public float RecoilReturnSpeedHandRotation;

		// Token: 0x04009F4A RID: 40778
		public float RecoilDampingHandRotation;

		// Token: 0x04009F4B RID: 40779
		public float RecoilCamera;

		// Token: 0x04009F4C RID: 40780
		public int RecoilStableIndexShot;

		// Token: 0x04009F4D RID: 40781
		public float RecoilForceBack;

		// Token: 0x04009F4E RID: 40782
		public float RecoilForceUp;

		// Token: 0x04009F4F RID: 40783
		public int RecolDispersion;

		// Token: 0x04009F50 RID: 40784
		public float RecoilPosZMult = 1f;

		// Token: 0x04009F51 RID: 40785
		public float RecoilReturnPathDampingHandRotation;

		// Token: 0x04009F52 RID: 40786
		public float RecoilReturnPathOffsetHandRotation;

		// Token: 0x04009F53 RID: 40787
		public int RecoilAngle;

		// Token: 0x04009F54 RID: 40788
		public float RecoilStableAngleIncreaseStep;

		// Token: 0x04009F55 RID: 40789
		public Vector3 ProgressRecoilAngleOnStable;

		// Token: 0x04009F56 RID: 40790
		public Vector3 RecoilCenter;

		// Token: 0x04009F57 RID: 40791
		public Vector2 PostRecoilVerticalRangeHandRotation;

		// Token: 0x04009F58 RID: 40792
		public Vector2 PostRecoilHorizontalRangeHandRotation;

		// Token: 0x04009F59 RID: 40793
		public Vector2 CameraToWeaponAngleSpeedRange;

		// Token: 0x04009F5A RID: 40794
		public float CameraToWeaponAngleStep;

		// Token: 0x04009F5B RID: 40795
		public ShotsGroupSettings[] ShotsGroupSettings;

		// Token: 0x04009F5C RID: 40796
		public float CameraSnap;

		// Token: 0x04009F5D RID: 40797
		public Vector3 MountingPosition;

		// Token: 0x04009F5E RID: 40798
		public float MountVerticalRecoilMultiplier;

		// Token: 0x04009F5F RID: 40799
		public float MountHorizontalRecoilMultiplier;

		// Token: 0x04009F60 RID: 40800
		public float MountReturnSpeedHandMultiplier;

		// Token: 0x04009F61 RID: 40801
		public float MountCameraSnapMultiplier;

		// Token: 0x04009F62 RID: 40802
		public bool ResetAfterShot;

		// Token: 0x04009F63 RID: 40803
		public WeaponRecoil WeaponRecoilSettings;

		// Token: 0x04009F64 RID: 40804
		public float Ergonomics;

		// Token: 0x04009F65 RID: 40805
		public float Velocity;

		// Token: 0x04009F66 RID: 40806
		public int durabSpawnMin;

		// Token: 0x04009F67 RID: 40807
		public int durabSpawnMax;

		// Token: 0x04009F68 RID: 40808
		public bool isFastReload;

		// Token: 0x04009F69 RID: 40809
		public bool isChamberLoad;

		// Token: 0x04009F6A RID: 40810
		public int ShotgunDispersion;

		// Token: 0x04009F6B RID: 40811
		public int bFirerate;

		// Token: 0x04009F6C RID: 40812
		public int SingleFireRate = 240;

		// Token: 0x04009F6D RID: 40813
		public bool CanQueueSecondShot = true;

		// Token: 0x04009F6E RID: 40814
		public int bEffDist;

		// Token: 0x04009F6F RID: 40815
		public int bHearDist;

		// Token: 0x04009F70 RID: 40816
		public bool isBoltCatch;

		// Token: 0x04009F71 RID: 40817
		public string defMagType;

		// Token: 0x04009F72 RID: 40818
		public string defAmmo;

		// Token: 0x04009F73 RID: 40819
		public float AimPlane;

		// Token: 0x04009F74 RID: 40820
		public Slot[] Chambers;

		// Token: 0x04009F75 RID: 40821
		public float CenterOfImpact;

		// Token: 0x04009F76 RID: 40822
		public float DoubleActionAccuracyPenalty;

		// Token: 0x04009F77 RID: 40823
		public float DeviationMax;

		// Token: 0x04009F78 RID: 40824
		public float DeviationCurve;

		// Token: 0x04009F79 RID: 40825
		public bool MustBoltBeOpennedForExternalReload;

		// Token: 0x04009F7A RID: 40826
		public bool MustBoltBeOpennedForInternalReload;

		// Token: 0x04009F7B RID: 40827
		public bool Foldable;

		// Token: 0x04009F7C RID: 40828
		public bool Retractable;

		// Token: 0x04009F7D RID: 40829
		public bool BoltAction;

		// Token: 0x04009F7E RID: 40830
		public bool ManualBoltCatch;

		// Token: 0x04009F7F RID: 40831
		public Vector3 TacticalReloadStiffnes;

		// Token: 0x04009F80 RID: 40832
		public float TacticalReloadFixation;

		// Token: 0x04009F81 RID: 40833
		public Vector3 RotationCenter;

		// Token: 0x04009F82 RID: 40834
		public Vector3 RotationCenterNoStock;

		// Token: 0x04009F83 RID: 40835
		public int IronSightRange;

		// Token: 0x04009F84 RID: 40836
		public float HipInnaccuracyGain;

		// Token: 0x04009F85 RID: 40837
		public float HipAccuracyRestorationDelay;

		// Token: 0x04009F86 RID: 40838
		public float HipAccuracyRestorationSpeed;

		// Token: 0x04009F87 RID: 40839
		public float MountingHorizontalOutOfBreathMultiplier;

		// Token: 0x04009F88 RID: 40840
		public float MountingVerticalOutOfBreathMultiplier;

		// Token: 0x04009F89 RID: 40841
		[NonSerialized]
		public AmmoTemplate DefAmmoTemplate_1;

		// Token: 0x04009F8A RID: 40842
		public bool CompactHandling;

		// Token: 0x04009F8B RID: 40843
		public float SightingRange;

		// Token: 0x04009F8C RID: 40844
		public bool AllowJam;

		// Token: 0x04009F8D RID: 40845
		public bool AllowFeed;

		// Token: 0x04009F8E RID: 40846
		public bool AllowMisfire;

		// Token: 0x04009F8F RID: 40847
		public bool AllowSlide;

		// Token: 0x04009F90 RID: 40848
		public float BaseMalfunctionChance;

		// Token: 0x04009F91 RID: 40849
		public float AimSensitivity = 1f;

		// Token: 0x04009F92 RID: 40850
		public float DurabilityBurnRatio = 1f;

		// Token: 0x04009F93 RID: 40851
		public float HeatFactorGun;

		// Token: 0x04009F94 RID: 40852
		public float CoolFactorGun;

		// Token: 0x04009F95 RID: 40853
		public bool AllowOverheat;

		// Token: 0x04009F96 RID: 40854
		public float HeatFactorByShot = 1f;

		// Token: 0x04009F97 RID: 40855
		public float CoolFactorGunMods = 1f;

		// Token: 0x04009F98 RID: 40856
		public bool IsFlareGun;

		// Token: 0x04009F99 RID: 40857
		public bool IsOneoff;

		// Token: 0x04009F9A RID: 40858
		public bool IsGrenadeLauncher;

		// Token: 0x04009F9B RID: 40859
		public bool NoFiremodeOnBoltcatch;

		// Token: 0x04009F9C RID: 40860
		public bool IsStationaryWeapon;

		// Token: 0x04009F9D RID: 40861
		public bool IsBeltMachineGun;

		// Token: 0x04009F9E RID: 40862
		public bool BlockLeftStance;

		// Token: 0x04009F9F RID: 40863
		public bool WithAnimatorAiming;

		// Token: 0x04009FA0 RID: 40864
		public bool IsMountable;

		// Token: 0x04009FA1 RID: 40865
		public bool UseAltMountBone;

		// Token: 0x04009FA2 RID: 40866
		public bool CanUnloadAmmoByPlayer;

		// Token: 0x04009FA3 RID: 40867
		public float MinRepairDegradation;

		// Token: 0x04009FA4 RID: 40868
		public float MaxRepairDegradation;

		// Token: 0x04009FA5 RID: 40869
		public int SizeReduceRight;

		// Token: 0x04009FA6 RID: 40870
		public string FoldedSlot;

		// Token: 0x04009FA7 RID: 40871
		public Weapon.EFireMode[] weapFireType;

		// Token: 0x04009FA8 RID: 40872
		public int BurstShotsCount = 3;
	}
}
