using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DC8 RID: 3528
	[HelpURL("http://www.root-motion.com/finalikdox/html/page9.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Trigonometric IK")]
	public class TrigonometricIK : IK
	{
		// Token: 0x06006C7D RID: 27773 RVA: 0x001C0724 File Offset: 0x001BE924
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
		}

		// Token: 0x06006C7E RID: 27774 RVA: 0x001C0730 File Offset: 0x001BE930
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_trigonometric_i_k.html");
		}

		// Token: 0x06006C7F RID: 27775 RVA: 0x001C073C File Offset: 0x001BE93C
		[ContextMenu("Support Group")]
		public void method_3()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006C80 RID: 27776 RVA: 0x001C0748 File Offset: 0x001BE948
		[ContextMenu("Asset Store Thread")]
		public void method_4()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006C81 RID: 27777 RVA: 0x001C0754 File Offset: 0x001BE954
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04005F0A RID: 24330
		public IKSolverTrigonometric solver = new IKSolverTrigonometric();
	}
}
