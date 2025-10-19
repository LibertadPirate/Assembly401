using System;
using UnityEngine;

// Token: 0x020016CA RID: 5834
public class GClass2790
{
	// Token: 0x0600B770 RID: 46960 RVA: 0x00523B94 File Offset: 0x00521D94
	public GClass2790(Transform playerTransform, Func<Vector2> directionGetter, Func<float> handsToBodyAngle, Func<float> actualLinearVelicityGetter)
	{
		this.Transform_0 = playerTransform;
		this.Func_0 = directionGetter;
		this.Func_1 = handsToBodyAngle;
		this.Func_2 = actualLinearVelicityGetter;
		this.Ginterface315_0 = new GClass2787(this.Transform_0, this.Func_0, this.Func_1, this.Func_2);
		this.Gclass2789_0 = new GClass2789(this.Ginterface315_0.KinematicModel);
		this.Gclass2788_0 = new GClass2788(this.Ginterface315_0.CollisionCalculatorModel);
	}

	// Token: 0x17001D3F RID: 7487
	// (get) Token: 0x0600B771 RID: 46961 RVA: 0x001F0A78 File Offset: 0x001EEC78
	public GClass2789 KinematicController
	{
		get
		{
			return this.Gclass2789_0;
		}
	}

	// Token: 0x0600B772 RID: 46962 RVA: 0x001F0A80 File Offset: 0x001EEC80
	public void Tick()
	{
		this.Gclass2789_0.Tick();
		this.Gclass2788_0.Tick();
	}

	// Token: 0x0600B773 RID: 46963 RVA: 0x001F0A98 File Offset: 0x001EEC98
	public void RecalculateCollision(float velocityThreshold)
	{
		this.Gclass2788_0.Recalculate(velocityThreshold);
	}

	// Token: 0x0600B774 RID: 46964 RVA: 0x001F0AA6 File Offset: 0x001EECA6
	public bool CanMove()
	{
		return this.Gclass2788_0.CanMove();
	}

	// Token: 0x0600B775 RID: 46965 RVA: 0x001F0AB3 File Offset: 0x001EECB3
	public void Reset()
	{
		this.Gclass2788_0.Reset();
	}

	// Token: 0x040092DA RID: 37594
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x040092DB RID: 37595
	[NonSerialized]
	public Func<Vector2> Func_0;

	// Token: 0x040092DC RID: 37596
	[NonSerialized]
	public Func<float> Func_1;

	// Token: 0x040092DD RID: 37597
	[NonSerialized]
	public Func<float> Func_2;

	// Token: 0x040092DE RID: 37598
	[NonSerialized]
	public GInterface315 Ginterface315_0;

	// Token: 0x040092DF RID: 37599
	[NonSerialized]
	public GClass2789 Gclass2789_0;

	// Token: 0x040092E0 RID: 37600
	[NonSerialized]
	public GClass2788 Gclass2788_0;
}
