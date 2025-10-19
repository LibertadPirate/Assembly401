using System;
using System.Runtime.CompilerServices;

// Token: 0x020018AC RID: 6316
public class Class2275
{
	// Token: 0x17001F74 RID: 8052
	// (get) Token: 0x0600C590 RID: 50576 RVA: 0x001FA80B File Offset: 0x001F8A0B
	public GClass3104 NetworkQualityParam
	{
		get
		{
			return this.Gclass3104_0;
		}
	}

	// Token: 0x0600C591 RID: 50577 RVA: 0x001FA813 File Offset: 0x001F8A13
	public Class2275(GClass3104 networkQualityParams, Class2275.Class2277 core = null)
	{
		this.Gclass3104_0 = networkQualityParams;
		this.Class2277_0 = (core ?? new Class2275.Class2277());
	}

	// Token: 0x17001F75 RID: 8053
	// (get) Token: 0x0600C592 RID: 50578 RVA: 0x001FA832 File Offset: 0x001F8A32
	// (set) Token: 0x0600C593 RID: 50579 RVA: 0x001FA83F File Offset: 0x001F8A3F
	public float? Nullable_0
	{
		get
		{
			return this.Class2277_0.TrackingTimer;
		}
		set
		{
			this.Class2277_0.TrackingTimer = value;
		}
	}

	// Token: 0x17001F76 RID: 8054
	// (get) Token: 0x0600C594 RID: 50580 RVA: 0x001FA84D File Offset: 0x001F8A4D
	// (set) Token: 0x0600C595 RID: 50581 RVA: 0x001FA85A File Offset: 0x001F8A5A
	public float? Nullable_1
	{
		get
		{
			return this.Class2277_0.KickTimer;
		}
		set
		{
			this.Class2277_0.KickTimer = value;
		}
	}

	// Token: 0x17001F77 RID: 8055
	// (get) Token: 0x0600C596 RID: 50582 RVA: 0x001FA868 File Offset: 0x001F8A68
	// (set) Token: 0x0600C597 RID: 50583 RVA: 0x001FA875 File Offset: 0x001F8A75
	public float? Nullable_2
	{
		get
		{
			return this.Class2277_0.PauseTimer;
		}
		set
		{
			this.Class2277_0.PauseTimer = value;
		}
	}

	// Token: 0x17001F78 RID: 8056
	// (get) Token: 0x0600C598 RID: 50584 RVA: 0x001FA883 File Offset: 0x001F8A83
	// (set) Token: 0x0600C599 RID: 50585 RVA: 0x001FA890 File Offset: 0x001F8A90
	public float Single_0
	{
		get
		{
			return this.Class2277_0.Pause;
		}
		set
		{
			this.Class2277_0.Pause = value;
		}
	}

	// Token: 0x17001F79 RID: 8057
	// (get) Token: 0x0600C59A RID: 50586 RVA: 0x001FA89E File Offset: 0x001F8A9E
	// (set) Token: 0x0600C59B RID: 50587 RVA: 0x0054CB88 File Offset: 0x0054AD88
	public bool Boolean_0
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			if (value == this.Bool_0)
			{
				return;
			}
			this.Bool_0 = value;
			this.Nullable_1 = null;
			this.Nullable_2 = null;
			this.Nullable_0 = null;
		}
	}

	// Token: 0x0600C59C RID: 50588 RVA: 0x001FA8A6 File Offset: 0x001F8AA6
	public Class2275.Class2276 Update(float now, int rtt)
	{
		if (!this.Boolean_0)
		{
			return null;
		}
		if (rtt > this.Gclass3104_0.Threshold)
		{
			return this.method_0(now);
		}
		this.method_1(now);
		return null;
	}

	// Token: 0x0600C59D RID: 50589 RVA: 0x0054CBD4 File Offset: 0x0054ADD4
	public Class2275.Class2276 method_0(float now)
	{
		if (this.Nullable_1 == null)
		{
			this.Nullable_1 = new float?(now);
			this.Nullable_0 = new float?(now);
			return null;
		}
		if (this.Nullable_2 != null)
		{
			this.Nullable_1 += this.Single_0;
			this.Nullable_2 = null;
			this.Single_0 = 0f;
		}
		if (now - this.Nullable_1.Value <= (float)this.Gclass3104_0.TrackingSeconds)
		{
			return null;
		}
		return new Class2275.Class2276
		{
			Time = (this.Nullable_0 ?? this.Nullable_1.GetValueOrDefault())
		};
	}

	// Token: 0x0600C59E RID: 50590 RVA: 0x0054CCC0 File Offset: 0x0054AEC0
	public void method_1(float now)
	{
		if (this.Nullable_1 == null)
		{
			return;
		}
		if (this.Nullable_2 == null)
		{
			this.Nullable_2 = new float?(now);
			this.Single_0 = 0f;
			return;
		}
		this.Single_0 = now - this.Nullable_2.Value;
		if (this.Single_0 < (float)this.Gclass3104_0.TrackingPauseSeconds)
		{
			return;
		}
		this.Single_0 = 0f;
		this.Nullable_2 = null;
		this.Nullable_1 = null;
		this.Nullable_0 = null;
	}

	// Token: 0x04009BC3 RID: 39875
	[NonSerialized]
	public GClass3104 Gclass3104_0;

	// Token: 0x04009BC4 RID: 39876
	[NonSerialized]
	public Class2275.Class2277 Class2277_0;

	// Token: 0x04009BC5 RID: 39877
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x020030D0 RID: 12496
	public class Class2276
	{
		// Token: 0x1700321C RID: 12828
		// (get) Token: 0x06013DB2 RID: 81330 RVA: 0x0024FA0C File Offset: 0x0024DC0C
		// (set) Token: 0x06013DB3 RID: 81331 RVA: 0x0024FA14 File Offset: 0x0024DC14
		public float Time { get; set; }

		// Token: 0x04010915 RID: 67861
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;
	}

	// Token: 0x020030D1 RID: 12497
	public class Class2277
	{
		// Token: 0x04010916 RID: 67862
		public float? TrackingTimer;

		// Token: 0x04010917 RID: 67863
		public float? KickTimer;

		// Token: 0x04010918 RID: 67864
		public float? PauseTimer;

		// Token: 0x04010919 RID: 67865
		public float Pause;
	}
}
