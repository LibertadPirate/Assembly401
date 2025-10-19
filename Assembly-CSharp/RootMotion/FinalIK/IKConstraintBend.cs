using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DCD RID: 3533
	[Serializable]
	public class IKConstraintBend
	{
		// Token: 0x06006CAF RID: 27823 RVA: 0x0043885C File Offset: 0x00436A5C
		public bool IsValid(IKSolverFullBody solver, GClass1465.GDelegate45 logger)
		{
			if (this.bone1 == null || this.bone2 == null || this.bone3 == null)
			{
				if (logger != null)
				{
					logger("Bend Constraint contains a null reference.");
				}
				return false;
			}
			if (solver.GetPoint(this.bone1) == null)
			{
				if (logger != null)
				{
					logger("Bend Constraint is referencing to a bone '" + this.bone1.name + "' that does not excist in the Node Chain.");
				}
				return false;
			}
			if (solver.GetPoint(this.bone2) == null)
			{
				if (logger != null)
				{
					logger("Bend Constraint is referencing to a bone '" + this.bone2.name + "' that does not excist in the Node Chain.");
				}
				return false;
			}
			if (solver.GetPoint(this.bone3) == null)
			{
				if (logger != null)
				{
					logger("Bend Constraint is referencing to a bone '" + this.bone3.name + "' that does not excist in the Node Chain.");
				}
				return false;
			}
			return true;
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06006CB0 RID: 27824 RVA: 0x001C0856 File Offset: 0x001BEA56
		// (set) Token: 0x06006CB1 RID: 27825 RVA: 0x001C085E File Offset: 0x001BEA5E
		public bool initiated { get; set; }

		// Token: 0x06006CB2 RID: 27826 RVA: 0x001C0867 File Offset: 0x001BEA67
		public IKConstraintBend()
		{
		}

		// Token: 0x06006CB3 RID: 27827 RVA: 0x001C0885 File Offset: 0x001BEA85
		public IKConstraintBend(Transform bone1, Transform bone2, Transform bone3)
		{
			this.SetBones(bone1, bone2, bone3);
		}

		// Token: 0x06006CB4 RID: 27828 RVA: 0x001C08AC File Offset: 0x001BEAAC
		public void SetBones(Transform bone1, Transform bone2, Transform bone3)
		{
			this.bone1 = bone1;
			this.bone2 = bone2;
			this.bone3 = bone3;
		}

		// Token: 0x06006CB5 RID: 27829 RVA: 0x00438948 File Offset: 0x00436B48
		public void Initiate(IKSolverFullBody solver)
		{
			solver.GetChainAndNodeIndexes(this.bone1, out this.ChainIndex1, out this.NodeIndex1);
			solver.GetChainAndNodeIndexes(this.bone2, out this.ChainIndex2, out this.NodeIndex2);
			solver.GetChainAndNodeIndexes(this.bone3, out this.ChainIndex3, out this.NodeIndex3);
			this.direction = this.method_1(solver, this.method_0(solver, this.bone2.position - this.bone1.position));
			this.defaultLocalDirection = Quaternion.Inverse(this.bone1.rotation) * this.direction;
			Vector3 point = Vector3.Cross((this.bone3.position - this.bone1.position).normalized, this.direction);
			this.defaultChildDirection = Quaternion.Inverse(this.bone3.rotation) * point;
			this.initiated = true;
		}

		// Token: 0x06006CB6 RID: 27830 RVA: 0x00438A40 File Offset: 0x00436C40
		public void SetLimbOrientation(Vector3 upper, Vector3 lower, Vector3 last)
		{
			if (upper == Vector3.zero)
			{
				Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
			}
			if (lower == Vector3.zero)
			{
				Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
			}
			if (last == Vector3.zero)
			{
				Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
			}
			this.defaultLocalDirection = upper.normalized;
			this.defaultChildDirection = last.normalized;
		}

		// Token: 0x06006CB7 RID: 27831 RVA: 0x00438AAC File Offset: 0x00436CAC
		public void LimitBend(float solverWeight, float positionWeight)
		{
			if (!this.initiated)
			{
				return;
			}
			Vector3 vector = this.bone1.rotation * -this.defaultLocalDirection;
			Vector3 fromDirection = this.bone3.position - this.bone2.position;
			bool flag = false;
			Vector3 toDirection = GClass1464.ClampDirection(fromDirection, vector, this.clampF * solverWeight, 0, out flag);
			Quaternion rotation = this.bone3.rotation;
			if (flag)
			{
				Quaternion lhs = Quaternion.FromToRotation(fromDirection, toDirection);
				this.bone2.rotation = lhs * this.bone2.rotation;
			}
			if (positionWeight > 0f)
			{
				Vector3 vector2 = this.bone2.position - this.bone1.position;
				Vector3 fromDirection2 = this.bone3.position - this.bone2.position;
				Vector3.OrthoNormalize(ref vector2, ref fromDirection2);
				Quaternion lhs2 = Quaternion.FromToRotation(fromDirection2, vector);
				this.bone2.rotation = Quaternion.Lerp(this.bone2.rotation, lhs2 * this.bone2.rotation, positionWeight * solverWeight);
			}
			if (flag || positionWeight > 0f)
			{
				this.bone3.rotation = rotation;
			}
		}

		// Token: 0x06006CB8 RID: 27832 RVA: 0x00438BE4 File Offset: 0x00436DE4
		public Vector3 GetDir(IKSolverFullBody solver)
		{
			if (!this.initiated)
			{
				return Vector3.zero;
			}
			float num = this.weight * solver.IKPositionWeight;
			if (this.bendGoal != null)
			{
				Vector3 lhs = this.bendGoal.position - solver.GetNode(this.ChainIndex1, this.NodeIndex1).solverPosition;
				if (lhs != Vector3.zero)
				{
					this.direction = lhs;
				}
			}
			if (num >= 1f)
			{
				return this.direction.normalized;
			}
			Vector3 vector = solver.GetNode(this.ChainIndex3, this.NodeIndex3).solverPosition - solver.GetNode(this.ChainIndex1, this.NodeIndex1).solverPosition;
			Vector3 vector2 = Quaternion.FromToRotation(this.bone3.position - this.bone1.position, vector) * (this.bone2.position - this.bone1.position);
			if (solver.GetNode(this.ChainIndex3, this.NodeIndex3).effectorRotationWeight > 0f)
			{
				Vector3 b = -Vector3.Cross(vector, solver.GetNode(this.ChainIndex3, this.NodeIndex3).solverRotation * this.defaultChildDirection);
				vector2 = Vector3.Lerp(vector2, b, solver.GetNode(this.ChainIndex3, this.NodeIndex3).effectorRotationWeight);
			}
			if (this.rotationOffset != Quaternion.identity)
			{
				vector2 = Quaternion.FromToRotation(this.rotationOffset * vector, vector) * this.rotationOffset * vector2;
			}
			if (num <= 0f)
			{
				return vector2;
			}
			return Vector3.Lerp(vector2, this.direction.normalized, num);
		}

		// Token: 0x06006CB9 RID: 27833 RVA: 0x00438DA0 File Offset: 0x00436FA0
		public Vector3 method_0(IKSolverFullBody solver, Vector3 tangent)
		{
			Vector3 vector = solver.GetNode(this.ChainIndex3, this.NodeIndex3).solverPosition - solver.GetNode(this.ChainIndex1, this.NodeIndex1).solverPosition;
			Vector3.OrthoNormalize(ref vector, ref tangent);
			return tangent;
		}

		// Token: 0x06006CBA RID: 27834 RVA: 0x00438DEC File Offset: 0x00436FEC
		public Vector3 method_1(IKSolverFullBody solver, Vector3 tangent)
		{
			Vector3 vector = solver.GetNode(this.ChainIndex2, this.NodeIndex2).solverPosition - solver.GetNode(this.ChainIndex1, this.NodeIndex1).solverPosition;
			Vector3.OrthoNormalize(ref vector, ref tangent);
			return tangent;
		}

		// Token: 0x04005F5B RID: 24411
		public Transform bone1;

		// Token: 0x04005F5C RID: 24412
		public Transform bone2;

		// Token: 0x04005F5D RID: 24413
		public Transform bone3;

		// Token: 0x04005F5E RID: 24414
		public Transform bendGoal;

		// Token: 0x04005F5F RID: 24415
		public Vector3 direction = Vector3.right;

		// Token: 0x04005F60 RID: 24416
		public Quaternion rotationOffset;

		// Token: 0x04005F61 RID: 24417
		[Range(0f, 1f)]
		public float weight;

		// Token: 0x04005F62 RID: 24418
		public Vector3 defaultLocalDirection;

		// Token: 0x04005F63 RID: 24419
		public Vector3 defaultChildDirection;

		// Token: 0x04005F64 RID: 24420
		[NonSerialized]
		public float clampF = 0.505f;

		// Token: 0x04005F65 RID: 24421
		[NonSerialized]
		public int ChainIndex1;

		// Token: 0x04005F66 RID: 24422
		[NonSerialized]
		public int NodeIndex1;

		// Token: 0x04005F67 RID: 24423
		[NonSerialized]
		public int ChainIndex2;

		// Token: 0x04005F68 RID: 24424
		[NonSerialized]
		public int NodeIndex2;

		// Token: 0x04005F69 RID: 24425
		[NonSerialized]
		public int ChainIndex3;

		// Token: 0x04005F6A RID: 24426
		[NonSerialized]
		public int NodeIndex3;
	}
}
