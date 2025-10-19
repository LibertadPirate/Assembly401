using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DD5 RID: 3541
	[Serializable]
	public class IKSolverCCD : IKSolverHeuristic
	{
		// Token: 0x06006D12 RID: 27922 RVA: 0x0043B0A0 File Offset: 0x004392A0
		public void FadeOutBoneWeights()
		{
			if (this.bones.Length < 2)
			{
				return;
			}
			this.bones[0].weight = 1f;
			float num = 1f / (float)(this.bones.Length - 1);
			for (int i = 1; i < this.bones.Length; i++)
			{
				this.bones[i].weight = num * (float)(this.bones.Length - 1 - i);
			}
		}

		// Token: 0x06006D13 RID: 27923 RVA: 0x001C0C4D File Offset: 0x001BEE4D
		public override void OnInitiate()
		{
			if (this.FirstInitiation || !Application.isPlaying)
			{
				this.IKPosition = this.bones[this.bones.Length - 1].transform.position;
			}
			base.InitiateBones();
		}

		// Token: 0x06006D14 RID: 27924 RVA: 0x0043B10C File Offset: 0x0043930C
		public override void OnUpdate()
		{
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			if (this.target != null)
			{
				this.IKPosition = this.target.position;
			}
			if (this.XY)
			{
				this.IKPosition.z = this.bones[0].transform.position.z;
			}
			Vector3 vector = (this.maxIterations > 1) ? base.GetSingularityOffset() : Vector3.zero;
			int num = 0;
			while (num < this.maxIterations && (!(vector == Vector3.zero) || num < 1 || this.tolerance <= 0f || base.positionOffset >= this.tolerance * this.tolerance))
			{
				this.LastLocalDirection = this.localDirection;
				if (this.OnPreIteration != null)
				{
					this.OnPreIteration(num);
				}
				this.method_1(this.IKPosition + ((num == 0) ? vector : Vector3.zero));
				num++;
			}
			this.LastLocalDirection = this.localDirection;
		}

		// Token: 0x06006D15 RID: 27925 RVA: 0x0043B230 File Offset: 0x00439430
		public void method_1(Vector3 targetPosition)
		{
			if (this.XY)
			{
				for (int i = this.bones.Length - 2; i > -1; i--)
				{
					float num = this.bones[i].weight * this.IKPositionWeight;
					if (num > 0f)
					{
						Vector3 vector = this.bones[this.bones.Length - 1].transform.position - this.bones[i].transform.position;
						Vector3 vector2 = targetPosition - this.bones[i].transform.position;
						float current = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
						float target = Mathf.Atan2(vector2.x, vector2.y) * 57.29578f;
						this.bones[i].transform.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(current, target) * num, Vector3.back) * this.bones[i].transform.rotation;
					}
					if (this.useRotationLimits && this.bones[i].rotationLimit != null)
					{
						this.bones[i].rotationLimit.Apply();
					}
				}
				return;
			}
			for (int j = this.bones.Length - 2; j > -1; j--)
			{
				float num2 = this.bones[j].weight * this.IKPositionWeight;
				if (num2 > 0f)
				{
					Vector3 fromDirection = this.bones[this.bones.Length - 1].transform.position - this.bones[j].transform.position;
					Vector3 toDirection = targetPosition - this.bones[j].transform.position;
					Quaternion quaternion = Quaternion.FromToRotation(fromDirection, toDirection) * this.bones[j].transform.rotation;
					if (num2 >= 1f)
					{
						this.bones[j].transform.rotation = quaternion;
					}
					else
					{
						this.bones[j].transform.rotation = Quaternion.Lerp(this.bones[j].transform.rotation, quaternion, num2);
					}
				}
				if (this.useRotationLimits && this.bones[j].rotationLimit != null)
				{
					this.bones[j].rotationLimit.Apply();
				}
			}
		}

		// Token: 0x06006D16 RID: 27926 RVA: 0x0043B4A4 File Offset: 0x004396A4
		public static void SolveVirtual(IKSolver.Bone[] bones, Vector3 targetPosition, float weight)
		{
			for (int i = bones.Length - 2; i > -1; i--)
			{
				float num = bones[i].weight * weight;
				if (num > 0f)
				{
					Vector3 fromDirection = bones[bones.Length - 1].solverPosition - bones[i].solverPosition;
					Vector3 toDirection = targetPosition - bones[i].solverPosition;
					Quaternion quaternion = Quaternion.FromToRotation(fromDirection, toDirection);
					if (num < 1f)
					{
						quaternion = Quaternion.Lerp(Quaternion.identity, quaternion, num);
					}
					IKSolver.SolverRotateBonesAroundPoint(bones, i, bones[i].solverPosition, quaternion);
				}
			}
		}

		// Token: 0x04005FBE RID: 24510
		public IKSolver.GDelegate48 OnPreIteration;
	}
}
