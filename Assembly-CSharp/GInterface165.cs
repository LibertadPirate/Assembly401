using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000F2E RID: 3886
public interface GInterface165
{
	// Token: 0x1700117C RID: 4476
	// (get) Token: 0x060079A7 RID: 31143
	float StartSpeed { get; }

	// Token: 0x1700117D RID: 4477
	// (get) Token: 0x060079A8 RID: 31144
	float Weight { get; }

	// Token: 0x1700117E RID: 4478
	// (get) Token: 0x060079A9 RID: 31145
	float Drag { get; }

	// Token: 0x1700117F RID: 4479
	// (get) Token: 0x060079AA RID: 31146
	ICollection<MeshRenderer> MeshRenderers { get; }

	// Token: 0x17001180 RID: 4480
	// (get) Token: 0x060079AB RID: 31147
	Collider SelfCollider { get; }

	// Token: 0x17001181 RID: 4481
	// (get) Token: 0x060079AC RID: 31148
	Rigidbody Rigidbody { get; }

	// Token: 0x17001182 RID: 4482
	// (get) Token: 0x060079AD RID: 31149
	Material ExplosionParticleMaterial { get; }
}
