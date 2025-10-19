using System;

// Token: 0x020018A9 RID: 6313
public class GClass3104
{
	// Token: 0x0600C588 RID: 50568 RVA: 0x0054C9B0 File Offset: 0x0054ABB0
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}", new object[]
		{
			"KickEnabled",
			this.KickEnabled,
			"Threshold",
			this.Threshold,
			"TrackingSeconds",
			this.TrackingSeconds,
			"TrackingPauseSeconds",
			this.TrackingPauseSeconds
		});
	}

	// Token: 0x04009BB9 RID: 39865
	public bool KickEnabled;

	// Token: 0x04009BBA RID: 39866
	public int Threshold;

	// Token: 0x04009BBB RID: 39867
	public int TrackingSeconds;

	// Token: 0x04009BBC RID: 39868
	public int TrackingPauseSeconds;
}
