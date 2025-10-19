using System;

// Token: 0x02000CBE RID: 3262
public class GClass1303<T> : GClass1302<T, T>
{
	// Token: 0x0600651C RID: 25884 RVA: 0x001BB87C File Offset: 0x001B9A7C
	public GClass1303(GInterface120<T> interpolationStrategy, int queueSize) : base(interpolationStrategy, queueSize)
	{
	}

	// Token: 0x0600651D RID: 25885 RVA: 0x001BB886 File Offset: 0x001B9A86
	public override T GetValueShortData(int index)
	{
		return this.GetTimeStampedValue(index).Value;
	}
}
