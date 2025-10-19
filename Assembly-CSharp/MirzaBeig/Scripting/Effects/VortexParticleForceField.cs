using System;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C8C RID: 3212
	[AddComponentMenu("Effects/Particle Force Fields/Vortex Particle Force Field")]
	public class VortexParticleForceField : ParticleForceField
	{
		// Token: 0x06006388 RID: 25480 RVA: 0x001BA50A File Offset: 0x001B870A
		public override void Awake()
		{
			base.Awake();
		}

		// Token: 0x06006389 RID: 25481 RVA: 0x001BA512 File Offset: 0x001B8712
		public override void Start()
		{
			base.Start();
		}

		// Token: 0x0600638A RID: 25482 RVA: 0x001BA51A File Offset: 0x001B871A
		public override void Update()
		{
			base.Update();
		}

		// Token: 0x0600638B RID: 25483 RVA: 0x001BA522 File Offset: 0x001B8722
		public override void LateUpdate()
		{
			base.LateUpdate();
		}

		// Token: 0x0600638C RID: 25484 RVA: 0x001BA52A File Offset: 0x001B872A
		public void method_0()
		{
			this.vector3_1 = Quaternion.Euler(this.axisOfRotationOffset) * base.transform.up;
		}

		// Token: 0x0600638D RID: 25485 RVA: 0x001BA54D File Offset: 0x001B874D
		public override void PerParticleSystemSetup()
		{
			this.method_0();
		}

		// Token: 0x0600638E RID: 25486 RVA: 0x001BA555 File Offset: 0x001B8755
		public override Vector3 GetForce()
		{
			return Vector3.Normalize(Vector3.Cross(this.vector3_1, this.parameters.scaledDirectionToForceFieldCenter));
		}

		// Token: 0x0600638F RID: 25487 RVA: 0x0041C48C File Offset: 0x0041A68C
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
				Vector3 vector = base.transform.position + this.center;
				Gizmos.DrawLine(vector, vector + a * base.scaledRadius);
			}
		}

		// Token: 0x040058C4 RID: 22724
		private Vector3 vector3_1;

		// Token: 0x040058C5 RID: 22725
		[Header("ForceField Controls")]
		[Tooltip("Internal offset for the axis of rotation.\n\nUseful if the force field and particle system are on the same game object, and you need a seperate rotation for the system, and the affector, but don't want to make the two different game objects.")]
		public Vector3 axisOfRotationOffset = Vector3.zero;
	}
}
