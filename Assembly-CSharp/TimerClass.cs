using System;
using UnityEngine;

// Token: 0x02000677 RID: 1655
public class TimerClass
{
	// Token: 0x06003722 RID: 14114 RVA: 0x0019B688 File Offset: 0x00199888
	public TimerClass(bool instantStart = false)
	{
		if (instantStart)
		{
			this.Start(0f);
		}
	}

	// Token: 0x06003723 RID: 14115 RVA: 0x0019B6B4 File Offset: 0x001998B4
	public void Start(float startTime = 0f)
	{
		this._startTime = UnityEngine.Time.realtimeSinceStartup - startTime;
		this.Float_0 = -1f;
	}

	// Token: 0x06003724 RID: 14116 RVA: 0x0019B6CE File Offset: 0x001998CE
	public void Stop()
	{
		this._startTime = -1f;
	}

	// Token: 0x06003725 RID: 14117 RVA: 0x0019B6DB File Offset: 0x001998DB
	public void SetPause(bool pause)
	{
		if (pause)
		{
			this.Float_0 = UnityEngine.Time.realtimeSinceStartup;
			return;
		}
		this.Start(this.Time);
	}

	// Token: 0x17000922 RID: 2338
	// (get) Token: 0x06003726 RID: 14118 RVA: 0x0019B6F8 File Offset: 0x001998F8
	public float Time
	{
		get
		{
			if (this._startTime < 0f)
			{
				return 0f;
			}
			if (this.Float_0 >= 0f)
			{
				return this.Float_0 - this._startTime;
			}
			return UnityEngine.Time.realtimeSinceStartup - this._startTime;
		}
	}

	// Token: 0x17000923 RID: 2339
	// (get) Token: 0x06003727 RID: 14119 RVA: 0x0019B734 File Offset: 0x00199934
	public bool IsStarted
	{
		get
		{
			return this._startTime >= 0f;
		}
	}

	// Token: 0x17000924 RID: 2340
	// (get) Token: 0x06003728 RID: 14120 RVA: 0x0019B746 File Offset: 0x00199946
	public bool IsPaused
	{
		get
		{
			return this.Float_0 >= 0f;
		}
	}

	// Token: 0x04002BCE RID: 11214
	public float _startTime = -1f;

	// Token: 0x04002BCF RID: 11215
	[NonSerialized]
	public float Float_0 = -1f;
}
