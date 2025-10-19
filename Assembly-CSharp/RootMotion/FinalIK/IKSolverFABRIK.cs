using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DD6 RID: 3542
	[Serializable]
	public class IKSolverFABRIK : IKSolverHeuristic
	{
		// Token: 0x06006D18 RID: 27928 RVA: 0x001C0C8D File Offset: 0x001BEE8D
		public void SolveForward(Vector3 position)
		{
			if (!base.initiated)
			{
				if (!GClass1465.logged)
				{
					base.LogWarning("Trying to solve uninitiated FABRIK chain.");
				}
				return;
			}
			this.method_2();
			this.method_5(position);
		}

		// Token: 0x06006D19 RID: 27929 RVA: 0x001C0CB7 File Offset: 0x001BEEB7
		public void SolveBackward(Vector3 position)
		{
			if (!base.initiated)
			{
				if (!GClass1465.logged)
				{
					base.LogWarning("Trying to solve uninitiated FABRIK chain.");
				}
				return;
			}
			this.method_14(position);
			this.method_3();
		}

		// Token: 0x06006D1A RID: 27930 RVA: 0x001C0CE1 File Offset: 0x001BEEE1
		public override Vector3 GetIKPosition()
		{
			if (this.target != null)
			{
				return this.target.position;
			}
			return this.IKPosition;
		}

		// Token: 0x06006D1B RID: 27931 RVA: 0x0043B528 File Offset: 0x00439728
		public override void OnInitiate()
		{
			if (this.FirstInitiation || !Application.isPlaying)
			{
				this.IKPosition = this.bones[this.bones.Length - 1].transform.position;
			}
			for (int i = 0; i < this.bones.Length; i++)
			{
				this.bones[i].solverPosition = this.bones[i].transform.position;
				this.bones[i].solverRotation = this.bones[i].transform.rotation;
			}
			this.LimitedBones = new bool[this.bones.Length];
			this.SolverLocalPositions = new Vector3[this.bones.Length];
			base.InitiateBones();
			for (int j = 0; j < this.bones.Length; j++)
			{
				this.SolverLocalPositions[j] = Quaternion.Inverse(this.method_10(j)) * (this.bones[j].transform.position - this.method_11(j));
			}
		}

		// Token: 0x06006D1C RID: 27932 RVA: 0x0043B630 File Offset: 0x00439830
		public override void OnUpdate()
		{
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			this.method_2();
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
				this.method_4(this.IKPosition + ((num == 0) ? vector : Vector3.zero));
				num++;
			}
			this.method_3();
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06006D1D RID: 27933 RVA: 0x001C0D03 File Offset: 0x001BEF03
		public override bool boneLengthCanBeZero
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06006D1E RID: 27934 RVA: 0x0043B754 File Offset: 0x00439954
		public Vector3 method_1(Vector3 pos1, Vector3 pos2, float length)
		{
			if (this.XY)
			{
				pos1.z = pos2.z;
			}
			return pos2 + (pos1 - pos2).normalized * length;
		}

		// Token: 0x06006D1F RID: 27935 RVA: 0x0043B794 File Offset: 0x00439994
		public void method_2()
		{
			this.ChainLength = 0f;
			for (int i = 0; i < this.bones.Length; i++)
			{
				this.bones[i].solverPosition = this.bones[i].transform.position;
				this.bones[i].solverRotation = this.bones[i].transform.rotation;
				if (i < this.bones.Length - 1)
				{
					this.bones[i].length = (this.bones[i].transform.position - this.bones[i + 1].transform.position).magnitude;
					this.bones[i].axis = Quaternion.Inverse(this.bones[i].transform.rotation) * (this.bones[i + 1].transform.position - this.bones[i].transform.position);
					this.ChainLength += this.bones[i].length;
				}
				if (this.useRotationLimits)
				{
					this.SolverLocalPositions[i] = Quaternion.Inverse(this.method_10(i)) * (this.bones[i].transform.position - this.method_11(i));
				}
			}
		}

		// Token: 0x06006D20 RID: 27936 RVA: 0x001C0D06 File Offset: 0x001BEF06
		public void method_3()
		{
			if (!this.useRotationLimits)
			{
				this.method_17();
			}
			else
			{
				this.method_18();
			}
			this.LastLocalDirection = this.localDirection;
		}

		// Token: 0x06006D21 RID: 27937 RVA: 0x001C0D2A File Offset: 0x001BEF2A
		public void method_4(Vector3 targetPosition)
		{
			this.method_5(targetPosition);
			this.method_14(this.bones[0].transform.position);
		}

		// Token: 0x06006D22 RID: 27938 RVA: 0x0043B904 File Offset: 0x00439B04
		public void method_5(Vector3 position)
		{
			this.bones[this.bones.Length - 1].solverPosition = Vector3.Lerp(this.bones[this.bones.Length - 1].solverPosition, position, this.IKPositionWeight);
			for (int i = 0; i < this.LimitedBones.Length; i++)
			{
				this.LimitedBones[i] = false;
			}
			for (int j = this.bones.Length - 2; j > -1; j--)
			{
				this.bones[j].solverPosition = this.method_1(this.bones[j].solverPosition, this.bones[j + 1].solverPosition, this.bones[j].length);
				this.method_13(j, j + 1);
			}
			this.method_13(0, 0);
		}

		// Token: 0x06006D23 RID: 27939 RVA: 0x0043B9C8 File Offset: 0x00439BC8
		public void method_6(int index, Vector3 offset)
		{
			for (int i = index; i < this.bones.Length; i++)
			{
				this.bones[i].solverPosition += offset;
			}
		}

		// Token: 0x06006D24 RID: 27940 RVA: 0x0043BA04 File Offset: 0x00439C04
		public void method_7(int index, Quaternion rotation, bool recursive)
		{
			for (int i = index; i < this.bones.Length; i++)
			{
				this.bones[i].solverRotation = rotation * this.bones[i].solverRotation;
				if (!recursive)
				{
					return;
				}
			}
		}

		// Token: 0x06006D25 RID: 27941 RVA: 0x0043BA48 File Offset: 0x00439C48
		public void method_8(int index, Quaternion rotation)
		{
			for (int i = index + 1; i < this.bones.Length; i++)
			{
				this.bones[i].solverRotation = rotation * this.bones[i].solverRotation;
			}
		}

		// Token: 0x06006D26 RID: 27942 RVA: 0x0043BA8C File Offset: 0x00439C8C
		public void method_9(int index, Quaternion rotation)
		{
			for (int i = index + 1; i < this.bones.Length; i++)
			{
				Vector3 point = this.bones[i].solverPosition - this.bones[index].solverPosition;
				this.bones[i].solverPosition = this.bones[index].solverPosition + rotation * point;
			}
		}

		// Token: 0x06006D27 RID: 27943 RVA: 0x0043BAF4 File Offset: 0x00439CF4
		public Quaternion method_10(int index)
		{
			if (index > 0)
			{
				return this.bones[index - 1].solverRotation;
			}
			if (this.bones[0].transform.parent == null)
			{
				return Quaternion.identity;
			}
			return this.bones[0].transform.parent.rotation;
		}

		// Token: 0x06006D28 RID: 27944 RVA: 0x0043BB4C File Offset: 0x00439D4C
		public Vector3 method_11(int index)
		{
			if (index > 0)
			{
				return this.bones[index - 1].solverPosition;
			}
			if (this.bones[0].transform.parent == null)
			{
				return Vector3.zero;
			}
			return this.bones[0].transform.parent.position;
		}

		// Token: 0x06006D29 RID: 27945 RVA: 0x0043BBA4 File Offset: 0x00439DA4
		public Quaternion method_12(int index, Quaternion q, out bool changed)
		{
			changed = false;
			Quaternion quaternion = this.method_10(index);
			Quaternion localRotation = Quaternion.Inverse(quaternion) * q;
			Quaternion limitedLocalRotation = this.bones[index].rotationLimit.GetLimitedLocalRotation(localRotation, out changed);
			if (!changed)
			{
				return q;
			}
			return quaternion * limitedLocalRotation;
		}

		// Token: 0x06006D2A RID: 27946 RVA: 0x0043BBEC File Offset: 0x00439DEC
		public void method_13(int rotateBone, int limitBone)
		{
			if (!this.useRotationLimits)
			{
				return;
			}
			if (this.bones[limitBone].rotationLimit == null)
			{
				return;
			}
			Vector3 solverPosition = this.bones[this.bones.Length - 1].solverPosition;
			int num = rotateBone;
			while (num < this.bones.Length - 1 && !this.LimitedBones[num])
			{
				Quaternion rotation = Quaternion.FromToRotation(this.bones[num].solverRotation * this.bones[num].axis, this.bones[num + 1].solverPosition - this.bones[num].solverPosition);
				this.method_7(num, rotation, false);
				num++;
			}
			bool flag = false;
			Quaternion quaternion = this.method_12(limitBone, this.bones[limitBone].solverRotation, out flag);
			if (flag)
			{
				if (limitBone < this.bones.Length - 1)
				{
					Quaternion rotation2 = GClass1463.FromToRotation(this.bones[limitBone].solverRotation, quaternion);
					this.bones[limitBone].solverRotation = quaternion;
					this.method_8(limitBone, rotation2);
					this.method_9(limitBone, rotation2);
					Quaternion rotation3 = Quaternion.FromToRotation(this.bones[this.bones.Length - 1].solverPosition - this.bones[rotateBone].solverPosition, solverPosition - this.bones[rotateBone].solverPosition);
					this.method_7(rotateBone, rotation3, true);
					this.method_9(rotateBone, rotation3);
					this.method_6(rotateBone, solverPosition - this.bones[this.bones.Length - 1].solverPosition);
				}
				else
				{
					this.bones[limitBone].solverRotation = quaternion;
				}
			}
			this.LimitedBones[limitBone] = true;
		}

		// Token: 0x06006D2B RID: 27947 RVA: 0x001C0D4B File Offset: 0x001BEF4B
		public void method_14(Vector3 position)
		{
			if (this.useRotationLimits)
			{
				this.method_16(position);
				return;
			}
			this.method_15(position);
		}

		// Token: 0x06006D2C RID: 27948 RVA: 0x0043BD94 File Offset: 0x00439F94
		public void method_15(Vector3 position)
		{
			this.bones[0].solverPosition = position;
			for (int i = 1; i < this.bones.Length; i++)
			{
				this.bones[i].solverPosition = this.method_1(this.bones[i].solverPosition, this.bones[i - 1].solverPosition, this.bones[i - 1].length);
			}
		}

		// Token: 0x06006D2D RID: 27949 RVA: 0x0043BE00 File Offset: 0x0043A000
		public void method_16(Vector3 position)
		{
			this.bones[0].solverPosition = position;
			for (int i = 0; i < this.bones.Length - 1; i++)
			{
				Vector3 a = this.method_1(this.bones[i + 1].solverPosition, this.bones[i].solverPosition, this.bones[i].length);
				Quaternion quaternion = Quaternion.FromToRotation(this.bones[i].solverRotation * this.bones[i].axis, a - this.bones[i].solverPosition) * this.bones[i].solverRotation;
				if (this.bones[i].rotationLimit != null)
				{
					bool flag = false;
					quaternion = this.method_12(i, quaternion, out flag);
				}
				Quaternion rotation = GClass1463.FromToRotation(this.bones[i].solverRotation, quaternion);
				this.bones[i].solverRotation = quaternion;
				this.method_8(i, rotation);
				this.bones[i + 1].solverPosition = this.bones[i].solverPosition + this.bones[i].solverRotation * this.SolverLocalPositions[i + 1];
			}
			for (int j = 0; j < this.bones.Length; j++)
			{
				this.bones[j].solverRotation = Quaternion.LookRotation(this.bones[j].solverRotation * Vector3.forward, this.bones[j].solverRotation * Vector3.up);
			}
		}

		// Token: 0x06006D2E RID: 27950 RVA: 0x0043BF98 File Offset: 0x0043A198
		public void method_17()
		{
			this.bones[0].transform.position = this.bones[0].solverPosition;
			for (int i = 0; i < this.bones.Length - 1; i++)
			{
				if (this.XY)
				{
					this.bones[i].Swing2D(this.bones[i + 1].solverPosition, 1f);
				}
				else
				{
					this.bones[i].Swing(this.bones[i + 1].solverPosition, 1f);
				}
			}
		}

		// Token: 0x06006D2F RID: 27951 RVA: 0x0043C028 File Offset: 0x0043A228
		public void method_18()
		{
			for (int i = 0; i < this.bones.Length; i++)
			{
				this.bones[i].transform.position = this.bones[i].solverPosition;
				if (i < this.bones.Length - 1)
				{
					this.bones[i].transform.rotation = this.bones[i].solverRotation;
				}
			}
		}

		// Token: 0x04005FBF RID: 24511
		public IKSolver.GDelegate48 OnPreIteration;

		// Token: 0x04005FC0 RID: 24512
		[NonSerialized]
		public bool[] LimitedBones = new bool[0];

		// Token: 0x04005FC1 RID: 24513
		[NonSerialized]
		public Vector3[] SolverLocalPositions = new Vector3[0];
	}
}
