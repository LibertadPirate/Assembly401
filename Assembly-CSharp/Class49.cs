using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000033 RID: 51
[CompilerGenerated]
public class Class49<T, U, V, W>
{
	// Token: 0x1700007A RID: 122
	// (get) Token: 0x0600013E RID: 318 RVA: 0x00176108 File Offset: 0x00174308
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700007B RID: 123
	// (get) Token: 0x0600013F RID: 319 RVA: 0x00176110 File Offset: 0x00174310
	public U offerId
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x06000140 RID: 320 RVA: 0x00176118 File Offset: 0x00174318
	public V priority
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x06000141 RID: 321 RVA: 0x00176120 File Offset: 0x00174320
	public W renewalTime
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00176128 File Offset: 0x00174328
	[DebuggerHidden]
	public Class49(T Action, U offerId, V priority, W renewalTime)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = offerId;
		this.Gparam_2 = priority;
		this.Gparam_3 = renewalTime;
	}

	// Token: 0x06000143 RID: 323 RVA: 0x0026D6CC File Offset: 0x0026B8CC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class49<T, U, V, W> @class = value as Class49<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x06000144 RID: 324 RVA: 0x0026D74C File Offset: 0x0026B94C
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((-1850310950 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x06000145 RID: 325 RVA: 0x0026D7B4 File Offset: 0x0026B9B4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, offerId = {1}, priority = {2}, renewalTime = {3} }}";
		object[] array = new object[4];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		int num3 = 2;
		V gparam_3 = this.Gparam_2;
		array[num3] = ((gparam_3 != null) ? gparam_3.ToString() : null);
		int num4 = 3;
		W gparam_4 = this.Gparam_3;
		array[num4] = ((gparam_4 != null) ? gparam_4.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400007A RID: 122
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400007B RID: 123
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x0400007C RID: 124
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x0400007D RID: 125
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
