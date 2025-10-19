using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DB7 RID: 3511
	[Serializable]
	public class Finger
	{
		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06006BD2 RID: 27602 RVA: 0x001BFFFF File Offset: 0x001BE1FF
		// (set) Token: 0x06006BD3 RID: 27603 RVA: 0x001C0007 File Offset: 0x001BE207
		public bool initiated { get; set; }

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06006BD4 RID: 27604 RVA: 0x001C0010 File Offset: 0x001BE210
		// (set) Token: 0x06006BD5 RID: 27605 RVA: 0x001C001D File Offset: 0x001BE21D
		public Vector3 IKPosition
		{
			get
			{
				return this.Solver.IKPosition;
			}
			set
			{
				this.Solver.IKPosition = value;
			}
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06006BD6 RID: 27606 RVA: 0x001C002B File Offset: 0x001BE22B
		// (set) Token: 0x06006BD7 RID: 27607 RVA: 0x001C0038 File Offset: 0x001BE238
		public Quaternion IKRotation
		{
			get
			{
				return this.Solver.IKRotation;
			}
			set
			{
				this.Solver.IKRotation = value;
			}
		}

		// Token: 0x06006BD8 RID: 27608 RVA: 0x001C0046 File Offset: 0x001BE246
		public bool IsValid(ref string errorMessage)
		{
			if (!(this.bone1 == null) && !(this.bone2 == null) && !(this.tip == null))
			{
				return true;
			}
			errorMessage = "One of the bones in the Finger Rig is null, can not initiate solvers.";
			return false;
		}

		// Token: 0x06006BD9 RID: 27609 RVA: 0x004338DC File Offset: 0x00431ADC
		public void Initiate(Transform hand, int index)
		{
			this.initiated = false;
			string empty = string.Empty;
			if (!this.IsValid(ref empty))
			{
				GClass1465.Log(empty, hand, false);
				return;
			}
			this.Solver = new IKSolverLimb();
			this.Solver.IKPositionWeight = this.weight;
			this.Solver.bendModifier = IKSolverLimb.BendModifier.Target;
			this.Solver.bendModifierWeight = 1f;
			this.IKPosition = this.tip.position;
			this.IKRotation = this.tip.rotation;
			if (this.bone3 != null)
			{
				this.Bone3RelativeToTarget = Quaternion.Inverse(this.IKRotation) * this.bone3.rotation;
				this.Bone3DefaultLocalPosition = this.bone3.localPosition;
				this.Bone3DefaultLocalRotation = this.bone3.localRotation;
			}
			this.Solver.SetChain(this.bone1, this.bone2, this.tip, hand);
			this.Solver.Initiate(hand);
			this.initiated = true;
		}

		// Token: 0x06006BDA RID: 27610 RVA: 0x004339E8 File Offset: 0x00431BE8
		public void FixTransforms()
		{
			if (!this.initiated)
			{
				return;
			}
			this.Solver.FixTransforms();
			if (this.bone3 != null)
			{
				this.bone3.localPosition = this.Bone3DefaultLocalPosition;
				this.bone3.localRotation = this.Bone3DefaultLocalRotation;
			}
		}

		// Token: 0x06006BDB RID: 27611 RVA: 0x00433A3C File Offset: 0x00431C3C
		public void Update(float masterWeight)
		{
			if (!this.initiated)
			{
				return;
			}
			float num = this.weight * masterWeight;
			if (num <= 0f)
			{
				return;
			}
			this.Solver.target = this.target;
			if (this.target != null)
			{
				this.IKPosition = this.target.position;
				this.IKRotation = this.target.rotation;
			}
			if (this.bone3 != null)
			{
				if (num >= 1f)
				{
					this.bone3.rotation = this.IKRotation * this.Bone3RelativeToTarget;
				}
				else
				{
					this.bone3.rotation = Quaternion.Lerp(this.bone3.rotation, this.IKRotation * this.Bone3RelativeToTarget, num);
				}
			}
			this.Solver.IKPositionWeight = num;
			this.Solver.Update();
		}

		// Token: 0x04005E9F RID: 24223
		[Tooltip("Master Weight for the finger.")]
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x04005EA0 RID: 24224
		[Tooltip("The first bone of the finger.")]
		public Transform bone1;

		// Token: 0x04005EA1 RID: 24225
		[Tooltip("The second bone of the finger.")]
		public Transform bone2;

		// Token: 0x04005EA2 RID: 24226
		[Tooltip("The (optional) third bone of the finger. This can be ignored for thumbs.")]
		public Transform bone3;

		// Token: 0x04005EA3 RID: 24227
		[Tooltip("The fingertip object. If your character doesn't have tip bones, you can create an empty GameObject and parent it to the last bone in the finger. Place it to the tip of the finger.")]
		public Transform tip;

		// Token: 0x04005EA4 RID: 24228
		[Tooltip("The IK target (optional, can use IKPosition and IKRotation directly).")]
		public Transform target;

		// Token: 0x04005EA6 RID: 24230
		[NonSerialized]
		public IKSolverLimb Solver;

		// Token: 0x04005EA7 RID: 24231
		[NonSerialized]
		public Quaternion Bone3RelativeToTarget;

		// Token: 0x04005EA8 RID: 24232
		[NonSerialized]
		public Vector3 Bone3DefaultLocalPosition;

		// Token: 0x04005EA9 RID: 24233
		[NonSerialized]
		public Quaternion Bone3DefaultLocalRotation;
	}
}
