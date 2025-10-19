using System;

// Token: 0x02001097 RID: 4247
public class GClass2070<T> where T : GInterface119
{
	// Token: 0x060084B3 RID: 33971 RVA: 0x001D0665 File Offset: 0x001CE865
	public GClass2070()
	{
		this.Gparam_0 = new T[2];
	}

	// Token: 0x060084B4 RID: 33972 RVA: 0x001D0679 File Offset: 0x001CE879
	public void Add(T message)
	{
		this.Gparam_0[1] = this.Gparam_0[0];
		this.Gparam_0[0] = message;
		this.Int_0++;
	}

	// Token: 0x060084B5 RID: 33973 RVA: 0x00489418 File Offset: 0x00487618
	public bool TryExtrapolate(float localTime, Func<T, T, float, T> interpolateFunc, out T snapshot)
	{
		snapshot = default(T);
		if (this.Int_0 < this.Gparam_0.Length)
		{
			return false;
		}
		double num = (double)localTime - this.Gparam_0[0].localTime;
		if (num > 0.25)
		{
			return false;
		}
		float num2 = (float)(num / (this.Gparam_0[0].remoteTime - this.Gparam_0[1].remoteTime)) * 0.9f;
		snapshot = interpolateFunc(this.Gparam_0[1], this.Gparam_0[0], 1f + num2);
		return true;
	}

	// Token: 0x04006ECF RID: 28367
	[NonSerialized]
	public const float Float_0 = 0.25f;

	// Token: 0x04006ED0 RID: 28368
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x04006ED1 RID: 28369
	[NonSerialized]
	public int Int_0;
}
