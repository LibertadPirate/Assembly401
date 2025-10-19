using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000011 RID: 17
[CompilerGenerated]
public class Class15<T, U>
{
	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000071 RID: 113 RVA: 0x00175862 File Offset: 0x00173A62
	public T traders
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000072 RID: 114 RVA: 0x0017586A File Offset: 0x00173A6A
	public U items
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00175872 File Offset: 0x00173A72
	[DebuggerHidden]
	public Class15(T traders, U items)
	{
		this.Gparam_0 = traders;
		this.Gparam_1 = items;
	}

	// Token: 0x06000074 RID: 116 RVA: 0x0026B9DC File Offset: 0x00269BDC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class15<T, U> @class = value as Class15<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00175888 File Offset: 0x00173A88
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (519713991 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x0026BA2C File Offset: 0x00269C2C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ traders = {0}, items = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000035 RID: 53
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000036 RID: 54
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
