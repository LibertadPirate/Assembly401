using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200002F RID: 47
[CompilerGenerated]
public class Class45<T, U>
{
	// Token: 0x17000070 RID: 112
	// (get) Token: 0x06000124 RID: 292 RVA: 0x00175FC4 File Offset: 0x001741C4
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x06000125 RID: 293 RVA: 0x00175FCC File Offset: 0x001741CC
	public U ids
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00175FD4 File Offset: 0x001741D4
	[DebuggerHidden]
	public Class45(T Action, U ids)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = ids;
	}

	// Token: 0x06000127 RID: 295 RVA: 0x0026D2E4 File Offset: 0x0026B4E4
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class45<T, U> @class = value as Class45<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00175FEA File Offset: 0x001741EA
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-811697898 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0026D334 File Offset: 0x0026B534
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, ids = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000070 RID: 112
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000071 RID: 113
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
