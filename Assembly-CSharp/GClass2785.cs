using System;
using EFT.ObstacleCollision;
using UnityEngine;

// Token: 0x020016C2 RID: 5826
public class GClass2785 : IObstacleCollisionFacade
{
	// Token: 0x0600B74A RID: 46922 RVA: 0x005239AC File Offset: 0x00521BAC
	public GClass2785(Transform playerTransform, Func<float> actualLinearVelicityGetter, Func<Vector2> directionGetter, Func<float> handsToBodyAngleGetter)
	{
		this.Transform_0 = playerTransform;
		this.Func_1 = directionGetter;
		this.Func_2 = handsToBodyAngleGetter;
		this.Func_0 = actualLinearVelicityGetter;
		this.Gclass2790_0 = new GClass2790(this.Transform_0, this.Func_1, this.Func_2, this.Func_0);
	}

	// Token: 0x0600B74B RID: 46923 RVA: 0x001F093B File Offset: 0x001EEB3B
	public bool CanMove()
	{
		return this.Gclass2790_0.CanMove();
	}

	// Token: 0x0600B74C RID: 46924 RVA: 0x001F0948 File Offset: 0x001EEB48
	public void RecalculateCollision(float velocityThreshold)
	{
		this.Gclass2790_0.RecalculateCollision(velocityThreshold);
	}

	// Token: 0x0600B74D RID: 46925 RVA: 0x001F0956 File Offset: 0x001EEB56
	public void Tick()
	{
		this.Func_1();
		this.Gclass2790_0.Tick();
	}

	// Token: 0x0600B74E RID: 46926 RVA: 0x001F096F File Offset: 0x001EEB6F
	public void Reset()
	{
		this.Gclass2790_0.Reset();
	}

	// Token: 0x0600B74F RID: 46927 RVA: 0x001F097C File Offset: 0x001EEB7C
	public void Dispose()
	{
	}

	// Token: 0x040092C2 RID: 37570
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x040092C3 RID: 37571
	[NonSerialized]
	public Func<float> Func_0;

	// Token: 0x040092C4 RID: 37572
	[NonSerialized]
	public Func<Vector2> Func_1;

	// Token: 0x040092C5 RID: 37573
	[NonSerialized]
	public Func<float> Func_2;

	// Token: 0x040092C6 RID: 37574
	[NonSerialized]
	public GClass2790 Gclass2790_0;
}
