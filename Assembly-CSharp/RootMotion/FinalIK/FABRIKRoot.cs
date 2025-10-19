using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DC2 RID: 3522
	[HelpURL("http://www.root-motion.com/finalikdox/html/page5.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/FABRIK Root")]
	public class FABRIKRoot : IK
	{
		// Token: 0x06006C54 RID: 27732 RVA: 0x001C0527 File Offset: 0x001BE727
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page5.html");
		}

		// Token: 0x06006C55 RID: 27733 RVA: 0x001C0533 File Offset: 0x001BE733
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_f_a_b_r_i_k_root.html");
		}

		// Token: 0x06006C56 RID: 27734 RVA: 0x001C053F File Offset: 0x001BE73F
		[ContextMenu("Support Group")]
		public void method_3()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006C57 RID: 27735 RVA: 0x001C054B File Offset: 0x001BE74B
		[ContextMenu("Asset Store Thread")]
		public void method_4()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006C58 RID: 27736 RVA: 0x001C0557 File Offset: 0x001BE757
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04005F04 RID: 24324
		public IKSolverFABRIKRoot solver = new IKSolverFABRIKRoot();
	}
}
