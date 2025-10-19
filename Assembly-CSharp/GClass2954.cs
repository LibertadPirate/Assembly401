using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using CommonAssets.Scripts;
using EFT;
using EFT.Animations;
using EFT.AssetsManager;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using EFT.WeaponMounting;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x0200178A RID: 6026
public class GClass2954
{
	// Token: 0x17001E1A RID: 7706
	// (get) Token: 0x0600BD39 RID: 48441 RVA: 0x001F5610 File Offset: 0x001F3810
	public BifacialTransform BifacialTransform_0
	{
		get
		{
			return this.PlayerBones_0.BodyTransform;
		}
	}

	// Token: 0x17001E1B RID: 7707
	// (get) Token: 0x0600BD3A RID: 48442 RVA: 0x001F561D File Offset: 0x001F381D
	// (set) Token: 0x0600BD3B RID: 48443 RVA: 0x001F5625 File Offset: 0x001F3825
	public GameObject GameObject_0 { get; set; }

	// Token: 0x17001E1C RID: 7708
	// (get) Token: 0x0600BD3C RID: 48444 RVA: 0x001F562E File Offset: 0x001F382E
	public HandPoser[] HandPosers
	{
		get
		{
			return this.HandPoser_0;
		}
	}

	// Token: 0x17001E1D RID: 7709
	// (get) Token: 0x0600BD3D RID: 48445 RVA: 0x001F5636 File Offset: 0x001F3836
	// (set) Token: 0x0600BD3E RID: 48446 RVA: 0x001F563E File Offset: 0x001F383E
	public ProceduralWeaponAnimation ProceduralWeaponAnimation { get; set; }

	// Token: 0x17001E1E RID: 7710
	// (get) Token: 0x0600BD3F RID: 48447 RVA: 0x001F5647 File Offset: 0x001F3847
	public TransformLinks HandsHierarchy
	{
		get
		{
			return this.TransformLinks_0;
		}
	}

	// Token: 0x17001E1F RID: 7711
	// (get) Token: 0x0600BD40 RID: 48448 RVA: 0x001F564F File Offset: 0x001F384F
	public StationaryWeapon StationaryWeapon
	{
		get
		{
			return this.StationaryWeapon_0;
		}
	}

	// Token: 0x17001E20 RID: 7712
	// (get) Token: 0x0600BD41 RID: 48449 RVA: 0x001F5657 File Offset: 0x001F3857
	public GClass2108 LeftStanceController
	{
		get
		{
			return this.Gclass2108_0;
		}
	}

	// Token: 0x17001E21 RID: 7713
	// (get) Token: 0x0600BD42 RID: 48450 RVA: 0x001F565F File Offset: 0x001F385F
	// (set) Token: 0x0600BD43 RID: 48451 RVA: 0x001F5667 File Offset: 0x001F3867
	public bool HaveStationalWeapon { get; set; }

	// Token: 0x17001E22 RID: 7714
	// (get) Token: 0x0600BD44 RID: 48452 RVA: 0x001F5670 File Offset: 0x001F3870
	public IAnimator BodyAnimator
	{
		get
		{
			return this.Ianimator_0;
		}
	}

	// Token: 0x17001E23 RID: 7715
	// (get) Token: 0x0600BD45 RID: 48453 RVA: 0x001F5678 File Offset: 0x001F3878
	public IAnimator UnderbarrelWeaponArmsAnimator
	{
		get
		{
			return this.Ianimator_1;
		}
	}

	// Token: 0x0600BD46 RID: 48454 RVA: 0x00530584 File Offset: 0x0052E784
	public GClass2954(PlayerBones bodyBones, IAnimator bodyAnimator, ObservedPlayerView observedPlayerView)
	{
		this.ObservedPlayerView_0 = observedPlayerView;
		this.PlayerBones_0 = bodyBones;
		this.Ianimator_0 = bodyAnimator;
		this.HandPoser_0 = this.PlayerBones_0.Ribcage.Original.GetComponentsInChildren<HandPoser>();
		this.TwistRelax_0 = this.PlayerBones_0.Ribcage.Original.GetComponentsInChildren<TwistRelax>();
		this.LimbIK_0 = this.PlayerBones_0.Ribcage.Original.GetComponentsInChildren<LimbIK>(true);
		this.LimbIK_0[0].enabled = false;
		this.LimbIK_0[1].enabled = false;
	}

	// Token: 0x0600BD47 RID: 48455 RVA: 0x00530698 File Offset: 0x0052E898
	public void UpdatePersonGrip()
	{
		this.HandPoser_0[0].GripWeight = 0f;
		this.HandPoser_0[0].MapGrip(this.TransformLinks_0.GetTransform(ECharacterWeaponBones.HumanLPalm));
		this.HandPoser_0[1].MapGrip(this.TransformLinks_0.GetTransform(ECharacterWeaponBones.HumanRPalm));
		Poser poser = this.HandPoser_0[0];
		Poser poser2 = this.HandPoser_0[1];
		float weight = 1f;
		float weight2 = 1f;
		poser2.weight = weight;
		poser.weight = weight2;
		GripPose[] source = this.PlayerBones_0.WeaponRoot.Original.GetComponentsInChildren<GripPose>().Where(new Func<GripPose, bool>(GClass2954.Class2165.class2165_0.method_0)).ToArray<GripPose>();
		GripPose gripPose = source.Where(new Func<GripPose, bool>(GClass2954.Class2165.class2165_0.method_1)).OrderByDescending(new Func<GripPose, bool>(GClass2954.Class2165.class2165_0.method_2)).ThenByDescending(new Func<GripPose, int>(this.method_12)).FirstOrDefault<GripPose>();
		GripPose gripPose2 = source.Where(new Func<GripPose, bool>(GClass2954.Class2165.class2165_0.method_3)).OrderByDescending(new Func<GripPose, int>(this.method_13)).FirstOrDefault<GripPose>();
		this.HandPoser_0[0].SetGrip(gripPose);
		this.HandPoser_0[1].SetGrip(gripPose2);
		this.HandPoser_0[1].IgnoreIndexFinger = (gripPose2 != null);
		this.Transform_3 = new Transform[]
		{
			gripPose ? gripPose.transform : null,
			gripPose2 ? gripPose2.transform : null
		};
	}

	// Token: 0x0600BD48 RID: 48456 RVA: 0x0053084C File Offset: 0x0052EA4C
	public void ChangeHandsItem(WeaponPrefab itemObject)
	{
		this.WeaponPrefab_0 = itemObject;
		this.TransformLinks_0 = itemObject.Hierarchy;
		this.PlayerBones_0.WeaponRoot.Original = this.TransformLinks_0.GetTransform(ECharacterWeaponBones.Weapon_root);
		this.PlayerBones_0.FindFireport();
		this.method_0();
		this.PlayerBones_0.UpdateImportantBones(this.TransformLinks_0);
		this.TransformLinks_0.GatherIK(this.Transform_1, this.Transform_2, this.Transform_0);
		this.Transform_4 = this.TransformLinks_0.GetTransformOutOfRangeSafe(ECharacterWeaponBones.prop);
		this.Bool_0 = (this.Transform_4 != null);
		if (this.Bool_0)
		{
			this.Transform_5[0] = this.Transform_4;
			this.Transform_5[1] = this.Transform_4.GetChild(0);
			this.Transform_5[2] = this.Transform_4.GetChild(1);
		}
		this.method_2(this.TransformLinks_0);
		this.UpdatePersonGrip();
		this.ProceduralWeaponAnimation.IsAiming = false;
		this.ProceduralWeaponAnimation.ResetScopeRotation();
		this.ProceduralWeaponAnimation.CameraContainer = this.GameObject_0;
		this.ProceduralWeaponAnimation.HandsContainer.CameraAnimatedFP = this.TransformLinks_0.GetTransform(ECharacterWeaponBones.Camera_animated);
		this.Gclass768_0 = itemObject.ContainerCollectionView;
		this.ProceduralWeaponAnimation.InitTransforms(this.TransformLinks_0, this.Gclass768_0);
		this.ProceduralWeaponAnimation.FindMountingPoint(this.TransformLinks_0);
		this.ProceduralWeaponAnimation.FindBipodMountingPoint();
		this.ProceduralWeaponAnimation.method_9(this.WeaponPrefab_0);
		if (this.ObservedPlayerView_0.ObservedPlayerController.HandsController.CurrentHandsControllerType == EHandsControllerType.UsableItem)
		{
			this.ProceduralWeaponAnimation.FindAimTransformsWithoutSights();
			this.ProceduralWeaponAnimation.ManualSetVariables(2f, 0f, 0f, 0f);
		}
	}

	// Token: 0x0600BD49 RID: 48457 RVA: 0x00530A14 File Offset: 0x0052EC14
	public void ManualUpdate(int IK_UPDATE_FRAME_INTERVAL)
	{
		float num = 0f;
		float num2 = this.ObservedPlayerView_0.PlayerBody.PointOfView.Value.IsFirstPerson() ? this.method_1(PlayerAnimator.FIRST_PERSON_CURVE_WEIGHT) : 1f;
		this.method_0();
		if (this.ObservedPlayerView_0.ObservedPlayerController.StateContext.IsInMountedState && this.ObservedPlayerView_0.ObservedPlayerController.StateContext.MountingDirection != EMountSideDirection.Forward)
		{
			this.ProceduralWeaponAnimation.SmoothedTilt = this.ObservedPlayerView_0.ObservedPlayerController.StateContext.CurrentTilt;
			this.ProceduralWeaponAnimation.UpdatePossibleTilt(this.ObservedPlayerView_0.ObservedPlayerController.StateContext.CharacterMovementSpeed, this.ObservedPlayerView_0.ObservedPlayerController.StateContext.PoseLevel);
		}
		else
		{
			this.ProceduralWeaponAnimation.SmoothedTilt = 0f;
		}
		this.ProceduralWeaponAnimation.ProcessEffectors(Time.deltaTime, 2, this.ObservedPlayerView_0.ObservedPlayerController.StateContext.ActualMotion, this.ObservedPlayerView_0.ObservedPlayerController.StateContext.Velocity);
		this.PlayerBones_0.Offset = this.ProceduralWeaponAnimation.HandsContainer.WeaponRootAnim.localPosition;
		this.PlayerBones_0.DeltaRotation = this.ProceduralWeaponAnimation.HandsContainer.WeaponRootAnim.localRotation;
		this.Float_4 = 1f - this.method_1(PlayerAnimator.RIGHT_HAND_WEIGHT) * num2;
		this.Float_5 = 1f - this.method_1(PlayerAnimator.LEFT_HAND_WEIGHT) * num2;
		this.Float_6 = ((this.StationaryWeapon != null || this.ObservedPlayerView_0.ObservedPlayerController.MovementController.ObservedPlayerStateContext.IsInMountedState) ? 0f : (this.method_1(PlayerAnimator.WEAPON_ROOT_3RD) * num2));
		if (Time.frameCount % IK_UPDATE_FRAME_INTERVAL == 0 && this.ObservedPlayerView_0.PlayerBody.PointOfView.Value.IsFirstPerson())
		{
			this.Float_8 = ((this.Float_8 > this.Float_5) ? this.Float_5 : Mathf.SmoothDamp(this.Float_8, this.Float_5, ref this.Float_7, 0.2f));
			this.PlayerBones_0.SetShoulders(1f - this.method_1(PlayerAnimator.LEFT_SHOULDER_WEIGHT), 1f - this.method_1(PlayerAnimator.RIGHT_SHOULDER_WEIGHT));
		}
		this.method_11();
		float num3 = this.method_1(PlayerAnimator.LEFT_STANCE_CURVE);
		this.ProceduralWeaponAnimation.GetLeftStanceCurrentCurveValue(num3);
		this.PlayerBones_0.ShiftWeaponRoot(Time.deltaTime, EPointOfView.ThirdPerson, this.Float_6, false, 0f, 0f, false, false, false, false, false, false);
		this.ProceduralWeaponAnimation.SetHeadRotation(this.ObservedPlayerView_0.ObservedPlayerController.StateContext.HeadRotation);
		this.PlayerBones_0.RotateHead(0f, this.ProceduralWeaponAnimation.GetHeadRotation(), this.LeftStanceController.LeftStance && this.ObservedPlayerView_0.ObservedPlayerController.HandsController.FirearmInHands(), num3, this.ProceduralWeaponAnimation.IsAiming);
		this.HandPoser_0[0].weight = this.Float_5;
		this.LimbIK_0[0].solver.IKRotationWeight = (this.LimbIK_0[0].solver.IKPositionWeight = this.Float_5);
		this.LimbIK_0[1].solver.IKRotationWeight = (this.LimbIK_0[1].solver.IKPositionWeight = this.Float_4);
		this.method_4(num);
		this.method_3(num2);
		this.method_5(num);
		if (this.Float_4 < 1f)
		{
			this.PlayerBones_0.Kinematics(this.Transform_1[1], this.Float_4);
		}
	}

	// Token: 0x0600BD4A RID: 48458 RVA: 0x00530DCC File Offset: 0x0052EFCC
	public void ShiftWeaponRoot()
	{
		this.PlayerBones_0.ShiftWeaponRoot(Time.deltaTime, EPointOfView.ThirdPerson, this.Float_6, false, 0f, 0f, false, false, false, false, false, false);
	}

	// Token: 0x0600BD4B RID: 48459 RVA: 0x001F5680 File Offset: 0x001F3880
	public void ShiftWeaponRoot(Transform targetTransform)
	{
		this.PlayerBones_0.Weapon_Root_Anim.SetPositionAndRotation(targetTransform.position, targetTransform.rotation);
	}

	// Token: 0x0600BD4C RID: 48460 RVA: 0x00530E04 File Offset: 0x0052F004
	public void method_0()
	{
		if (this.StationaryWeapon_0 == null && !this.ObservedPlayerView_0.ObservedPlayerController.MovementController.ObservedPlayerStateContext.IsInMountedState)
		{
			this.WeaponPrefab_0.transform.SetPositionAndRotation(this.PlayerBones_0.Ribcage.Original.position, this.ObservedPlayerView_0.ObservedPlayerController.StateContext.HandsRotation);
		}
		this.GameObject_0.transform.rotation = this.ObservedPlayerView_0.ObservedPlayerController.StateContext.HandsRotation;
	}

	// Token: 0x0600BD4D RID: 48461 RVA: 0x00530E9C File Offset: 0x0052F09C
	public void Shoot(AmmoItemClass ammo)
	{
		float str = 1f + (float)ammo.ammoRec / 100f;
		this.ProceduralWeaponAnimation.Shoot(str);
	}

	// Token: 0x0600BD4E RID: 48462 RVA: 0x001F569E File Offset: 0x001F389E
	public float method_1(int hash)
	{
		return Mathf.Min(this.Ianimator_0.GetFloat(hash), 1f);
	}

	// Token: 0x0600BD4F RID: 48463 RVA: 0x001F56B6 File Offset: 0x001F38B6
	public void method_2(TransformLinks links)
	{
		this.Transform_7 = ((links.Transforms.Length > 18) ? links.GetTransform(ECharacterWeaponBones.weapon_vest_IK_marker) : null);
	}

	// Token: 0x0600BD50 RID: 48464 RVA: 0x001F56D5 File Offset: 0x001F38D5
	public void MouseLook()
	{
		this.Action_0(this.ObservedPlayerView_0);
	}

	// Token: 0x0600BD51 RID: 48465 RVA: 0x00530ECC File Offset: 0x0052F0CC
	public void InitHandsContainer(bool weaponInHands)
	{
		this.GameObject_0 = this.BifacialTransform_0.Original.FindTransform("CameraContainer").gameObject;
		this.ProceduralWeaponAnimation = this.PlayerBones_0.Ribcage.Original.GetComponent<ProceduralWeaponAnimation>();
		this.ProceduralWeaponAnimation.Breath.Physical = this.ObservedPlayerView_0.Physical;
		this.ProceduralWeaponAnimation.ClearPreviousWeapon();
		if (weaponInHands)
		{
			HandsControllerClass handsController = this.ObservedPlayerView_0.ObservedPlayerController.HandsController;
			handsController.OnChangeInHandItem += this.method_9;
			this.ProceduralWeaponAnimation.method_8(handsController, handsController.Weapon, handsController.CurrentWeaponPrefab, new SkillManager.GClass2250());
		}
		this.ProceduralWeaponAnimation.PointOfView = this.ObservedPlayerView_0.PlayerBody.PointOfView;
	}

	// Token: 0x0600BD52 RID: 48466 RVA: 0x00530FA0 File Offset: 0x0052F1A0
	public void UpdateUnderbarrelBones(bool launcherEnable, WeaponPrefab weaponPrefab)
	{
		if (launcherEnable)
		{
			Transform transform = weaponPrefab.transform;
			Transform transform2 = this.PlayerBones_0.WeaponRoot.Original.GetComponentInChildren<AlternativePropBone>().transform;
			this.ProceduralWeaponAnimation.SetLauncherWeaponBone(weaponPrefab.transform, transform2);
			this.TransformLinks_0.GatherUnderbarrelWeaponIK(transform, this.Transform_0);
			return;
		}
		this.UpdateBonesOnWeaponChange(this.TransformLinks_0);
	}

	// Token: 0x0600BD53 RID: 48467 RVA: 0x00531004 File Offset: 0x0052F204
	public void UpdateBonesOnWeaponChange(TransformLinks links)
	{
		this.PlayerBones_0.UpdateImportantBones(links);
		this.method_2(this.TransformLinks_0);
		this.Transform_0 = new Transform[2];
		links.GatherIK(this.Transform_1, this.Transform_2, this.Transform_0);
		this.Transform_4 = links.GetTransformOutOfRangeSafe(ECharacterWeaponBones.prop);
		this.Bool_0 = (this.Transform_4 != null);
		if (this.Bool_0)
		{
			this.Transform_5[0] = this.Transform_4;
			this.Transform_5[1] = this.Transform_4.GetChild(0);
			this.Transform_5[2] = this.Transform_4.GetChild(1);
		}
	}

	// Token: 0x0600BD54 RID: 48468 RVA: 0x005310AC File Offset: 0x0052F2AC
	public void InitPlayerControllerVariables()
	{
		this.ProceduralWeaponAnimation.Walk.Speed = this.ObservedPlayerView_0.ObservedPlayerController.StateContext.CharacterMovementSpeed;
		this.ObservedPlayerView_0.ObservedPlayerController.StateContext.OnStateChanged += this.method_7;
	}

	// Token: 0x0600BD55 RID: 48469 RVA: 0x001F56E8 File Offset: 0x001F38E8
	public void InitLeftStanceController()
	{
		this.Gclass2108_0 = new GClass2108(new Action<bool>(this.method_10), new Func<bool>(this.ObservedPlayerView_0.ObservedPlayerController.HandsController.FirearmInHands));
	}

	// Token: 0x0600BD56 RID: 48470 RVA: 0x00531100 File Offset: 0x0052F300
	public void method_3(float curveWeight)
	{
		if (this.Transform_0 != null && !(this.Transform_0[0] == null))
		{
			Quaternion rotation = Quaternion.Euler(0.65f * this.ObservedPlayerView_0.ObservedPlayerController.StateContext.Pitch, this.ObservedPlayerView_0.ObservedPlayerController.StateContext.Yaw, 0f);
			Vector3 b = rotation * this.ProceduralWeaponAnimation.TurnAway.RElbowShift;
			Vector3 b2 = rotation * this.ProceduralWeaponAnimation.TurnAway.LElbowShift;
			float num = curveWeight * this.method_1(PlayerAnimator.ELBOW_LEFT_WEIGHT);
			if (num < 1f)
			{
				this.PlayerBones_0.BendGoals[0].position = Vector3.Lerp(this.Transform_0[0].position + b2, this.PlayerBones_0.BendGoals[0].position, num);
			}
			float num2 = curveWeight * this.method_1(PlayerAnimator.ELBOW_RIGHT_WEIGHT);
			if (num2 < 1f)
			{
				this.PlayerBones_0.BendGoals[1].position = Vector3.Lerp(this.Transform_0[1].position + b, this.PlayerBones_0.BendGoals[1].position, num2);
			}
			return;
		}
	}

	// Token: 0x0600BD57 RID: 48471 RVA: 0x0053123C File Offset: 0x0052F43C
	public void method_4(float distance2Camera)
	{
		for (int i = 0; i < 2; i++)
		{
			if (!(this.Transform_1[i] == null) && Math.Abs(this.LimbIK_0[i].solver.IKPositionWeight) >= 1E-45f)
			{
				if (this.Transform_3[i] != null && distance2Camera < 40f)
				{
					float value = Vector3.Distance(this.Transform_1[i].position, this.Transform_2[i].position);
					float num = Mathf.InverseLerp(0.1f, 0f, value);
					this.HandPoser_0[i].GripWeight = num;
					this.Vector3_0 = Vector3.Lerp(this.Transform_1[i].position, this.Transform_3[i].position, num);
					this.Quaternion_0 = Quaternion.Lerp(this.Transform_1[i].rotation, this.Transform_3[i].rotation, num);
				}
				else
				{
					this.Vector3_0 = this.Transform_1[i].position;
					this.Quaternion_0 = this.Transform_1[i].rotation;
				}
				if (this.GripPose_0 != null && i == 0)
				{
					this.Vector3_0 = Vector3.Lerp(this.Vector3_0, this.GripPose_0.transform.position, this.BetterValueBlender_0.Value);
					this.Quaternion_0 = Quaternion.Slerp(this.Quaternion_0, this.GripPose_0.transform.rotation, this.BetterValueBlender_0.Value);
				}
				this.LimbIK_0[i].solver.SetIKPosition(this.Vector3_0);
				this.LimbIK_0[i].solver.SetIKRotation(this.Quaternion_0);
			}
		}
	}

	// Token: 0x0600BD58 RID: 48472 RVA: 0x005313FC File Offset: 0x0052F5FC
	public void method_5(float d)
	{
		this.LimbIK_0[0].solver.Update();
		this.LimbIK_0[1].solver.Update();
		bool skip;
		if (!(skip = (d > 40f)))
		{
			TwistRelax[] twistRelax_ = this.TwistRelax_0;
			for (int i = 0; i < twistRelax_.Length; i++)
			{
				twistRelax_[i].Relax();
			}
		}
		this.HandPoser_0[0].ManualUpdate(skip);
		this.HandPoser_0[1].ManualUpdate(skip);
	}

	// Token: 0x0600BD59 RID: 48473 RVA: 0x00531474 File Offset: 0x0052F674
	public void CreateCompass()
	{
		if (this.Bool_3)
		{
			return;
		}
		Transform transform = Singleton<PoolManagerClass>.Instance.CreateFromPool<Transform>(new ResourceKey
		{
			path = "assets/content/weapons/additional_hands/item_compass.bundle"
		});
		transform.SetParent(this.PlayerBones_0.Ribcage.Original, false);
		transform.localRotation = Quaternion.identity;
		transform.localPosition = Vector3.zero;
		this.method_6(transform.gameObject);
		this.Bool_3 = true;
	}

	// Token: 0x0600BD5A RID: 48474 RVA: 0x005314E8 File Offset: 0x0052F6E8
	public void method_6(GameObject obj)
	{
		this.Bool_1 = (obj != null);
		if (this.Bool_1)
		{
			this.CompassArrow_0 = obj.GetComponentInChildren<CompassArrow>();
			this.CompassArrow_0.NorthDirection = Singleton<LevelSettings>.Instance.NorthVector;
			this.CompassArrow_0.enabled = true;
			this.Transform_6[0] = obj.transform;
			this.Transform_6[1] = obj.transform.FindTransform("prop_bone_001");
			this.Transform_6[2] = obj.transform.FindTransform("prop_bone_002");
			obj.SetActive(false);
			return;
		}
		this.Transform_6 = new Transform[3];
		this.Bool_2 = false;
		if (this.CompassArrow_0)
		{
			this.CompassArrow_0.enabled = false;
			this.CompassArrow_0 = null;
		}
	}

	// Token: 0x0600BD5B RID: 48475 RVA: 0x005315B0 File Offset: 0x0052F7B0
	public void SetPropVisibility(bool isVisible)
	{
		if (this.Bool_1 && this.Bool_0)
		{
			this.Transform_6[0].gameObject.SetActive(isVisible);
			this.Transform_6[0].transform.SetPositionAndRotation(this.Transform_5[0].position, this.Transform_5[0].rotation);
			this.CompassArrow_0.enabled = isVisible;
			this.Bool_2 = isVisible;
		}
	}

	// Token: 0x0600BD5C RID: 48476 RVA: 0x00531620 File Offset: 0x0052F820
	public void PropUpdate()
	{
		if (!this.Bool_2)
		{
			return;
		}
		if (this.Bool_0 && this.Bool_2)
		{
			for (int i = 0; i < this.Transform_5.Length; i++)
			{
				this.Transform_6[i].SetPositionAndRotation(this.Transform_5[i].position, this.Transform_5[i].rotation);
			}
		}
		if (this.Float_5 < 1f)
		{
			Quaternion rhs = Quaternion.Inverse(this.Transform_1[0].rotation) * this.Transform_5[0].rotation;
			Vector3 position = this.Transform_1[0].InverseTransformPoint(this.Transform_5[0].position);
			this.Transform_6[0].position = this.PlayerBones_0.LeftPalm.TransformPoint(position);
			this.Transform_6[0].rotation = this.PlayerBones_0.LeftPalm.rotation * rhs;
		}
	}

	// Token: 0x0600BD5D RID: 48477 RVA: 0x001F571C File Offset: 0x001F391C
	public void method_7(EPlayerState previousState, EPlayerState nextState)
	{
		this.ProceduralWeaponAnimation.WalkEffectorEnabled = (nextState == EPlayerState.Run);
		this.ProceduralWeaponAnimation.DrawEffectorEnabled = (nextState != EPlayerState.ProneMove);
		this.ProceduralWeaponAnimation.TiltBlender.Target = (float)((nextState == EPlayerState.Idle || nextState == EPlayerState.ProneIdle) ? 1 : 0);
	}

	// Token: 0x0600BD5E RID: 48478 RVA: 0x00531714 File Offset: 0x0052F914
	public void SpawnInHands(Item item, string parentBone)
	{
		this.GameObject_1 = Singleton<PoolManagerClass>.Instance.CreateItem(item, true);
		Transform transform = this.GameObject_1.transform.FindTransform("pivot");
		Transform transform2 = this.LimbIK_0[0].solver.bone3.transform.FindTransform(parentBone);
		this.GameObject_1.transform.SetParent(transform2, false);
		this.GameObject_1.transform.localRotation = Quaternion.identity;
		this.GameObject_1.transform.localPosition = Vector3.zero;
		this.GameObject_1.SetActive(true);
		if (transform != null)
		{
			Quaternion rhs = Quaternion.Inverse(transform.rotation) * transform2.rotation;
			this.GameObject_1.transform.localRotation *= rhs;
			Vector3 b = transform2.position - transform.position;
			this.GameObject_1.transform.position += b;
			return;
		}
		string str = "pivot not found in ";
		GameObject gameObject_ = this.GameObject_1;
		Debug.LogError(str + ((gameObject_ != null) ? gameObject_.ToString() : null) + " for keyId = " + item.Id);
	}

	// Token: 0x0600BD5F RID: 48479 RVA: 0x001F575C File Offset: 0x001F395C
	public void UnspawnInHands()
	{
		if (this.GameObject_1 == null)
		{
			return;
		}
		AssetPoolObject.ReturnToPool(this.GameObject_1, true);
		this.GameObject_1 = null;
	}

	// Token: 0x0600BD60 RID: 48480 RVA: 0x00531848 File Offset: 0x0052FA48
	public void method_8()
	{
		if (this.StationaryWeapon_0 == null)
		{
			return;
		}
		this.ProceduralWeaponAnimation.SetStrategy(new GClass911());
		this.LeftStanceController.DisableLeftStanceAnimFromHandsAction();
		this.Bool_4 = true;
		this.StationaryWeapon_0.Hide(false);
		this.StationaryWeapon_0.SetPivots(this.TransformLinks_0);
		this.Action_0 = ((this.StationaryWeapon.Animation == StationaryWeapon.EStationaryAnimationType.AGS_17) ? GClass2954.AGSRotationFunction : GClass2954.UtesRotationFunction);
	}

	// Token: 0x0600BD61 RID: 48481 RVA: 0x005318C4 File Offset: 0x0052FAC4
	public void ExitFromStationaryWeapon()
	{
		this.ProceduralWeaponAnimation.SetStrategy(EPointOfView.ThirdPerson);
		StationaryWeapon stationaryWeapon_ = this.StationaryWeapon_0;
		if (stationaryWeapon_ != null)
		{
			stationaryWeapon_.Unlock(this.ObservedPlayerView_0.ProfileId);
		}
		StationaryWeapon stationaryWeapon_2 = this.StationaryWeapon_0;
		if (stationaryWeapon_2 != null)
		{
			stationaryWeapon_2.Show();
		}
		this.StationaryWeapon_0 = null;
		this.HaveStationalWeapon = false;
		this.Bool_4 = false;
		this.ObservedPlayerView_0.PlayerAnimator.SetStationary(false);
		this.Action_0 = GClass2954.DefaultRotationFunction;
	}

	// Token: 0x0600BD62 RID: 48482 RVA: 0x0053193C File Offset: 0x0052FB3C
	public void UpdateStationaryWeaponPosition()
	{
		if (this.Bool_4)
		{
			StationaryWeapon stationaryWeapon = this.StationaryWeapon;
			if (stationaryWeapon == null)
			{
				return;
			}
			stationaryWeapon.ManualUpdate(this.ProceduralWeaponAnimation.HandsContainer.Weapon.position, this.ProceduralWeaponAnimation.HandsContainer.Weapon.rotation);
		}
	}

	// Token: 0x0600BD63 RID: 48483 RVA: 0x0053198C File Offset: 0x0052FB8C
	public Task SetStationaryWeaponOnSpawn(Weapon weapon)
	{
		GClass2954.Struct820 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2954_0 = this;
		@struct.weapon = weapon;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2954.Struct820>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BD64 RID: 48484 RVA: 0x005319D8 File Offset: 0x0052FBD8
	public void SetStationaryWeapon(GClass2832 commandMessage)
	{
		GClass2954.Class2166 @class = new GClass2954.Class2166();
		@class.commandMessage = commandMessage;
		StationaryWeapon stationaryWeapon_ = Singleton<GameWorld>.Instance.FindStationaryWeapon(@class.commandMessage.StationaryWeaponId);
		if (@class.commandMessage.StationaryCommand == StationaryPacketStruct.EStationaryCommand.Occupy)
		{
			this.StationaryWeapon_0 = stationaryWeapon_;
			this.HaveStationalWeapon = true;
			this.ObservedPlayerView_0.PlayerAnimator.SetApproached(true);
			this.ObservedPlayerView_0.PlayerAnimator.SetStationary(true);
			this.ObservedPlayerView_0.PlayerAnimator.SetStationaryType((int)this.StationaryWeapon_0.Animation);
		}
		else if (@class.commandMessage.StationaryCommand == StationaryPacketStruct.EStationaryCommand.Denied)
		{
			this.ExitFromStationaryWeapon();
		}
		if (this.StationaryWeapon_0 == null)
		{
			return;
		}
		Weapon weapon = this.StationaryWeapon_0.Item as Weapon;
		if (weapon == null)
		{
			return;
		}
		Item item = @class.commandMessage.Magazine.Deserialize(null);
		HandsControllerClass.SetupItemInSlot(weapon.AllSlots.First(new Func<Slot, bool>(@class.method_0)), item);
		if (@class.commandMessage.ChamberAmmo != null)
		{
			Item item2 = @class.commandMessage.ChamberAmmo.Deserialize(null);
			HandsControllerClass.SetupItemInSlot(weapon.AllSlots.First(new Func<Slot, bool>(@class.method_1)), item2);
		}
		this.StationaryWeapon_0.InitMagazine();
		this.StationaryWeapon_0.ObserverMagazineAmmoCount = @class.commandMessage.AmmoInMagCount;
	}

	// Token: 0x0600BD65 RID: 48485 RVA: 0x001F5780 File Offset: 0x001F3980
	public void EnterMountingState()
	{
		this.Action_0 = GClass2954.MountingRotationFunction;
	}

	// Token: 0x0600BD66 RID: 48486 RVA: 0x001F578D File Offset: 0x001F398D
	public void ExitMountingState()
	{
		this.Action_0 = GClass2954.DefaultRotationFunction;
	}

	// Token: 0x0600BD67 RID: 48487 RVA: 0x001F579A File Offset: 0x001F399A
	public void ApplyDeath()
	{
		if (this.StationaryWeapon_0 != null)
		{
			this.ExitFromStationaryWeapon();
		}
	}

	// Token: 0x0600BD68 RID: 48488 RVA: 0x001F57B0 File Offset: 0x001F39B0
	public void SetIKInteract(GripPose grip)
	{
		this.HandPosers[0].MapIkPalm(grip);
		this.GripPose_0 = grip;
		this.BetterValueBlender_0.Value = 0f;
	}

	// Token: 0x0600BD69 RID: 48489 RVA: 0x001F57D7 File Offset: 0x001F39D7
	public void UpdateIKInteract(float progress)
	{
		this.BetterValueBlender_0.Value = progress;
	}

	// Token: 0x0600BD6A RID: 48490 RVA: 0x001F57E5 File Offset: 0x001F39E5
	public void ClearIKInteract()
	{
		this.HandPosers[0].MapIkPalm(null);
		this.GripPose_0 = null;
		this.BetterValueBlender_0.Value = 0f;
	}

	// Token: 0x0600BD6B RID: 48491 RVA: 0x00531B28 File Offset: 0x0052FD28
	public void method_9(ValueTuple<Item, WeaponPrefab> prevState, ValueTuple<Item, WeaponPrefab> newState)
	{
		if (this.StationaryWeapon_0 == null)
		{
			return;
		}
		Weapon weapon = prevState.Item1 as Weapon;
		if (weapon != null && weapon.IsStationaryWeapon)
		{
			this.ExitFromStationaryWeapon();
			return;
		}
		Weapon weapon2 = newState.Item1 as Weapon;
		if (weapon2 != null && weapon2.IsStationaryWeapon)
		{
			this.method_8();
		}
	}

	// Token: 0x0600BD6C RID: 48492 RVA: 0x001F580C File Offset: 0x001F3A0C
	public void StationaryWeaponFire()
	{
		if (this.StationaryWeapon_0 == null)
		{
			return;
		}
		this.StationaryWeapon_0.ObservedShot();
	}

	// Token: 0x0600BD6D RID: 48493 RVA: 0x001F5828 File Offset: 0x001F3A28
	public void Dispose()
	{
		this.ProceduralWeaponAnimation.Clear();
	}

	// Token: 0x0600BD6E RID: 48494 RVA: 0x001F5835 File Offset: 0x001F3A35
	public void SetAnimatorLeftStanceToCacheValueInIdleState()
	{
		if (this.ObservedPlayerView_0.ObservedPlayerController.MovementController.ObservedPlayerStateContext.CurrentStateName != EPlayerState.Idle)
		{
			return;
		}
		this.Gclass2108_0.SetAnimatorLeftStanceToCacheFromHandsAction();
	}

	// Token: 0x0600BD6F RID: 48495 RVA: 0x001F5860 File Offset: 0x001F3A60
	public void method_10(bool value)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.Ianimator_0.SetBool(PlayerAnimator.LEFT_STANCE_BOOL_HASH, value);
	}

	// Token: 0x0600BD70 RID: 48496 RVA: 0x00531B80 File Offset: 0x0052FD80
	public void method_11()
	{
		if (this.Transform_1[0] != null && this.Transform_7 != null)
		{
			this.Float_2 = ((this.ObservedPlayerView_0.ObservedPlayerController.HandsController.InReloadOperation || this.ObservedPlayerView_0.IsInventoryOpened) ? Mathf.InverseLerp(this.Vector2_0.x, this.Vector2_0.y, Vector3.Distance(this.Transform_1[0].position, this.Transform_7.position)) : Mathf.Lerp(this.Float_2, 0f, Time.deltaTime * this.Float_3));
			this.Ianimator_0.SetLayerWeight(2, this.Float_2);
			return;
		}
		this.Ianimator_0.SetLayerWeight(2, 0f);
	}

	// Token: 0x0600BD72 RID: 48498 RVA: 0x001F5881 File Offset: 0x001F3A81
	[CompilerGenerated]
	public int method_12(GripPose x)
	{
		return HandPoser.NumParents(x.transform, this.PlayerBones_0.WeaponRoot.Original, 0);
	}

	// Token: 0x0600BD73 RID: 48499 RVA: 0x001F589F File Offset: 0x001F3A9F
	[CompilerGenerated]
	public int method_13(GripPose x)
	{
		return HandPoser.NumParents(x.transform, this.PlayerBones_0.WeaponRoot.Original, 0);
	}

	// Token: 0x040096EE RID: 38638
	[NonSerialized]
	public const float Float_0 = 0.1f;

	// Token: 0x040096EF RID: 38639
	[NonSerialized]
	public const int Int_0 = 40;

	// Token: 0x040096F0 RID: 38640
	[NonSerialized]
	public const string String_0 = "assets/content/weapons/additional_hands/item_compass.bundle";

	// Token: 0x040096F1 RID: 38641
	[NonSerialized]
	public const float Float_1 = 2f;

	// Token: 0x040096F2 RID: 38642
	[NonSerialized]
	public Action<ObservedPlayerView> Action_0 = GClass2954.DefaultRotationFunction;

	// Token: 0x040096F3 RID: 38643
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x040096F4 RID: 38644
	[NonSerialized]
	public PlayerBones PlayerBones_0;

	// Token: 0x040096F5 RID: 38645
	[NonSerialized]
	public IAnimator Ianimator_0;

	// Token: 0x040096F6 RID: 38646
	[NonSerialized]
	public HandPoser[] HandPoser_0;

	// Token: 0x040096F7 RID: 38647
	[NonSerialized]
	public LimbIK[] LimbIK_0;

	// Token: 0x040096F8 RID: 38648
	[NonSerialized]
	public TwistRelax[] TwistRelax_0;

	// Token: 0x040096F9 RID: 38649
	[NonSerialized]
	public WeaponPrefab WeaponPrefab_0;

	// Token: 0x040096FA RID: 38650
	[NonSerialized]
	public Transform[] Transform_0 = new Transform[2];

	// Token: 0x040096FB RID: 38651
	[NonSerialized]
	public Transform[] Transform_1 = new Transform[2];

	// Token: 0x040096FC RID: 38652
	[NonSerialized]
	public Transform[] Transform_2 = new Transform[2];

	// Token: 0x040096FD RID: 38653
	[NonSerialized]
	public Transform[] Transform_3;

	// Token: 0x040096FE RID: 38654
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040096FF RID: 38655
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04009700 RID: 38656
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04009701 RID: 38657
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04009702 RID: 38658
	[NonSerialized]
	public CompassArrow CompassArrow_0;

	// Token: 0x04009703 RID: 38659
	[NonSerialized]
	public Transform Transform_4;

	// Token: 0x04009704 RID: 38660
	[NonSerialized]
	public GClass768 Gclass768_0;

	// Token: 0x04009705 RID: 38661
	[NonSerialized]
	public float Float_2;

	// Token: 0x04009706 RID: 38662
	[NonSerialized]
	public GClass2108 Gclass2108_0;

	// Token: 0x04009707 RID: 38663
	[NonSerialized]
	public StationaryWeapon StationaryWeapon_0;

	// Token: 0x04009708 RID: 38664
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04009709 RID: 38665
	[NonSerialized]
	public Transform[] Transform_5 = new Transform[3];

	// Token: 0x0400970A RID: 38666
	[NonSerialized]
	public Transform[] Transform_6 = new Transform[3];

	// Token: 0x0400970B RID: 38667
	[NonSerialized]
	public TransformLinks TransformLinks_0;

	// Token: 0x0400970C RID: 38668
	[CompilerGenerated]
	[NonSerialized]
	public GameObject GameObject_0_1;

	// Token: 0x0400970D RID: 38669
	[CompilerGenerated]
	[NonSerialized]
	public ProceduralWeaponAnimation ProceduralWeaponAnimation_0;

	// Token: 0x0400970E RID: 38670
	[NonSerialized]
	public Transform Transform_7;

	// Token: 0x0400970F RID: 38671
	[NonSerialized]
	public Vector2 Vector2_0 = new Vector2(0.5f, 0.2f);

	// Token: 0x04009710 RID: 38672
	[NonSerialized]
	public float Float_3 = 3f;

	// Token: 0x04009711 RID: 38673
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04009712 RID: 38674
	[NonSerialized]
	public IAnimator Ianimator_1;

	// Token: 0x04009713 RID: 38675
	[NonSerialized]
	public Quaternion Quaternion_0;

	// Token: 0x04009714 RID: 38676
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04009715 RID: 38677
	[NonSerialized]
	public float Float_4;

	// Token: 0x04009716 RID: 38678
	[NonSerialized]
	public float Float_5;

	// Token: 0x04009717 RID: 38679
	[NonSerialized]
	public float Float_6;

	// Token: 0x04009718 RID: 38680
	[NonSerialized]
	public float Float_7;

	// Token: 0x04009719 RID: 38681
	[NonSerialized]
	public float Float_8;

	// Token: 0x0400971A RID: 38682
	[NonSerialized]
	public GripPose GripPose_0;

	// Token: 0x0400971B RID: 38683
	[NonSerialized]
	public Player.BetterValueBlender BetterValueBlender_0 = new Player.BetterValueBlender
	{
		Speed = 3f
	};

	// Token: 0x0400971C RID: 38684
	public static Action<ObservedPlayerView> DefaultRotationFunction = new Action<ObservedPlayerView>(GClass2954.Class2165.class2165_0.method_4);

	// Token: 0x0400971D RID: 38685
	public static Action<ObservedPlayerView> UtesRotationFunction = new Action<ObservedPlayerView>(GClass2954.Class2165.class2165_0.method_5);

	// Token: 0x0400971E RID: 38686
	public static Action<ObservedPlayerView> AGSRotationFunction = new Action<ObservedPlayerView>(GClass2954.Class2165.class2165_0.method_6);

	// Token: 0x0400971F RID: 38687
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04009720 RID: 38688
	public static Action<ObservedPlayerView> MountingRotationFunction = new Action<ObservedPlayerView>(GClass2954.Class2165.class2165_0.method_7);

	// Token: 0x04009721 RID: 38689
	[NonSerialized]
	public GameObject GameObject_1;

	// Token: 0x02002F52 RID: 12114
	[CompilerGenerated]
	[Serializable]
	public class Class2165
	{
		// Token: 0x060138C0 RID: 80064 RVA: 0x0024C4CE File Offset: 0x0024A6CE
		public bool method_0(GripPose x)
		{
			return x.GripType == GripPose.EGripType.Common || x.GripType == GripPose.EGripType.UnderbarrelWeapon;
		}

		// Token: 0x060138C1 RID: 80065 RVA: 0x0024C4E3 File Offset: 0x0024A6E3
		public bool method_1(GripPose x)
		{
			return x.Hand == GripPose.EHand.Left;
		}

		// Token: 0x060138C2 RID: 80066 RVA: 0x0024C4EE File Offset: 0x0024A6EE
		public bool method_2(GripPose x)
		{
			return x.GripType == GripPose.EGripType.UnderbarrelWeapon;
		}

		// Token: 0x060138C3 RID: 80067 RVA: 0x0024C4F9 File Offset: 0x0024A6F9
		public bool method_3(GripPose x)
		{
			return x.Hand == GripPose.EHand.Right;
		}

		// Token: 0x060138C4 RID: 80068 RVA: 0x006CEB24 File Offset: 0x006CCD24
		public void method_4(ObservedPlayerView observedPlayerView)
		{
			if (observedPlayerView.UsedSimplifiedSkeleton)
			{
				return;
			}
			Quaternion handsRotation = observedPlayerView.ObservedPlayerController.StateContext.HandsRotation;
			observedPlayerView.ObservedPlayerController.HandsController.ItemGameObject.transform.SetPositionAndRotation(observedPlayerView.PlayerBones.Ribcage.Original.position, handsRotation);
		}

		// Token: 0x060138C5 RID: 80069 RVA: 0x006CEB7C File Offset: 0x006CCD7C
		public void method_5(ObservedPlayerView observedPlayerView)
		{
			GClass2954 bundleAnimationBones = observedPlayerView.BundleAnimationBones;
			ObservedPlayerControllerClass observedPlayerController = observedPlayerView.ObservedPlayerController;
			StationaryWeapon stationaryWeapon = bundleAnimationBones.StationaryWeapon;
			Quaternion handsRotation = observedPlayerController.StateContext.HandsRotation;
			observedPlayerController.HandsController.ItemGameObject.transform.rotation = handsRotation;
			Vector3 b = stationaryWeapon.Hinge.position - bundleAnimationBones.HandsHierarchy.GetTransform(ECharacterWeaponBones.Weapon_root).TransformPoint(stationaryWeapon.Hinge.localPosition);
			observedPlayerController.HandsController.ItemGameObject.transform.position += b;
			bundleAnimationBones.StationaryWeapon.OnRotation();
		}

		// Token: 0x060138C6 RID: 80070 RVA: 0x006CEC18 File Offset: 0x006CCE18
		public void method_6(ObservedPlayerView observedPlayerView)
		{
			GClass2954 bundleAnimationBones = observedPlayerView.BundleAnimationBones;
			ObservedPlayerControllerClass observedPlayerController = observedPlayerView.ObservedPlayerController;
			Quaternion quaternion = Quaternion.Euler(0f, observedPlayerController.StateContext.Yaw, 0f);
			Quaternion rotation = Quaternion.Euler(observedPlayerController.StateContext.Pitch - 90f, observedPlayerController.StateContext.Yaw, 0f);
			StationaryWeapon stationaryWeapon = bundleAnimationBones.StationaryWeapon;
			Quaternion rotation2 = quaternion;
			observedPlayerController.HandsController.ItemGameObject.transform.rotation = rotation2;
			Vector3 b = stationaryWeapon.Hinge.position - bundleAnimationBones.HandsHierarchy.GetTransform(ECharacterWeaponBones.Weapon_root).TransformPoint(stationaryWeapon.Hinge.localPosition);
			bundleAnimationBones.HandsHierarchy.GetCachedTransform(3).rotation = rotation;
			observedPlayerController.HandsController.ItemGameObject.transform.position += b;
			bundleAnimationBones.StationaryWeapon.OnRotation();
		}

		// Token: 0x060138C7 RID: 80071 RVA: 0x006CED04 File Offset: 0x006CCF04
		public void method_7(ObservedPlayerView observedPlayerView)
		{
			ObservedPlayerControllerClass observedPlayerController = observedPlayerView.ObservedPlayerController;
			Quaternion handsRotation = observedPlayerController.StateContext.HandsRotation;
			observedPlayerController.HandsController.ItemGameObject.transform.rotation = handsRotation;
			ProceduralWeaponAnimation proceduralWeaponAnimation = observedPlayerController.HandsController.BundleAnimationBones.ProceduralWeaponAnimation;
			Vector3 a = observedPlayerController.StateContext.MountingPoint + Vector3.up * observedPlayerController.StateContext.CurrentMountingPointVerticalOffset;
			Vector3 position = (observedPlayerController.StateContext.MountingDirection != EMountSideDirection.Forward || !proceduralWeaponAnimation.IsBipodUsed) ? proceduralWeaponAnimation.HandsContainer.MountingRotationCenter : proceduralWeaponAnimation.HandsContainer.MountingRotationCenterBipods;
			Vector3 b = a - proceduralWeaponAnimation.HandsContainer.WeaponRoot.TransformPoint(position);
			observedPlayerController.HandsController.BundleAnimationBones.Vector3_1 = observedPlayerController.HandsController.ItemGameObject.transform.position + b;
			float num = (Time.time - observedPlayerController.StateContext.MountingStartTransitionTime) / (observedPlayerController.StateContext.MountingTransitionTime - observedPlayerController.StateContext.MountingStartTransitionTime);
			if (observedPlayerController.StateContext.IsExitingMountedState)
			{
				num = 1f - num;
			}
			Vector3 position2 = Vector3.Lerp(observedPlayerView.PlayerBones.Ribcage.Original.position, observedPlayerController.HandsController.BundleAnimationBones.Vector3_1, num);
			observedPlayerController.HandsController.ItemGameObject.transform.position = position2;
			observedPlayerController.HandsController.ItemGameObject.transform.rotation = handsRotation;
		}

		// Token: 0x04010512 RID: 66834
		public static readonly GClass2954.Class2165 class2165_0 = new GClass2954.Class2165();

		// Token: 0x04010513 RID: 66835
		public static Func<GripPose, bool> func_0;

		// Token: 0x04010514 RID: 66836
		public static Func<GripPose, bool> func_1;

		// Token: 0x04010515 RID: 66837
		public static Func<GripPose, bool> func_2;

		// Token: 0x04010516 RID: 66838
		public static Func<GripPose, bool> func_3;
	}

	// Token: 0x02002F53 RID: 12115
	[CompilerGenerated]
	public class Class2166
	{
		// Token: 0x060138C9 RID: 80073 RVA: 0x0024C50C File Offset: 0x0024A70C
		public bool method_0(Slot s)
		{
			return s.FullId == this.commandMessage.MagazineSlotModeID;
		}

		// Token: 0x060138CA RID: 80074 RVA: 0x0024C524 File Offset: 0x0024A724
		public bool method_1(Slot s)
		{
			return s.FullId == this.commandMessage.ChamberSlotModeID;
		}

		// Token: 0x04010517 RID: 66839
		public GClass2832 commandMessage;
	}
}
