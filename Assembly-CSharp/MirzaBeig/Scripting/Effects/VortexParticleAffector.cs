using System;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C86 RID: 3206
	public class VortexParticleAffector : ParticleAffector
	{
		// Token: 0x06006352 RID: 25426 RVA: 0x001BA303 File Offset: 0x001B8503
		public override void Awake()
		{
			base.Awake();
		}

		// Token: 0x06006353 RID: 25427 RVA: 0x001BA30B File Offset: 0x001B850B
		public override void Start()
		{
			base.Start();
		}

		// Token: 0x06006354 RID: 25428 RVA: 0x001BA313 File Offset: 0x001B8513
		public override void Update()
		{
			base.Update();
		}

		// Token: 0x06006355 RID: 25429 RVA: 0x001BA31B File Offset: 0x001B851B
		public override void LateUpdate()
		{
			base.LateUpdate();
		}

		// Token: 0x06006356 RID: 25430 RVA: 0x001BA323 File Offset: 0x001B8523
		public void method_0()
		{
			this.vector3_1 = Quaternion.Euler(this.axisOfRotationOffset) * base.transform.up;
		}

		// Token: 0x06006357 RID: 25431 RVA: 0x001BA346 File Offset: 0x001B8546
		public override void PerParticleSystemSetup()
		{
			this.method_0();
		}

		// Token: 0x06006358 RID: 25432 RVA: 0x001BA34E File Offset: 0x001B854E
		public override Vector3 GetForce()
		{
			return Vector3.Normalize(Vector3.Cross(this.vector3_1, this.parameters.scaledDirectionToAffectorCenter));
		}

		// Token: 0x06006359 RID: 25433 RVA: 0x0041945C File Offset: 0x0041765C
		public override void OnDrawGizmosSelected()
		{
			if (base.enabled)
			{
				base.OnDrawGizmosSelected();
				Gizmos.color = Color.red;
				Vector3 a;
				if (Application.isPlaying && base.enabled)
				{
					this.method_0();
					a = this.vector3_1;
				}
				else
				{
					a = Quaternion.Euler(this.axisOfRotationOffset) * base.transform.up;
				}
				Gizmos.DrawLine(base.transform.position + this.offset, base.transform.position + this.offset + a * base.scaledRadius);
			}
		}

		// Token: 0x0400588A RID: 22666
		private Vector3 vector3_1;

		// Token: 0x0400588B RID: 22667
		[Header("Affector Controls")]
		public Vector3 axisOfRotationOffset = Vector3.zero;
	}
}
