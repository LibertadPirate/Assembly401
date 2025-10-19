using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AnimationEventSystem;
using EFT;
using JetBrains.Annotations;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000807 RID: 2055
public class MenuPlayerPoser : MonoBehaviour, IActorEvents
{
	// Token: 0x17000A65 RID: 2661
	// (get) Token: 0x06004338 RID: 17208 RVA: 0x001A4721 File Offset: 0x001A2921
	// (set) Token: 0x06004339 RID: 17209 RVA: 0x001A4729 File Offset: 0x001A2929
	public Animator PlayerAnimatorController { get; set; }

	// Token: 0x17000A66 RID: 2662
	// (set) Token: 0x0600433A RID: 17210 RVA: 0x00378B08 File Offset: 0x00376D08
	public bool Boolean_0
	{
		set
		{
			WeaponAnimationSpeedControllerClass.SetPatrol(this._weaponAnimator, value);
			if (this._blender != null)
			{
				this._blender.Blender.Target = (float)(value ? 0 : 1);
			}
			this._crutchBlender.Target = (float)(value ? 1 : 0);
		}
	}

	// Token: 0x17000A67 RID: 2663
	// (get) Token: 0x0600433B RID: 17211 RVA: 0x001A4732 File Offset: 0x001A2932
	public static int Int32_0
	{
		get
		{
			return UnityEngine.Random.Range(2, 11);
		}
	}

	// Token: 0x0600433C RID: 17212 RVA: 0x00378B54 File Offset: 0x00376D54
	public void Init(Animator playerAnimatorController)
	{
		this._eventConsumers.Add(this);
		Behaviour behaviour = this.Limbs[0];
		this.Limbs[1].enabled = false;
		behaviour.enabled = false;
		this._handPosers = new HandPoser[]
		{
			this.LeftHandPoser,
			this.RightHandPoser
		};
		this.LeftHandPoser.enabled = false;
		this.RightHandPoser.enabled = false;
		this.PlayerAnimatorController = playerAnimatorController;
		this._randomAnimationsCount = this.PlayerAnimatorController.GetInteger(PlayerAnimator.UI_RANDOM_ANIMATIONS_COUNT);
		this._initialized = true;
	}

	// Token: 0x0600433D RID: 17213 RVA: 0x00378BE4 File Offset: 0x00376DE4
	public void ChangeWeapon([CanBeNull] AnimationEventsEmitter eventsEmitter, [CanBeNull] IAnimator animator, [CanBeNull] TransformLinks links, bool canReload, bool canCheckChamber, bool animate = true)
	{
		if (!this._initialized)
		{
			this.Init(base.GetComponent<Animator>());
		}
		this.method_6();
		this._canReload = canReload;
		this._canCheckChamber = canCheckChamber;
		this._weaponAnimationType = -1;
		this._gestureAnimationType = EInteraction.None;
		this._animate = animate;
		this._weaponAnimations = new List<ValueTuple<int, Action<IAnimator>>>
		{
			new ValueTuple<int, Action<IAnimator>>(WeaponAnimationSpeedControllerClass.TRIGGER_LOOK, new Action<IAnimator>(WeaponAnimationSpeedControllerClass.TriggerLook))
		};
		if (this._canCheckChamber)
		{
			this._weaponAnimations.Add(new ValueTuple<int, Action<IAnimator>>(WeaponAnimationSpeedControllerClass.TRIGGER_CHECKCHAMBER, new Action<IAnimator>(WeaponAnimationSpeedControllerClass.TriggerCheckChamber)));
		}
		if (this._canReload)
		{
			this._weaponAnimations.Add(new ValueTuple<int, Action<IAnimator>>(WeaponAnimationSpeedControllerClass.TRIGGER_CHECKAMMO, new Action<IAnimator>(WeaponAnimationSpeedControllerClass.TriggerCheckAmmo)));
			this._weaponAnimations.Add(new ValueTuple<int, Action<IAnimator>>(WeaponAnimationSpeedControllerClass.TRIGGER_RELOAD, new Action<IAnimator>(WeaponAnimationSpeedControllerClass.TriggerReload)));
		}
		if (links != null)
		{
			this.PBones.UpdateImportantBones(links);
		}
		this._animEventEmitter = eventsEmitter;
		if (this._animEventEmitter != null)
		{
			this._animEventEmitter.OnEventAction += this.method_4;
		}
		if (animator != null)
		{
			this._weaponAnimator = animator;
			this._weaponAnimator.enabled = true;
			WeaponAnimationSpeedControllerClass.SetActive(this._weaponAnimator, true);
			this.Boolean_0 = true;
			this._weaponAnimator.Play("PATROL", 1, 0f);
			WeaponAnimationSpeedControllerClass.SetCanReload(this._weaponAnimator, this._canReload);
		}
		if (links != null)
		{
			links.GatherIK(this._markers, this._gripReferences, this._elbowBends);
		}
		this.method_5(links);
		this.LateUpdate();
	}

	// Token: 0x0600433E RID: 17214 RVA: 0x00378D84 File Offset: 0x00376F84
	public void OnWeaponOperationStart()
	{
		if (!this._initialized)
		{
			return;
		}
		if (this._weaponAnimationType >= 0)
		{
			this._weaponAnimations[this._weaponAnimationType].Item2(this._weaponAnimator);
			return;
		}
		if (this._gestureAnimationType != EInteraction.None)
		{
			this.method_1(this._gestureAnimationType);
			return;
		}
		this._patrolDelayed = false;
		this.PlayerAnimatorController.SetBool(PlayerAnimator.UI_WEAPON_OPERATION, false);
		this.OnWeaponOperationEnd();
	}

	// Token: 0x0600433F RID: 17215 RVA: 0x001A473C File Offset: 0x001A293C
	public void OnWeaponOperationEnd()
	{
		if (!this._initialized)
		{
			return;
		}
		this.Boolean_0 = true;
		WeaponAnimationSpeedControllerClass.SetCanReload(this._weaponAnimator, this._canReload);
	}

	// Token: 0x06004340 RID: 17216 RVA: 0x00378DF8 File Offset: 0x00376FF8
	public void OnRandomizeAnimation()
	{
		if (!this._initialized)
		{
			return;
		}
		if (this._animate && this._weaponAnimator != null)
		{
			switch (UnityEngine.Random.Range(0, 3))
			{
			case 0:
				break;
			case 1:
				this.PlayerAnimatorController.SetInteger(PlayerAnimator.UI_RANDOM_TRANSITION, UnityEngine.Random.Range(1, this._randomAnimationsCount + 1));
				return;
			case 2:
			{
				this._weaponAnimationType = UnityEngine.Random.Range(0, this._weaponAnimations.Count);
				ValueTuple<int, Action<IAnimator>> valueTuple = this._weaponAnimations[this._weaponAnimationType];
				if (!this._weaponAnimator.HasParameter(valueTuple.Item1))
				{
					this._weaponAnimationType = -1;
					this.PlayerAnimatorController.SetInteger(PlayerAnimator.UI_RANDOM_TRANSITION, 0);
					return;
				}
				this.method_0();
				return;
			}
			case 3:
				this._gestureAnimationType = this._gestures[UnityEngine.Random.Range(1, this._gestures.Count)];
				this.method_0();
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		this.PlayerAnimatorController.SetInteger(PlayerAnimator.UI_RANDOM_TRANSITION, 0);
	}

	// Token: 0x06004341 RID: 17217 RVA: 0x001A475F File Offset: 0x001A295F
	public void method_0()
	{
		this.PlayerAnimatorController.SetBool(PlayerAnimator.UI_WEAPON_OPERATION, true);
		this.PlayerAnimatorController.SetInteger(PlayerAnimator.UI_RANDOM_TRANSITION, 0);
		this.Boolean_0 = false;
		this._patrolDelayed = true;
	}

	// Token: 0x06004342 RID: 17218 RVA: 0x001A4791 File Offset: 0x001A2991
	public void method_1(EInteraction index)
	{
		WeaponAnimationSpeedControllerClass.TriggerGesture(this._weaponAnimator);
		WeaponAnimationSpeedControllerClass.SetUseLeftHand(this._weaponAnimator, true);
		WeaponAnimationSpeedControllerClass.SetLActionIndex(this._weaponAnimator, 0);
		WeaponAnimationSpeedControllerClass.SetGestureIndex(this._weaponAnimator, (float)(index - EInteraction.ThereGesture));
	}

	// Token: 0x06004343 RID: 17219 RVA: 0x00378F00 File Offset: 0x00377100
	public void method_2()
	{
		if (this._ammoToLoad < 0)
		{
			this._ammoToLoad = MenuPlayerPoser.Int32_0;
		}
		this._ammoToLoad--;
		if (this._ammoToLoad != 0)
		{
			return;
		}
		WeaponAnimationSpeedControllerClass.SetCanReload(this._weaponAnimator, false);
		this._ammoToLoad = MenuPlayerPoser.Int32_0;
	}

	// Token: 0x06004344 RID: 17220 RVA: 0x001A47C6 File Offset: 0x001A29C6
	public void method_3()
	{
		if (this._patrolDelayed)
		{
			this._patrolDelayed = false;
			return;
		}
		this.PlayerAnimatorController.SetBool(PlayerAnimator.UI_WEAPON_OPERATION, false);
	}

	// Token: 0x06004345 RID: 17221 RVA: 0x001A47E9 File Offset: 0x001A29E9
	public void method_4(int functionNameHash, AnimationEventParameter parameter)
	{
		GClass756.AnimatorEventHandler(this._eventConsumers, functionNameHash, parameter);
	}

	// Token: 0x06004346 RID: 17222 RVA: 0x00378F50 File Offset: 0x00377150
	public void method_5(TransformLinks transforms = null)
	{
		this._handPosers[0].GripWeight = 0f;
		float weight2;
		if (transforms == null)
		{
			Poser poser = this._handPosers[0];
			Poser poser2 = this._handPosers[1];
			float weight = 0f;
			weight2 = 0f;
			poser2.weight = weight;
			poser.weight = weight2;
			return;
		}
		this._handPosers[0].MapGrip(transforms.GetTransform(ECharacterWeaponBones.HumanLPalm));
		this._handPosers[1].MapGrip(transforms.GetTransform(ECharacterWeaponBones.HumanRPalm));
		Poser poser3 = this._handPosers[0];
		Poser poser4 = this._handPosers[1];
		float weight3 = 1f;
		weight2 = 1f;
		poser4.weight = weight3;
		poser3.weight = weight2;
		GripPose[] source = transforms.Self.GetComponentsInChildren<GripPose>().ToArray<GripPose>();
		GripPose[] source2 = source.Where(new Func<GripPose, bool>(MenuPlayerPoser.Class582.class582_0.method_0)).OrderByDescending(new Func<GripPose, bool>(MenuPlayerPoser.Class582.class582_0.method_1)).ThenByDescending(new Func<GripPose, int>(this.method_7)).ToArray<GripPose>();
		GripPose gripPose = source2.FirstOrDefault(new Func<GripPose, bool>(MenuPlayerPoser.Class582.class582_0.method_2));
		GripPose gripPose2 = source2.FirstOrDefault(new Func<GripPose, bool>(MenuPlayerPoser.Class582.class582_0.method_3));
		GripPose gripPose3 = source.Where(new Func<GripPose, bool>(MenuPlayerPoser.Class582.class582_0.method_4)).OrderBy(new Func<GripPose, bool>(MenuPlayerPoser.Class582.class582_0.method_5)).ThenByDescending(new Func<GripPose, int>(this.method_8)).FirstOrDefault<GripPose>();
		if (gripPose != null && gripPose2 != null)
		{
			if (gripPose.GripType == GripPose.EGripType.UnderbarrelWeapon)
			{
				gripPose2 = gripPose;
			}
			this._blender = new GClass703(gripPose, gripPose2, 2f, 0f);
			this._grips = new GInterface26[]
			{
				this._blender,
				gripPose3
			};
		}
		else
		{
			this._grips = new GInterface26[]
			{
				gripPose ? gripPose : gripPose2,
				gripPose3
			};
		}
		this._handPosers[0].SetGrip(this._grips[0]);
		this._handPosers[1].SetGrip(this._grips[1]);
	}

	// Token: 0x06004347 RID: 17223 RVA: 0x003791A0 File Offset: 0x003773A0
	public void LateUpdate()
	{
		if (!this._initialized)
		{
			return;
		}
		AnimationEventsEmitter animEventEmitter = this._animEventEmitter;
		if (animEventEmitter != null)
		{
			animEventEmitter.EmitEvents();
		}
		if (this._weaponAnimator != null && !(this._weaponAnimator.runtimeAnimatorController == null))
		{
			float num = 1f - this.PlayerAnimatorController.GetFloat(PlayerAnimator.RIGHT_HAND_WEIGHT);
			float weight = 1f - this.PlayerAnimatorController.GetFloat(PlayerAnimator.LEFT_HAND_WEIGHT);
			float @float = this.PlayerAnimatorController.GetFloat(PlayerAnimator.WEAPON_ROOT_3RD);
			float num2 = 1f - this.PlayerAnimatorController.GetFloat(PlayerAnimator.ELBOW_LEFT_WEIGHT);
			float num3 = 1f - this.PlayerAnimatorController.GetFloat(PlayerAnimator.ELBOW_RIGHT_WEIGHT);
			if (num < 1f && this._markers[1] != null)
			{
				this.PBones.Kinematics(this._markers[1], 0f);
			}
			else if (@float > 0.01f)
			{
				this.PBones.ShiftWeaponRoot(Time.deltaTime, EPointOfView.ThirdPerson, @float, false, 0f, 0f, false, false, false, false, false, false);
			}
			else
			{
				this.PBones.WeaponRoot.Original.localPosition = Vector3.zero;
				this.PBones.WeaponRoot.Original.localRotation = Quaternion.identity;
			}
			this.Limbs[0].solver.IKRotationWeight = (this.Limbs[0].solver.IKPositionWeight = (this._handPosers[0].weight = weight));
			this.Limbs[1].solver.IKRotationWeight = (this.Limbs[1].solver.IKPositionWeight = num);
			if (this._elbowBends[0] != null && this._elbowBends[1] != null)
			{
				for (int i = 0; i < this.PBones.BendGoals.Length; i++)
				{
					Transform transform = this.PBones.BendGoals[i];
					float t = (i == 0) ? num2 : num3;
					transform.position = Vector3.Lerp(transform.position, this._elbowBends[i].position, t);
				}
			}
			for (int j = 0; j < 2; j++)
			{
				if (!(this._markers[j] == null) && Math.Abs(this.Limbs[j].solver.IKPositionWeight) >= 1E-45f)
				{
					if (this._grips[j] != null)
					{
						float num4 = Vector3.Distance(this._markers[j].position, this._gripReferences[j].position);
						if (this._grips[j].IsAlternative)
						{
							num4 *= 1f - this._crutchBlender.Value;
						}
						float num5 = Mathf.InverseLerp(0.1f, 0f, num4);
						this._handPosers[j].GripWeight = num5;
						this._ikPosition = Vector3.Lerp(this._markers[j].position, this._grips[j].Position, num5);
						this._ikRotation = Quaternion.Lerp(this._markers[j].rotation, this._grips[j].Rotation, num5);
					}
					else
					{
						this._ikPosition = this._markers[j].position;
						this._ikRotation = this._markers[j].rotation;
					}
					this.Limbs[j].solver.SetIKPosition(this._ikPosition);
					this.Limbs[j].solver.SetIKRotation(this._ikRotation);
				}
			}
			LimbIK[] limbs = this.Limbs;
			for (int k = 0; k < limbs.Length; k++)
			{
				limbs[k].solver.Update();
			}
			this._handPosers[0].ManualUpdate(false);
			this._handPosers[1].ManualUpdate(false);
			GClass703 blender = this._blender;
			if (blender != null)
			{
				blender.Update();
			}
			TwistRelax[] twists = this.Twists;
			for (int k = 0; k < twists.Length; k++)
			{
				twists[k].Relax();
			}
			return;
		}
	}

	// Token: 0x06004348 RID: 17224 RVA: 0x001A47F8 File Offset: 0x001A29F8
	public void OnDestroy()
	{
		this.method_6();
	}

	// Token: 0x06004349 RID: 17225 RVA: 0x001A4800 File Offset: 0x001A2A00
	public void method_6()
	{
		if (this._animEventEmitter != null)
		{
			this._animEventEmitter.OnEventAction -= this.method_4;
		}
	}

	// Token: 0x0600434A RID: 17226 RVA: 0x001A4821 File Offset: 0x001A2A21
	public void OnAddAmmoInChamber()
	{
		this.method_2();
	}

	// Token: 0x0600434B RID: 17227 RVA: 0x001A4829 File Offset: 0x001A2A29
	public void OnAddAmmoInMag()
	{
		this.method_2();
	}

	// Token: 0x0600434C RID: 17228 RVA: 0x001A4831 File Offset: 0x001A2A31
	public void OnArm()
	{
	}

	// Token: 0x0600434D RID: 17229 RVA: 0x001A4833 File Offset: 0x001A2A33
	public void OnCook()
	{
	}

	// Token: 0x0600434E RID: 17230 RVA: 0x001A4835 File Offset: 0x001A2A35
	public void OnDelAmmoChamber()
	{
	}

	// Token: 0x0600434F RID: 17231 RVA: 0x001A4837 File Offset: 0x001A2A37
	public void OnDelAmmoFromMag()
	{
	}

	// Token: 0x06004350 RID: 17232 RVA: 0x001A4839 File Offset: 0x001A2A39
	public void OnDisarm()
	{
	}

	// Token: 0x06004351 RID: 17233 RVA: 0x001A483B File Offset: 0x001A2A3B
	public void OnFireEnd()
	{
	}

	// Token: 0x06004352 RID: 17234 RVA: 0x001A483D File Offset: 0x001A2A3D
	public void OnFiringBullet()
	{
	}

	// Token: 0x06004353 RID: 17235 RVA: 0x001A483F File Offset: 0x001A2A3F
	public void OnFoldOff()
	{
	}

	// Token: 0x06004354 RID: 17236 RVA: 0x001A4841 File Offset: 0x001A2A41
	public void OnFoldOn()
	{
	}

	// Token: 0x06004355 RID: 17237 RVA: 0x001A4843 File Offset: 0x001A2A43
	public void OnIdleStart()
	{
		this.method_3();
	}

	// Token: 0x06004356 RID: 17238 RVA: 0x001A484B File Offset: 0x001A2A4B
	public void OnMagHide()
	{
	}

	// Token: 0x06004357 RID: 17239 RVA: 0x001A484D File Offset: 0x001A2A4D
	public void OnMagIn()
	{
	}

	// Token: 0x06004358 RID: 17240 RVA: 0x001A484F File Offset: 0x001A2A4F
	public void OnMagOut()
	{
	}

	// Token: 0x06004359 RID: 17241 RVA: 0x001A4851 File Offset: 0x001A2A51
	public void OnMagShow()
	{
	}

	// Token: 0x0600435A RID: 17242 RVA: 0x001A4853 File Offset: 0x001A2A53
	public void OnMessageName()
	{
	}

	// Token: 0x0600435B RID: 17243 RVA: 0x001A4855 File Offset: 0x001A2A55
	public void OnMalfunctionOff()
	{
	}

	// Token: 0x0600435C RID: 17244 RVA: 0x001A4857 File Offset: 0x001A2A57
	public void OnModChanged()
	{
	}

	// Token: 0x0600435D RID: 17245 RVA: 0x001A4859 File Offset: 0x001A2A59
	public void OnOffBoltCatch()
	{
	}

	// Token: 0x0600435E RID: 17246 RVA: 0x001A485B File Offset: 0x001A2A5B
	public void OnOnBoltCatch()
	{
	}

	// Token: 0x0600435F RID: 17247 RVA: 0x001A485D File Offset: 0x001A2A5D
	public void OnPutMagToRig()
	{
	}

	// Token: 0x06004360 RID: 17248 RVA: 0x001A485F File Offset: 0x001A2A5F
	public void OnRemoveShell()
	{
	}

	// Token: 0x06004361 RID: 17249 RVA: 0x001A4861 File Offset: 0x001A2A61
	public void OnReplaceSecondMag()
	{
	}

	// Token: 0x06004362 RID: 17250 RVA: 0x001A4863 File Offset: 0x001A2A63
	public void OnShellEject()
	{
	}

	// Token: 0x06004363 RID: 17251 RVA: 0x001A4865 File Offset: 0x001A2A65
	public void OnShowAmmo(bool BoolParam)
	{
	}

	// Token: 0x06004364 RID: 17252 RVA: 0x001A4867 File Offset: 0x001A2A67
	public void OnSound(string StringParam)
	{
	}

	// Token: 0x06004365 RID: 17253 RVA: 0x001A4869 File Offset: 0x001A2A69
	public void OnSoundAtPoint(string StringParam)
	{
	}

	// Token: 0x06004366 RID: 17254 RVA: 0x001A486B File Offset: 0x001A2A6B
	public void OnStartUtilityOperation()
	{
	}

	// Token: 0x06004367 RID: 17255 RVA: 0x001A486D File Offset: 0x001A2A6D
	public void OnThirdAction(int IntParam)
	{
	}

	// Token: 0x06004368 RID: 17256 RVA: 0x001A486F File Offset: 0x001A2A6F
	public void OnUseSecondMagForReload()
	{
	}

	// Token: 0x06004369 RID: 17257 RVA: 0x001A4871 File Offset: 0x001A2A71
	public void OnWeapIn()
	{
	}

	// Token: 0x0600436A RID: 17258 RVA: 0x001A4873 File Offset: 0x001A2A73
	public void OnWeapOut()
	{
	}

	// Token: 0x0600436B RID: 17259 RVA: 0x001A4875 File Offset: 0x001A2A75
	public void OnLauncherAppeared()
	{
	}

	// Token: 0x0600436C RID: 17260 RVA: 0x001A4877 File Offset: 0x001A2A77
	public void OnLauncherDisappeared()
	{
	}

	// Token: 0x0600436D RID: 17261 RVA: 0x001A4879 File Offset: 0x001A2A79
	public void OnShowMag()
	{
	}

	// Token: 0x0600436E RID: 17262 RVA: 0x001A487B File Offset: 0x001A2A7B
	public void OnSliderOut()
	{
	}

	// Token: 0x0600436F RID: 17263 RVA: 0x001A487D File Offset: 0x001A2A7D
	public void OnUseProp(bool BoolParam)
	{
	}

	// Token: 0x06004370 RID: 17264 RVA: 0x001A487F File Offset: 0x001A2A7F
	public void OnBackpackDrop()
	{
	}

	// Token: 0x06004371 RID: 17265 RVA: 0x001A4881 File Offset: 0x001A2A81
	public void OnComboPlanning()
	{
	}

	// Token: 0x06004372 RID: 17266 RVA: 0x001A4883 File Offset: 0x001A2A83
	public void OnCurrentAnimStateEnded()
	{
	}

	// Token: 0x06004373 RID: 17267 RVA: 0x001A4885 File Offset: 0x001A2A85
	public void OnSetActiveObject(int objectID)
	{
	}

	// Token: 0x06004374 RID: 17268 RVA: 0x001A4887 File Offset: 0x001A2A87
	public void OnDeactivateObject(int objectID)
	{
	}

	// Token: 0x06004375 RID: 17269 RVA: 0x001A4889 File Offset: 0x001A2A89
	public void OutUse()
	{
	}

	// Token: 0x06004376 RID: 17270 RVA: 0x001A488B File Offset: 0x001A2A8B
	public void ReloadTest()
	{
	}

	// Token: 0x06004377 RID: 17271 RVA: 0x001A488D File Offset: 0x001A2A8D
	public void BipodOpen()
	{
	}

	// Token: 0x06004378 RID: 17272 RVA: 0x001A488F File Offset: 0x001A2A8F
	public void BipodClose()
	{
	}

	// Token: 0x06004379 RID: 17273 RVA: 0x001A4891 File Offset: 0x001A2A91
	public void AimReady()
	{
	}

	// Token: 0x0600437A RID: 17274 RVA: 0x001A4893 File Offset: 0x001A2A93
	public void IdleReady()
	{
	}

	// Token: 0x0600437B RID: 17275 RVA: 0x001A4895 File Offset: 0x001A2A95
	public void DropWeapon()
	{
	}

	// Token: 0x0600437D RID: 17277 RVA: 0x001A4897 File Offset: 0x001A2A97
	[CompilerGenerated]
	public int method_7(GripPose x)
	{
		return HandPoser.NumParents(x.transform, this.PBones.WeaponRoot.Original, 0);
	}

	// Token: 0x0600437E RID: 17278 RVA: 0x001A48B5 File Offset: 0x001A2AB5
	[CompilerGenerated]
	public int method_8(GripPose x)
	{
		return HandPoser.NumParents(x.transform, this.PBones.WeaponRoot.Original, 0);
	}

	// Token: 0x04003708 RID: 14088
	private const int MIN_AMMO_COUNT = 2;

	// Token: 0x04003709 RID: 14089
	private const int MAX_AMMO_COUNT = 10;

	// Token: 0x0400370A RID: 14090
	public LimbIK[] Limbs;

	// Token: 0x0400370B RID: 14091
	public PlayerBones PBones;

	// Token: 0x0400370C RID: 14092
	public TwistRelax[] Twists;

	// Token: 0x0400370D RID: 14093
	public HandPoser LeftHandPoser;

	// Token: 0x0400370E RID: 14094
	public HandPoser RightHandPoser;

	// Token: 0x0400370F RID: 14095
	public GameObject BottomShadow;

	// Token: 0x04003710 RID: 14096
	private bool _initialized;

	// Token: 0x04003711 RID: 14097
	private Transform[] _markers = new Transform[2];

	// Token: 0x04003712 RID: 14098
	private readonly Transform[] _gripReferences = new Transform[2];

	// Token: 0x04003713 RID: 14099
	private HandPoser[] _handPosers;

	// Token: 0x04003714 RID: 14100
	private Quaternion _ikRotation;

	// Token: 0x04003715 RID: 14101
	private Vector3 _ikPosition;

	// Token: 0x04003716 RID: 14102
	private Transform[] _elbowBends = new Transform[2];

	// Token: 0x04003717 RID: 14103
	private IAnimator _weaponAnimator;

	// Token: 0x04003718 RID: 14104
	private int _randomAnimationsCount;

	// Token: 0x04003719 RID: 14105
	private bool _patrolDelayed;

	// Token: 0x0400371A RID: 14106
	private bool _canReload;

	// Token: 0x0400371B RID: 14107
	private bool _canCheckChamber;

	// Token: 0x0400371C RID: 14108
	private int _ammoToLoad = -1;

	// Token: 0x0400371D RID: 14109
	private int _weaponAnimationType = -1;

	// Token: 0x0400371E RID: 14110
	private EInteraction _gestureAnimationType;

	// Token: 0x0400371F RID: 14111
	private AnimationEventsEmitter _animEventEmitter;

	// Token: 0x04003720 RID: 14112
	private List<IActorEvents> _eventConsumers = new List<IActorEvents>();

	// Token: 0x04003721 RID: 14113
	private GInterface26[] _grips = new GInterface26[2];

	// Token: 0x04003722 RID: 14114
	private GClass703 _blender;

	// Token: 0x04003723 RID: 14115
	private Player.ValueBlender _crutchBlender = new Player.ValueBlender(1)
	{
		Speed = 2f
	};

	// Token: 0x04003724 RID: 14116
	private List<EInteraction> _gestures = Enum.GetValues(typeof(EInteraction)).Cast<EInteraction>().Where(new Func<EInteraction, bool>(MenuPlayerPoser.Class582.class582_0.method_6)).ToList<EInteraction>();

	// Token: 0x04003725 RID: 14117
	[TupleElementNames(new string[]
	{
		"Parameter",
		"AnimateAction"
	})]
	private List<ValueTuple<int, Action<IAnimator>>> _weaponAnimations = new List<ValueTuple<int, Action<IAnimator>>>();

	// Token: 0x04003726 RID: 14118
	private bool _animate;

	// Token: 0x02002502 RID: 9474
	public enum EMenuPlayerAnimationType
	{
		// Token: 0x0400DAAC RID: 55980
		Idle,
		// Token: 0x0400DAAD RID: 55981
		RandomAnimation,
		// Token: 0x0400DAAE RID: 55982
		WeaponAnimation,
		// Token: 0x0400DAAF RID: 55983
		GestureAnimation
	}

	// Token: 0x02002503 RID: 9475
	[CompilerGenerated]
	[Serializable]
	public class Class582
	{
		// Token: 0x0601160F RID: 71183 RVA: 0x00234911 File Offset: 0x00232B11
		public bool method_0(GripPose x)
		{
			return x.Hand == GripPose.EHand.Left;
		}

		// Token: 0x06011610 RID: 71184 RVA: 0x0023491C File Offset: 0x00232B1C
		public bool method_1(GripPose x)
		{
			return x.GripType == GripPose.EGripType.UnderbarrelWeapon;
		}

		// Token: 0x06011611 RID: 71185 RVA: 0x00234927 File Offset: 0x00232B27
		public bool method_2(GripPose x)
		{
			return x.GripType > GripPose.EGripType.Common;
		}

		// Token: 0x06011612 RID: 71186 RVA: 0x00234932 File Offset: 0x00232B32
		public bool method_3(GripPose x)
		{
			return x.GripType == GripPose.EGripType.Common;
		}

		// Token: 0x06011613 RID: 71187 RVA: 0x0023493D File Offset: 0x00232B3D
		public bool method_4(GripPose x)
		{
			return x.Hand == GripPose.EHand.Right;
		}

		// Token: 0x06011614 RID: 71188 RVA: 0x00234948 File Offset: 0x00232B48
		public bool method_5(GripPose x)
		{
			return x.GripType != GripPose.EGripType.Alternative;
		}

		// Token: 0x06011615 RID: 71189 RVA: 0x00234956 File Offset: 0x00232B56
		public bool method_6(EInteraction g)
		{
			return g > EInteraction.None;
		}

		// Token: 0x0400DAB0 RID: 55984
		public static readonly MenuPlayerPoser.Class582 class582_0 = new MenuPlayerPoser.Class582();

		// Token: 0x0400DAB1 RID: 55985
		public static Func<GripPose, bool> func_0;

		// Token: 0x0400DAB2 RID: 55986
		public static Func<GripPose, bool> func_1;

		// Token: 0x0400DAB3 RID: 55987
		public static Func<GripPose, bool> func_2;

		// Token: 0x0400DAB4 RID: 55988
		public static Func<GripPose, bool> func_3;

		// Token: 0x0400DAB5 RID: 55989
		public static Func<GripPose, bool> func_4;

		// Token: 0x0400DAB6 RID: 55990
		public static Func<GripPose, bool> func_5;

		// Token: 0x0400DAB7 RID: 55991
		public static Func<EInteraction, bool> func_6;
	}
}
