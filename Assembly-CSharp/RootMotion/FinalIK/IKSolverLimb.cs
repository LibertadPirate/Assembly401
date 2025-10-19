using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DDD RID: 3549
	[Serializable]
	public class IKSolverLimb : IKSolverTrigonometric
	{
		// Token: 0x06006D8D RID: 28045 RVA: 0x001C10FD File Offset: 0x001BF2FD
		public void MaintainRotation()
		{
			if (!base.initiated)
			{
				return;
			}
			this.MaintainRotation = this.bone3.transform.rotation;
			this.MaintainRotationFor1Frame = true;
		}

		// Token: 0x06006D8E RID: 28046 RVA: 0x001C1125 File Offset: 0x001BF325
		public void MaintainBend()
		{
			if (!base.initiated)
			{
				return;
			}
			this.AnimationNormal = this.bone1.GetBendNormalFromCurrentRotation();
			this.MaintainBendFor1Frame = true;
		}

		// Token: 0x06006D8F RID: 28047 RVA: 0x0043E480 File Offset: 0x0043C680
		public override void OnInitiateVirtual()
		{
			this.DefaultRootRotation = this.root.rotation;
			if (this.bone1.transform.parent != null)
			{
				this.ParentDefaultRotation = Quaternion.Inverse(this.DefaultRootRotation) * this.bone1.transform.parent.rotation;
			}
			if (this.bone3.rotationLimit != null)
			{
				this.bone3.rotationLimit.Disable();
			}
			this.Bone3DefaultRotation = this.bone3.transform.rotation;
			Vector3 vector = Vector3.Cross(this.bone2.transform.position - this.bone1.transform.position, this.bone3.transform.position - this.bone2.transform.position);
			if (vector != Vector3.zero)
			{
				this.bendNormal = vector;
			}
			this.AnimationNormal = this.bendNormal;
			this.method_2(ref this.AxisDirectionsLeft);
			this.method_2(ref this.AxisDirectionsRight);
		}

		// Token: 0x06006D90 RID: 28048 RVA: 0x0043E5A4 File Offset: 0x0043C7A4
		public override void OnUpdateVirtual()
		{
			if (this.IKPositionWeight > 0f)
			{
				this.bendModifierWeight = Mathf.Clamp(this.bendModifierWeight, 0f, 1f);
				this.maintainRotationWeight = Mathf.Clamp(this.maintainRotationWeight, 0f, 1f);
				this.BendNormal = this.bendNormal;
				this.bendNormal = this.method_3();
			}
			if (this.maintainRotationWeight * this.IKPositionWeight > 0f)
			{
				this.Bone3RotationBeforeSolve = (this.MaintainRotationFor1Frame ? this.MaintainRotation : this.bone3.transform.rotation);
				this.MaintainRotationFor1Frame = false;
			}
		}

		// Token: 0x06006D91 RID: 28049 RVA: 0x0043E650 File Offset: 0x0043C850
		public override void OnPostSolveVirtual()
		{
			if (this.IKPositionWeight > 0f)
			{
				this.bendNormal = this.BendNormal;
			}
			if (this.maintainRotationWeight * this.IKPositionWeight > 0f)
			{
				this.bone3.transform.rotation = Quaternion.Slerp(this.bone3.transform.rotation, this.Bone3RotationBeforeSolve, this.maintainRotationWeight * this.IKPositionWeight);
			}
		}

		// Token: 0x06006D92 RID: 28050 RVA: 0x001C1148 File Offset: 0x001BF348
		public IKSolverLimb()
		{
		}

		// Token: 0x06006D93 RID: 28051 RVA: 0x001C1173 File Offset: 0x001BF373
		public IKSolverLimb(AvatarIKGoal goal)
		{
			this.goal = goal;
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06006D94 RID: 28052 RVA: 0x001C11A5 File Offset: 0x001BF3A5
		public IKSolverLimb.AxisDirection[] AxisDirection_0
		{
			get
			{
				if (this.goal == AvatarIKGoal.LeftHand)
				{
					return this.AxisDirectionsLeft;
				}
				return this.AxisDirectionsRight;
			}
		}

		// Token: 0x06006D95 RID: 28053 RVA: 0x0043E6C4 File Offset: 0x0043C8C4
		public void method_2(ref IKSolverLimb.AxisDirection[] axisDirections)
		{
			axisDirections[0] = new IKSolverLimb.AxisDirection(Vector3.zero, new Vector3(-1f, 0f, 0f));
			axisDirections[1] = new IKSolverLimb.AxisDirection(new Vector3(0.5f, 0f, -0.2f), new Vector3(-0.5f, -1f, 1f));
			axisDirections[2] = new IKSolverLimb.AxisDirection(new Vector3(-0.5f, -1f, -0.2f), new Vector3(0f, 0.5f, -1f));
			axisDirections[3] = new IKSolverLimb.AxisDirection(new Vector3(-0.5f, -0.5f, 1f), new Vector3(-1f, -1f, -1f));
		}

		// Token: 0x06006D96 RID: 28054 RVA: 0x0043E798 File Offset: 0x0043C998
		public Vector3 method_3()
		{
			float num = this.bendModifierWeight;
			if (num <= 0f)
			{
				return this.bendNormal;
			}
			switch (this.bendModifier)
			{
			case IKSolverLimb.BendModifier.Animation:
				if (!this.MaintainBendFor1Frame)
				{
					this.MaintainBend();
				}
				this.MaintainBendFor1Frame = false;
				return Vector3.Lerp(this.bendNormal, this.AnimationNormal, num);
			case IKSolverLimb.BendModifier.Target:
			{
				Quaternion b = this.IKRotation * Quaternion.Inverse(this.Bone3DefaultRotation);
				return Quaternion.Slerp(Quaternion.identity, b, num) * this.bendNormal;
			}
			case IKSolverLimb.BendModifier.Parent:
			{
				if (this.bone1.transform.parent == null)
				{
					return this.bendNormal;
				}
				Quaternion lhs = this.bone1.transform.parent.rotation * Quaternion.Inverse(this.ParentDefaultRotation);
				return Quaternion.Slerp(Quaternion.identity, lhs * Quaternion.Inverse(this.DefaultRootRotation), num) * this.bendNormal;
			}
			case IKSolverLimb.BendModifier.Arm:
				if (this.bone1.transform.parent == null)
				{
					return this.bendNormal;
				}
				if (this.goal != AvatarIKGoal.LeftFoot)
				{
					if (this.goal != AvatarIKGoal.RightFoot)
					{
						Vector3 vector = (this.IKPosition - this.bone1.transform.position).normalized;
						vector = Quaternion.Inverse(this.bone1.transform.parent.rotation * Quaternion.Inverse(this.ParentDefaultRotation)) * vector;
						if (this.goal == AvatarIKGoal.LeftHand)
						{
							vector.x = -vector.x;
						}
						for (int i = 1; i < this.AxisDirection_0.Length; i++)
						{
							this.AxisDirection_0[i].dot = Mathf.Clamp(Vector3.Dot(this.AxisDirection_0[i].direction, vector), 0f, 1f);
							this.AxisDirection_0[i].dot = GClass1462.Float(this.AxisDirection_0[i].dot, InterpolationMode.InOutQuintic);
						}
						Vector3 vector2 = this.AxisDirection_0[0].axis;
						for (int j = 1; j < this.AxisDirection_0.Length; j++)
						{
							vector2 = Vector3.Slerp(vector2, this.AxisDirection_0[j].axis, this.AxisDirection_0[j].dot);
						}
						if (this.goal == AvatarIKGoal.LeftHand)
						{
							vector2.x = -vector2.x;
							vector2 = -vector2;
						}
						Vector3 vector3 = this.bone1.transform.parent.rotation * Quaternion.Inverse(this.ParentDefaultRotation) * vector2;
						if (num >= 1f)
						{
							return vector3;
						}
						return Vector3.Lerp(this.bendNormal, vector3, num);
					}
				}
				if (!GClass1465.logged)
				{
					base.LogWarning("Trying to use the 'Arm' bend modifier on a leg.");
				}
				return this.bendNormal;
			case IKSolverLimb.BendModifier.Goal:
			{
				if (this.bendGoal == null)
				{
					if (!GClass1465.logged)
					{
						base.LogWarning("Trying to use the 'Goal' Bend Modifier, but the Bend Goal is unassigned.");
					}
					return this.bendNormal;
				}
				Vector3 vector4 = Vector3.Cross(this.bendGoal.position - this.bone1.transform.position, this.IKPosition - this.bone1.transform.position);
				if (vector4 == Vector3.zero)
				{
					return this.bendNormal;
				}
				if (num >= 1f)
				{
					return vector4;
				}
				return Vector3.Lerp(this.bendNormal, vector4, num);
			}
			case IKSolverLimb.BendModifier.Custom:
				return this.bendNormal;
			default:
				return this.bendNormal;
			}
		}

		// Token: 0x06006D97 RID: 28055 RVA: 0x001C11BD File Offset: 0x001BF3BD
		public override void SetBendGoalPosition(Vector3 goalPosition, float weight)
		{
		}

		// Token: 0x04005FF3 RID: 24563
		public AvatarIKGoal goal;

		// Token: 0x04005FF4 RID: 24564
		public IKSolverLimb.BendModifier bendModifier;

		// Token: 0x04005FF5 RID: 24565
		[Range(0f, 1f)]
		public float maintainRotationWeight;

		// Token: 0x04005FF6 RID: 24566
		[Range(0f, 1f)]
		public float bendModifierWeight = 1f;

		// Token: 0x04005FF7 RID: 24567
		public Transform bendGoal;

		// Token: 0x04005FF8 RID: 24568
		[NonSerialized]
		public bool MaintainBendFor1Frame;

		// Token: 0x04005FF9 RID: 24569
		[NonSerialized]
		public bool MaintainRotationFor1Frame;

		// Token: 0x04005FFA RID: 24570
		[NonSerialized]
		public Quaternion DefaultRootRotation;

		// Token: 0x04005FFB RID: 24571
		[NonSerialized]
		public Quaternion ParentDefaultRotation;

		// Token: 0x04005FFC RID: 24572
		[NonSerialized]
		public Quaternion Bone3RotationBeforeSolve;

		// Token: 0x04005FFD RID: 24573
		[NonSerialized]
		public Quaternion MaintainRotation;

		// Token: 0x04005FFE RID: 24574
		[NonSerialized]
		public Quaternion Bone3DefaultRotation;

		// Token: 0x04005FFF RID: 24575
		[NonSerialized]
		public Vector3 BendNormal;

		// Token: 0x04006000 RID: 24576
		[NonSerialized]
		public Vector3 AnimationNormal;

		// Token: 0x04006001 RID: 24577
		[NonSerialized]
		public IKSolverLimb.AxisDirection[] AxisDirectionsLeft = new IKSolverLimb.AxisDirection[4];

		// Token: 0x04006002 RID: 24578
		[NonSerialized]
		public IKSolverLimb.AxisDirection[] AxisDirectionsRight = new IKSolverLimb.AxisDirection[4];

		// Token: 0x020027B1 RID: 10161
		[Serializable]
		public enum BendModifier
		{
			// Token: 0x0400E640 RID: 58944
			Animation,
			// Token: 0x0400E641 RID: 58945
			Target,
			// Token: 0x0400E642 RID: 58946
			Parent,
			// Token: 0x0400E643 RID: 58947
			Arm,
			// Token: 0x0400E644 RID: 58948
			Goal,
			// Token: 0x0400E645 RID: 58949
			Custom
		}

		// Token: 0x020027B2 RID: 10162
		[Serializable]
		public struct AxisDirection
		{
			// Token: 0x06011D70 RID: 73072 RVA: 0x00239E3D File Offset: 0x0023803D
			public AxisDirection(Vector3 direction, Vector3 axis)
			{
				this.direction = direction.normalized;
				this.axis = axis.normalized;
				this.dot = 0f;
			}

			// Token: 0x0400E646 RID: 58950
			public Vector3 direction;

			// Token: 0x0400E647 RID: 58951
			public Vector3 axis;

			// Token: 0x0400E648 RID: 58952
			public float dot;
		}
	}
}
