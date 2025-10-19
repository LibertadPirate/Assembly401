using System;
using System.Threading;
using EFT;
using UnityEngine;

// Token: 0x020018AB RID: 6315
public class GClass3106
{
	// Token: 0x17001F73 RID: 8051
	// (set) Token: 0x0600C58C RID: 50572 RVA: 0x001FA7B7 File Offset: 0x001F89B7
	public bool Started
	{
		set
		{
			this.Class2275_0.Boolean_0 = value;
			this.Class2275_1.Boolean_0 = value;
		}
	}

	// Token: 0x0600C58D RID: 50573 RVA: 0x001FA7D1 File Offset: 0x001F89D1
	public GClass3106(GClass3071 connection, GClass3105 networkQualityParams, GClass3106.GDelegate78 callback)
	{
		this.Gclass3071_0 = connection;
		this.Class2275_0 = new Class2275(networkQualityParams.Ping, null);
		this.Class2275_1 = new Class2275(networkQualityParams.Loss, null);
		this.Gdelegate78_0 = callback;
	}

	// Token: 0x0600C58E RID: 50574 RVA: 0x0054CA28 File Offset: 0x0054AC28
	public void ManualUpdate(float time)
	{
		GStruct420 statistics = this.Gclass3071_0.GetStatistics();
		int rtt = Mathf.RoundToInt(statistics.Rtt);
		int loss = Mathf.RoundToInt(statistics.Lose * 100f);
		this.method_0(time, rtt, loss);
	}

	// Token: 0x0600C58F RID: 50575 RVA: 0x0054CA68 File Offset: 0x0054AC68
	public void method_0(float time, int rtt, int loss)
	{
		Class2275 class2275_ = this.Class2275_0;
		Class2275.Class2276 @class = (class2275_ != null) ? class2275_.Update(time, rtt) : null;
		Class2275 class2275_2 = this.Class2275_0;
		GClass3104 networkQualityParam = (class2275_2 != null) ? class2275_2.NetworkQualityParam : null;
		EDisconnectionCode edisconnectionCode = EDisconnectionCode.BAD_RTT;
		if (@class == null)
		{
			Class2275 class2275_3 = this.Class2275_1;
			@class = ((class2275_3 != null) ? class2275_3.Update(time, loss) : null);
			if (@class == null)
			{
				return;
			}
			Class2275 class2275_4 = this.Class2275_1;
			networkQualityParam = ((class2275_4 != null) ? class2275_4.NetworkQualityParam : null);
			edisconnectionCode = EDisconnectionCode.HIGH_PACKETS_LOSS;
		}
		if (this.Class2275_0 != null)
		{
			this.Class2275_0.Boolean_0 = false;
		}
		if (this.Class2275_1 != null)
		{
			this.Class2275_1.Boolean_0 = false;
		}
		float num = time - @class.Time;
		Debug.LogError(string.Format("Bad network quality detected. Connection host:{0} connectionId:{1} disconnectionCode:{2} now:{3} kick.time:{4} period:{5}", new object[]
		{
			this.Gclass3071_0.HostIndex,
			this.Gclass3071_0.ConnectionIndex,
			edisconnectionCode,
			time,
			@class.Time,
			num
		}));
		GClass3106.GDelegate78 gdelegate = Interlocked.Exchange<GClass3106.GDelegate78>(ref this.Gdelegate78_0, null);
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(networkQualityParam, edisconnectionCode, @class.Time, num);
	}

	// Token: 0x04009BBF RID: 39871
	[NonSerialized]
	public GClass3071 Gclass3071_0;

	// Token: 0x04009BC0 RID: 39872
	[NonSerialized]
	public GClass3106.GDelegate78 Gdelegate78_0;

	// Token: 0x04009BC1 RID: 39873
	[NonSerialized]
	public Class2275 Class2275_0;

	// Token: 0x04009BC2 RID: 39874
	[NonSerialized]
	public Class2275 Class2275_1;

	// Token: 0x020030CF RID: 12495
	// (Invoke) Token: 0x06013DAF RID: 81327
	public delegate void GDelegate78(GClass3104 networkQualityParam, EDisconnectionCode disconnectionCode, float time, float period);
}
