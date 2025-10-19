using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DD4 RID: 3540
	[Serializable]
	public class IKSolverAim : IKSolverHeuristic
	{
		// Token: 0x06006D07 RID: 27911 RVA: 0x001C0B98 File Offset: 0x001BED98
		public float GetAngle()
		{
			return Vector3.Angle(this.transformAxis, this.IKPosition - this.transform.position);
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06006D08 RID: 27912 RVA: 0x001C0BBB File Offset: 0x001BEDBB
		public Vector3 transformAxis
		{
			get
			{
				return this.transform.rotation * this.axis;
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06006D09 RID: 27913 RVA: 0x001C0BD3 File Offset: 0x001BEDD3
		public Vector3 transformPoleAxis
		{
			get
			{
				return this.transform.rotation * this.poleAxis;
			}
		}

		// Token: 0x06006D0A RID: 27914 RVA: 0x0043A9D0 File Offset: 0x00438BD0
		public override void OnInitiate()
		{
			if ((this.FirstInitiation || !Application.isPlaying) && this.transform != null)
			{
				this.IKPosition = this.transform.position + this.transformAxis * 3f;
				this.polePosition = this.transform.position + this.transformPoleAxis * 3f;
			}
			for (int i = 0; i < this.bones.Length; i++)
			{
				if (this.bones[i].rotationLimit != null)
				{
					this.bones[i].rotationLimit.Disable();
				}
			}
			this.Step = 1f / (float)this.bones.Length;
			if (Application.isPlaying)
			{
				this.axis = this.axis.normalized;
			}
		}

		// Token: 0x06006D0B RID: 27915 RVA: 0x0043AAB0 File Offset: 0x00438CB0
		public override void OnUpdate()
		{
			if (this.axis == Vector3.zero)
			{
				if (!GClass1465.logged)
				{
					base.LogWarning("IKSolverAim axis is Vector3.zero.");
				}
				return;
			}
			if (this.poleAxis == Vector3.zero && this.poleWeight > 0f)
			{
				if (!GClass1465.logged)
				{
					base.LogWarning("IKSolverAim poleAxis is Vector3.zero.");
				}
				return;
			}
			if (this.target != null)
			{
				this.IKPosition = this.target.position;
			}
			if (this.poleTarget != null)
			{
				this.polePosition = this.poleTarget.position;
			}
			if (this.XY)
			{
				this.IKPosition.z = this.bones[0].transform.position.z;
			}
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			if (this.transform != this.LastTransform)
			{
				this.TransformLimit = this.transform.GetComponent<RotationLimit>();
				if (this.TransformLimit != null)
				{
					this.TransformLimit.enabled = false;
				}
				this.LastTransform = this.transform;
			}
			if (this.TransformLimit != null)
			{
				this.TransformLimit.Apply();
			}
			if (this.transform == null)
			{
				if (!GClass1465.logged)
				{
					base.LogWarning("Aim Transform unassigned in Aim IK solver. Please Assign a Transform (lineal descendant to the last bone in the spine) that you want to be aimed at IKPosition");
				}
				return;
			}
			this.clampWeight = Mathf.Clamp(this.clampWeight, 0f, 1f);
			this.ClampedIKPosition = this.method_2();
			Vector3 b = this.ClampedIKPosition - this.transform.position;
			b = Vector3.Slerp(this.transformAxis * b.magnitude, b, this.IKPositionWeight);
			this.ClampedIKPosition = this.transform.position + b;
			int num = 0;
			while (num < this.maxIterations && (num < 1 || this.tolerance <= 0f || this.GetAngle() >= this.tolerance))
			{
				this.LastLocalDirection = this.localDirection;
				if (this.OnPreIteration != null)
				{
					this.OnPreIteration(num);
				}
				this.method_1();
				num++;
			}
			this.LastLocalDirection = this.localDirection;
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06006D0C RID: 27916 RVA: 0x001C0BEB File Offset: 0x001BEDEB
		public override int minBones
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06006D0D RID: 27917 RVA: 0x0043AD00 File Offset: 0x00438F00
		public void method_1()
		{
			for (int i = 0; i < this.bones.Length - 1; i++)
			{
				this.method_3(this.ClampedIKPosition, this.bones[i], this.Step * (float)(i + 1) * this.IKPositionWeight * this.bones[i].weight);
			}
			this.method_3(this.ClampedIKPosition, this.bones[this.bones.Length - 1], this.IKPositionWeight * this.bones[this.bones.Length - 1].weight);
		}

		// Token: 0x06006D0E RID: 27918 RVA: 0x0043AD90 File Offset: 0x00438F90
		public Vector3 method_2()
		{
			if (this.clampWeight <= 0f)
			{
				return this.IKPosition;
			}
			if (this.clampWeight >= 1f)
			{
				return this.transform.position + this.transformAxis * (this.IKPosition - this.transform.position).magnitude;
			}
			float num = Vector3.Angle(this.transformAxis, this.IKPosition - this.transform.position);
			float num2 = 1f - num / 180f;
			float num3 = (this.clampWeight > 0f) ? Mathf.Clamp(1f - (this.clampWeight - num2) / (1f - num2), 0f, 1f) : 1f;
			float num4 = (this.clampWeight > 0f) ? Mathf.Clamp(num2 / this.clampWeight, 0f, 1f) : 1f;
			for (int i = 0; i < this.clampSmoothing; i++)
			{
				num4 = Mathf.Sin(num4 * 3.1415927f * 0.5f);
			}
			return this.transform.position + Vector3.Slerp(this.transformAxis * 10f, this.IKPosition - this.transform.position, num4 * num3);
		}

		// Token: 0x06006D0F RID: 27919 RVA: 0x0043AEF8 File Offset: 0x004390F8
		public void method_3(Vector3 targetPosition, IKSolver.Bone bone, float weight)
		{
			if (this.XY)
			{
				if (weight >= 0f)
				{
					Vector3 transformAxis = this.transformAxis;
					Vector3 vector = targetPosition - this.transform.position;
					float current = Mathf.Atan2(transformAxis.x, transformAxis.y) * 57.29578f;
					float target = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
					bone.transform.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(current, target), Vector3.back) * bone.transform.rotation;
				}
			}
			else
			{
				if (weight >= 0f)
				{
					Quaternion quaternion = Quaternion.FromToRotation(this.transformAxis, targetPosition - this.transform.position);
					if (weight >= 1f)
					{
						bone.transform.rotation = quaternion * bone.transform.rotation;
					}
					else
					{
						bone.transform.rotation = Quaternion.Lerp(Quaternion.identity, quaternion, weight) * bone.transform.rotation;
					}
				}
				if (this.poleWeight > 0f)
				{
					Vector3 toDirection = this.polePosition - this.transform.position;
					Vector3 transformAxis2 = this.transformAxis;
					Vector3.OrthoNormalize(ref transformAxis2, ref toDirection);
					Quaternion b = Quaternion.FromToRotation(this.transformPoleAxis, toDirection);
					bone.transform.rotation = Quaternion.Lerp(Quaternion.identity, b, weight * this.poleWeight) * bone.transform.rotation;
				}
			}
			if (this.useRotationLimits && bone.rotationLimit != null)
			{
				bone.rotationLimit.Apply();
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06006D10 RID: 27920 RVA: 0x001C0BEE File Offset: 0x001BEDEE
		public override Vector3 localDirection
		{
			get
			{
				return this.bones[0].transform.InverseTransformDirection(this.bones[this.bones.Length - 1].transform.forward);
			}
		}

		// Token: 0x04005FB1 RID: 24497
		public Transform transform;

		// Token: 0x04005FB2 RID: 24498
		public Vector3 axis = Vector3.forward;

		// Token: 0x04005FB3 RID: 24499
		public Vector3 poleAxis = Vector3.up;

		// Token: 0x04005FB4 RID: 24500
		public Vector3 polePosition;

		// Token: 0x04005FB5 RID: 24501
		[Range(0f, 1f)]
		public float poleWeight;

		// Token: 0x04005FB6 RID: 24502
		public Transform poleTarget;

		// Token: 0x04005FB7 RID: 24503
		[Range(0f, 1f)]
		public float clampWeight = 0.1f;

		// Token: 0x04005FB8 RID: 24504
		[Range(0f, 2f)]
		public int clampSmoothing = 2;

		// Token: 0x04005FB9 RID: 24505
		public IKSolver.GDelegate48 OnPreIteration;

		// Token: 0x04005FBA RID: 24506
		[NonSerialized]
		public float Step;

		// Token: 0x04005FBB RID: 24507
		[NonSerialized]
		public Vector3 ClampedIKPosition;

		// Token: 0x04005FBC RID: 24508
		[NonSerialized]
		public RotationLimit TransformLimit;

		// Token: 0x04005FBD RID: 24509
		[NonSerialized]
		public Transform LastTransform;
	}
}
