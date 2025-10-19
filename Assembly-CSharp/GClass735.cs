using System;
using UnityEngine;

// Token: 0x020005DA RID: 1498
public class GClass735<T> : IDisposable where T : IComparable<T>
{
	// Token: 0x060030F7 RID: 12535 RVA: 0x00197383 File Offset: 0x00195583
	public GClass735(LoggerClass logger, string logType, string logTypeValue, T badValue)
	{
		this.LoggerClass = logger;
		this.String_0 = logType;
		this.String_1 = logTypeValue;
		this.Gparam_0 = badValue;
	}

	// Token: 0x060030F8 RID: 12536 RVA: 0x00334F54 File Offset: 0x00333154
	public void Check(T value)
	{
		if (value.CompareTo(this.Gparam_0) >= 0)
		{
			if (this.Int_0 == 0)
			{
				this.Float_0 = Time.time;
			}
			this.Int_0++;
			if (value.CompareTo(this.Gparam_1) > 0)
			{
				this.Gparam_1 = value;
				return;
			}
		}
		else
		{
			this.method_0();
		}
	}

	// Token: 0x060030F9 RID: 12537 RVA: 0x00334FBC File Offset: 0x003331BC
	public void method_0()
	{
		if (this.Int_0 > 0)
		{
			this.LoggerClass.LogWarnFields(new object[]
			{
				this.String_0,
				this.String_1,
				"maxBadValue",
				this.Gparam_1,
				"count",
				this.Int_0,
				"durationTime",
				(Time.time - this.Float_0).ToString("F2"),
				"currentFrameNumber",
				Time.frameCount
			});
			this.Reset();
		}
	}

	// Token: 0x060030FA RID: 12538 RVA: 0x001973A8 File Offset: 0x001955A8
	public void Reset()
	{
		this.Int_0 = 0;
		this.Float_0 = 0f;
		this.Gparam_1 = default(T);
	}

	// Token: 0x060030FB RID: 12539 RVA: 0x001973C8 File Offset: 0x001955C8
	public void Dispose()
	{
		this.method_0();
	}

	// Token: 0x04002697 RID: 9879
	[NonSerialized]
	public LoggerClass LoggerClass;

	// Token: 0x04002698 RID: 9880
	[NonSerialized]
	public string String_0;

	// Token: 0x04002699 RID: 9881
	[NonSerialized]
	public string String_1;

	// Token: 0x0400269A RID: 9882
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400269B RID: 9883
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400269C RID: 9884
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400269D RID: 9885
	[NonSerialized]
	public T Gparam_1;
}
