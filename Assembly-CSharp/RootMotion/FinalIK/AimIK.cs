using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DBF RID: 3519
	[HelpURL("https://www.youtube.com/watch?v=wT8fViZpLmQ&index=3&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Aim IK")]
	public class AimIK : IK
	{
		// Token: 0x06006C41 RID: 27713 RVA: 0x001C043A File Offset: 0x001BE63A
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page1.html");
		}

		// Token: 0x06006C42 RID: 27714 RVA: 0x001C0446 File Offset: 0x001BE646
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_aim_i_k.html");
		}

		// Token: 0x06006C43 RID: 27715 RVA: 0x001C0452 File Offset: 0x001BE652
		[ContextMenu("TUTORIAL VIDEO")]
		public void method_3()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=wT8fViZpLmQ");
		}

		// Token: 0x06006C44 RID: 27716 RVA: 0x001C045E File Offset: 0x001BE65E
		[ContextMenu("Support Group")]
		public void method_4()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006C45 RID: 27717 RVA: 0x001C046A File Offset: 0x001BE66A
		[ContextMenu("Asset Store Thread")]
		public void method_5()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006C46 RID: 27718 RVA: 0x001C0476 File Offset: 0x001BE676
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x04005F01 RID: 24321
		public IKSolverAim solver = new IKSolverAim();
	}
}
