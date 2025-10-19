using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DC0 RID: 3520
	[HelpURL("http://www.root-motion.com/finalikdox/html/page3.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/CCD IK")]
	public class CCDIK : IK
	{
		// Token: 0x06006C48 RID: 27720 RVA: 0x001C0491 File Offset: 0x001BE691
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page3.html");
		}

		// Token: 0x06006C49 RID: 27721 RVA: 0x001C049D File Offset: 0x001BE69D
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_c_c_d_i_k.html");
		}

		// Token: 0x06006C4A RID: 27722 RVA: 0x001C04A9 File Offset: 0x001BE6A9
		[ContextMenu("Support Group")]
		public void method_3()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006C4B RID: 27723 RVA: 0x001C04B5 File Offset: 0x001BE6B5
		[ContextMenu("Asset Store Thread")]
		public void method_4()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006C4C RID: 27724 RVA: 0x001C04C1 File Offset: 0x001BE6C1
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04005F02 RID: 24322
		public IKSolverCCD solver = new IKSolverCCD();
	}
}
