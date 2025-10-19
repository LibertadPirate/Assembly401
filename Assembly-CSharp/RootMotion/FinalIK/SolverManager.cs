using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DE0 RID: 3552
	public class SolverManager : MonoBehaviour
	{
		// Token: 0x06006DCC RID: 28108 RVA: 0x001C1347 File Offset: 0x001BF547
		public void Disable()
		{
			Debug.Log("IK.Disable() is deprecated. Use enabled = false instead", base.transform);
			base.enabled = false;
		}

		// Token: 0x06006DCD RID: 28109 RVA: 0x001C1360 File Offset: 0x001BF560
		public virtual void InitiateSolver()
		{
		}

		// Token: 0x06006DCE RID: 28110 RVA: 0x001C1362 File Offset: 0x001BF562
		public virtual void UpdateSolver()
		{
		}

		// Token: 0x06006DCF RID: 28111 RVA: 0x001C1364 File Offset: 0x001BF564
		public virtual void FixTransforms()
		{
		}

		// Token: 0x06006DD0 RID: 28112 RVA: 0x001C1366 File Offset: 0x001BF566
		public void OnDisable()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.method_0();
		}

		// Token: 0x06006DD1 RID: 28113 RVA: 0x001C1376 File Offset: 0x001BF576
		public void Start()
		{
			this.method_0();
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06006DD2 RID: 28114 RVA: 0x001C137E File Offset: 0x001BF57E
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

		// Token: 0x06006DD3 RID: 28115 RVA: 0x001C13B8 File Offset: 0x001BF5B8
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

		// Token: 0x06006DD4 RID: 28116 RVA: 0x001C13DD File Offset: 0x001BF5DD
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

		// Token: 0x06006DD5 RID: 28117 RVA: 0x004402BC File Offset: 0x0043E4BC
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

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06006DD6 RID: 28118 RVA: 0x001C13FF File Offset: 0x001BF5FF
		public bool Boolean_1
		{
			get
			{
				return this.animator_0 != null || this.animation_0 != null;
			}
		}

		// Token: 0x06006DD7 RID: 28119 RVA: 0x001C141D File Offset: 0x001BF61D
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

		// Token: 0x06006DD8 RID: 28120 RVA: 0x00440350 File Offset: 0x0043E550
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

		// Token: 0x06006DD9 RID: 28121 RVA: 0x004403C0 File Offset: 0x0043E5C0
		public void method_2()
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

		// Token: 0x0400601B RID: 24603
		[Tooltip("If zero, will update the solver in every LateUpdate(). Use this for chains that are animated. If > 0, will be used as updating frequency so that the solver will reach its target in the same time on all machines.")]
		public float timeStep;

		// Token: 0x0400601C RID: 24604
		[Tooltip("If true, will fix all the Transforms used by the solver to their initial state in each Update. This prevents potential problems with unanimated bones and animator culling with a small cost of performance. Not recommended for CCD and FABRIK solvers.")]
		public bool fixTransforms = true;

		// Token: 0x0400601D RID: 24605
		private float float_0;

		// Token: 0x0400601E RID: 24606
		private Animator animator_0;

		// Token: 0x0400601F RID: 24607
		private Animation animation_0;

		// Token: 0x04006020 RID: 24608
		private bool bool_0;

		// Token: 0x04006021 RID: 24609
		private bool bool_1;

		// Token: 0x04006022 RID: 24610
		private bool bool_2;
	}
}
