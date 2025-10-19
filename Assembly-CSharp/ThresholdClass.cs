using System;
using System.Globalization;

// Token: 0x02000CCC RID: 3276
public class ThresholdClass : IDisposable
{
	// Token: 0x0600655E RID: 25950 RVA: 0x001BBD8C File Offset: 0x001B9F8C
	public ThresholdClass(ThresholdClass.EAnimatorValueType valueType)
	{
		this.ValueType = valueType;
	}

	// Token: 0x0600655F RID: 25951 RVA: 0x001BBD9B File Offset: 0x001B9F9B
	public float GetFloatValue()
	{
		if (this.ValueType == ThresholdClass.EAnimatorValueType.Float)
		{
			return this.Float_0;
		}
		return this.method_0();
	}

	// Token: 0x06006560 RID: 25952 RVA: 0x001BBDB3 File Offset: 0x001B9FB3
	public int GetIntValue()
	{
		if (this.ValueType == ThresholdClass.EAnimatorValueType.Int)
		{
			return this.Int_0;
		}
		return this.method_1();
	}

	// Token: 0x06006561 RID: 25953 RVA: 0x001BBDCA File Offset: 0x001B9FCA
	public bool GetBoolValue()
	{
		if (this.ValueType != ThresholdClass.EAnimatorValueType.Boolean)
		{
			if (this.ValueType != ThresholdClass.EAnimatorValueType.Trigger)
			{
				return this.method_2();
			}
		}
		return this.Bool_0;
	}

	// Token: 0x06006562 RID: 25954 RVA: 0x00420C10 File Offset: 0x0041EE10
	public string GetStringValue()
	{
		switch (this.ValueType)
		{
		case ThresholdClass.EAnimatorValueType.Int:
			return this.GetIntValue().ToString(CultureInfo.InvariantCulture);
		case ThresholdClass.EAnimatorValueType.Float:
			return this.GetFloatValue().ToString(CultureInfo.InvariantCulture);
		case ThresholdClass.EAnimatorValueType.Boolean:
		case ThresholdClass.EAnimatorValueType.Trigger:
			return this.GetBoolValue().ToString(CultureInfo.InvariantCulture);
		default:
			throw new ThresholdClass.GException9(string.Format("Can't create delegate for {0} type", this.ValueType));
		}
	}

	// Token: 0x06006563 RID: 25955 RVA: 0x001BBDED File Offset: 0x001B9FED
	public void SetValue(float value)
	{
		if (this.ValueType == ThresholdClass.EAnimatorValueType.Float)
		{
			if (Math.Abs(this.Float_0 - value) >= 1E-45f)
			{
				this.Float_0 = value;
				this.ValueChanged();
				return;
			}
		}
		else
		{
			this.method_3(value);
		}
	}

	// Token: 0x06006564 RID: 25956 RVA: 0x001BBE21 File Offset: 0x001BA021
	public void SetValue(int value)
	{
		if (this.ValueType == ThresholdClass.EAnimatorValueType.Int)
		{
			if (this.Int_0 != value)
			{
				this.Int_0 = value;
				this.ValueChanged();
				return;
			}
		}
		else
		{
			this.method_4(value);
		}
	}

	// Token: 0x06006565 RID: 25957 RVA: 0x001BBE49 File Offset: 0x001BA049
	public void SetValue(bool value)
	{
		if (this.ValueType != ThresholdClass.EAnimatorValueType.Boolean)
		{
			if (this.ValueType != ThresholdClass.EAnimatorValueType.Trigger)
			{
				this.method_5(value);
				return;
			}
		}
		if (this.Bool_0 != value)
		{
			this.Bool_0 = value;
			this.ValueChanged();
			return;
		}
	}

	// Token: 0x06006566 RID: 25958 RVA: 0x00420C90 File Offset: 0x0041EE90
	public void SetValue(string value)
	{
		switch (this.ValueType)
		{
		case ThresholdClass.EAnimatorValueType.Int:
			this.SetValue(int.Parse(value));
			return;
		case ThresholdClass.EAnimatorValueType.Float:
			this.SetValue(float.Parse(value, CultureInfo.InvariantCulture));
			return;
		case ThresholdClass.EAnimatorValueType.Boolean:
		case ThresholdClass.EAnimatorValueType.Trigger:
			this.SetValue(bool.Parse(value));
			return;
		default:
			throw new ThresholdClass.GException9(string.Format("Can't create delegate for {0} type", this.ValueType));
		}
	}

	// Token: 0x06006567 RID: 25959 RVA: 0x001BBE7F File Offset: 0x001BA07F
	public virtual void ValueChanged()
	{
	}

	// Token: 0x06006568 RID: 25960 RVA: 0x001BBE81 File Offset: 0x001BA081
	public float method_0()
	{
		return 0f;
	}

	// Token: 0x06006569 RID: 25961 RVA: 0x001BBE88 File Offset: 0x001BA088
	public int method_1()
	{
		return 0;
	}

	// Token: 0x0600656A RID: 25962 RVA: 0x001BBE8B File Offset: 0x001BA08B
	public bool method_2()
	{
		return false;
	}

	// Token: 0x0600656B RID: 25963 RVA: 0x001BBE8E File Offset: 0x001BA08E
	public void method_3(float value)
	{
	}

	// Token: 0x0600656C RID: 25964 RVA: 0x001BBE90 File Offset: 0x001BA090
	public void method_4(int value)
	{
	}

	// Token: 0x0600656D RID: 25965 RVA: 0x001BBE92 File Offset: 0x001BA092
	public void method_5(bool value)
	{
	}

	// Token: 0x0600656E RID: 25966 RVA: 0x001BBE94 File Offset: 0x001BA094
	public override string ToString()
	{
		return string.Format("{0}:'{1}'", this.ValueType, this.GetStringValue());
	}

	// Token: 0x0600656F RID: 25967 RVA: 0x001BBEB1 File Offset: 0x001BA0B1
	public virtual void Dispose(bool disposing)
	{
	}

	// Token: 0x06006570 RID: 25968 RVA: 0x001BBEB3 File Offset: 0x001BA0B3
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0400595D RID: 22877
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400595E RID: 22878
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400595F RID: 22879
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005960 RID: 22880
	public readonly ThresholdClass.EAnimatorValueType ValueType;

	// Token: 0x02002763 RID: 10083
	public class GException9 : Exception
	{
		// Token: 0x06011C35 RID: 72757 RVA: 0x00238DA0 File Offset: 0x00236FA0
		public GException9()
		{
		}

		// Token: 0x06011C36 RID: 72758 RVA: 0x00238DA8 File Offset: 0x00236FA8
		public GException9(string message) : base(message)
		{
		}
	}

	// Token: 0x02002764 RID: 10084
	public enum EAnimatorValueType
	{
		// Token: 0x0400E486 RID: 58502
		Undefined = -1,
		// Token: 0x0400E487 RID: 58503
		Int,
		// Token: 0x0400E488 RID: 58504
		Float,
		// Token: 0x0400E489 RID: 58505
		Boolean,
		// Token: 0x0400E48A RID: 58506
		Trigger
	}
}
