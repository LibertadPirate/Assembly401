using System;

// Token: 0x02000CC6 RID: 3270
public readonly struct GStruct131<T>
{
	// Token: 0x0600653D RID: 25917 RVA: 0x001BBB5C File Offset: 0x001B9D5C
	public GStruct131(TimeRangeInfoStruct timeInfo, T value)
	{
		this.TimeInfo = timeInfo;
		this.Value = value;
	}

	// Token: 0x0600653E RID: 25918 RVA: 0x001BBB6C File Offset: 0x001B9D6C
	public override string ToString()
	{
		return string.Format("Time: {0}, Value: {1}", this.TimeInfo, this.Value);
	}

	// Token: 0x04005950 RID: 22864
	public readonly TimeRangeInfoStruct TimeInfo;

	// Token: 0x04005951 RID: 22865
	public readonly T Value;
}
