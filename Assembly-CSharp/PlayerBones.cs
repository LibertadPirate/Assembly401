using System;
using System.Collections.Generic;
using System.Linq;
using CommonAssets.Scripts;
using EFT;
using EFT.WeaponMounting;
using FastAnimatorSystem;
using UnityEngine;

// Token: 0x02000639 RID: 1593
public class PlayerBones : MonoBehaviour
{
	// Token: 0x060035A2 RID: 13730 RVA: 0x0034393C File Offset: 0x00341B3C
	public void RotateHead(float blendValue, Vector3 offset, bool leftStance, float leftStanceCurveValue, bool isAiming)
	{
		if (blendValue <= 0f && offset.sqrMagnitude < 0.01f)
		{
			return;
		}
		float num = this.HeadRotationCurve.Evaluate(blendValue);
		Quaternion rhs = Quaternion.Euler(offset * this.NeckChain);
		Quaternion rhs2 = Quaternion.Euler(offset * this.HeadChain);
		Vector3 euler = leftStance ? this.R_Neck_LeftStance : this.R_Neck;
		Vector3 euler2 = leftStance ? this.R_Head_LeftStance : this.R_Head;
		Quaternion a = Quaternion.identity;
		Quaternion a2 = Quaternion.identity;
		if (isAiming && (leftStance || leftStanceCurveValue > 0f))
		{
			a = (leftStance ? ((blendValue >= 1f) ? Quaternion.Euler(this.R_Neck) : Quaternion.identity) : ((blendValue >= 1f) ? Quaternion.Euler(this.R_Neck_LeftStance) : Quaternion.identity));
			a2 = (leftStance ? ((blendValue >= 1f) ? Quaternion.Euler(this.R_Head) : Quaternion.identity) : ((blendValue >= 1f) ? Quaternion.Euler(this.R_Head_LeftStance) : Quaternion.identity));
			num *= leftStanceCurveValue;
			num = (leftStance ? num : (1f - num));
		}
		this.Neck.transform.localRotation *= Quaternion.Lerp(a, Quaternion.Euler(euler), num) * rhs;
		this.Head.Original.transform.localRotation *= Quaternion.Lerp(a2, Quaternion.Euler(euler2), num) * rhs2;
	}

	// Token: 0x060035A3 RID: 13731 RVA: 0x00343ACC File Offset: 0x00341CCC
	public void SetArmorPlateCollidersState(EArmorPlateCollider activeCollidersMask)
	{
		foreach (ArmorPlateCollider armorPlateCollider in this.ArmorPlateColliders)
		{
			bool active;
			if ((active = activeCollidersMask.HasFlag(armorPlateCollider.ArmorPlateColliderType)) != armorPlateCollider.gameObject.activeSelf)
			{
				armorPlateCollider.gameObject.SetActive(active);
			}
		}
	}

	// Token: 0x060035A4 RID: 13732 RVA: 0x00343B24 File Offset: 0x00341D24
	public void Awake()
	{
		this.CreateBifacialTransformsCollection();
		this.BodyPartCollidersHashSet.Clear();
		this.BodyPartCollidersDictionary.Clear();
		foreach (BodyPartCollider bodyPartCollider in this.BodyPartColliders)
		{
			this.BodyPartCollidersHashSet.Add(bodyPartCollider.Collider);
			this.BodyPartCollidersDictionary[bodyPartCollider.BodyPartColliderType] = bodyPartCollider;
			PlayerBones.BodyPartCollidersStaticMap[bodyPartCollider.BodyPartColliderType] = bodyPartCollider.BodyPartType;
		}
		foreach (ArmorPlateCollider armorPlateCollider in this.ArmorPlateColliders)
		{
			this.BodyPartCollidersHashSet.Add(armorPlateCollider.Collider);
			foreach (Collider item in armorPlateCollider.GetComponentsInChildren<Collider>())
			{
				this.BodyPartCollidersHashSet.Add(item);
			}
		}
		this._transition.executed = true;
		foreach (ArmorPlateCollider armorPlateCollider2 in this.ArmorPlateColliders)
		{
			this.ArmorPlateCollidersDict[armorPlateCollider2.ArmorPlateColliderType] = armorPlateCollider2;
		}
		this.SetArmorPlateCollidersState((EArmorPlateCollider)0);
	}

	// Token: 0x060035A5 RID: 13733 RVA: 0x00343C40 File Offset: 0x00341E40
	public void CreateBifacialTransformsCollection()
	{
		this.BifacialTransforms.Clear();
		this.BifacialTransforms.Add(PlayerBoneType.WeaponRoot, this.WeaponRoot);
		this.BifacialTransforms.Add(PlayerBoneType.Ribcage, this.Ribcage);
		this.BifacialTransforms.Add(PlayerBoneType.Head, this.Head);
		this.BifacialTransforms.Add(PlayerBoneType.LeftShoulder, this.LeftShoulder);
		this.BifacialTransforms.Add(PlayerBoneType.RightShoulder, this.RightShoulder);
		this.BifacialTransforms.Add(PlayerBoneType.Body, this.BodyTransform);
		this.BifacialTransforms.Add(PlayerBoneType.LeftThigh2, this.LeftThigh2);
		this.BifacialTransforms.Add(PlayerBoneType.RightThigh2, this.RightThigh2);
		this.BifacialTransforms.Add(PlayerBoneType.Fireport, this.Fireport);
		this.BifacialTransforms.Add(PlayerBoneType.Pelvis, this.Pelvis);
		this.BifacialTransforms.Add(PlayerBoneType.LeftThigh1, this.LeftThigh1);
		this.BifacialTransforms.Add(PlayerBoneType.RightThigh1, this.RightThigh1);
		this.BifacialTransforms.Add(PlayerBoneType.Spine, this.Spine3);
		this.BifacialTransforms.Add(PlayerBoneType.LeftFirePort, this.LeftMultiBarrelFireport);
		this.BifacialTransforms.Add(PlayerBoneType.RightFirePort, this.RightMultiBarrelFireport);
	}

	// Token: 0x060035A6 RID: 13734 RVA: 0x00343D70 File Offset: 0x00341F70
	public void EnableBoneImitation(bool useImitation)
	{
		foreach (BifacialTransform bifacialTransform in this.BifacialTransforms.Values)
		{
			bifacialTransform.UseImitation = useImitation;
		}
	}

	// Token: 0x060035A7 RID: 13735 RVA: 0x00343DC8 File Offset: 0x00341FC8
	public void AdjustPistolHolster(Transform holsterTransform, bool isRightLeg)
	{
		if (isRightLeg && this.HolsterPistol != null)
		{
			this.HolsterPistol.localPosition = holsterTransform.localPosition;
			this.HolsterPistol.localRotation = holsterTransform.localRotation;
			return;
		}
		if (!isRightLeg && this.LeftLegHolsterPistol != null)
		{
			this.LeftLegHolsterPistol.localPosition = holsterTransform.localPosition;
			this.LeftLegHolsterPistol.localRotation = holsterTransform.localRotation;
		}
	}

	// Token: 0x060035A8 RID: 13736 RVA: 0x0019A921 File Offset: 0x00198B21
	public void UpdateImportantBones(TransformLinks tLinks)
	{
		this.Weapon_Root_Anim = tLinks.GetTransform(ECharacterWeaponBones.Weapon_root_anim);
		this.Shoulders_Anim[0] = tLinks.GetTransform(ECharacterWeaponBones.HumanLUpperarm);
		this.Shoulders_Anim[1] = tLinks.GetTransform(ECharacterWeaponBones.HumanRUpperarm);
	}

	// Token: 0x060035A9 RID: 13737 RVA: 0x00343E3C File Offset: 0x0034203C
	public void UpdateLauncherRightHand()
	{
		AlternativePropBone[] array = this.WeaponRoot.Original.GetComponentsInChildren<AlternativePropBone>().ToArray<AlternativePropBone>();
		if (array.Length == 0)
		{
			return;
		}
		this.Weapon_Root_Anim = array[0].transform;
	}

	// Token: 0x060035AA RID: 13738 RVA: 0x00343E74 File Offset: 0x00342074
	public void SetShoulders(float str, float strRight)
	{
		this.Shoulders[0].LerpPositionAndRotation(this.Shoulders_Anim[0].position, this.Shoulders_Anim[0].rotation, str);
		this.Shoulders[1].LerpPositionAndRotation(this.Shoulders_Anim[1].position, this.Shoulders_Anim[1].rotation, strRight);
	}

	// Token: 0x060035AB RID: 13739 RVA: 0x00343ED4 File Offset: 0x003420D4
	public void Kinematics(Transform target, float weight)
	{
		Quaternion quaternion = Quaternion.Lerp(this.RightPalm.rotation, target.rotation, weight);
		Vector3 vector = Vector3.Lerp(this.RightPalm.position, target.position, weight);
		this.Weapon_Root_Anim.transform.SetPositionAndRotation(vector, quaternion);
		Quaternion rhs = Quaternion.Inverse(target.rotation) * quaternion;
		Transform transform = this.Weapon_Root_Anim.transform;
		transform.rotation *= rhs;
		transform.position += vector - target.position;
	}

	// Token: 0x060035AC RID: 13740 RVA: 0x00343F70 File Offset: 0x00342170
	public void ShiftWeaponRoot(float t, EPointOfView pv, float thirdPersonAuthority, bool armsupdated = false, float positionCacheValue = 0f, float leftStanceCurveValue = 0f, bool inSprint = false, bool inLeftStanceAnimValue = false, bool inLeftStanceCacheValue = false, bool isAiming = false, bool isAnimatedInteraction = false, bool isLeftHandUsing = false)
	{
		if (pv != EPointOfView.FirstPerson || !(this.Weapon_Root_Anim != null))
		{
			if (pv != EPointOfView.FirstPerson)
			{
				this._lastWeaponRotationInLeftStance = this.Weapon_Root_Anim.rotation;
				this.targetLSPosition = this.Weapon_Root_Anim.position;
				this._targetLSInAimPosition = this.Weapon_Root_Anim.localPosition;
				if (this.Weapon_Root_Anim != null && this.Weapon_Root_Third != null)
				{
					Vector3 position = Vector3.Lerp(this.Weapon_Root_Anim.position, this.Weapon_Root_Third.position + this.Weapon_Root_Third.rotation * this.Offset, thirdPersonAuthority);
					Quaternion rotation = Quaternion.Lerp(this.Weapon_Root_Anim.rotation, this.Weapon_Root_Third.rotation * this.DeltaRotation, thirdPersonAuthority);
					this.Weapon_Root_Anim.SetPositionAndRotation(position, rotation);
					return;
				}
			}
			else
			{
				this._lastWeaponRotationInLeftStance = this.Weapon_Root_Anim.rotation;
				this.targetLSPosition = this.Weapon_Root_Anim.position;
				this._targetLSInAimPosition = this.Weapon_Root_Anim.localPosition;
			}
			return;
		}
		if (leftStanceCurveValue >= 1f && !inSprint)
		{
			if (isAiming && this.Player.IsForwardInputDirection)
			{
				this._wasMovingInLsAim = true;
			}
			if (isAiming && !this._wasMovingInLsAim)
			{
				this.targetLSPosition = Vector3.Lerp(this.targetLSPosition, this.Weapon_Root_Third.position + this.Weapon_Root_Third.rotation * this.Offset, t * this.leftStanceRotationAndPositionChangeSpeed);
			}
			else
			{
				this.targetLSPosition = this.Weapon_Root_Third.position + this.Weapon_Root_Third.rotation * this.Offset;
			}
			this.Weapon_Root_Anim.position = this.targetLSPosition;
			if (isAiming)
			{
				this._targetLSInAimPosition = Vector3.Lerp(this._targetLSInAimPosition, this.Ribcage.Original.localPosition + this._offsterDirrectionForLeftStanceInAim * this._offsetForRootAimInLeftStance, t);
				this.Weapon_Root_Anim.localPosition = this._targetLSInAimPosition;
				Quaternion rotation2 = this.Weapon_Root_Anim.rotation;
				Vector3 localEulerAngles = this.Weapon_Root_Anim.localEulerAngles;
				this.Weapon_Root_Anim.rotation = Quaternion.Lerp(this._lastWeaponRotationInLeftStance, rotation2, t * this.leftStanceRotationAndPositionChangeSpeed);
				Vector3 localEulerAngles2 = new Vector3(localEulerAngles.x, this.Weapon_Root_Anim.localEulerAngles.y, localEulerAngles.z);
				this.Weapon_Root_Anim.localEulerAngles = localEulerAngles2;
				this.Weapon_Root_Anim.localPosition += this.Player.ProceduralWeaponAnimation.Shootingg.CurrentRecoilEffect.GetHandPositionRecoil();
			}
			else
			{
				Vector3 localEulerAngles3 = this.Weapon_Root_Anim.localEulerAngles;
				if (this._gotFullLeftStanceLastFrame)
				{
					this._lastWeaponRotationInLeftStance = this.Weapon_Root_Third.rotation * this.DeltaRotation;
				}
				else
				{
					this._lastWeaponRotationInLeftStance = Quaternion.Lerp(this._lastWeaponRotationInLeftStance, this.Weapon_Root_Third.rotation * this.DeltaRotation, t * ((!inLeftStanceAnimValue) ? this.leftStanceReturnBackSpeed : this.leftStanceRotationAndPositionChangeSpeed));
				}
				this.Weapon_Root_Anim.rotation = this._lastWeaponRotationInLeftStance;
				Vector3 localEulerAngles4 = new Vector3(localEulerAngles3.x, this.Weapon_Root_Anim.localEulerAngles.y, localEulerAngles3.z);
				this.Weapon_Root_Anim.localEulerAngles = localEulerAngles4;
			}
			this._lastWeaponRotationInLeftStance = this.Weapon_Root_Anim.rotation;
			this._gotFullLeftStanceLastFrame = false;
			return;
		}
		this._gotFullLeftStanceLastFrame = true;
		this._wasMovingInLsAim = false;
		Vector3 localEulerAngles5 = this.Weapon_Root_Anim.localEulerAngles;
		if (positionCacheValue <= 0f)
		{
			if (isAnimatedInteraction || isLeftHandUsing)
			{
				this.Weapon_Root_Anim.SetPositionAndRotation(Vector3.Lerp(this.Weapon_Root_Anim.position, this.Weapon_Root_Third.position + this.Weapon_Root_Third.rotation * this.Offset, thirdPersonAuthority), Quaternion.Lerp(this.Weapon_Root_Anim.rotation, this.Weapon_Root_Third.rotation, thirdPersonAuthority));
				this.Weapon_Root_Anim.localRotation = this.DeltaRotation;
			}
			else
			{
				this.Weapon_Root_Anim.SetPositionAndRotation(Vector3.Lerp(this.Weapon_Root_Anim.position, this.Weapon_Root_Third.position + this.Weapon_Root_Third.rotation * this.Offset, Mathf.Max(leftStanceCurveValue, thirdPersonAuthority)), Quaternion.Lerp(this.Weapon_Root_Anim.rotation, this.Weapon_Root_Third.rotation * this.DeltaRotation, Mathf.Max(leftStanceCurveValue, thirdPersonAuthority)));
			}
			if (leftStanceCurveValue > 0f && !inSprint)
			{
				this.Weapon_Root_Anim.localEulerAngles = new Vector3(localEulerAngles5.x, this.Weapon_Root_Anim.localEulerAngles.y, localEulerAngles5.z);
			}
		}
		else
		{
			this.Weapon_Root_Anim.SetPositionAndRotation(Vector3.Lerp(this.Weapon_Root_Anim.position, this.Weapon_Root_Third.position + this.Weapon_Root_Third.rotation * this.Offset, positionCacheValue), Quaternion.Lerp(this.Weapon_Root_Anim.rotation, this.Weapon_Root_Third.rotation * this.DeltaRotation, positionCacheValue));
			if (leftStanceCurveValue > 0f && !inSprint)
			{
				this.Weapon_Root_Anim.localEulerAngles = new Vector3(localEulerAngles5.x, this.Weapon_Root_Anim.localEulerAngles.y, localEulerAngles5.z);
			}
		}
		this.targetLSPosition = this.Weapon_Root_Anim.position;
		this._targetLSInAimPosition = this.Weapon_Root_Anim.localPosition;
		this._lastWeaponRotationInLeftStance = this.Weapon_Root_Anim.rotation;
	}

	// Token: 0x060035AD RID: 13741 RVA: 0x00344530 File Offset: 0x00342730
	public void ExecuteTransition(ref PlayerBones.GStruct41 trans)
	{
		trans.executed = true;
		PlayerBones.ETransitionType type = trans.type;
		AnimationCurve c = trans.c;
		if (this._transitionCurve != null)
		{
			if (this._transitionTime != this._transitionLn || type == this._transitionType)
			{
				if (type != this._transitionType)
				{
					this._transitionTime = 1f - this._transitionTime / this._transitionLn;
					this._transitionTime = c[c.length - 1].time * this._transitionTime;
					goto IL_88;
				}
				goto IL_88;
			}
		}
		this._transitionTime = 0f;
		IL_88:
		this._transitionType = type;
		this._transitionLn = c[c.length - 1].time;
		this._transitionCurve = c;
	}

	// Token: 0x060035AE RID: 13742 RVA: 0x003445F0 File Offset: 0x003427F0
	public void Transit(AnimationCurve c, PlayerBones.ETransitionType type)
	{
		if (!this._transition.executed)
		{
			Debug.Log(string.Format("Reject {0} --> {1}  ({2})", c[0].value, c[1].value, type.ToString()));
		}
		this._transition.c = c;
		this._transition.type = type;
		this._transition.executed = false;
	}

	// Token: 0x060035AF RID: 13743 RVA: 0x0019A950 File Offset: 0x00198B50
	public void IKTransit(PlayerBones.ETransitionType eTransitionType, float speed = 4f)
	{
		if (this.Player == null)
		{
			return;
		}
		this.Player.ThirdIkWeight.Target = (float)((eTransitionType == PlayerBones.ETransitionType.In) ? 1 : 0);
	}

	// Token: 0x060035B0 RID: 13744 RVA: 0x0019A979 File Offset: 0x00198B79
	public BifacialTransform FindFireport()
	{
		this.Fireport.Original = TransformHelperClass.FindTransformRecursive(this.WeaponRoot.Original, "fireport", false);
		return this.Fireport;
	}

	// Token: 0x060035B1 RID: 13745 RVA: 0x00344674 File Offset: 0x00342874
	public BifacialTransform[] FindMultiBarrelsFireports(bool isMultiBarrel)
	{
		if (!isMultiBarrel)
		{
			return null;
		}
		this.LeftMultiBarrelFireport.Original = TransformHelperClass.FindTransformRecursive(this.WeaponRoot.Original, "fireport_l", false);
		this.RightMultiBarrelFireport.Original = TransformHelperClass.FindTransformRecursive(this.WeaponRoot.Original, "fireport_r", false);
		this.MultiBarrelsFireports = new BifacialTransform[]
		{
			this.LeftMultiBarrelFireport,
			this.RightMultiBarrelFireport
		};
		return this.MultiBarrelsFireports;
	}

	// Token: 0x04002997 RID: 10647
	public Player Player;

	// Token: 0x04002998 RID: 10648
	public PlayableAnimator PlayableAnimator;

	// Token: 0x04002999 RID: 10649
	public WeaponMountingView weaponMountingView;

	// Token: 0x0400299A RID: 10650
	public Transform Weapon_Root_Third;

	// Token: 0x0400299B RID: 10651
	public Transform Weapon_Root_Anim;

	// Token: 0x0400299C RID: 10652
	public Transform Neck;

	// Token: 0x0400299D RID: 10653
	public Transform Weapon_reference_point;

	// Token: 0x0400299E RID: 10654
	public Vector3 R_Neck;

	// Token: 0x0400299F RID: 10655
	public Vector3 R_Head;

	// Token: 0x040029A0 RID: 10656
	public Vector3 R_Neck_LeftStance;

	// Token: 0x040029A1 RID: 10657
	public Vector3 R_Head_LeftStance;

	// Token: 0x040029A2 RID: 10658
	public Transform[] Shoulders;

	// Token: 0x040029A3 RID: 10659
	public Transform[] Shoulders_Anim = new Transform[2];

	// Token: 0x040029A4 RID: 10660
	public Transform[] Upperarms;

	// Token: 0x040029A5 RID: 10661
	public Transform[] Forearms;

	// Token: 0x040029A6 RID: 10662
	public Transform LeftPalm;

	// Token: 0x040029A7 RID: 10663
	public Transform RightPalm;

	// Token: 0x040029A8 RID: 10664
	public Transform LootRaycastOrigin;

	// Token: 0x040029A9 RID: 10665
	public Transform RootJoint;

	// Token: 0x040029AA RID: 10666
	public Transform VaultingGridRoot;

	// Token: 0x040029AB RID: 10667
	public Transform WeaponMeleeRoot;

	// Token: 0x040029AC RID: 10668
	public Transform WeaponPistolRoot;

	// Token: 0x040029AD RID: 10669
	public Transform WeaponRifleRoot;

	// Token: 0x040029AE RID: 10670
	public Transform HolsterPrimary;

	// Token: 0x040029AF RID: 10671
	public Transform HolsterPrimaryAlternative;

	// Token: 0x040029B0 RID: 10672
	public Transform HolsterSecondary;

	// Token: 0x040029B1 RID: 10673
	public Transform HolsterSecondaryAlternative;

	// Token: 0x040029B2 RID: 10674
	public Transform ScabbardTagillaMelee;

	// Token: 0x040029B3 RID: 10675
	public Transform HolsterPistol;

	// Token: 0x040029B4 RID: 10676
	public Transform LeftLegHolsterPistol;

	// Token: 0x040029B5 RID: 10677
	public Transform[] BendGoals;

	// Token: 0x040029B6 RID: 10678
	public Transform KickingFoot;

	// Token: 0x040029B7 RID: 10679
	public Transform[] FovSpecialTransforms;

	// Token: 0x040029B8 RID: 10680
	public BifacialTransform WeaponRoot;

	// Token: 0x040029B9 RID: 10681
	public BifacialTransform Ribcage;

	// Token: 0x040029BA RID: 10682
	public BifacialTransform Head;

	// Token: 0x040029BB RID: 10683
	public BifacialTransform LeftShoulder;

	// Token: 0x040029BC RID: 10684
	public BifacialTransform RightShoulder;

	// Token: 0x040029BD RID: 10685
	public BifacialTransform LeftThigh2;

	// Token: 0x040029BE RID: 10686
	public BifacialTransform RightThigh2;

	// Token: 0x040029BF RID: 10687
	public BifacialTransform BodyTransform;

	// Token: 0x040029C0 RID: 10688
	public BifacialTransform AnimatedTransform;

	// Token: 0x040029C1 RID: 10689
	public BifacialTransform Pelvis;

	// Token: 0x040029C2 RID: 10690
	public BifacialTransform LeftThigh1;

	// Token: 0x040029C3 RID: 10691
	public BifacialTransform RightThigh1;

	// Token: 0x040029C4 RID: 10692
	public BifacialTransform Spine3;

	// Token: 0x040029C5 RID: 10693
	public Vector3 Offset = Vector3.zero;

	// Token: 0x040029C6 RID: 10694
	public Quaternion DeltaRotation = Quaternion.identity;

	// Token: 0x040029C7 RID: 10695
	public BodyPartCollider LeftHandCollider;

	// Token: 0x040029C8 RID: 10696
	[HideInInspector]
	public BifacialTransform Fireport = new BifacialTransform();

	// Token: 0x040029C9 RID: 10697
	public BifacialTransform LeftMultiBarrelFireport = new BifacialTransform();

	// Token: 0x040029CA RID: 10698
	public BifacialTransform RightMultiBarrelFireport = new BifacialTransform();

	// Token: 0x040029CB RID: 10699
	public BifacialTransform[] MultiBarrelsFireports;

	// Token: 0x040029CC RID: 10700
	public readonly Dictionary<PlayerBoneType, BifacialTransform> BifacialTransforms = GClass866<PlayerBoneType>.GetDictWith<BifacialTransform>();

	// Token: 0x040029CD RID: 10701
	public readonly Dictionary<EBodyPartColliderType, BodyPartCollider> BodyPartCollidersDictionary = GClass866<EBodyPartColliderType>.GetDictWith<BodyPartCollider>();

	// Token: 0x040029CE RID: 10702
	public static readonly Dictionary<EBodyPartColliderType, EBodyPart> BodyPartCollidersStaticMap = GClass866<EBodyPartColliderType>.GetDictWith<EBodyPart>();

	// Token: 0x040029CF RID: 10703
	public readonly Dictionary<EArmorPlateCollider, ArmorPlateCollider> ArmorPlateCollidersDict = GClass866<EArmorPlateCollider>.GetDictWith<ArmorPlateCollider>();

	// Token: 0x040029D0 RID: 10704
	public BodyPartCollider[] BodyPartColliders;

	// Token: 0x040029D1 RID: 10705
	public ArmorPlateCollider[] ArmorPlateColliders;

	// Token: 0x040029D2 RID: 10706
	public Collider HeadCameraCollider;

	// Token: 0x040029D3 RID: 10707
	public readonly HashSet<Collider> BodyPartCollidersHashSet = new HashSet<Collider>();

	// Token: 0x040029D4 RID: 10708
	private AnimationCurve _transitionCurve;

	// Token: 0x040029D5 RID: 10709
	private float _transitionTime;

	// Token: 0x040029D6 RID: 10710
	private float _transitionLn;

	// Token: 0x040029D7 RID: 10711
	private PlayerBones.ETransitionType _transitionType = PlayerBones.ETransitionType.None;

	// Token: 0x040029D8 RID: 10712
	public AnimationCurve HeadRotationCurve;

	// Token: 0x040029D9 RID: 10713
	public Transform Spine1;

	// Token: 0x040029DA RID: 10714
	private PlayerBones.GStruct41 _transition;

	// Token: 0x040029DB RID: 10715
	public float HeadChain = 0.5f;

	// Token: 0x040029DC RID: 10716
	public float NeckChain = 0.5f;

	// Token: 0x040029DD RID: 10717
	private float _offsetForRootAimInLeftStance = 0.2f;

	// Token: 0x040029DE RID: 10718
	private readonly Vector3 _offsterDirrectionForLeftStanceInAim = new Vector3(0.13f, -0.305f, 0.023f);

	// Token: 0x040029DF RID: 10719
	public float leftStanceRotationAndPositionChangeSpeed = 10f;

	// Token: 0x040029E0 RID: 10720
	public float leftStanceReturnBackSpeed = 20f;

	// Token: 0x040029E1 RID: 10721
	private Quaternion _lastWeaponRotationInLeftStance;

	// Token: 0x040029E2 RID: 10722
	private Vector3 targetLSPosition;

	// Token: 0x040029E3 RID: 10723
	private bool _gotFullLeftStanceLastFrame = true;

	// Token: 0x040029E4 RID: 10724
	private bool _wasMovingInLsAim;

	// Token: 0x040029E5 RID: 10725
	private Vector3 _targetLSInAimPosition;

	// Token: 0x020023E9 RID: 9193
	public struct GStruct41
	{
		// Token: 0x0400D5EF RID: 54767
		public PlayerBones.ETransitionType type;

		// Token: 0x0400D5F0 RID: 54768
		public AnimationCurve c;

		// Token: 0x0400D5F1 RID: 54769
		public bool executed;
	}

	// Token: 0x020023EA RID: 9194
	public enum ETransitionType
	{
		// Token: 0x0400D5F3 RID: 54771
		In,
		// Token: 0x0400D5F4 RID: 54772
		Out,
		// Token: 0x0400D5F5 RID: 54773
		None
	}
}
