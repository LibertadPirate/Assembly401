using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DDC RID: 3548
	[Serializable]
	public class IKSolverHeuristic : IKSolver
	{
		// Token: 0x06006D7B RID: 28027 RVA: 0x0043DDC8 File Offset: 0x0043BFC8
		public bool SetChain(Transform[] hierarchy, Transform root)
		{
			if (this.bones == null || this.bones.Length != hierarchy.Length)
			{
				this.bones = new IKSolver.Bone[hierarchy.Length];
			}
			for (int i = 0; i < hierarchy.Length; i++)
			{
				if (this.bones[i] == null)
				{
					this.bones[i] = new IKSolver.Bone();
				}
				this.bones[i].transform = hierarchy[i];
			}
			base.Initiate(root);
			return base.initiated;
		}

		// Token: 0x06006D7C RID: 28028 RVA: 0x0043DE3C File Offset: 0x0043C03C
		public void AddBone(Transform bone)
		{
			Transform[] array = new Transform[this.bones.Length + 1];
			for (int i = 0; i < this.bones.Length; i++)
			{
				array[i] = this.bones[i].transform;
			}
			array[array.Length - 1] = bone;
			this.SetChain(array, this.root);
		}

		// Token: 0x06006D7D RID: 28029 RVA: 0x0043DE94 File Offset: 0x0043C094
		public override void StoreDefaultLocalState()
		{
			for (int i = 0; i < this.bones.Length; i++)
			{
				this.bones[i].StoreDefaultLocalState();
			}
		}

		// Token: 0x06006D7E RID: 28030 RVA: 0x0043DEC4 File Offset: 0x0043C0C4
		public override void FixTransforms()
		{
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			for (int i = 0; i < this.bones.Length; i++)
			{
				this.bones[i].FixTransform();
			}
		}

		// Token: 0x06006D7F RID: 28031 RVA: 0x0043DF00 File Offset: 0x0043C100
		public override bool IsValid(ref string message)
		{
			if (this.bones.Length == 0)
			{
				message = "IK chain has no Bones.";
				return false;
			}
			if (this.bones.Length < this.minBones)
			{
				message = "IK chain has less than " + this.minBones.ToString() + " Bones.";
				return false;
			}
			IKSolver.Bone[] array = this.bones;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].transform == null)
				{
					message = "One of the Bones is null.";
					return false;
				}
			}
			Transform transform = IKSolver.ContainsDuplicateBone(this.bones);
			if (transform != null)
			{
				message = transform.name + " is represented multiple times in the Bones.";
				return false;
			}
			if (!this.allowCommonParent && !IKSolver.HierarchyIsValid(this.bones))
			{
				message = "Invalid bone hierarchy detected. IK requires for it's bones to be parented to each other in descending order.";
				return false;
			}
			if (!this.boneLengthCanBeZero)
			{
				for (int j = 0; j < this.bones.Length - 1; j++)
				{
					if ((this.bones[j].transform.position - this.bones[j + 1].transform.position).magnitude == 0f)
					{
						message = "Bone " + j.ToString() + " length is zero.";
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06006D80 RID: 28032 RVA: 0x0043E040 File Offset: 0x0043C240
		public override IKSolver.Point[] GetPoints()
		{
			return this.bones;
		}

		// Token: 0x06006D81 RID: 28033 RVA: 0x0043E058 File Offset: 0x0043C258
		public override IKSolver.Point GetPoint(Transform transform)
		{
			for (int i = 0; i < this.bones.Length; i++)
			{
				if (this.bones[i].transform == transform)
				{
					return this.bones[i];
				}
			}
			return null;
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06006D82 RID: 28034 RVA: 0x001C10B6 File Offset: 0x001BF2B6
		public virtual int minBones
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06006D83 RID: 28035 RVA: 0x001C10B9 File Offset: 0x001BF2B9
		public virtual bool boneLengthCanBeZero
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06006D84 RID: 28036 RVA: 0x001C10BC File Offset: 0x001BF2BC
		public virtual bool allowCommonParent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06006D85 RID: 28037 RVA: 0x001C10BF File Offset: 0x001BF2BF
		public override void OnInitiate()
		{
		}

		// Token: 0x06006D86 RID: 28038 RVA: 0x001C10C1 File Offset: 0x001BF2C1
		public override void OnUpdate()
		{
		}

		// Token: 0x06006D87 RID: 28039 RVA: 0x0043E098 File Offset: 0x0043C298
		public void InitiateBones()
		{
			this.ChainLength = 0f;
			for (int i = 0; i < this.bones.Length; i++)
			{
				if (i < this.bones.Length - 1)
				{
					this.bones[i].length = (this.bones[i].transform.position - this.bones[i + 1].transform.position).magnitude;
					this.ChainLength += this.bones[i].length;
					Vector3 position = this.bones[i + 1].transform.position;
					this.bones[i].axis = Quaternion.Inverse(this.bones[i].transform.rotation) * (position - this.bones[i].transform.position);
					if (this.bones[i].rotationLimit != null)
					{
						if (this.XY && !(this.bones[i].rotationLimit is RotationLimitHinge))
						{
							GClass1465.Log("Only Hinge Rotation Limits should be used on 2D IK solvers.", this.bones[i].transform, false);
						}
						this.bones[i].rotationLimit.Disable();
					}
				}
				else
				{
					this.bones[i].axis = Quaternion.Inverse(this.bones[i].transform.rotation) * (this.bones[this.bones.Length - 1].transform.position - this.bones[0].transform.position);
				}
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06006D88 RID: 28040 RVA: 0x0043E244 File Offset: 0x0043C444
		public virtual Vector3 localDirection
		{
			get
			{
				return this.bones[0].transform.InverseTransformDirection(this.bones[this.bones.Length - 1].transform.position - this.bones[0].transform.position);
			}
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06006D89 RID: 28041 RVA: 0x001C10C3 File Offset: 0x001BF2C3
		public float positionOffset
		{
			get
			{
				return Vector3.SqrMagnitude(this.localDirection - this.LastLocalDirection);
			}
		}

		// Token: 0x06006D8A RID: 28042 RVA: 0x0043E298 File Offset: 0x0043C498
		public Vector3 GetSingularityOffset()
		{
			if (!this.method_0())
			{
				return Vector3.zero;
			}
			Vector3 normalized = (this.IKPosition - this.bones[0].transform.position).normalized;
			Vector3 rhs = new Vector3(normalized.y, normalized.z, normalized.x);
			if (this.useRotationLimits && this.bones[this.bones.Length - 2].rotationLimit != null && this.bones[this.bones.Length - 2].rotationLimit is RotationLimitHinge)
			{
				rhs = this.bones[this.bones.Length - 2].transform.rotation * this.bones[this.bones.Length - 2].rotationLimit.axis;
			}
			return Vector3.Cross(normalized, rhs) * this.bones[this.bones.Length - 2].length * 0.5f;
		}

		// Token: 0x06006D8B RID: 28043 RVA: 0x0043E3A0 File Offset: 0x0043C5A0
		public bool method_0()
		{
			if (!base.initiated)
			{
				return false;
			}
			Vector3 a = this.bones[this.bones.Length - 1].transform.position - this.bones[0].transform.position;
			Vector3 a2 = this.IKPosition - this.bones[0].transform.position;
			float magnitude = a.magnitude;
			float magnitude2 = a2.magnitude;
			return magnitude >= magnitude2 && magnitude >= this.ChainLength - this.bones[this.bones.Length - 2].length * 0.1f && magnitude != 0f && magnitude2 != 0f && magnitude2 <= magnitude && Vector3.Dot(a / magnitude, a2 / magnitude2) >= 0.999f;
		}

		// Token: 0x04005FEB RID: 24555
		public Transform target;

		// Token: 0x04005FEC RID: 24556
		public float tolerance;

		// Token: 0x04005FED RID: 24557
		public int maxIterations = 4;

		// Token: 0x04005FEE RID: 24558
		public bool useRotationLimits = true;

		// Token: 0x04005FEF RID: 24559
		public bool XY;

		// Token: 0x04005FF0 RID: 24560
		public IKSolver.Bone[] bones = new IKSolver.Bone[0];

		// Token: 0x04005FF1 RID: 24561
		[NonSerialized]
		public Vector3 LastLocalDirection;

		// Token: 0x04005FF2 RID: 24562
		[NonSerialized]
		public float ChainLength;
	}
}
