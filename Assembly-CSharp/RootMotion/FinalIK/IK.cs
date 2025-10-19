using System;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DC4 RID: 3524
	public abstract class IK : SolverManager
	{
		// Token: 0x06006C67 RID: 27751
		public abstract IKSolver GetIKSolver();

		// Token: 0x06006C68 RID: 27752 RVA: 0x001C0614 File Offset: 0x001BE814
		public override void UpdateSolver()
		{
			if (!this.GetIKSolver().initiated)
			{
				this.InitiateSolver();
			}
			if (!this.GetIKSolver().initiated)
			{
				return;
			}
			this.GetIKSolver().Update();
		}

		// Token: 0x06006C69 RID: 27753 RVA: 0x001C0642 File Offset: 0x001BE842
		public override void InitiateSolver()
		{
			if (this.GetIKSolver().initiated)
			{
				return;
			}
			this.GetIKSolver().Initiate(base.transform);
		}

		// Token: 0x06006C6A RID: 27754 RVA: 0x001C0663 File Offset: 0x001BE863
		public override void FixTransforms()
		{
			if (!this.GetIKSolver().initiated)
			{
				return;
			}
			this.GetIKSolver().FixTransforms();
		}

		// Token: 0x06006C6B RID: 27755
		public abstract void OpenUserManual();

		// Token: 0x06006C6C RID: 27756
		public abstract void OpenScriptReference();

		// Token: 0x06006C6D RID: 27757 RVA: 0x001C067E File Offset: 0x001BE87E
		public IK()
		{
		}
	}
}
