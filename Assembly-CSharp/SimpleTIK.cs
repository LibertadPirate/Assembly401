using System;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000703 RID: 1795
public class SimpleTIK : TrigonometricIK
{
	// Token: 0x06003B4D RID: 15181 RVA: 0x0019ECD8 File Offset: 0x0019CED8
	[ContextMenu("User Manual")]
	public override void OpenUserManual()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page9.html");
	}

	// Token: 0x06003B4E RID: 15182 RVA: 0x0019ECE4 File Offset: 0x0019CEE4
	[ContextMenu("Scrpt Reference")]
	public override void OpenScriptReference()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_trigonometric_i_k.html");
	}

	// Token: 0x06003B4F RID: 15183 RVA: 0x0019ECF0 File Offset: 0x0019CEF0
	[ContextMenu("Support Group")]
	public void method_5()
	{
		Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
	}

	// Token: 0x06003B50 RID: 15184 RVA: 0x0019ECFC File Offset: 0x0019CEFC
	[ContextMenu("Asset Store Thread")]
	public void method_6()
	{
		Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
	}

	// Token: 0x06003B51 RID: 15185 RVA: 0x0019ED08 File Offset: 0x0019CF08
	public override IKSolver GetIKSolver()
	{
		return this.solver;
	}

	// Token: 0x040030CC RID: 12492
	public new GClass1466 solver = new GClass1466();
}
