using System;

// Token: 0x020017AC RID: 6060
public class GClass2979
{
	// Token: 0x0600BF81 RID: 49025 RVA: 0x001F6F45 File Offset: 0x001F5145
	public GClass2979()
	{
		this.DateTime_0 = DateTime.Now;
	}

	// Token: 0x0600BF82 RID: 49026 RVA: 0x0053A1B4 File Offset: 0x005383B4
	public void OnTick()
	{
		DateTime now = DateTime.Now;
		TimeSpan timeSpan = now - this.DateTime_0;
		this._maximumTime = Math.Max(this._maximumTime, timeSpan.TotalMilliseconds);
		this.DateTime_0 = now;
	}

	// Token: 0x0600BF83 RID: 49027 RVA: 0x001F6F58 File Offset: 0x001F5158
	public double Max()
	{
		return this._maximumTime;
	}

	// Token: 0x0600BF84 RID: 49028 RVA: 0x001F6F60 File Offset: 0x001F5160
	public void Clear()
	{
		this._maximumTime = 0.0;
	}

	// Token: 0x04009859 RID: 39001
	[NonSerialized]
	public DateTime DateTime_0;

	// Token: 0x0400985A RID: 39002
	public double _maximumTime;
}
