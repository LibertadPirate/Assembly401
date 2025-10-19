using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DDF RID: 3551
	[Serializable]
	public class IKSolverTrigonometric : IKSolver
	{
		// Token: 0x06006DB2 RID: 28082 RVA: 0x0043F7B8 File Offset: 0x0043D9B8
		public virtual void SetBendGoalPosition(Vector3 goalPosition, float weight)
		{
			if (!base.initiated)
			{
				return;
			}
			if (weight <= 0f)
			{
				return;
			}
			Vector3 vector = Vector3.Cross(goalPosition - this.bone1.transform.position, this.IKPosition - this.bone1.transform.position);
			if (vector != Vector3.zero)
			{
				if (weight >= 1f)
				{
					this.bendNormal = vector;
					return;
				}
				this.bendNormal = Vector3.Lerp(this.bendNormal, vector, weight);
			}
		}

		// Token: 0x06006DB3 RID: 28083 RVA: 0x0043F840 File Offset: 0x0043DA40
		public void SetBendGoalPosition(Vector3 goalPosition, Vector3 ikPos)
		{
			if (!base.initiated)
			{
				return;
			}
			Vector3 lhs = Vector3.Cross(goalPosition - this.bone1.transform.position, ikPos - this.bone1.transform.position);
			if (lhs != Vector3.zero)
			{
				this.bendNormal = lhs;
			}
		}

		// Token: 0x06006DB4 RID: 28084 RVA: 0x0043F89C File Offset: 0x0043DA9C
		public void SetBendPlaneToCurrent()
		{
			if (!base.initiated)
			{
				return;
			}
			Vector3 lhs = Vector3.Cross(this.bone2.transform.position - this.bone1.transform.position, this.bone3.transform.position - this.bone2.transform.position);
			if (lhs != Vector3.zero)
			{
				this.bendNormal = lhs;
			}
		}

		// Token: 0x06006DB5 RID: 28085 RVA: 0x001C1273 File Offset: 0x001BF473
		public void SetIKRotation(Quaternion rotation)
		{
			this.IKRotation = rotation;
		}

		// Token: 0x06006DB6 RID: 28086 RVA: 0x001C127C File Offset: 0x001BF47C
		public void SetIKRotationWeight(float weight)
		{
			this.IKRotationWeight = Mathf.Clamp(weight, 0f, 1f);
		}

		// Token: 0x06006DB7 RID: 28087 RVA: 0x001C1294 File Offset: 0x001BF494
		public Quaternion GetIKRotation()
		{
			return this.IKRotation;
		}

		// Token: 0x06006DB8 RID: 28088 RVA: 0x001C129C File Offset: 0x001BF49C
		public float GetIKRotationWeight()
		{
			return this.IKRotationWeight;
		}

		// Token: 0x06006DB9 RID: 28089 RVA: 0x001C12A4 File Offset: 0x001BF4A4
		public override IKSolver.Point[] GetPoints()
		{
			return new IKSolver.Point[]
			{
				this.bone1,
				this.bone2,
				this.bone3
			};
		}

		// Token: 0x06006DBA RID: 28090 RVA: 0x0043F918 File Offset: 0x0043DB18
		public override IKSolver.Point GetPoint(Transform transform)
		{
			if (this.bone1.transform == transform)
			{
				return this.bone1;
			}
			if (this.bone2.transform == transform)
			{
				return this.bone2;
			}
			if (this.bone3.transform == transform)
			{
				return this.bone3;
			}
			return null;
		}

		// Token: 0x06006DBB RID: 28091 RVA: 0x001C12C7 File Offset: 0x001BF4C7
		public override void StoreDefaultLocalState()
		{
			this.bone1.StoreDefaultLocalState();
			this.bone2.StoreDefaultLocalState();
			this.bone3.StoreDefaultLocalState();
		}

		// Token: 0x06006DBC RID: 28092 RVA: 0x001C12EA File Offset: 0x001BF4EA
		public override void FixTransforms()
		{
			this.bone1.FixTransform();
			this.bone2.FixTransform();
			this.bone3.FixTransform();
		}

		// Token: 0x06006DBD RID: 28093 RVA: 0x0043F974 File Offset: 0x0043DB74
		public override bool IsValid(ref string message)
		{
			if (this.bone1.transform == null || this.bone2.transform == null || this.bone3.transform == null)
			{
				message = "Please assign all Bones to the IK solver.";
				return false;
			}
			UnityEngine.Object[] objects = new Transform[]
			{
				this.bone1.transform,
				this.bone2.transform,
				this.bone3.transform
			};
			Transform transform = (Transform)GClass1461.ContainsDuplicate(objects);
			if (transform != null)
			{
				message = transform.name + " is represented multiple times in the Bones.";
				return false;
			}
			if (this.bone1.transform.position == this.bone2.transform.position)
			{
				message = "first bone position is the same as second bone position.";
				return false;
			}
			if (this.bone2.transform.position == this.bone3.transform.position)
			{
				message = "second bone position is the same as third bone position.";
				return false;
			}
			return true;
		}

		// Token: 0x06006DBE RID: 28094 RVA: 0x001C130D File Offset: 0x001BF50D
		public bool SetChain(Transform bone1, Transform bone2, Transform bone3, Transform root)
		{
			this.bone1.transform = bone1;
			this.bone2.transform = bone2;
			this.bone3.transform = bone3;
			base.Initiate(root);
			return base.initiated;
		}

		// Token: 0x06006DBF RID: 28095 RVA: 0x0043FA88 File Offset: 0x0043DC88
		public static void Solve(Transform bone1, Transform bone2, Transform bone3, Vector3 targetPosition, Vector3 bendNormal, float weight)
		{
			targetPosition = Vector3.Lerp(bone3.position, targetPosition, weight);
			Vector3 vector = targetPosition - bone1.position;
			float magnitude = vector.magnitude;
			if (magnitude == 0f)
			{
				return;
			}
			float sqrMagnitude = (bone2.position - bone1.position).sqrMagnitude;
			float sqrMagnitude2 = (bone3.position - bone2.position).sqrMagnitude;
			Vector3 bendDirection = Vector3.Cross(vector, bendNormal);
			Vector3 toDirection = IKSolverTrigonometric.smethod_0(vector, magnitude, bendDirection, sqrMagnitude, sqrMagnitude2);
			bone1.rotation = Quaternion.FromToRotation(bone2.position - bone1.position, toDirection) * bone1.rotation;
			bone2.rotation = Quaternion.FromToRotation(bone3.position - bone2.position, targetPosition - bone2.position) * bone2.rotation;
		}

		// Token: 0x06006DC0 RID: 28096 RVA: 0x0043FB70 File Offset: 0x0043DD70
		public static void SolveVirtual(IKSolver.Bone[] bones, int first, int second, int third, Vector3 targetPosition, Vector3 bendNormal, float weight)
		{
			targetPosition = Vector3.Lerp(bones[third].solverPosition, targetPosition, weight);
			Vector3 vector = targetPosition - bones[first].solverPosition;
			float sqrMagnitude = vector.sqrMagnitude;
			if (sqrMagnitude == 0f)
			{
				return;
			}
			float directionMag = Mathf.Sqrt(sqrMagnitude);
			float sqrMagnitude2 = (bones[second].solverPosition - bones[first].solverPosition).sqrMagnitude;
			float sqrMagnitude3 = (bones[third].solverPosition - bones[second].solverPosition).sqrMagnitude;
			Vector3 bendDirection = Vector3.Cross(vector, bendNormal);
			Vector3 toDirection = IKSolverTrigonometric.smethod_0(vector, directionMag, bendDirection, sqrMagnitude2, sqrMagnitude3);
			Quaternion rotation = Quaternion.FromToRotation(bones[second].solverPosition - bones[first].solverPosition, toDirection);
			IKSolver.SolverRotateBonesAroundPoint(bones, first, bones[first].solverPosition, rotation);
			Quaternion rotation2 = Quaternion.FromToRotation(bones[third].solverPosition - bones[second].solverPosition, targetPosition - bones[second].solverPosition);
			IKSolver.SolverRotateBonesAroundPoint(bones, second, bones[second].solverPosition, rotation2);
		}

		// Token: 0x06006DC1 RID: 28097 RVA: 0x0043FC7C File Offset: 0x0043DE7C
		public static void SolveVirtualPositions(IKSolver.Bone bone1, IKSolver.Bone bone2, IKSolver.Bone bone3, Vector3 targetPosition, Vector3 bendNormal, float weight)
		{
			targetPosition = Vector3.Lerp(bone3.solverPosition, targetPosition, weight);
			Vector3 vector = targetPosition - bone1.solverPosition;
			float sqrMagnitude = vector.sqrMagnitude;
			if (sqrMagnitude == 0f)
			{
				return;
			}
			float directionMag = Mathf.Sqrt(sqrMagnitude);
			float sqrMagnitude2 = (bone2.solverPosition - bone1.solverPosition).sqrMagnitude;
			float sqrMagnitude3 = (bone3.solverPosition - bone2.solverPosition).sqrMagnitude;
			Vector3 bendDirection = Vector3.Cross(vector, bendNormal);
			Vector3 vector2 = IKSolverTrigonometric.smethod_0(vector, directionMag, bendDirection, sqrMagnitude2, sqrMagnitude3);
			bone2.solverPosition = bone1.solverPosition + vector2.normalized * Mathf.Sqrt(sqrMagnitude2);
			bone3.solverPosition = ((sqrMagnitude < sqrMagnitude2 + sqrMagnitude3) ? targetPosition : (bone2.solverPosition + (targetPosition - bone2.solverPosition).normalized * Mathf.Sqrt(sqrMagnitude3)));
		}

		// Token: 0x06006DC2 RID: 28098 RVA: 0x0043FD70 File Offset: 0x0043DF70
		public static Vector3 smethod_0(Vector3 direction, float directionMag, Vector3 bendDirection, float sqrMag1, float sqrMag2)
		{
			float num = (directionMag * directionMag + (sqrMag1 - sqrMag2)) / 2f / directionMag;
			float y = (float)Math.Sqrt((double)Mathf.Clamp(sqrMag1 - num * num, 0f, float.PositiveInfinity));
			if (direction == Vector3.zero)
			{
				return Vector3.zero;
			}
			return Quaternion.LookRotation(direction, bendDirection) * new Vector3(0f, y, num);
		}

		// Token: 0x06006DC3 RID: 28099 RVA: 0x0043FDD8 File Offset: 0x0043DFD8
		public override void OnInitiate()
		{
			if (this.bendNormal == Vector3.zero)
			{
				this.bendNormal = Vector3.right;
			}
			this.OnInitiateVirtual();
			this.IKPosition = this.bone3.transform.position;
			this.IKRotation = this.bone3.transform.rotation;
			this.method_1();
			this.DirectHierarchy = this.method_0();
		}

		// Token: 0x06006DC4 RID: 28100 RVA: 0x0043FE48 File Offset: 0x0043E048
		public bool method_0()
		{
			return !(this.bone3.transform.parent != this.bone2.transform) && !(this.bone2.transform.parent != this.bone1.transform);
		}

		// Token: 0x06006DC5 RID: 28101 RVA: 0x0043FEA0 File Offset: 0x0043E0A0
		public void method_1()
		{
			this.bone1.Initiate(this.bone2.transform.position, this.bendNormal);
			this.bone2.Initiate(this.bone3.transform.position, this.bendNormal);
			this.SetBendPlaneToCurrent();
		}

		// Token: 0x06006DC6 RID: 28102 RVA: 0x0043FEF8 File Offset: 0x0043E0F8
		public override void OnUpdate()
		{
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			this.IKRotationWeight = Mathf.Clamp(this.IKRotationWeight, 0f, 1f);
			if (this.target != null)
			{
				this.IKPosition = this.target.position;
				this.IKRotation = this.target.rotation;
			}
			this.OnUpdateVirtual();
			if (this.IKPositionWeight > 0f)
			{
				if (!this.DirectHierarchy)
				{
					this.bone1.Initiate(this.bone2.transform.position, this.bendNormal);
					this.bone2.Initiate(this.bone3.transform.position, this.bendNormal);
				}
				this.bone1.sqrMag = (this.bone2.transform.position - this.bone1.transform.position).sqrMagnitude;
				this.bone2.sqrMag = (this.bone3.transform.position - this.bone2.transform.position).sqrMagnitude;
				if (this.bendNormal == Vector3.zero && !GClass1465.logged)
				{
					base.LogWarning("IKSolverTrigonometric Bend Normal is Vector3.zero.");
				}
				this.WeightIKPosition = Vector3.Lerp(this.bone3.transform.position, this.IKPosition, this.IKPositionWeight);
				Vector3 vector = Vector3.Lerp(this.bone1.GetBendNormalFromCurrentRotation(), this.bendNormal, this.IKPositionWeight);
				Vector3 vector2 = Vector3.Lerp(this.bone2.transform.position - this.bone1.transform.position, this.GetBendDirection(this.WeightIKPosition, vector), this.IKPositionWeight);
				if (vector2 == Vector3.zero)
				{
					vector2 = this.bone2.transform.position - this.bone1.transform.position;
				}
				this.bone1.transform.rotation = this.bone1.GetRotation(vector2, vector);
				this.bone2.transform.rotation = this.bone2.GetRotation(this.WeightIKPosition - this.bone2.transform.position, this.bone2.GetBendNormalFromCurrentRotation());
			}
			if (this.IKRotationWeight > 0f)
			{
				this.bone3.transform.rotation = Quaternion.Slerp(this.bone3.transform.rotation, this.IKRotation, this.IKRotationWeight);
			}
			this.OnPostSolveVirtual();
		}

		// Token: 0x06006DC7 RID: 28103 RVA: 0x001C1341 File Offset: 0x001BF541
		public virtual void OnInitiateVirtual()
		{
		}

		// Token: 0x06006DC8 RID: 28104 RVA: 0x001C1343 File Offset: 0x001BF543
		public virtual void OnUpdateVirtual()
		{
		}

		// Token: 0x06006DC9 RID: 28105 RVA: 0x001C1345 File Offset: 0x001BF545
		public virtual void OnPostSolveVirtual()
		{
		}

		// Token: 0x06006DCA RID: 28106 RVA: 0x004401B8 File Offset: 0x0043E3B8
		public Vector3 GetBendDirection(Vector3 IKPosition, Vector3 bendNormal)
		{
			Vector3 vector = IKPosition - this.bone1.transform.position;
			if (vector == Vector3.zero)
			{
				return Vector3.zero;
			}
			float sqrMagnitude = vector.sqrMagnitude;
			float num = (float)Math.Sqrt((double)sqrMagnitude);
			float num2 = (sqrMagnitude + this.bone1.sqrMag - this.bone2.sqrMag) / 2f / num;
			float y = (float)Math.Sqrt((double)Mathf.Clamp(this.bone1.sqrMag - num2 * num2, 0f, float.PositiveInfinity));
			Vector3 upwards = Vector3.Cross(vector, bendNormal);
			return Quaternion.LookRotation(vector, upwards) * new Vector3(0f, y, num2);
		}

		// Token: 0x04006012 RID: 24594
		public Transform target;

		// Token: 0x04006013 RID: 24595
		[Range(0f, 1f)]
		public float IKRotationWeight = 1f;

		// Token: 0x04006014 RID: 24596
		public Quaternion IKRotation;

		// Token: 0x04006015 RID: 24597
		public Vector3 bendNormal = Vector3.right;

		// Token: 0x04006016 RID: 24598
		public IKSolverTrigonometric.TrigonometricBone bone1 = new IKSolverTrigonometric.TrigonometricBone();

		// Token: 0x04006017 RID: 24599
		public IKSolverTrigonometric.TrigonometricBone bone2 = new IKSolverTrigonometric.TrigonometricBone();

		// Token: 0x04006018 RID: 24600
		public IKSolverTrigonometric.TrigonometricBone bone3 = new IKSolverTrigonometric.TrigonometricBone();

		// Token: 0x04006019 RID: 24601
		[NonSerialized]
		public Vector3 WeightIKPosition;

		// Token: 0x0400601A RID: 24602
		[NonSerialized]
		public bool DirectHierarchy = true;

		// Token: 0x020027B4 RID: 10164
		[Serializable]
		public class TrigonometricBone : IKSolver.Bone
		{
			// Token: 0x06011D76 RID: 73078 RVA: 0x00675068 File Offset: 0x00673268
			public void Initiate(Vector3 childPosition, Vector3 bendNormal)
			{
				Quaternion rotation = Quaternion.LookRotation(childPosition - this.transform.position, bendNormal);
				this.TargetToLocalSpace = GClass1463.RotationToLocalSpace(this.transform.rotation, rotation);
				this.DefaultLocalBendNormal = Quaternion.Inverse(this.transform.rotation) * bendNormal;
			}

			// Token: 0x06011D77 RID: 73079 RVA: 0x00239EC5 File Offset: 0x002380C5
			public Quaternion GetRotation(Vector3 direction, Vector3 bendNormal)
			{
				return Quaternion.LookRotation(direction, bendNormal) * this.TargetToLocalSpace;
			}

			// Token: 0x06011D78 RID: 73080 RVA: 0x00239ED9 File Offset: 0x002380D9
			public Vector3 GetBendNormalFromCurrentRotation()
			{
				return this.transform.rotation * this.DefaultLocalBendNormal;
			}

			// Token: 0x0400E649 RID: 58953
			[NonSerialized]
			public Quaternion TargetToLocalSpace;

			// Token: 0x0400E64A RID: 58954
			[NonSerialized]
			public Vector3 DefaultLocalBendNormal;
		}
	}
}
