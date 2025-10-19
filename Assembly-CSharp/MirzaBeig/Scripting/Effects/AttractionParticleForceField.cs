using System;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C88 RID: 3208
	[AddComponentMenu("Effects/Particle Force Fields/Attraction Particle Force Field")]
	public class AttractionParticleForceField : ParticleForceField
	{
		// Token: 0x06006362 RID: 25442 RVA: 0x001BA3AF File Offset: 0x001B85AF
		public override void Awake()
		{
			base.Awake();
		}

		// Token: 0x06006363 RID: 25443 RVA: 0x001BA3B7 File Offset: 0x001B85B7
		public override void Start()
		{
			base.Start();
		}

		// Token: 0x06006364 RID: 25444 RVA: 0x001BA3BF File Offset: 0x001B85BF
		public override void Update()
		{
			base.Update();
		}

		// Token: 0x06006365 RID: 25445 RVA: 0x00419D88 File Offset: 0x00417F88
		public override void LateUpdate()
		{
			float x = base.transform.lossyScale.x;
			this.float_4 = this.arrivalRadius * this.arrivalRadius * x;
			this.float_5 = this.arrivedRadius * this.arrivedRadius * x;
			base.LateUpdate();
		}

		// Token: 0x06006366 RID: 25446 RVA: 0x00419DD8 File Offset: 0x00417FD8
		public override Vector3 GetForce()
		{
			Vector3 result;
			if (this.parameters.distanceToForceFieldCenterSqr < this.float_5)
			{
				result.x = 0f;
				result.y = 0f;
				result.z = 0f;
			}
			else if (this.parameters.distanceToForceFieldCenterSqr < this.float_4)
			{
				float d = 1f - this.parameters.distanceToForceFieldCenterSqr / this.float_4;
				result = Vector3.Normalize(this.parameters.scaledDirectionToForceFieldCenter) * d;
			}
			else
			{
				result = Vector3.Normalize(this.parameters.scaledDirectionToForceFieldCenter);
			}
			return result;
		}

		// Token: 0x06006367 RID: 25447 RVA: 0x00419E78 File Offset: 0x00418078
		public override void OnDrawGizmosSelected()
		{
			if (base.enabled)
			{
				base.OnDrawGizmosSelected();
				float x = base.transform.lossyScale.x;
				float radius = this.arrivalRadius * x;
				float radius2 = this.arrivedRadius * x;
				Vector3 center = base.transform.position + this.center;
				Gizmos.color = Color.yellow;
				Gizmos.DrawWireSphere(center, radius);
				Gizmos.color = Color.red;
				Gizmos.DrawWireSphere(center, radius2);
			}
		}

		// Token: 0x0400589D RID: 22685
		[Header("ForceField Controls")]
		[Tooltip("Tether force based on linear inverse particle distance to force field center.")]
		public float arrivalRadius = 1f;

		// Token: 0x0400589E RID: 22686
		[Tooltip("Dead zone from force field center in which no additional force is applied.")]
		public float arrivedRadius = 0.5f;

		// Token: 0x0400589F RID: 22687
		private float float_4;

		// Token: 0x040058A0 RID: 22688
		private float float_5;
	}
}
