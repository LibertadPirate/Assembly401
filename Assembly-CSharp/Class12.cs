using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200000E RID: 14
[CompilerGenerated]
public class Class12<T, U, V>
{
	// Token: 0x1700002C RID: 44
	// (get) Token: 0x0600005C RID: 92 RVA: 0x001757C3 File Offset: 0x001739C3
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x0600005D RID: 93 RVA: 0x001757CB File Offset: 0x001739CB
	public U fromOwner
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x0600005E RID: 94 RVA: 0x001757D3 File Offset: 0x001739D3
	public V toOwner
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x0600005F RID: 95 RVA: 0x001757DB File Offset: 0x001739DB
	[DebuggerHidden]
	public Class12(T Action, U fromOwner, V toOwner)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = fromOwner;
		this.Gparam_2 = toOwner;
	}

	// Token: 0x06000060 RID: 96 RVA: 0x0026B5E0 File Offset: 0x002697E0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class12<T, U, V> @class = value as Class12<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x06000061 RID: 97 RVA: 0x0026B648 File Offset: 0x00269848
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-608834173 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x0026B69C File Offset: 0x0026989C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, fromOwner = {1}, toOwner = {2} }}";
		object[] array = new object[3];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		int num3 = 2;
		V gparam_3 = this.Gparam_2;
		array[num3] = ((gparam_3 != null) ? gparam_3.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400002C RID: 44
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400002D RID: 45
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x0400002E RID: 46
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
