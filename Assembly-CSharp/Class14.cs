using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000010 RID: 16
[CompilerGenerated]
public class Class14<T, U, V>
{
	// Token: 0x17000032 RID: 50
	// (get) Token: 0x0600006A RID: 106 RVA: 0x0017582D File Offset: 0x00173A2D
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x0600006B RID: 107 RVA: 0x00175835 File Offset: 0x00173A35
	public U tid
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x0600006C RID: 108 RVA: 0x0017583D File Offset: 0x00173A3D
	public V repairItems
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00175845 File Offset: 0x00173A45
	[DebuggerHidden]
	public Class14(T Action, U tid, V repairItems)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = tid;
		this.Gparam_2 = repairItems;
	}

	// Token: 0x0600006E RID: 110 RVA: 0x0026B888 File Offset: 0x00269A88
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class14<T, U, V> @class = value as Class14<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x0600006F RID: 111 RVA: 0x0026B8F0 File Offset: 0x00269AF0
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-1988389134 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x0026B944 File Offset: 0x00269B44
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, tid = {1}, repairItems = {2} }}";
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

	// Token: 0x04000032 RID: 50
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000033 RID: 51
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000034 RID: 52
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
