using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020016C6 RID: 5830
public class GClass2787 : GInterface315
{
	// Token: 0x17001D39 RID: 7481
	// (get) Token: 0x0600B761 RID: 46945 RVA: 0x001F09E1 File Offset: 0x001EEBE1
	public GInterface313 KinematicModel
	{
		get
		{
			return this.Ginterface313_0;
		}
	}

	// Token: 0x17001D3A RID: 7482
	// (get) Token: 0x0600B762 RID: 46946 RVA: 0x001F09E9 File Offset: 0x001EEBE9
	public GInterface314 CollisionCalculatorModel
	{
		get
		{
			return this.Ginterface314_0;
		}
	}

	// Token: 0x0600B763 RID: 46947 RVA: 0x00523B24 File Offset: 0x00521D24
	public GClass2787(Transform playerTransform, Func<Vector2> directionGetter, Func<float> handsToBodyAngleGetter, Func<float> actualLinearVelocity)
	{
		this.Transform_0 = playerTransform;
		this.Func_0 = directionGetter;
		this.Func_1 = handsToBodyAngleGetter;
		this.Func_2 = actualLinearVelocity;
		this.Ginterface313_0 = new GClass2784(this.Transform_0, this.Func_0);
		this.Ginterface314_0 = new GClass2786(this.Func_0, new Func<Vector3>(this.method_0), this.Func_1, this.Func_2);
	}

	// Token: 0x0600B764 RID: 46948 RVA: 0x001F09F1 File Offset: 0x001EEBF1
	[CompilerGenerated]
	public Vector3 method_0()
	{
		return this.Ginterface313_0.Velocity;
	}

	// Token: 0x040092D2 RID: 37586
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x040092D3 RID: 37587
	[NonSerialized]
	public Func<Vector2> Func_0;

	// Token: 0x040092D4 RID: 37588
	[NonSerialized]
	public Func<float> Func_1;

	// Token: 0x040092D5 RID: 37589
	[NonSerialized]
	public Func<float> Func_2;

	// Token: 0x040092D6 RID: 37590
	[NonSerialized]
	public GInterface313 Ginterface313_0;

	// Token: 0x040092D7 RID: 37591
	[NonSerialized]
	public GInterface314 Ginterface314_0;
}
