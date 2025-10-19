using System;

// Token: 0x02000D16 RID: 3350
public struct FloatQuantizerStruct
{
	// Token: 0x06006837 RID: 26679 RVA: 0x004286E4 File Offset: 0x004268E4
	public FloatQuantizerStruct(float min, float max, float resolution, bool checkBounds = false)
	{
		this.Min = min;
		this.Max = max;
		this.Resolution = resolution;
		this.CheckBounds = checkBounds;
		GClass1365.CalculateDataForQuantizing(this.Min, this.Max, this.Resolution, out this.Delta, out this.MaxIntegerValue, out this.BitsRequired);
	}

	// Token: 0x06006838 RID: 26680 RVA: 0x00428738 File Offset: 0x00426938
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}", new object[]
		{
			"Min",
			this.Min,
			"Max",
			this.Max,
			"Resolution",
			this.Resolution,
			"CheckBounds",
			this.CheckBounds
		});
	}

	// Token: 0x04005B98 RID: 23448
	public readonly float Min;

	// Token: 0x04005B99 RID: 23449
	public readonly float Max;

	// Token: 0x04005B9A RID: 23450
	public readonly float Resolution;

	// Token: 0x04005B9B RID: 23451
	public readonly int BitsRequired;

	// Token: 0x04005B9C RID: 23452
	public readonly float Delta;

	// Token: 0x04005B9D RID: 23453
	public readonly int MaxIntegerValue;

	// Token: 0x04005B9E RID: 23454
	public readonly bool CheckBounds;
}
