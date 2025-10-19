using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DC7 RID: 3527
	[HelpURL("http://www.root-motion.com/finalikdox/html/page8.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Look At IK")]
	public class LookAtIK : IK
	{
		// Token: 0x06006C77 RID: 27767 RVA: 0x001C06D9 File Offset: 0x001BE8D9
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page8.html");
		}

		// Token: 0x06006C78 RID: 27768 RVA: 0x001C06E5 File Offset: 0x001BE8E5
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_look_at_i_k.html");
		}

		// Token: 0x06006C79 RID: 27769 RVA: 0x001C06F1 File Offset: 0x001BE8F1
		[ContextMenu("Support Group")]
		public void method_3()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006C7A RID: 27770 RVA: 0x001C06FD File Offset: 0x001BE8FD
		[ContextMenu("Asset Store Thread")]
		public void method_4()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006C7B RID: 27771 RVA: 0x001C0709 File Offset: 0x001BE909
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04005F09 RID: 24329
		public IKSolverLookAt solver = new IKSolverLookAt();
	}
}
