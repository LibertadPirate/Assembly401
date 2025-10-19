using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000D99 RID: 3481
	[Serializable]
	public class BipedReferences
	{
		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06006AF7 RID: 27383 RVA: 0x0042F824 File Offset: 0x0042DA24
		public virtual bool isFilled
		{
			get
			{
				if (this.root == null)
				{
					return false;
				}
				if (this.pelvis == null)
				{
					return false;
				}
				if (this.leftThigh == null || this.leftCalf == null || this.leftFoot == null)
				{
					return false;
				}
				if (this.rightThigh == null || this.rightCalf == null || this.rightFoot == null)
				{
					return false;
				}
				if (this.leftUpperArm == null || this.leftForearm == null || this.leftHand == null)
				{
					return false;
				}
				if (!(this.rightUpperArm == null) && !(this.rightForearm == null) && !(this.rightHand == null))
				{
					Transform[] array = this.spine;
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] == null)
						{
							return false;
						}
					}
					array = this.eyes;
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] == null)
						{
							return false;
						}
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06006AF8 RID: 27384 RVA: 0x001BF5E2 File Offset: 0x001BD7E2
		public bool isEmpty
		{
			get
			{
				return this.IsEmpty(true);
			}
		}

		// Token: 0x06006AF9 RID: 27385 RVA: 0x0042F960 File Offset: 0x0042DB60
		public virtual bool IsEmpty(bool includeRoot)
		{
			if (includeRoot && this.root != null)
			{
				return false;
			}
			if (this.pelvis != null || this.head != null)
			{
				return false;
			}
			if (this.leftThigh != null || this.leftCalf != null || this.leftFoot != null)
			{
				return false;
			}
			if (this.rightThigh != null || this.rightCalf != null || this.rightFoot != null)
			{
				return false;
			}
			if (this.leftUpperArm != null || this.leftForearm != null || this.leftHand != null)
			{
				return false;
			}
			if (!(this.rightUpperArm != null) && !(this.rightForearm != null) && !(this.rightHand != null))
			{
				Transform[] array = this.spine;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != null)
					{
						return false;
					}
				}
				array = this.eyes;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != null)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06006AFA RID: 27386 RVA: 0x0042FAB4 File Offset: 0x0042DCB4
		public virtual bool Contains(Transform t, bool ignoreRoot = false)
		{
			if (!ignoreRoot && this.root == t)
			{
				return true;
			}
			if (this.pelvis == t)
			{
				return true;
			}
			if (this.leftThigh == t)
			{
				return true;
			}
			if (this.leftCalf == t)
			{
				return true;
			}
			if (this.leftFoot == t)
			{
				return true;
			}
			if (this.rightThigh == t)
			{
				return true;
			}
			if (this.rightCalf == t)
			{
				return true;
			}
			if (this.rightFoot == t)
			{
				return true;
			}
			if (this.leftUpperArm == t)
			{
				return true;
			}
			if (this.leftForearm == t)
			{
				return true;
			}
			if (this.leftHand == t)
			{
				return true;
			}
			if (this.rightUpperArm == t)
			{
				return true;
			}
			if (this.rightForearm == t)
			{
				return true;
			}
			if (this.rightHand == t)
			{
				return true;
			}
			if (this.head == t)
			{
				return true;
			}
			Transform[] array = this.spine;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == t)
				{
					return true;
				}
			}
			array = this.eyes;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == t)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006AFB RID: 27387 RVA: 0x0042FBFC File Offset: 0x0042DDFC
		public static bool AutoDetectReferences(ref BipedReferences references, Transform root, BipedReferences.GStruct144 autoDetectParams)
		{
			if (references == null)
			{
				references = new BipedReferences();
			}
			references.root = root;
			Animator component = root.GetComponent<Animator>();
			if (component != null && component.isHuman)
			{
				BipedReferences.AssignHumanoidReferences(ref references, component, autoDetectParams);
				return true;
			}
			BipedReferences.DetectReferencesByNaming(ref references, root, autoDetectParams);
			GClass1465.logged = false;
			if (!references.isFilled)
			{
				GClass1465.Log("BipedReferences contains one or more missing Transforms.", root, true);
				return false;
			}
			string message = "";
			if (BipedReferences.SetupError(references, ref message))
			{
				GClass1465.Log(message, references.root, true);
				return false;
			}
			if (BipedReferences.SetupWarning(references, ref message))
			{
				GClass1465.Log(message, references.root, true);
			}
			return true;
		}

		// Token: 0x06006AFC RID: 27388 RVA: 0x0042FCA0 File Offset: 0x0042DEA0
		public static void DetectReferencesByNaming(ref BipedReferences references, Transform root, BipedReferences.GStruct144 autoDetectParams)
		{
			if (references == null)
			{
				references = new BipedReferences();
			}
			Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>();
			BipedReferences.smethod_3(GClass1460.BoneType.Arm, GClass1460.BoneSide.Left, ref references.leftUpperArm, ref references.leftForearm, ref references.leftHand, componentsInChildren);
			BipedReferences.smethod_3(GClass1460.BoneType.Arm, GClass1460.BoneSide.Right, ref references.rightUpperArm, ref references.rightForearm, ref references.rightHand, componentsInChildren);
			BipedReferences.smethod_3(GClass1460.BoneType.Leg, GClass1460.BoneSide.Left, ref references.leftThigh, ref references.leftCalf, ref references.leftFoot, componentsInChildren);
			BipedReferences.smethod_3(GClass1460.BoneType.Leg, GClass1460.BoneSide.Right, ref references.rightThigh, ref references.rightCalf, ref references.rightFoot, componentsInChildren);
			references.head = GClass1460.GetBone(componentsInChildren, GClass1460.BoneType.Head, GClass1460.BoneSide.Center, Array.Empty<string[]>());
			references.pelvis = GClass1460.GetNamingMatch(componentsInChildren, new string[][]
			{
				GClass1460.pelvis
			});
			if ((references.pelvis == null || !GClass1461.IsAncestor(references.leftThigh, references.pelvis)) && references.leftThigh != null)
			{
				references.pelvis = references.leftThigh.parent;
			}
			if (references.leftUpperArm != null && references.rightUpperArm != null && references.pelvis != null && references.leftThigh != null)
			{
				Transform firstCommonAncestor = GClass1461.GetFirstCommonAncestor(references.leftUpperArm, references.rightUpperArm);
				if (firstCommonAncestor != null)
				{
					Transform[] array = new Transform[]
					{
						firstCommonAncestor
					};
					GClass1461.AddAncestors(array[0], references.pelvis, ref array);
					references.spine = new Transform[0];
					for (int i = array.Length - 1; i > -1; i--)
					{
						if (BipedReferences.smethod_2(array[i], ref references, autoDetectParams))
						{
							Array.Resize<Transform>(ref references.spine, references.spine.Length + 1);
							references.spine[references.spine.Length - 1] = array[i];
						}
					}
					if (references.head == null)
					{
						for (int j = 0; j < firstCommonAncestor.childCount; j++)
						{
							Transform child = firstCommonAncestor.GetChild(j);
							if (!GClass1461.ContainsChild(child, references.leftUpperArm) && !GClass1461.ContainsChild(child, references.rightUpperArm))
							{
								references.head = child;
								break;
							}
						}
					}
				}
			}
			Transform[] bonesOfType = GClass1460.GetBonesOfType(GClass1460.BoneType.Eye, componentsInChildren);
			references.eyes = new Transform[0];
			if (autoDetectParams.includeEyes)
			{
				for (int k = 0; k < bonesOfType.Length; k++)
				{
					if (BipedReferences.smethod_1(bonesOfType[k], ref references, autoDetectParams))
					{
						Array.Resize<Transform>(ref references.eyes, references.eyes.Length + 1);
						references.eyes[references.eyes.Length - 1] = bonesOfType[k];
					}
				}
			}
		}

		// Token: 0x06006AFD RID: 27389 RVA: 0x0042FF4C File Offset: 0x0042E14C
		public static void AssignHumanoidReferences(ref BipedReferences references, Animator animator, BipedReferences.GStruct144 autoDetectParams)
		{
			if (references == null)
			{
				references = new BipedReferences();
			}
			if (!(animator == null) && animator.isHuman)
			{
				references.spine = new Transform[0];
				references.eyes = new Transform[0];
				references.head = animator.GetBoneTransform(HumanBodyBones.Head);
				references.leftThigh = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
				references.leftCalf = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
				references.leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
				references.rightThigh = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
				references.rightCalf = animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
				references.rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot);
				references.leftUpperArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
				references.leftForearm = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
				references.leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
				references.rightUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
				references.rightForearm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
				references.rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
				references.pelvis = animator.GetBoneTransform(HumanBodyBones.Hips);
				BipedReferences.smethod_4(ref references.spine, animator.GetBoneTransform(HumanBodyBones.Spine));
				BipedReferences.smethod_4(ref references.spine, animator.GetBoneTransform(HumanBodyBones.Chest));
				if (references.leftUpperArm != null && !BipedReferences.smethod_0(animator.GetBoneTransform(HumanBodyBones.Neck), references.leftUpperArm))
				{
					BipedReferences.smethod_4(ref references.spine, animator.GetBoneTransform(HumanBodyBones.Neck));
				}
				if (autoDetectParams.includeEyes)
				{
					BipedReferences.smethod_4(ref references.eyes, animator.GetBoneTransform(HumanBodyBones.LeftEye));
					BipedReferences.smethod_4(ref references.eyes, animator.GetBoneTransform(HumanBodyBones.RightEye));
				}
				return;
			}
		}

		// Token: 0x06006AFE RID: 27390 RVA: 0x004300F0 File Offset: 0x0042E2F0
		public static bool SetupError(BipedReferences references, ref string errorMessage)
		{
			if (!references.isFilled)
			{
				errorMessage = "BipedReferences contains one or more missing Transforms.";
				return true;
			}
			return BipedReferences.smethod_5(references.leftThigh, references.leftCalf, references.leftFoot, ref errorMessage) || BipedReferences.smethod_5(references.rightThigh, references.rightCalf, references.rightFoot, ref errorMessage) || BipedReferences.smethod_5(references.leftUpperArm, references.leftForearm, references.leftHand, ref errorMessage) || BipedReferences.smethod_5(references.rightUpperArm, references.rightForearm, references.rightHand, ref errorMessage) || BipedReferences.smethod_7(references, ref errorMessage) || BipedReferences.smethod_9(references, ref errorMessage);
		}

		// Token: 0x06006AFF RID: 27391 RVA: 0x00430198 File Offset: 0x0042E398
		public static bool SetupWarning(BipedReferences references, ref string warningMessage)
		{
			return BipedReferences.smethod_6(references.leftThigh, references.leftCalf, references.leftFoot, ref warningMessage) || BipedReferences.smethod_6(references.rightThigh, references.rightCalf, references.rightFoot, ref warningMessage) || BipedReferences.smethod_6(references.leftUpperArm, references.leftForearm, references.leftHand, ref warningMessage) || BipedReferences.smethod_6(references.rightUpperArm, references.rightForearm, references.rightHand, ref warningMessage) || BipedReferences.smethod_8(references, ref warningMessage) || BipedReferences.smethod_10(references, ref warningMessage) || BipedReferences.smethod_11(references, ref warningMessage) || BipedReferences.smethod_12(references, ref warningMessage);
		}

		// Token: 0x06006B00 RID: 27392 RVA: 0x001BF5EB File Offset: 0x001BD7EB
		public static bool smethod_0(Transform bone, Transform leftUpperArm)
		{
			return (!(leftUpperArm.parent != null) || !(leftUpperArm.parent == bone)) && !GClass1461.IsAncestor(leftUpperArm, bone);
		}

		// Token: 0x06006B01 RID: 27393 RVA: 0x001BF617 File Offset: 0x001BD817
		public static bool smethod_1(Transform bone, ref BipedReferences references, BipedReferences.GStruct144 autoDetectParams)
		{
			return (!(references.head != null) || GClass1461.IsAncestor(bone, references.head)) && !(bone.GetComponent<SkinnedMeshRenderer>() != null);
		}

		// Token: 0x06006B02 RID: 27394 RVA: 0x00430244 File Offset: 0x0042E444
		public static bool smethod_2(Transform bone, ref BipedReferences references, BipedReferences.GStruct144 autoDetectParams)
		{
			if (bone == references.root)
			{
				return false;
			}
			if (bone == references.leftThigh.parent && !autoDetectParams.legsParentInSpine)
			{
				return false;
			}
			if (references.pelvis != null)
			{
				if (bone == references.pelvis)
				{
					return false;
				}
				if (GClass1461.IsAncestor(references.pelvis, bone))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06006B03 RID: 27395 RVA: 0x004302B4 File Offset: 0x0042E4B4
		public static void smethod_3(GClass1460.BoneType boneType, GClass1460.BoneSide boneSide, ref Transform firstBone, ref Transform secondBone, ref Transform lastBone, Transform[] transforms)
		{
			Transform[] bonesOfTypeAndSide = GClass1460.GetBonesOfTypeAndSide(boneType, boneSide, transforms);
			if (bonesOfTypeAndSide.Length < 3)
			{
				return;
			}
			if (bonesOfTypeAndSide.Length == 3)
			{
				firstBone = bonesOfTypeAndSide[0];
				secondBone = bonesOfTypeAndSide[1];
				lastBone = bonesOfTypeAndSide[2];
			}
			if (bonesOfTypeAndSide.Length > 3)
			{
				firstBone = bonesOfTypeAndSide[0];
				secondBone = bonesOfTypeAndSide[2];
				lastBone = bonesOfTypeAndSide[bonesOfTypeAndSide.Length - 1];
			}
		}

		// Token: 0x06006B04 RID: 27396 RVA: 0x001BF64A File Offset: 0x001BD84A
		public static void smethod_4(ref Transform[] bones, Transform transform)
		{
			if (transform == null)
			{
				return;
			}
			Array.Resize<Transform>(ref bones, bones.Length + 1);
			bones[bones.Length - 1] = transform;
		}

		// Token: 0x06006B05 RID: 27397 RVA: 0x00430304 File Offset: 0x0042E504
		public static bool smethod_5(Transform bone1, Transform bone2, Transform bone3, ref string errorMessage)
		{
			if (bone1 == null)
			{
				errorMessage = "Bone 1 of a BipedReferences limb is null.";
				return true;
			}
			if (bone2 == null)
			{
				errorMessage = "Bone 2 of a BipedReferences limb is null.";
				return true;
			}
			if (bone3 == null)
			{
				errorMessage = "Bone 3 of a BipedReferences limb is null.";
				return true;
			}
			UnityEngine.Object[] objects = new Transform[]
			{
				bone1,
				bone2,
				bone3
			};
			Transform transform = (Transform)GClass1461.ContainsDuplicate(objects);
			if (transform != null)
			{
				errorMessage = transform.name + " is represented multiple times in the same BipedReferences limb.";
				return true;
			}
			if (bone2.position == bone1.position)
			{
				errorMessage = "Second bone's position equals first bone's position in the biped's limb.";
				return true;
			}
			if (bone3.position == bone2.position)
			{
				errorMessage = "Third bone's position equals second bone's position in the biped's limb.";
				return true;
			}
			if (!GClass1461.HierarchyIsValid(new Transform[]
			{
				bone1,
				bone2,
				bone3
			}))
			{
				errorMessage = string.Concat(new string[]
				{
					"BipedReferences limb hierarchy is invalid. Bone transforms in a limb do not belong to the same ancestry. Please make sure the bones are parented to each other. Bones: ",
					bone1.name,
					", ",
					bone2.name,
					", ",
					bone3.name
				});
				return true;
			}
			return false;
		}

		// Token: 0x06006B06 RID: 27398 RVA: 0x00430418 File Offset: 0x0042E618
		public static bool smethod_6(Transform bone1, Transform bone2, Transform bone3, ref string warningMessage)
		{
			if (Vector3.Cross(bone2.position - bone1.position, bone3.position - bone1.position) == Vector3.zero)
			{
				warningMessage = string.Concat(new string[]
				{
					"BipedReferences limb is completely stretched out in the initial pose. IK solver can not calculate the default bend plane for the limb. Please make sure you character's limbs are at least slightly bent in the initial pose. First bone: ",
					bone1.name,
					", second bone: ",
					bone2.name,
					"."
				});
				return true;
			}
			return false;
		}

		// Token: 0x06006B07 RID: 27399 RVA: 0x00430494 File Offset: 0x0042E694
		public static bool smethod_7(BipedReferences references, ref string errorMessage)
		{
			if (references.spine.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < references.spine.Length; i++)
			{
				if (references.spine[i] == null)
				{
					errorMessage = "BipedReferences spine bone at index " + i.ToString() + " is null.";
					return true;
				}
			}
			UnityEngine.Object[] objects = references.spine;
			Transform transform = (Transform)GClass1461.ContainsDuplicate(objects);
			if (transform != null)
			{
				errorMessage = transform.name + " is represented multiple times in BipedReferences spine.";
				return true;
			}
			if (!GClass1461.HierarchyIsValid(references.spine))
			{
				errorMessage = "BipedReferences spine hierarchy is invalid. Bone transforms in the spine do not belong to the same ancestry. Please make sure the bones are parented to each other.";
				return true;
			}
			for (int j = 0; j < references.spine.Length; j++)
			{
				bool flag = false;
				if (j == 0 && references.spine[j].position == references.pelvis.position)
				{
					flag = true;
				}
				if (j != 0 && references.spine.Length > 1 && references.spine[j].position == references.spine[j - 1].position)
				{
					flag = true;
				}
				if (flag)
				{
					errorMessage = "Biped's spine bone nr " + j.ToString() + " position is the same as it's parent spine/pelvis bone's position. Please remove this bone from the spine.";
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006B08 RID: 27400 RVA: 0x001BF66C File Offset: 0x001BD86C
		public static bool smethod_8(BipedReferences references, ref string warningMessage)
		{
			return false;
		}

		// Token: 0x06006B09 RID: 27401 RVA: 0x004305C0 File Offset: 0x0042E7C0
		public static bool smethod_9(BipedReferences references, ref string errorMessage)
		{
			if (references.eyes.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < references.eyes.Length; i++)
			{
				if (references.eyes[i] == null)
				{
					errorMessage = "BipedReferences eye bone at index " + i.ToString() + " is null.";
					return true;
				}
			}
			UnityEngine.Object[] objects = references.eyes;
			Transform transform = (Transform)GClass1461.ContainsDuplicate(objects);
			if (transform != null)
			{
				errorMessage = transform.name + " is represented multiple times in BipedReferences eyes.";
				return true;
			}
			return false;
		}

		// Token: 0x06006B0A RID: 27402 RVA: 0x001BF66F File Offset: 0x001BD86F
		public static bool smethod_10(BipedReferences references, ref string warningMessage)
		{
			return false;
		}

		// Token: 0x06006B0B RID: 27403 RVA: 0x00430648 File Offset: 0x0042E848
		public static bool smethod_11(BipedReferences references, ref string warningMessage)
		{
			if (references.head == null)
			{
				return false;
			}
			float num = BipedReferences.smethod_13(references.head.position, references.leftFoot.position, references.root.rotation);
			if (BipedReferences.smethod_13(references.root.position, references.leftFoot.position, references.root.rotation) / num > 0.2f)
			{
				warningMessage = "Biped's root Transform's position should be at ground level relative to the character (at the character's feet not at it's pelvis).";
				return true;
			}
			return false;
		}

		// Token: 0x06006B0C RID: 27404 RVA: 0x004306C8 File Offset: 0x0042E8C8
		public static bool smethod_12(BipedReferences references, ref string warningMessage)
		{
			Vector3 vector = references.rightHand.position - references.leftHand.position;
			Vector3 vector2 = references.rightFoot.position - references.leftFoot.position;
			float num = Vector3.Dot(vector.normalized, references.root.right);
			float num2 = Vector3.Dot(vector2.normalized, references.root.right);
			if (num >= 0f && num2 >= 0f)
			{
				return false;
			}
			warningMessage = "Biped does not seem to be facing it's forward axis. Please make sure that in the initial pose the character is facing towards the positive Z axis of the Biped root gameobject.";
			return true;
		}

		// Token: 0x06006B0D RID: 27405 RVA: 0x001BF672 File Offset: 0x001BD872
		public static float smethod_13(Vector3 p1, Vector3 p2, Quaternion rotation)
		{
			return (Quaternion.Inverse(rotation) * (p1 - p2)).y;
		}

		// Token: 0x04005DDA RID: 24026
		public Transform root;

		// Token: 0x04005DDB RID: 24027
		public Transform pelvis;

		// Token: 0x04005DDC RID: 24028
		public Transform leftThigh;

		// Token: 0x04005DDD RID: 24029
		public Transform leftCalf;

		// Token: 0x04005DDE RID: 24030
		public Transform leftFoot;

		// Token: 0x04005DDF RID: 24031
		public Transform rightThigh;

		// Token: 0x04005DE0 RID: 24032
		public Transform rightCalf;

		// Token: 0x04005DE1 RID: 24033
		public Transform rightFoot;

		// Token: 0x04005DE2 RID: 24034
		public Transform leftUpperArm;

		// Token: 0x04005DE3 RID: 24035
		public Transform leftForearm;

		// Token: 0x04005DE4 RID: 24036
		public Transform leftHand;

		// Token: 0x04005DE5 RID: 24037
		public Transform rightUpperArm;

		// Token: 0x04005DE6 RID: 24038
		public Transform rightForearm;

		// Token: 0x04005DE7 RID: 24039
		public Transform rightHand;

		// Token: 0x04005DE8 RID: 24040
		public Transform head;

		// Token: 0x04005DE9 RID: 24041
		public Transform[] spine = new Transform[0];

		// Token: 0x04005DEA RID: 24042
		public Transform[] eyes = new Transform[0];

		// Token: 0x0200279B RID: 10139
		public struct GStruct144
		{
			// Token: 0x06011CFA RID: 72954 RVA: 0x0023972E File Offset: 0x0023792E
			public GStruct144(bool legsParentInSpine, bool includeEyes)
			{
				this.legsParentInSpine = legsParentInSpine;
				this.includeEyes = includeEyes;
			}

			// Token: 0x17002E87 RID: 11911
			// (get) Token: 0x06011CFB RID: 72955 RVA: 0x0023973E File Offset: 0x0023793E
			public static BipedReferences.GStruct144 Default
			{
				get
				{
					return new BipedReferences.GStruct144(true, true);
				}
			}

			// Token: 0x0400E5D0 RID: 58832
			public bool legsParentInSpine;

			// Token: 0x0400E5D1 RID: 58833
			public bool includeEyes;
		}
	}
}
