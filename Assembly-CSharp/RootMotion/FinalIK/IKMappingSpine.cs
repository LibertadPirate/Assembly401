using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DD2 RID: 3538
	[Serializable]
	public class IKMappingSpine : IKMapping
	{
		// Token: 0x06006CE2 RID: 27874 RVA: 0x00439D08 File Offset: 0x00437F08
		public override bool IsValid(IKSolver solver, ref string message)
		{
			if (!base.IsValid(solver, ref message))
			{
				return false;
			}
			Transform[] array = this.spineBones;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == null)
				{
					message = "Spine bones contains a null reference.";
					return false;
				}
			}
			int num = 0;
			for (int j = 0; j < this.spineBones.Length; j++)
			{
				if (solver.GetPoint(this.spineBones[j]) != null)
				{
					num++;
				}
			}
			if (num == 0)
			{
				message = "IKMappingSpine does not contain any nodes.";
				return false;
			}
			if (this.leftUpperArmBone == null)
			{
				message = "IKMappingSpine is missing the left upper arm bone.";
				return false;
			}
			if (this.rightUpperArmBone == null)
			{
				message = "IKMappingSpine is missing the right upper arm bone.";
				return false;
			}
			if (this.leftThighBone == null)
			{
				message = "IKMappingSpine is missing the left thigh bone.";
				return false;
			}
			if (this.rightThighBone == null)
			{
				message = "IKMappingSpine is missing the right thigh bone.";
				return false;
			}
			if (solver.GetPoint(this.leftUpperArmBone) == null)
			{
				message = "Full Body IK is missing the left upper arm node.";
				return false;
			}
			if (solver.GetPoint(this.rightUpperArmBone) == null)
			{
				message = "Full Body IK is missing the right upper arm node.";
				return false;
			}
			if (solver.GetPoint(this.leftThighBone) == null)
			{
				message = "Full Body IK is missing the left thigh node.";
				return false;
			}
			if (solver.GetPoint(this.rightThighBone) == null)
			{
				message = "Full Body IK is missing the right thigh node.";
				return false;
			}
			return true;
		}

		// Token: 0x06006CE3 RID: 27875 RVA: 0x00439E3C File Offset: 0x0043803C
		public IKMappingSpine()
		{
		}

		// Token: 0x06006CE4 RID: 27876 RVA: 0x00439E9C File Offset: 0x0043809C
		public IKMappingSpine(Transform[] spineBones, Transform leftUpperArmBone, Transform rightUpperArmBone, Transform leftThighBone, Transform rightThighBone)
		{
			this.SetBones(spineBones, leftUpperArmBone, rightUpperArmBone, leftThighBone, rightThighBone);
		}

		// Token: 0x06006CE5 RID: 27877 RVA: 0x001C0AE3 File Offset: 0x001BECE3
		public void SetBones(Transform[] spineBones, Transform leftUpperArmBone, Transform rightUpperArmBone, Transform leftThighBone, Transform rightThighBone)
		{
			this.spineBones = spineBones;
			this.leftUpperArmBone = leftUpperArmBone;
			this.rightUpperArmBone = rightUpperArmBone;
			this.leftThighBone = leftThighBone;
			this.rightThighBone = rightThighBone;
		}

		// Token: 0x06006CE6 RID: 27878 RVA: 0x00439F08 File Offset: 0x00438108
		public void StoreDefaultLocalState()
		{
			for (int i = 0; i < this.Spine.Length; i++)
			{
				this.Spine[i].StoreDefaultLocalState();
			}
		}

		// Token: 0x06006CE7 RID: 27879 RVA: 0x00439F38 File Offset: 0x00438138
		public void FixTransforms()
		{
			for (int i = 0; i < this.Spine.Length; i++)
			{
				this.Spine[i].FixTransform(i == 0 || i == this.Spine.Length - 1);
			}
		}

		// Token: 0x06006CE8 RID: 27880 RVA: 0x00439F78 File Offset: 0x00438178
		public override void Initiate(IKSolverFullBody solver)
		{
			if (this.iterations <= 0)
			{
				this.iterations = 3;
			}
			if (this.Spine == null || this.Spine.Length != this.spineBones.Length)
			{
				this.Spine = new IKMapping.BoneMap[this.spineBones.Length];
			}
			this.RootNodeIndex = -1;
			for (int i = 0; i < this.spineBones.Length; i++)
			{
				if (this.Spine[i] == null)
				{
					this.Spine[i] = new IKMapping.BoneMap();
				}
				this.Spine[i].Initiate(this.spineBones[i], solver);
				if (this.Spine[i].isNodeBone)
				{
					this.RootNodeIndex = i;
				}
			}
			if (this.LeftUpperArm == null)
			{
				this.LeftUpperArm = new IKMapping.BoneMap();
			}
			if (this.RightUpperArm == null)
			{
				this.RightUpperArm = new IKMapping.BoneMap();
			}
			if (this.LeftThigh == null)
			{
				this.LeftThigh = new IKMapping.BoneMap();
			}
			if (this.RightThigh == null)
			{
				this.RightThigh = new IKMapping.BoneMap();
			}
			this.LeftUpperArm.Initiate(this.leftUpperArmBone, solver);
			this.RightUpperArm.Initiate(this.rightUpperArmBone, solver);
			this.LeftThigh.Initiate(this.leftThighBone, solver);
			this.RightThigh.Initiate(this.rightThighBone, solver);
			for (int j = 0; j < this.Spine.Length; j++)
			{
				this.Spine[j].SetIKPosition();
			}
			this.Spine[0].SetPlane(solver, this.Spine[this.RootNodeIndex].transform, this.LeftThigh.transform, this.RightThigh.transform);
			for (int k = 0; k < this.Spine.Length - 1; k++)
			{
				this.Spine[k].SetLength(this.Spine[k + 1]);
				this.Spine[k].SetLocalSwingAxis(this.Spine[k + 1]);
				this.Spine[k].SetLocalTwistAxis(this.LeftUpperArm.transform.position - this.RightUpperArm.transform.position, this.Spine[k + 1].transform.position - this.Spine[k].transform.position);
			}
			this.Spine[this.Spine.Length - 1].SetPlane(solver, this.Spine[this.RootNodeIndex].transform, this.LeftUpperArm.transform, this.RightUpperArm.transform);
			this.Spine[this.Spine.Length - 1].SetLocalSwingAxis(this.LeftUpperArm, this.RightUpperArm);
			this.UseFABRIK = this.method_0();
		}

		// Token: 0x06006CE9 RID: 27881 RVA: 0x001C0B0A File Offset: 0x001BED0A
		public bool method_0()
		{
			return this.Spine.Length > 3 || this.RootNodeIndex != 1;
		}

		// Token: 0x06006CEA RID: 27882 RVA: 0x0043A21C File Offset: 0x0043841C
		public void ReadPose()
		{
			this.Spine[0].UpdatePlane(true, true);
			for (int i = 0; i < this.Spine.Length - 1; i++)
			{
				this.Spine[i].SetLength(this.Spine[i + 1]);
				this.Spine[i].SetLocalSwingAxis(this.Spine[i + 1]);
				this.Spine[i].SetLocalTwistAxis(this.LeftUpperArm.transform.position - this.RightUpperArm.transform.position, this.Spine[i + 1].transform.position - this.Spine[i].transform.position);
			}
			this.Spine[this.Spine.Length - 1].UpdatePlane(true, true);
			this.Spine[this.Spine.Length - 1].SetLocalSwingAxis(this.LeftUpperArm, this.RightUpperArm);
		}

		// Token: 0x06006CEB RID: 27883 RVA: 0x0043A318 File Offset: 0x00438518
		public void WritePose(IKSolverFullBody solver)
		{
			Vector3 planePosition = this.Spine[0].GetPlanePosition(solver);
			Vector3 solverPosition = solver.GetNode(this.Spine[this.RootNodeIndex].chainIndex, this.Spine[this.RootNodeIndex].nodeIndex).solverPosition;
			Vector3 planePosition2 = this.Spine[this.Spine.Length - 1].GetPlanePosition(solver);
			if (this.UseFABRIK)
			{
				Vector3 b = solver.GetNode(this.Spine[this.RootNodeIndex].chainIndex, this.Spine[this.RootNodeIndex].nodeIndex).solverPosition - this.Spine[this.RootNodeIndex].transform.position;
				for (int i = 0; i < this.Spine.Length; i++)
				{
					this.Spine[i].ikPosition = this.Spine[i].transform.position + b;
				}
				for (int j = 0; j < this.iterations; j++)
				{
					this.ForwardReach(planePosition2);
					this.method_1(planePosition);
					this.Spine[this.RootNodeIndex].ikPosition = solverPosition;
				}
			}
			else
			{
				this.Spine[0].ikPosition = planePosition;
				this.Spine[this.RootNodeIndex].ikPosition = solverPosition;
			}
			this.Spine[this.Spine.Length - 1].ikPosition = planePosition2;
			this.method_2(solver);
		}

		// Token: 0x06006CEC RID: 27884 RVA: 0x0043A488 File Offset: 0x00438688
		public void ForwardReach(Vector3 position)
		{
			this.Spine[this.spineBones.Length - 1].ikPosition = position;
			for (int i = this.Spine.Length - 2; i > -1; i--)
			{
				this.Spine[i].ikPosition = base.SolveFABRIKJoint(this.Spine[i].ikPosition, this.Spine[i + 1].ikPosition, this.Spine[i].length);
			}
		}

		// Token: 0x06006CED RID: 27885 RVA: 0x0043A500 File Offset: 0x00438700
		public void method_1(Vector3 position)
		{
			this.Spine[0].ikPosition = position;
			for (int i = 1; i < this.Spine.Length; i++)
			{
				this.Spine[i].ikPosition = base.SolveFABRIKJoint(this.Spine[i].ikPosition, this.Spine[i - 1].ikPosition, this.Spine[i - 1].length);
			}
		}

		// Token: 0x06006CEE RID: 27886 RVA: 0x0043A56C File Offset: 0x0043876C
		public void method_2(IKSolverFullBody solver)
		{
			this.Spine[0].SetToIKPosition();
			this.Spine[0].RotateToPlane(solver, 1f);
			for (int i = 1; i < this.Spine.Length - 1; i++)
			{
				this.Spine[i].Swing(this.Spine[i + 1].ikPosition, 1f);
				if (this.twistWeight > 0f)
				{
					float num = (float)i / ((float)this.Spine.Length - 2f);
					Vector3 solverPosition = solver.GetNode(this.LeftUpperArm.chainIndex, this.LeftUpperArm.nodeIndex).solverPosition;
					Vector3 solverPosition2 = solver.GetNode(this.RightUpperArm.chainIndex, this.RightUpperArm.nodeIndex).solverPosition;
					this.Spine[i].Twist(solverPosition - solverPosition2, this.Spine[i + 1].ikPosition - this.Spine[i].transform.position, num * this.twistWeight);
				}
			}
			this.Spine[this.Spine.Length - 1].SetToIKPosition();
			this.Spine[this.Spine.Length - 1].RotateToPlane(solver, 1f);
		}

		// Token: 0x04005F99 RID: 24473
		public Transform[] spineBones;

		// Token: 0x04005F9A RID: 24474
		public Transform leftUpperArmBone;

		// Token: 0x04005F9B RID: 24475
		public Transform rightUpperArmBone;

		// Token: 0x04005F9C RID: 24476
		public Transform leftThighBone;

		// Token: 0x04005F9D RID: 24477
		public Transform rightThighBone;

		// Token: 0x04005F9E RID: 24478
		[Range(1f, 3f)]
		public int iterations = 3;

		// Token: 0x04005F9F RID: 24479
		[Range(0f, 1f)]
		public float twistWeight = 1f;

		// Token: 0x04005FA0 RID: 24480
		[NonSerialized]
		public int RootNodeIndex;

		// Token: 0x04005FA1 RID: 24481
		[NonSerialized]
		public IKMapping.BoneMap[] Spine = new IKMapping.BoneMap[0];

		// Token: 0x04005FA2 RID: 24482
		[NonSerialized]
		public IKMapping.BoneMap LeftUpperArm = new IKMapping.BoneMap();

		// Token: 0x04005FA3 RID: 24483
		[NonSerialized]
		public IKMapping.BoneMap RightUpperArm = new IKMapping.BoneMap();

		// Token: 0x04005FA4 RID: 24484
		[NonSerialized]
		public IKMapping.BoneMap LeftThigh = new IKMapping.BoneMap();

		// Token: 0x04005FA5 RID: 24485
		[NonSerialized]
		public IKMapping.BoneMap RightThigh = new IKMapping.BoneMap();

		// Token: 0x04005FA6 RID: 24486
		[NonSerialized]
		public bool UseFABRIK;
	}
}
