using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DB0 RID: 3504
	[Serializable]
	public class BipedIKSolvers
	{
		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06006BB9 RID: 27577 RVA: 0x00433434 File Offset: 0x00431634
		public IKSolverLimb[] limbs
		{
			get
			{
				if (this.Limbs == null || (this.Limbs != null && this.Limbs.Length != 4))
				{
					this.Limbs = new IKSolverLimb[]
					{
						this.leftFoot,
						this.rightFoot,
						this.leftHand,
						this.rightHand
					};
				}
				return this.Limbs;
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06006BBA RID: 27578 RVA: 0x00433494 File Offset: 0x00431694
		public IKSolver[] ikSolvers
		{
			get
			{
				if (this.IkSolvers == null || (this.IkSolvers != null && this.IkSolvers.Length != 7))
				{
					this.IkSolvers = new IKSolver[]
					{
						this.leftFoot,
						this.rightFoot,
						this.leftHand,
						this.rightHand,
						this.spine,
						this.lookAt,
						this.aim
					};
				}
				return this.IkSolvers;
			}
		}

		// Token: 0x06006BBB RID: 27579 RVA: 0x00433510 File Offset: 0x00431710
		public void AssignReferences(BipedReferences references)
		{
			this.leftHand.SetChain(references.leftUpperArm, references.leftForearm, references.leftHand, references.root);
			this.rightHand.SetChain(references.rightUpperArm, references.rightForearm, references.rightHand, references.root);
			this.leftFoot.SetChain(references.leftThigh, references.leftCalf, references.leftFoot, references.root);
			this.rightFoot.SetChain(references.rightThigh, references.rightCalf, references.rightFoot, references.root);
			this.spine.SetChain(references.spine, references.root);
			this.lookAt.SetChain(references.spine, references.head, references.eyes, references.root);
			this.aim.SetChain(references.spine, references.root);
			this.leftFoot.goal = AvatarIKGoal.LeftFoot;
			this.rightFoot.goal = AvatarIKGoal.RightFoot;
			this.leftHand.goal = AvatarIKGoal.LeftHand;
			this.rightHand.goal = AvatarIKGoal.RightHand;
		}

		// Token: 0x04005E80 RID: 24192
		public IKSolverLimb leftFoot = new IKSolverLimb(AvatarIKGoal.LeftFoot);

		// Token: 0x04005E81 RID: 24193
		public IKSolverLimb rightFoot = new IKSolverLimb(AvatarIKGoal.RightFoot);

		// Token: 0x04005E82 RID: 24194
		public IKSolverLimb leftHand = new IKSolverLimb(AvatarIKGoal.LeftHand);

		// Token: 0x04005E83 RID: 24195
		public IKSolverLimb rightHand = new IKSolverLimb(AvatarIKGoal.RightHand);

		// Token: 0x04005E84 RID: 24196
		public IKSolverFABRIK spine = new IKSolverFABRIK();

		// Token: 0x04005E85 RID: 24197
		public IKSolverLookAt lookAt = new IKSolverLookAt();

		// Token: 0x04005E86 RID: 24198
		public IKSolverAim aim = new IKSolverAim();

		// Token: 0x04005E87 RID: 24199
		public Constraints pelvis = new Constraints();

		// Token: 0x04005E88 RID: 24200
		[NonSerialized]
		public IKSolverLimb[] Limbs;

		// Token: 0x04005E89 RID: 24201
		[NonSerialized]
		public IKSolver[] IkSolvers;
	}
}
