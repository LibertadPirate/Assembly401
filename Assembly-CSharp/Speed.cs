using System;

// Token: 0x0200060D RID: 1549
[Obsolete]
[Serializable]
public class Speed
{
	// Token: 0x060033F9 RID: 13305 RVA: 0x00199350 File Offset: 0x00197550
	public Speed(float forward, float side, float backward)
	{
		this.Forward = forward;
		this.Side = side;
		this.Backward = backward;
	}

	// Token: 0x060033FA RID: 13306 RVA: 0x0019936D File Offset: 0x0019756D
	public static Speed operator *(Speed speed, float multiplier)
	{
		return new Speed(speed.Forward * multiplier, speed.Side * multiplier, speed.Backward * multiplier);
	}

	// Token: 0x04002854 RID: 10324
	public float Forward;

	// Token: 0x04002855 RID: 10325
	public float Side;

	// Token: 0x04002856 RID: 10326
	public float Backward;
}
