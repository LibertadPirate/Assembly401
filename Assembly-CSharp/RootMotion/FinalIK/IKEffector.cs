using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DCE RID: 3534
	[Serializable]
	public class IKEffector
	{
		// Token: 0x06006CBB RID: 27835 RVA: 0x001C08C3 File Offset: 0x001BEAC3
		public IKSolver.Node GetNode(IKSolverFullBody solver)
		{
			return solver.chain[this.ChainIndex].nodes[this.NodeIndex];
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06006CBC RID: 27836 RVA: 0x001C08DE File Offset: 0x001BEADE
		// (set) Token: 0x06006CBD RID: 27837 RVA: 0x001C08E6 File Offset: 0x001BEAE6
		public bool isEndEffector { get; set; }

		// Token: 0x06006CBE RID: 27838 RVA: 0x00438E38 File Offset: 0x00437038
		public void PinToBone(float positionWeight, float rotationWeight)
		{
			this.position = this.bone.position;
			this.positionWeight = Mathf.Clamp(positionWeight, 0f, 1f);
			this.rotation = this.bone.rotation;
			this.rotationWeight = Mathf.Clamp(rotationWeight, 0f, 1f);
		}

		// Token: 0x06006CBF RID: 27839 RVA: 0x00438E94 File Offset: 0x00437094
		public IKEffector()
		{
		}

		// Token: 0x06006CC0 RID: 27840 RVA: 0x00438F3C File Offset: 0x0043713C
		public IKEffector(Transform bone, Transform[] childBones)
		{
			this.bone = bone;
			this.childBones = childBones;
		}

		// Token: 0x06006CC1 RID: 27841 RVA: 0x00438FF4 File Offset: 0x004371F4
		public bool IsValid(IKSolver solver, ref string message)
		{
			if (this.bone == null)
			{
				message = "IK Effector bone is null.";
				return false;
			}
			if (solver.GetPoint(this.bone) == null)
			{
				message = "IK Effector is referencing to a bone '" + this.bone.name + "' that does not excist in the Node Chain.";
				return false;
			}
			Transform[] array = this.childBones;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == null)
				{
					message = "IK Effector contains a null reference.";
					return false;
				}
			}
			foreach (Transform transform in this.childBones)
			{
				if (solver.GetPoint(transform) == null)
				{
					message = "IK Effector is referencing to a bone '" + transform.name + "' that does not excist in the Node Chain.";
					return false;
				}
			}
			if (this.planeBone1 != null && solver.GetPoint(this.planeBone1) == null)
			{
				message = "IK Effector is referencing to a bone '" + this.planeBone1.name + "' that does not excist in the Node Chain.";
				return false;
			}
			if (this.planeBone2 != null && solver.GetPoint(this.planeBone2) == null)
			{
				message = "IK Effector is referencing to a bone '" + this.planeBone2.name + "' that does not excist in the Node Chain.";
				return false;
			}
			if (this.planeBone3 != null && solver.GetPoint(this.planeBone3) == null)
			{
				message = "IK Effector is referencing to a bone '" + this.planeBone3.name + "' that does not excist in the Node Chain.";
				return false;
			}
			return true;
		}

		// Token: 0x06006CC2 RID: 27842 RVA: 0x00439160 File Offset: 0x00437360
		public void Initiate(IKSolverFullBody solver)
		{
			this.position = this.bone.position;
			this.rotation = this.bone.rotation;
			this.AnimatedPlaneRotation = Quaternion.identity;
			solver.GetChainAndNodeIndexes(this.bone, out this.ChainIndex, out this.NodeIndex);
			this.ChildChainIndexes = new int[this.childBones.Length];
			this.ChildNodeIndexes = new int[this.childBones.Length];
			for (int i = 0; i < this.childBones.Length; i++)
			{
				solver.GetChainAndNodeIndexes(this.childBones[i], out this.ChildChainIndexes[i], out this.ChildNodeIndexes[i]);
			}
			this.LocalPositions = new Vector3[this.childBones.Length];
			this.UsePlaneNodes = false;
			if (this.planeBone1 != null)
			{
				solver.GetChainAndNodeIndexes(this.planeBone1, out this.Plane1ChainIndex, out this.Plane1NodeIndex);
				if (this.planeBone2 != null)
				{
					solver.GetChainAndNodeIndexes(this.planeBone2, out this.Plane2ChainIndex, out this.Plane2NodeIndex);
					if (this.planeBone3 != null)
					{
						solver.GetChainAndNodeIndexes(this.planeBone3, out this.Plane3ChainIndex, out this.Plane3NodeIndex);
						this.UsePlaneNodes = true;
					}
				}
				this.isEndEffector = true;
				return;
			}
			this.isEndEffector = false;
		}

		// Token: 0x06006CC3 RID: 27843 RVA: 0x004392B4 File Offset: 0x004374B4
		public void ResetOffset(IKSolverFullBody solver)
		{
			solver.GetNode(this.ChainIndex, this.NodeIndex).offset = Vector3.zero;
			for (int i = 0; i < this.ChildChainIndexes.Length; i++)
			{
				solver.GetNode(this.ChildChainIndexes[i], this.ChildNodeIndexes[i]).offset = Vector3.zero;
			}
		}

		// Token: 0x06006CC4 RID: 27844 RVA: 0x001C08EF File Offset: 0x001BEAEF
		public void SetToTarget()
		{
			if (this.target == null)
			{
				return;
			}
			this.position = this.target.position;
			this.rotation = this.target.rotation;
		}

		// Token: 0x06006CC5 RID: 27845 RVA: 0x00439310 File Offset: 0x00437510
		public void OnPreSolve(IKSolverFullBody solver)
		{
			this.positionWeight = Mathf.Clamp(this.positionWeight, 0f, 1f);
			this.rotationWeight = Mathf.Clamp(this.rotationWeight, 0f, 1f);
			this.maintainRelativePositionWeight = Mathf.Clamp(this.maintainRelativePositionWeight, 0f, 1f);
			this.PosW = this.positionWeight * solver.IKPositionWeight;
			this.RotW = this.rotationWeight * solver.IKPositionWeight;
			solver.GetNode(this.ChainIndex, this.NodeIndex).effectorPositionWeight = this.PosW;
			solver.GetNode(this.ChainIndex, this.NodeIndex).effectorRotationWeight = this.RotW;
			solver.GetNode(this.ChainIndex, this.NodeIndex).solverRotation = this.rotation;
			if (float.IsInfinity(this.positionOffset.x) || float.IsInfinity(this.positionOffset.y) || float.IsInfinity(this.positionOffset.z))
			{
				Debug.LogError("Invalid IKEffector.positionOffset (contains Infinity)! Please make sure not to set IKEffector.positionOffset to infinite values.", this.bone);
			}
			if (float.IsNaN(this.positionOffset.x) || float.IsNaN(this.positionOffset.y) || float.IsNaN(this.positionOffset.z))
			{
				Debug.LogError("Invalid IKEffector.positionOffset (contains NaN)! Please make sure not to set IKEffector.positionOffset to NaN values.", this.bone);
			}
			if (this.positionOffset.sqrMagnitude > 1E+10f)
			{
				Debug.LogError("Additive effector positionOffset detected in Full Body IK (extremely large value). Make sure you are not circularily adding to effector positionOffset each frame.", this.bone);
			}
			if (float.IsInfinity(this.position.x) || float.IsInfinity(this.position.y) || float.IsInfinity(this.position.z))
			{
				Debug.LogError("Invalid IKEffector.position (contains Infinity)!");
			}
			solver.GetNode(this.ChainIndex, this.NodeIndex).offset += this.positionOffset * solver.IKPositionWeight;
			if (this.effectChildNodes && solver.iterations > 0)
			{
				for (int i = 0; i < this.childBones.Length; i++)
				{
					this.LocalPositions[i] = this.childBones[i].transform.position - this.bone.transform.position;
					solver.GetNode(this.ChildChainIndexes[i], this.ChildNodeIndexes[i]).offset += this.positionOffset * solver.IKPositionWeight;
				}
			}
			if (this.UsePlaneNodes && this.maintainRelativePositionWeight > 0f)
			{
				this.AnimatedPlaneRotation = Quaternion.LookRotation(this.planeBone2.position - this.planeBone1.position, this.planeBone3.position - this.planeBone1.position);
			}
			this.FirstUpdate = true;
		}

		// Token: 0x06006CC6 RID: 27846 RVA: 0x001C0922 File Offset: 0x001BEB22
		public void OnPostWrite()
		{
			this.positionOffset = Vector3.zero;
		}

		// Token: 0x06006CC7 RID: 27847 RVA: 0x004395FC File Offset: 0x004377FC
		public Quaternion method_0(IKSolverFullBody solver)
		{
			Vector3 solverPosition = solver.GetNode(this.Plane1ChainIndex, this.Plane1NodeIndex).solverPosition;
			Vector3 solverPosition2 = solver.GetNode(this.Plane2ChainIndex, this.Plane2NodeIndex).solverPosition;
			Vector3 solverPosition3 = solver.GetNode(this.Plane3ChainIndex, this.Plane3NodeIndex).solverPosition;
			Vector3 vector = solverPosition2 - solverPosition;
			Vector3 upwards = solverPosition3 - solverPosition;
			if (vector == Vector3.zero)
			{
				GClass1465.Log("Make sure you are not placing 2 or more FBBIK effectors of the same chain to exactly the same position.", this.bone, false);
				return Quaternion.identity;
			}
			return Quaternion.LookRotation(vector, upwards);
		}

		// Token: 0x06006CC8 RID: 27848 RVA: 0x0043968C File Offset: 0x0043788C
		public void Update(IKSolverFullBody solver)
		{
			if (this.FirstUpdate)
			{
				this.AnimatedPosition = this.bone.position + solver.GetNode(this.ChainIndex, this.NodeIndex).offset;
				this.FirstUpdate = false;
			}
			solver.GetNode(this.ChainIndex, this.NodeIndex).solverPosition = Vector3.Lerp(this.method_1(solver, out this.planeRotationOffset), this.position, this.PosW);
			if (!this.effectChildNodes)
			{
				return;
			}
			for (int i = 0; i < this.childBones.Length; i++)
			{
				solver.GetNode(this.ChildChainIndexes[i], this.ChildNodeIndexes[i]).solverPosition = Vector3.Lerp(solver.GetNode(this.ChildChainIndexes[i], this.ChildNodeIndexes[i]).solverPosition, solver.GetNode(this.ChainIndex, this.NodeIndex).solverPosition + this.LocalPositions[i], this.PosW);
			}
		}

		// Token: 0x06006CC9 RID: 27849 RVA: 0x00439790 File Offset: 0x00437990
		public Vector3 method_1(IKSolverFullBody solver, out Quaternion planeRotationOffset)
		{
			planeRotationOffset = Quaternion.identity;
			if (!this.isEndEffector)
			{
				return solver.GetNode(this.ChainIndex, this.NodeIndex).solverPosition;
			}
			if (this.maintainRelativePositionWeight <= 0f)
			{
				return this.AnimatedPosition;
			}
			Vector3 a = this.bone.position;
			Vector3 point = a - this.planeBone1.position;
			planeRotationOffset = this.method_0(solver) * Quaternion.Inverse(this.AnimatedPlaneRotation);
			a = solver.GetNode(this.Plane1ChainIndex, this.Plane1NodeIndex).solverPosition + planeRotationOffset * point;
			planeRotationOffset = Quaternion.Lerp(Quaternion.identity, planeRotationOffset, this.maintainRelativePositionWeight);
			return Vector3.Lerp(this.AnimatedPosition, a + solver.GetNode(this.ChainIndex, this.NodeIndex).offset, this.maintainRelativePositionWeight);
		}

		// Token: 0x04005F6C RID: 24428
		public Transform bone;

		// Token: 0x04005F6D RID: 24429
		public Transform target;

		// Token: 0x04005F6E RID: 24430
		[Range(0f, 1f)]
		public float positionWeight;

		// Token: 0x04005F6F RID: 24431
		[Range(0f, 1f)]
		public float rotationWeight;

		// Token: 0x04005F70 RID: 24432
		public Vector3 position = Vector3.zero;

		// Token: 0x04005F71 RID: 24433
		public Quaternion rotation = Quaternion.identity;

		// Token: 0x04005F72 RID: 24434
		public Vector3 positionOffset;

		// Token: 0x04005F74 RID: 24436
		public bool effectChildNodes = true;

		// Token: 0x04005F75 RID: 24437
		[Range(0f, 1f)]
		public float maintainRelativePositionWeight;

		// Token: 0x04005F76 RID: 24438
		public Transform[] childBones = new Transform[0];

		// Token: 0x04005F77 RID: 24439
		public Transform planeBone1;

		// Token: 0x04005F78 RID: 24440
		public Transform planeBone2;

		// Token: 0x04005F79 RID: 24441
		public Transform planeBone3;

		// Token: 0x04005F7A RID: 24442
		public Quaternion planeRotationOffset = Quaternion.identity;

		// Token: 0x04005F7B RID: 24443
		[NonSerialized]
		public float PosW;

		// Token: 0x04005F7C RID: 24444
		[NonSerialized]
		public float RotW;

		// Token: 0x04005F7D RID: 24445
		[NonSerialized]
		public Vector3[] LocalPositions = new Vector3[0];

		// Token: 0x04005F7E RID: 24446
		[NonSerialized]
		public bool UsePlaneNodes;

		// Token: 0x04005F7F RID: 24447
		[NonSerialized]
		public Quaternion AnimatedPlaneRotation = Quaternion.identity;

		// Token: 0x04005F80 RID: 24448
		[NonSerialized]
		public Vector3 AnimatedPosition;

		// Token: 0x04005F81 RID: 24449
		[NonSerialized]
		public bool FirstUpdate;

		// Token: 0x04005F82 RID: 24450
		[NonSerialized]
		public int ChainIndex = -1;

		// Token: 0x04005F83 RID: 24451
		[NonSerialized]
		public int NodeIndex = -1;

		// Token: 0x04005F84 RID: 24452
		[NonSerialized]
		public int Plane1ChainIndex;

		// Token: 0x04005F85 RID: 24453
		[NonSerialized]
		public int Plane1NodeIndex = -1;

		// Token: 0x04005F86 RID: 24454
		[NonSerialized]
		public int Plane2ChainIndex = -1;

		// Token: 0x04005F87 RID: 24455
		[NonSerialized]
		public int Plane2NodeIndex = -1;

		// Token: 0x04005F88 RID: 24456
		[NonSerialized]
		public int Plane3ChainIndex = -1;

		// Token: 0x04005F89 RID: 24457
		[NonSerialized]
		public int Plane3NodeIndex = -1;

		// Token: 0x04005F8A RID: 24458
		[NonSerialized]
		public int[] ChildChainIndexes = new int[0];

		// Token: 0x04005F8B RID: 24459
		[NonSerialized]
		public int[] ChildNodeIndexes = new int[0];
	}
}
