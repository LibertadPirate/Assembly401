using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DE2 RID: 3554
	[Serializable]
	public class InteractionLookAt
	{
		// Token: 0x06006DEF RID: 28143 RVA: 0x00441198 File Offset: 0x0043F398
		public void Look(Transform target, float time)
		{
			if (this.ik == null)
			{
				return;
			}
			if (this.ik.solver.IKPositionWeight <= 0f)
			{
				this.ik.solver.IKPosition = this.ik.solver.GetRoot().position + this.ik.solver.GetRoot().forward * 3f;
			}
			this.LookAtTarget = target;
			this.StopLookTime = time;
		}

		// Token: 0x06006DF0 RID: 28144 RVA: 0x00441224 File Offset: 0x0043F424
		public void Update()
		{
			if (this.ik == null)
			{
				return;
			}
			if (this.ik.enabled)
			{
				this.ik.enabled = false;
			}
			if (this.LookAtTarget == null)
			{
				return;
			}
			if (this.isPaused)
			{
				this.StopLookTime += Time.deltaTime;
			}
			float num = (Time.time < this.StopLookTime) ? this.weightSpeed : (-this.weightSpeed);
			this.Weight = Mathf.Clamp(this.Weight + num * Time.deltaTime, 0f, 1f);
			this.ik.solver.IKPositionWeight = GClass1462.Float(this.Weight, InterpolationMode.InOutQuintic);
			this.ik.solver.IKPosition = Vector3.Lerp(this.ik.solver.IKPosition, this.LookAtTarget.position, this.lerpSpeed * Time.deltaTime);
			if (this.Weight <= 0f)
			{
				this.LookAtTarget = null;
			}
			this.FirstFBBIKSolve = true;
		}

		// Token: 0x06006DF1 RID: 28145 RVA: 0x00441338 File Offset: 0x0043F538
		public void SolveSpine()
		{
			if (this.ik == null)
			{
				return;
			}
			if (!this.FirstFBBIKSolve)
			{
				return;
			}
			float headWeight = this.ik.solver.headWeight;
			float eyesWeight = this.ik.solver.eyesWeight;
			this.ik.solver.headWeight = 0f;
			this.ik.solver.eyesWeight = 0f;
			this.ik.solver.Update();
			this.ik.solver.headWeight = headWeight;
			this.ik.solver.eyesWeight = eyesWeight;
		}

		// Token: 0x06006DF2 RID: 28146 RVA: 0x004413DC File Offset: 0x0043F5DC
		public void SolveHead()
		{
			if (this.ik == null)
			{
				return;
			}
			if (!this.FirstFBBIKSolve)
			{
				return;
			}
			float bodyWeight = this.ik.solver.bodyWeight;
			this.ik.solver.bodyWeight = 0f;
			this.ik.solver.Update();
			this.ik.solver.bodyWeight = bodyWeight;
			this.FirstFBBIKSolve = false;
		}

		// Token: 0x04006045 RID: 24645
		[Tooltip("(Optional) reference to the LookAtIK component that will be used to make the character look at the objects that it is interacting with.")]
		public LookAtIK ik;

		// Token: 0x04006046 RID: 24646
		[Tooltip("Interpolation speed of the LookAtIK target.")]
		public float lerpSpeed = 5f;

		// Token: 0x04006047 RID: 24647
		[Tooltip("Interpolation speed of the LookAtIK weight.")]
		public float weightSpeed = 1f;

		// Token: 0x04006048 RID: 24648
		[HideInInspector]
		public bool isPaused;

		// Token: 0x04006049 RID: 24649
		[NonSerialized]
		public Transform LookAtTarget;

		// Token: 0x0400604A RID: 24650
		[NonSerialized]
		public float StopLookTime;

		// Token: 0x0400604B RID: 24651
		[NonSerialized]
		public float Weight;

		// Token: 0x0400604C RID: 24652
		[NonSerialized]
		public bool FirstFBBIKSolve;
	}
}
