using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DC3 RID: 3523
	[HelpURL("https://www.youtube.com/watch?v=7__IafZGwvI&index=1&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Full Body Biped IK")]
	public class FullBodyBipedIK : IK
	{
		// Token: 0x06006C5A RID: 27738 RVA: 0x001C0572 File Offset: 0x001BE772
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page6.html");
		}

		// Token: 0x06006C5B RID: 27739 RVA: 0x001C057E File Offset: 0x001BE77E
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_full_body_biped_i_k.html");
		}

		// Token: 0x06006C5C RID: 27740 RVA: 0x001C058A File Offset: 0x001BE78A
		[ContextMenu("TUTORIAL VIDEO (SETUP)")]
		public void method_3()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=7__IafZGwvI");
		}

		// Token: 0x06006C5D RID: 27741 RVA: 0x001C0596 File Offset: 0x001BE796
		[ContextMenu("TUTORIAL VIDEO (INSPECTOR)")]
		public void method_4()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=tgRMsTphjJo");
		}

		// Token: 0x06006C5E RID: 27742 RVA: 0x001C05A2 File Offset: 0x001BE7A2
		[ContextMenu("Support Group")]
		public void method_5()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006C5F RID: 27743 RVA: 0x001C05AE File Offset: 0x001BE7AE
		[ContextMenu("Asset Store Thread")]
		public void method_6()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006C60 RID: 27744 RVA: 0x001C05BA File Offset: 0x001BE7BA
		public void SetReferences(BipedReferences references, Transform rootNode)
		{
			this.references = references;
			this.solver.SetToReferences(this.references, rootNode);
		}

		// Token: 0x06006C61 RID: 27745 RVA: 0x001C05D5 File Offset: 0x001BE7D5
		public override IKSolver GetIKSolver()
		{
			return this.solver;
		}

		// Token: 0x06006C62 RID: 27746 RVA: 0x00436000 File Offset: 0x00434200
		public bool ReferencesError(ref string errorMessage)
		{
			if (BipedReferences.SetupError(this.references, ref errorMessage))
			{
				return true;
			}
			if (this.references.spine.Length == 0)
			{
				errorMessage = "References has no spine bones assigned, can not initiate the solver.";
				return true;
			}
			if (this.solver.rootNode == null)
			{
				errorMessage = "Root Node bone is null, can not initiate the solver.";
				return true;
			}
			if (this.solver.rootNode != this.references.pelvis)
			{
				bool flag = false;
				int i = 0;
				while (i < this.references.spine.Length)
				{
					if (!(this.solver.rootNode == this.references.spine[i]))
					{
						i++;
					}
					else
					{
						flag = true;
						IL_9D:
						if (!flag)
						{
							errorMessage = "The Root Node has to be one of the bones in the Spine or the Pelvis, can not initiate the solver.";
							return true;
						}
						return false;
					}
				}
				goto IL_9D;
			}
			return false;
		}

		// Token: 0x06006C63 RID: 27747 RVA: 0x004360B8 File Offset: 0x004342B8
		public bool ReferencesWarning(ref string warningMessage)
		{
			if (BipedReferences.SetupWarning(this.references, ref warningMessage))
			{
				return true;
			}
			Vector3 vector = this.references.rightUpperArm.position - this.references.leftUpperArm.position;
			Vector3 vector2 = this.solver.rootNode.position - this.references.leftUpperArm.position;
			if (Vector3.Dot(vector.normalized, vector2.normalized) > 0.95f)
			{
				warningMessage = "The root node, the left upper arm and the right upper arm bones should ideally form a triangle that is as close to equilateral as possible. Currently the root node bone seems to be very close to the line between the left upper arm and the right upper arm bones. This might cause unwanted behaviour like the spine turning upside down when pulled by a hand effector.Please set the root node bone to be one of the lower bones in the spine.";
				return true;
			}
			Vector3 vector3 = this.references.rightThigh.position - this.references.leftThigh.position;
			Vector3 vector4 = this.solver.rootNode.position - this.references.leftThigh.position;
			if (Vector3.Dot(vector3.normalized, vector4.normalized) > 0.95f)
			{
				warningMessage = "The root node, the left thigh and the right thigh bones should ideally form a triangle that is as close to equilateral as possible. Currently the root node bone seems to be very close to the line between the left thigh and the right thigh bones. This might cause unwanted behaviour like the hip turning upside down when pulled by an effector.Please set the root node bone to be one of the higher bones in the spine.";
				return true;
			}
			return false;
		}

		// Token: 0x06006C64 RID: 27748 RVA: 0x001C05DD File Offset: 0x001BE7DD
		[ContextMenu("Reinitiate")]
		public void method_7()
		{
			this.SetReferences(this.references, this.solver.rootNode);
		}

		// Token: 0x06006C65 RID: 27749 RVA: 0x004361B4 File Offset: 0x004343B4
		[ContextMenu("Auto-detect References")]
		public void method_8()
		{
			this.references = new BipedReferences();
			BipedReferences.AutoDetectReferences(ref this.references, base.transform, new BipedReferences.GStruct144(true, false));
			this.solver.rootNode = IKSolverFullBodyBiped.DetectRootNodeBone(this.references);
			this.solver.SetToReferences(this.references, this.solver.rootNode);
		}

		// Token: 0x04005F05 RID: 24325
		public BipedReferences references = new BipedReferences();

		// Token: 0x04005F06 RID: 24326
		public IKSolverFullBodyBiped solver = new IKSolverFullBodyBiped();
	}
}
