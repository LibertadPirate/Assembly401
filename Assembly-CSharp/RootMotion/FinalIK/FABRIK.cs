using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DC1 RID: 3521
	[HelpURL("http://www.root-motion.com/finalikdox/html/page4.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/FABRIK")]
	public class FABRIK : IK
	{
		// Token: 0x06006C4E RID: 27726 RVA: 0x001C04DC File Offset: 0x001BE6DC
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page4.html");
		}

		// Token: 0x06006C4F RID: 27727 RVA: 0x001C04E8 File Offset: 0x001BE6E8
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_f_a_b_r_i_k.html");
		}

		// Token: 0x06006C50 RID: 27728 RVA: 0x001C04F4 File Offset: 0x001BE6F4
		[ContextMenu("Support Group")]
		public void method_3()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006C51 RID: 27729 RVA: 0x001C0500 File Offset: 0x001BE700
		[ContextMenu("Asset Store Thread")]
		public void method_4()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006C52 RID: 27730 RVA: 0x001C050C File Offset: 0x001BE70C
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04005F03 RID: 24323
		public IKSolverFABRIK solver = new IKSolverFABRIK();
	}
}
