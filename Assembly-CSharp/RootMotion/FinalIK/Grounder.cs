using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DB9 RID: 3513
	public abstract class Grounder : MonoBehaviour
	{
		// Token: 0x06006BEA RID: 27626
		public abstract void ResetPosition();

		// Token: 0x06006BEB RID: 27627 RVA: 0x00433E04 File Offset: 0x00432004
		public Vector3 GetSpineOffsetTarget()
		{
			Vector3 vector = Vector3.zero;
			for (int i = 0; i < this.solver.legs.Length; i++)
			{
				vector += this.method_0(this.solver.legs[i]);
			}
			return vector;
		}

		// Token: 0x06006BEC RID: 27628 RVA: 0x001C00FF File Offset: 0x001BE2FF
		public void LogWarning(string message)
		{
			GClass1465.Log(message, base.transform, false);
		}

		// Token: 0x06006BED RID: 27629 RVA: 0x00433E4C File Offset: 0x0043204C
		public Vector3 method_0(Grounding.Leg leg)
		{
			Vector3 a = this.method_1(leg);
			float d = (Vector3.Dot(this.solver.root.forward, a.normalized) + 1f) * 0.5f;
			float magnitude = (leg.IKPosition - leg.transform.position).magnitude;
			return a * magnitude * d;
		}

		// Token: 0x06006BEE RID: 27630 RVA: 0x00433EB8 File Offset: 0x004320B8
		public Vector3 method_1(Grounding.Leg leg)
		{
			Vector3 vector = leg.transform.position - this.solver.root.position;
			if (this.solver.rotateSolver && !(this.solver.root.up == Vector3.up))
			{
				Vector3 up = this.solver.root.up;
				Vector3.OrthoNormalize(ref up, ref vector);
				return vector;
			}
			return new Vector3(vector.x, 0f, vector.z);
		}

		// Token: 0x06006BEF RID: 27631
		public abstract void OpenUserManual();

		// Token: 0x06006BF0 RID: 27632
		public abstract void OpenScriptReference();

		// Token: 0x06006BF1 RID: 27633 RVA: 0x001C010E File Offset: 0x001BE30E
		public Grounder()
		{
		}

		// Token: 0x04005EAD RID: 24237
		[Tooltip("The master weight. Use this to fade in/out the grounding effect.")]
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x04005EAE RID: 24238
		[Tooltip("The Grounding solver. Not to confuse with IK solvers.")]
		public Grounding solver = new Grounding();

		// Token: 0x04005EAF RID: 24239
		public Grounder.GDelegate46 OnPreGrounder;

		// Token: 0x04005EB0 RID: 24240
		public Grounder.GDelegate46 OnPostGrounder;

		// Token: 0x04005EB1 RID: 24241
		protected bool initiated;

		// Token: 0x020027A1 RID: 10145
		// (Invoke) Token: 0x06011D01 RID: 72961
		public delegate void GDelegate46();
	}
}
