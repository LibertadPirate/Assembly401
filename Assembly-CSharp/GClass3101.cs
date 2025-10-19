using System;

// Token: 0x020018A6 RID: 6310
public class GClass3101
{
	// Token: 0x0600C582 RID: 50562 RVA: 0x001FA70E File Offset: 0x001F890E
	public void Set(float value)
	{
		this.value = value;
		this.averageValue = this.Gclass3103_0.Update(value);
	}

	// Token: 0x04009BAE RID: 39854
	public float value;

	// Token: 0x04009BAF RID: 39855
	public float averageValue;

	// Token: 0x04009BB0 RID: 39856
	[NonSerialized]
	public GClass3103 Gclass3103_0 = new GClass3103(8);
}
