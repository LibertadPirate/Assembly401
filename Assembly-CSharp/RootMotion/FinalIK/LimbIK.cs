using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DC6 RID: 3526
	[HelpURL("http://www.root-motion.com/finalikdox/html/page7.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Limb IK")]
	public class LimbIK : IK
	{
		// Token: 0x06006C71 RID: 27761 RVA: 0x001C068E File Offset: 0x001BE88E
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page7.html");
		}

		// Token: 0x06006C72 RID: 27762 RVA: 0x001C069A File Offset: 0x001BE89A
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_limb_i_k.html");
		}

		// Token: 0x06006C73 RID: 27763 RVA: 0x001C06A6 File Offset: 0x001BE8A6
		[ContextMenu("Support Group")]
		public void method_3()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006C74 RID: 27764 RVA: 0x001C06B2 File Offset: 0x001BE8B2
		[ContextMenu("Asset Store Thread")]
		public void method_4()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006C75 RID: 27765 RVA: 0x001C06BE File Offset: 0x001BE8BE
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04005F08 RID: 24328
		public IKSolverLimb solver = new IKSolverLimb();
	}
}
