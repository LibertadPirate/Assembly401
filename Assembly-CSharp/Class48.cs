using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000032 RID: 50
[CompilerGenerated]
public class Class48<T, U>
{
	// Token: 0x17000078 RID: 120
	// (get) Token: 0x06000138 RID: 312 RVA: 0x001760B3 File Offset: 0x001742B3
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x06000139 RID: 313 RVA: 0x001760BB File Offset: 0x001742BB
	public U offerId
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x0600013A RID: 314 RVA: 0x001760C3 File Offset: 0x001742C3
	[DebuggerHidden]
	public Class48(T Action, U offerId)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = offerId;
	}

	// Token: 0x0600013B RID: 315 RVA: 0x0026D60C File Offset: 0x0026B80C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class48<T, U> @class = value as Class48<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x0600013C RID: 316 RVA: 0x001760D9 File Offset: 0x001742D9
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (463324381 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x0026D65C File Offset: 0x0026B85C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, offerId = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000078 RID: 120
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000079 RID: 121
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
