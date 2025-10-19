using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000024 RID: 36
[CompilerGenerated]
public class Class34<T, U, V, W>
{
	// Token: 0x1700005A RID: 90
	// (get) Token: 0x060000E2 RID: 226 RVA: 0x00175D31 File Offset: 0x00173F31
	public T type
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x060000E3 RID: 227 RVA: 0x00175D39 File Offset: 0x00173F39
	public U dialogId
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x060000E4 RID: 228 RVA: 0x00175D41 File Offset: 0x00173F41
	public V limit
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x060000E5 RID: 229 RVA: 0x00175D49 File Offset: 0x00173F49
	public W time
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00175D51 File Offset: 0x00173F51
	[DebuggerHidden]
	public Class34(T type, U dialogId, V limit, W time)
	{
		this.Gparam_0 = type;
		this.Gparam_1 = dialogId;
		this.Gparam_2 = limit;
		this.Gparam_3 = time;
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x0026C96C File Offset: 0x0026AB6C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class34<T, U, V, W> @class = value as Class34<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x0026C9EC File Offset: 0x0026ABEC
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((292421661 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x0026CA54 File Offset: 0x0026AC54
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ type = {0}, dialogId = {1}, limit = {2}, time = {3} }}";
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

	// Token: 0x0400005A RID: 90
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400005B RID: 91
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x0400005C RID: 92
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x0400005D RID: 93
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
