using System;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000313 RID: 787
public abstract class GClass65 : GClass62
{
	// Token: 0x170004B2 RID: 1202
	// (get) Token: 0x0600183B RID: 6203 RVA: 0x00186325 File Offset: 0x00184525
	// (set) Token: 0x0600183C RID: 6204 RVA: 0x0018632D File Offset: 0x0018452D
	public GClass435 GClass435_0 { get; set; }

	// Token: 0x0600183D RID: 6205 RVA: 0x00186336 File Offset: 0x00184536
	public GClass65([NotNull] BotOwner owner, int priority) : base(owner, priority)
	{
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x002CE2D8 File Offset: 0x002CC4D8
	public void SetBoss(GClass435 gluhar)
	{
		this.GClass435_0 = gluhar;
		if (this.GClass435_0.HaveTrainInfo)
		{
			Vector3 vector = this.GClass435_0.TrainBounds.Collider.center + this.GClass435_0.TrainBounds.transform.position;
			Vector3 vector2 = vector - this.GClass435_0.TrainBounds.Collider.size * 0.3f;
			Vector3 vector3 = vector + this.GClass435_0.TrainBounds.Collider.size * 0.3f;
			float x = GClass856.Random(vector2.x, vector3.x);
			float z = GClass856.Random(vector2.z, vector3.z);
			this.Vector3_1 = new Vector3(x, vector.y, z);
		}
	}

	// Token: 0x04001152 RID: 4434
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_1;

	// Token: 0x04001153 RID: 4435
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04001154 RID: 4436
	[NonSerialized]
	public float Float_7;

	// Token: 0x04001155 RID: 4437
	[CompilerGenerated]
	[NonSerialized]
	public GClass435 Gclass435_0;
}
