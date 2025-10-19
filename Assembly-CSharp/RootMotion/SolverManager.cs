using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000DA2 RID: 3490
	public class SolverManager : MonoBehaviour
	{
		// Token: 0x06006B49 RID: 27465 RVA: 0x001BF8EA File Offset: 0x001BDAEA
		public void Disable()
		{
			Debug.Log("IK.Disable() is deprecated. Use enabled = false instead", base.transform);
			base.enabled = false;
		}

		// Token: 0x06006B4A RID: 27466 RVA: 0x001BF903 File Offset: 0x001BDB03
		public virtual void InitiateSolver()
		{
		}

		// Token: 0x06006B4B RID: 27467 RVA: 0x001BF905 File Offset: 0x001BDB05
		public virtual void UpdateSolver()
		{
		}

		// Token: 0x06006B4C RID: 27468 RVA: 0x001BF907 File Offset: 0x001BDB07
		public virtual void FixTransforms()
		{
		}

		// Token: 0x06006B4D RID: 27469 RVA: 0x001BF909 File Offset: 0x001BDB09
		public void OnDisable()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.method_0();
		}

		// Token: 0x06006B4E RID: 27470 RVA: 0x001BF919 File Offset: 0x001BDB19
		public void Start()
		{
			this.method_0();
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06006B4F RID: 27471 RVA: 0x001BF921 File Offset: 0x001BDB21
		public bool Boolean_0
		{
			get
			{
				if (this.animator_0 != null)
				{
					return this.animator_0.updateMode == AnimatorUpdateMode.AnimatePhysics;
				}
				return this.animation_0 != null && this.animation_0.animatePhysics;
			}
		}

		// Token: 0x06006B50 RID: 27472 RVA: 0x001BF95B File Offset: 0x001BDB5B
		public void method_0()
		{
			if (this.bool_1)
			{
				return;
			}
			this.method_1(base.transform, true);
			this.InitiateSolver();
			this.bool_1 = true;
		}

		// Token: 0x06006B51 RID: 27473 RVA: 0x001BF980 File Offset: 0x001BDB80
		public void Update()
		{
			if (this.bool_2)
			{
				return;
			}
			if (this.Boolean_0)
			{
				return;
			}
			if (this.fixTransforms)
			{
				this.FixTransforms();
			}
		}

		// Token: 0x06006B52 RID: 27474 RVA: 0x004314E8 File Offset: 0x0042F6E8
		public void method_1(Transform t, bool findInChildren)
		{
			if (this.Boolean_1)
			{
				return;
			}
			this.animator_0 = t.GetComponent<Animator>();
			this.animation_0 = t.GetComponent<Animation>();
			if (this.Boolean_1)
			{
				return;
			}
			if (this.animator_0 == null && findInChildren)
			{
				this.animator_0 = t.GetComponentInChildren<Animator>();
			}
			if (this.animation_0 == null && findInChildren)
			{
				this.animation_0 = t.GetComponentInChildren<Animation>();
			}
			if (!this.Boolean_1 && t.parent != null)
			{
				this.method_1(t.parent, false);
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06006B53 RID: 27475 RVA: 0x001BF9A2 File Offset: 0x001BDBA2
		public bool Boolean_1
		{
			get
			{
				return this.animator_0 != null || this.animation_0 != null;
			}
		}

		// Token: 0x06006B54 RID: 27476 RVA: 0x001BF9C0 File Offset: 0x001BDBC0
		public void FixedUpdate()
		{
			if (this.bool_2)
			{
				this.bool_2 = false;
			}
			this.bool_0 = true;
			if (this.Boolean_0 && this.fixTransforms)
			{
				this.FixTransforms();
			}
		}

		// Token: 0x06006B55 RID: 27477 RVA: 0x0043157C File Offset: 0x0042F77C
		public void LateUpdate()
		{
			if (this.bool_2)
			{
				return;
			}
			if (!this.Boolean_0)
			{
				this.bool_0 = true;
			}
			if (!this.bool_0)
			{
				return;
			}
			this.bool_0 = false;
			if (this.timeStep == 0f)
			{
				this.UpdateSolver();
				return;
			}
			if (Time.time >= this.float_0 + this.timeStep)
			{
				this.UpdateSolver();
				this.float_0 = Time.time;
			}
		}

		// Token: 0x06006B56 RID: 27478 RVA: 0x004315EC File Offset: 0x0042F7EC
		public void UpdateSolverExternal()
		{
			if (!base.enabled)
			{
				return;
			}
			this.bool_2 = true;
			if (this.timeStep == 0f)
			{
				this.UpdateSolver();
				return;
			}
			if (Time.time >= this.float_0 + this.timeStep)
			{
				this.UpdateSolver();
				this.float_0 = Time.time;
			}
		}

		// Token: 0x04005E0D RID: 24077
		[Tooltip("If zero, will update the solver in every LateUpdate(). Use this for chains that are animated. If > 0, will be used as updating frequency so that the solver will reach its target in the same time on all machines.")]
		public float timeStep;

		// Token: 0x04005E0E RID: 24078
		[Tooltip("If true, will fix all the Transforms used by the solver to their initial state in each Update. This prevents potential problems with unanimated bones and animator culling with a small cost of performance. Not recommended for CCD and FABRIK solvers.")]
		public bool fixTransforms = true;

		// Token: 0x04005E0F RID: 24079
		private float float_0;

		// Token: 0x04005E10 RID: 24080
		private Animator animator_0;

		// Token: 0x04005E11 RID: 24081
		private Animation animation_0;

		// Token: 0x04005E12 RID: 24082
		private bool bool_0;

		// Token: 0x04005E13 RID: 24083
		private bool bool_1;

		// Token: 0x04005E14 RID: 24084
		private bool bool_2;
	}
}
