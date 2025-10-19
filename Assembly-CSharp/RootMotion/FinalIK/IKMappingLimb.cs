using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DD1 RID: 3537
	[Serializable]
	public class IKMappingLimb : IKMapping
	{
		// Token: 0x06006CD7 RID: 27863 RVA: 0x00439910 File Offset: 0x00437B10
		public override bool IsValid(IKSolver solver, ref string message)
		{
			return base.IsValid(solver, ref message) && base.BoneIsValid(this.bone1, solver, ref message, null) && base.BoneIsValid(this.bone2, solver, ref message, null) && base.BoneIsValid(this.bone3, solver, ref message, null);
		}

		// Token: 0x06006CD8 RID: 27864 RVA: 0x00439964 File Offset: 0x00437B64
		public IKMapping.BoneMap GetBoneMap(IKMappingLimb.BoneMapType boneMap)
		{
			switch (boneMap)
			{
			case IKMappingLimb.BoneMapType.Parent:
				if (this.parentBone == null)
				{
					GClass1465.Log("This limb does not have a parent (shoulder) bone", this.bone1, false);
				}
				return this.BoneMapParent;
			case IKMappingLimb.BoneMapType.Bone1:
				return this.BoneMap1;
			case IKMappingLimb.BoneMapType.Bone2:
				return this.BoneMap2;
			default:
				return this.BoneMap3;
			}
		}

		// Token: 0x06006CD9 RID: 27865 RVA: 0x004399C0 File Offset: 0x00437BC0
		public void SetLimbOrientation(Vector3 upper, Vector3 lower)
		{
			this.BoneMap1.defaultLocalTargetRotation = Quaternion.Inverse(Quaternion.Inverse(this.bone1.rotation) * Quaternion.LookRotation(this.bone2.position - this.bone1.position, this.bone1.rotation * -upper));
			this.BoneMap2.defaultLocalTargetRotation = Quaternion.Inverse(Quaternion.Inverse(this.bone2.rotation) * Quaternion.LookRotation(this.bone3.position - this.bone2.position, this.bone2.rotation * -lower));
		}

		// Token: 0x06006CDA RID: 27866 RVA: 0x001C0A09 File Offset: 0x001BEC09
		public IKMappingLimb()
		{
		}

		// Token: 0x06006CDB RID: 27867 RVA: 0x00439A84 File Offset: 0x00437C84
		public IKMappingLimb(Transform bone1, Transform bone2, Transform bone3, Transform parentBone = null)
		{
			this.SetBones(bone1, bone2, bone3, parentBone);
		}

		// Token: 0x06006CDC RID: 27868 RVA: 0x001C0A48 File Offset: 0x001BEC48
		public void SetBones(Transform bone1, Transform bone2, Transform bone3, Transform parentBone = null)
		{
			this.bone1 = bone1;
			this.bone2 = bone2;
			this.bone3 = bone3;
			this.parentBone = parentBone;
		}

		// Token: 0x06006CDD RID: 27869 RVA: 0x001C0A67 File Offset: 0x001BEC67
		public void StoreDefaultLocalState()
		{
			if (this.parentBone != null)
			{
				this.BoneMapParent.StoreDefaultLocalState();
			}
			this.BoneMap1.StoreDefaultLocalState();
			this.BoneMap2.StoreDefaultLocalState();
			this.BoneMap3.StoreDefaultLocalState();
		}

		// Token: 0x06006CDE RID: 27870 RVA: 0x001C0AA3 File Offset: 0x001BECA3
		public void FixTransforms()
		{
			if (this.parentBone != null)
			{
				this.BoneMapParent.FixTransform(false);
			}
			this.BoneMap1.FixTransform(true);
			this.BoneMap2.FixTransform(false);
			this.BoneMap3.FixTransform(false);
		}

		// Token: 0x06006CDF RID: 27871 RVA: 0x00439ADC File Offset: 0x00437CDC
		public override void Initiate(IKSolverFullBody solver)
		{
			if (this.BoneMapParent == null)
			{
				this.BoneMapParent = new IKMapping.BoneMap();
			}
			if (this.BoneMap1 == null)
			{
				this.BoneMap1 = new IKMapping.BoneMap();
			}
			if (this.BoneMap2 == null)
			{
				this.BoneMap2 = new IKMapping.BoneMap();
			}
			if (this.BoneMap3 == null)
			{
				this.BoneMap3 = new IKMapping.BoneMap();
			}
			if (this.parentBone != null)
			{
				this.BoneMapParent.Initiate(this.parentBone, solver);
			}
			this.BoneMap1.Initiate(this.bone1, solver);
			this.BoneMap2.Initiate(this.bone2, solver);
			this.BoneMap3.Initiate(this.bone3, solver);
			this.BoneMap1.SetPlane(solver, this.BoneMap1.transform, this.BoneMap2.transform, this.BoneMap3.transform);
			this.BoneMap2.SetPlane(solver, this.BoneMap2.transform, this.BoneMap3.transform, this.BoneMap1.transform);
			if (this.parentBone != null)
			{
				this.BoneMapParent.SetLocalSwingAxis(this.BoneMap1);
			}
		}

		// Token: 0x06006CE0 RID: 27872 RVA: 0x00439C04 File Offset: 0x00437E04
		public void ReadPose()
		{
			this.BoneMap1.UpdatePlane(true, true);
			this.BoneMap2.UpdatePlane(true, false);
			this.weight = Mathf.Clamp(this.weight, 0f, 1f);
			this.BoneMap3.MaintainRotation();
		}

		// Token: 0x06006CE1 RID: 27873 RVA: 0x00439C54 File Offset: 0x00437E54
		public void WritePose(IKSolverFullBody solver, bool fullBody)
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (fullBody && this.parentBone != null)
			{
				this.BoneMapParent.Swing(solver.GetNode(this.BoneMap1.chainIndex, this.BoneMap1.nodeIndex).solverPosition, this.weight);
			}
			this.BoneMap1.RotateToPlane(solver, this.weight);
			this.BoneMap2.RotateToPlane(solver, this.weight);
			this.BoneMap3.RotateToMaintain(this.maintainRotationWeight * this.weight * solver.IKPositionWeight);
			this.BoneMap3.RotateToEffector(solver, this.weight);
		}

		// Token: 0x04005F8F RID: 24463
		public Transform parentBone;

		// Token: 0x04005F90 RID: 24464
		public Transform bone1;

		// Token: 0x04005F91 RID: 24465
		public Transform bone2;

		// Token: 0x04005F92 RID: 24466
		public Transform bone3;

		// Token: 0x04005F93 RID: 24467
		[Range(0f, 1f)]
		public float maintainRotationWeight;

		// Token: 0x04005F94 RID: 24468
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x04005F95 RID: 24469
		[NonSerialized]
		public IKMapping.BoneMap BoneMapParent = new IKMapping.BoneMap();

		// Token: 0x04005F96 RID: 24470
		[NonSerialized]
		public IKMapping.BoneMap BoneMap1 = new IKMapping.BoneMap();

		// Token: 0x04005F97 RID: 24471
		[NonSerialized]
		public IKMapping.BoneMap BoneMap2 = new IKMapping.BoneMap();

		// Token: 0x04005F98 RID: 24472
		[NonSerialized]
		public IKMapping.BoneMap BoneMap3 = new IKMapping.BoneMap();

		// Token: 0x020027AB RID: 10155
		[Serializable]
		public enum BoneMapType
		{
			// Token: 0x0400E62C RID: 58924
			Parent,
			// Token: 0x0400E62D RID: 58925
			Bone1,
			// Token: 0x0400E62E RID: 58926
			Bone2,
			// Token: 0x0400E62F RID: 58927
			Bone3
		}
	}
}
