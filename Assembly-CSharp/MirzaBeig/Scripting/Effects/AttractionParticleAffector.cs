using System;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C80 RID: 3200
	public class AttractionParticleAffector : ParticleAffector
	{
		// Token: 0x0600631E RID: 25374 RVA: 0x001BA14A File Offset: 0x001B834A
		public override void Awake()
		{
			base.Awake();
		}

		// Token: 0x0600631F RID: 25375 RVA: 0x001BA152 File Offset: 0x001B8352
		public override void Start()
		{
			base.Start();
		}

		// Token: 0x06006320 RID: 25376 RVA: 0x001BA15A File Offset: 0x001B835A
		public override void Update()
		{
			base.Update();
		}

		// Token: 0x06006321 RID: 25377 RVA: 0x004166E0 File Offset: 0x004148E0
		public override void LateUpdate()
		{
			float x = base.transform.lossyScale.x;
			this.float_4 = this.arrivalRadius * this.arrivalRadius * x;
			this.float_5 = this.arrivedRadius * this.arrivedRadius * x;
			base.LateUpdate();
		}

		// Token: 0x06006322 RID: 25378 RVA: 0x00416730 File Offset: 0x00414930
		public override Vector3 GetForce()
		{
			Vector3 result;
			if (this.parameters.distanceToAffectorCenterSqr < this.float_5)
			{
				result.x = 0f;
				result.y = 0f;
				result.z = 0f;
			}
			else if (this.parameters.distanceToAffectorCenterSqr < this.float_4)
			{
				float d = 1f - this.parameters.distanceToAffectorCenterSqr / this.float_4;
				result = Vector3.Normalize(this.parameters.scaledDirectionToAffectorCenter) * d;
			}
			else
			{
				result = Vector3.Normalize(this.parameters.scaledDirectionToAffectorCenter);
			}
			return result;
		}

		// Token: 0x06006323 RID: 25379 RVA: 0x004167D0 File Offset: 0x004149D0
		public override void OnDrawGizmosSelected()
		{
			if (base.enabled)
			{
				base.OnDrawGizmosSelected();
				float x = base.transform.lossyScale.x;
				float radius = this.arrivalRadius * x;
				float radius2 = this.arrivedRadius * x;
				Vector3 center = base.transform.position + this.offset;
				Gizmos.color = Color.yellow;
				Gizmos.DrawWireSphere(center, radius);
				Gizmos.color = Color.red;
				Gizmos.DrawWireSphere(center, radius2);
			}
		}

		// Token: 0x04005845 RID: 22597
		[Header("Affector Controls")]
		public float arrivalRadius = 1f;

		// Token: 0x04005846 RID: 22598
		public float arrivedRadius = 0.5f;

		// Token: 0x04005847 RID: 22599
		private float float_4;

		// Token: 0x04005848 RID: 22600
		private float float_5;
	}
}
