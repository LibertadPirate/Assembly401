using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DAF RID: 3503
	[HelpURL("http://www.root-motion.com/finalikdox/html/page2.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Biped IK")]
	public class BipedIK : SolverManager
	{
		// Token: 0x06006BA0 RID: 27552 RVA: 0x001BFD6F File Offset: 0x001BDF6F
		[ContextMenu("User Manual")]
		public void method_3()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page2.html");
		}

		// Token: 0x06006BA1 RID: 27553 RVA: 0x001BFD7B File Offset: 0x001BDF7B
		[ContextMenu("Scrpt Reference")]
		public void method_4()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_biped_i_k.html");
		}

		// Token: 0x06006BA2 RID: 27554 RVA: 0x001BFD87 File Offset: 0x001BDF87
		[ContextMenu("Support Group")]
		public void method_5()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006BA3 RID: 27555 RVA: 0x001BFD93 File Offset: 0x001BDF93
		[ContextMenu("Asset Store Thread")]
		public void method_6()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006BA4 RID: 27556 RVA: 0x001BFD9F File Offset: 0x001BDF9F
		public float GetIKPositionWeight(AvatarIKGoal goal)
		{
			return this.GetGoalIK(goal).GetIKPositionWeight();
		}

		// Token: 0x06006BA5 RID: 27557 RVA: 0x001BFDAD File Offset: 0x001BDFAD
		public float GetIKRotationWeight(AvatarIKGoal goal)
		{
			return this.GetGoalIK(goal).GetIKRotationWeight();
		}

		// Token: 0x06006BA6 RID: 27558 RVA: 0x001BFDBB File Offset: 0x001BDFBB
		public void SetIKPositionWeight(AvatarIKGoal goal, float weight)
		{
			this.GetGoalIK(goal).SetIKPositionWeight(weight);
		}

		// Token: 0x06006BA7 RID: 27559 RVA: 0x001BFDCA File Offset: 0x001BDFCA
		public void SetIKRotationWeight(AvatarIKGoal goal, float weight)
		{
			this.GetGoalIK(goal).SetIKRotationWeight(weight);
		}

		// Token: 0x06006BA8 RID: 27560 RVA: 0x001BFDD9 File Offset: 0x001BDFD9
		public void SetIKPosition(AvatarIKGoal goal, Vector3 IKPosition)
		{
			this.GetGoalIK(goal).SetIKPosition(IKPosition);
		}

		// Token: 0x06006BA9 RID: 27561 RVA: 0x001BFDE8 File Offset: 0x001BDFE8
		public void SetIKRotation(AvatarIKGoal goal, Quaternion IKRotation)
		{
			this.GetGoalIK(goal).SetIKRotation(IKRotation);
		}

		// Token: 0x06006BAA RID: 27562 RVA: 0x001BFDF7 File Offset: 0x001BDFF7
		public Vector3 GetIKPosition(AvatarIKGoal goal)
		{
			return this.GetGoalIK(goal).GetIKPosition();
		}

		// Token: 0x06006BAB RID: 27563 RVA: 0x001BFE05 File Offset: 0x001BE005
		public Quaternion GetIKRotation(AvatarIKGoal goal)
		{
			return this.GetGoalIK(goal).GetIKRotation();
		}

		// Token: 0x06006BAC RID: 27564 RVA: 0x001BFE13 File Offset: 0x001BE013
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight, float clampWeightHead, float clampWeightEyes)
		{
			this.solvers.lookAt.SetLookAtWeight(weight, bodyWeight, headWeight, eyesWeight, clampWeight, clampWeightHead, clampWeightEyes);
		}

		// Token: 0x06006BAD RID: 27565 RVA: 0x001BFE30 File Offset: 0x001BE030
		public void SetLookAtPosition(Vector3 lookAtPosition)
		{
			this.solvers.lookAt.SetIKPosition(lookAtPosition);
		}

		// Token: 0x06006BAE RID: 27566 RVA: 0x001BFE43 File Offset: 0x001BE043
		public void SetSpinePosition(Vector3 spinePosition)
		{
			this.solvers.spine.SetIKPosition(spinePosition);
		}

		// Token: 0x06006BAF RID: 27567 RVA: 0x001BFE56 File Offset: 0x001BE056
		public void SetSpineWeight(float weight)
		{
			this.solvers.spine.SetIKPositionWeight(weight);
		}

		// Token: 0x06006BB0 RID: 27568 RVA: 0x004330C4 File Offset: 0x004312C4
		public IKSolverLimb GetGoalIK(AvatarIKGoal goal)
		{
			switch (goal)
			{
			case AvatarIKGoal.LeftFoot:
				return this.solvers.leftFoot;
			case AvatarIKGoal.RightFoot:
				return this.solvers.rightFoot;
			case AvatarIKGoal.LeftHand:
				return this.solvers.leftHand;
			case AvatarIKGoal.RightHand:
				return this.solvers.rightHand;
			default:
				return null;
			}
		}

		// Token: 0x06006BB1 RID: 27569 RVA: 0x001BFE69 File Offset: 0x001BE069
		public void InitiateBipedIK()
		{
			this.InitiateSolver();
		}

		// Token: 0x06006BB2 RID: 27570 RVA: 0x001BFE71 File Offset: 0x001BE071
		public void UpdateBipedIK()
		{
			this.UpdateSolver();
		}

		// Token: 0x06006BB3 RID: 27571 RVA: 0x00433118 File Offset: 0x00431318
		public void SetToDefaults()
		{
			foreach (IKSolverLimb iksolverLimb in this.solvers.limbs)
			{
				iksolverLimb.SetIKPositionWeight(0f);
				iksolverLimb.SetIKRotationWeight(0f);
				iksolverLimb.bendModifier = IKSolverLimb.BendModifier.Animation;
				iksolverLimb.bendModifierWeight = 1f;
			}
			this.solvers.leftHand.maintainRotationWeight = 0f;
			this.solvers.rightHand.maintainRotationWeight = 0f;
			this.solvers.spine.SetIKPositionWeight(0f);
			this.solvers.spine.tolerance = 0f;
			this.solvers.spine.maxIterations = 2;
			this.solvers.spine.useRotationLimits = false;
			this.solvers.aim.SetIKPositionWeight(0f);
			this.solvers.aim.tolerance = 0f;
			this.solvers.aim.maxIterations = 2;
			this.SetLookAtWeight(0f, 0.5f, 1f, 1f, 0.5f, 0.7f, 0.5f);
		}

		// Token: 0x06006BB4 RID: 27572 RVA: 0x00433244 File Offset: 0x00431444
		public override void FixTransforms()
		{
			this.solvers.lookAt.FixTransforms();
			for (int i = 0; i < this.solvers.limbs.Length; i++)
			{
				this.solvers.limbs[i].FixTransforms();
			}
		}

		// Token: 0x06006BB5 RID: 27573 RVA: 0x0043328C File Offset: 0x0043148C
		public override void InitiateSolver()
		{
			string message = "";
			if (BipedReferences.SetupError(this.references, ref message))
			{
				GClass1465.Log(message, this.references.root, false);
				return;
			}
			this.solvers.AssignReferences(this.references);
			if (this.solvers.spine.bones.Length > 1)
			{
				this.solvers.spine.Initiate(base.transform);
			}
			this.solvers.lookAt.Initiate(base.transform);
			this.solvers.aim.Initiate(base.transform);
			IKSolverLimb[] limbs = this.solvers.limbs;
			for (int i = 0; i < limbs.Length; i++)
			{
				limbs[i].Initiate(base.transform);
			}
			this.solvers.pelvis.Initiate(this.references.pelvis);
		}

		// Token: 0x06006BB6 RID: 27574 RVA: 0x0043336C File Offset: 0x0043156C
		public override void UpdateSolver()
		{
			for (int i = 0; i < this.solvers.limbs.Length; i++)
			{
				this.solvers.limbs[i].MaintainBend();
				this.solvers.limbs[i].MaintainRotation();
			}
			this.solvers.pelvis.Update();
			if (this.solvers.spine.bones.Length > 1)
			{
				this.solvers.spine.Update();
			}
			this.solvers.aim.Update();
			this.solvers.lookAt.Update();
			for (int j = 0; j < this.solvers.limbs.Length; j++)
			{
				this.solvers.limbs[j].Update();
			}
		}

		// Token: 0x06006BB7 RID: 27575 RVA: 0x001BFE79 File Offset: 0x001BE079
		public void LogWarning(string message)
		{
			GClass1465.Log(message, base.transform, false);
		}

		// Token: 0x04005E7E RID: 24190
		public BipedReferences references = new BipedReferences();

		// Token: 0x04005E7F RID: 24191
		public BipedIKSolvers solvers = new BipedIKSolvers();
	}
}
