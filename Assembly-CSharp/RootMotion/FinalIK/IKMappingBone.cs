using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DD0 RID: 3536
	[Serializable]
	public class IKMappingBone : IKMapping
	{
		// Token: 0x06006CCF RID: 27855 RVA: 0x001C093C File Offset: 0x001BEB3C
		public override bool IsValid(IKSolver solver, ref string message)
		{
			if (!base.IsValid(solver, ref message))
			{
				return false;
			}
			if (this.bone == null)
			{
				message = "IKMappingBone's bone is null.";
				return false;
			}
			return true;
		}

		// Token: 0x06006CD0 RID: 27856 RVA: 0x001C0962 File Offset: 0x001BEB62
		public IKMappingBone()
		{
		}

		// Token: 0x06006CD1 RID: 27857 RVA: 0x001C0980 File Offset: 0x001BEB80
		public IKMappingBone(Transform bone)
		{
			this.bone = bone;
		}

		// Token: 0x06006CD2 RID: 27858 RVA: 0x001C09A5 File Offset: 0x001BEBA5
		public void StoreDefaultLocalState()
		{
			this.BoneMap.StoreDefaultLocalState();
		}

		// Token: 0x06006CD3 RID: 27859 RVA: 0x001C09B2 File Offset: 0x001BEBB2
		public void FixTransforms()
		{
			this.BoneMap.FixTransform(false);
		}

		// Token: 0x06006CD4 RID: 27860 RVA: 0x001C09C0 File Offset: 0x001BEBC0
		public override void Initiate(IKSolverFullBody solver)
		{
			if (this.BoneMap == null)
			{
				this.BoneMap = new IKMapping.BoneMap();
			}
			this.BoneMap.Initiate(this.bone, solver);
		}

		// Token: 0x06006CD5 RID: 27861 RVA: 0x001C09E7 File Offset: 0x001BEBE7
		public void ReadPose()
		{
			this.BoneMap.MaintainRotation();
		}

		// Token: 0x06006CD6 RID: 27862 RVA: 0x001C09F4 File Offset: 0x001BEBF4
		public void WritePose(float solverWeight)
		{
			this.BoneMap.RotateToMaintain(solverWeight * this.maintainRotationWeight);
		}

		// Token: 0x04005F8C RID: 24460
		public Transform bone;

		// Token: 0x04005F8D RID: 24461
		[Range(0f, 1f)]
		public float maintainRotationWeight = 1f;

		// Token: 0x04005F8E RID: 24462
		[NonSerialized]
		public new IKMapping.BoneMap BoneMap = new IKMapping.BoneMap();
	}
}
