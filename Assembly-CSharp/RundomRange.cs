using System;

// Token: 0x020008D4 RID: 2260
[Serializable]
public class RundomRange
{
	// Token: 0x06004940 RID: 18752 RVA: 0x001A892B File Offset: 0x001A6B2B
	public void Init()
	{
		this.Random = (this.Range > float.Epsilon);
	}

	// Token: 0x17000ADB RID: 2779
	// (get) Token: 0x06004941 RID: 18753 RVA: 0x001A8940 File Offset: 0x001A6B40
	public float Value
	{
		get
		{
			if (!this.Random)
			{
				return this.Min;
			}
			return this.Min + GClass2608.Float() * this.Range;
		}
	}

	// Token: 0x04003EE5 RID: 16101
	public float Min;

	// Token: 0x04003EE6 RID: 16102
	public float Range;

	// Token: 0x04003EE7 RID: 16103
	[NonSerialized]
	public bool Random;
}
