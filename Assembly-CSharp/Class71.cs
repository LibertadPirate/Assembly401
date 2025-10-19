using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000049 RID: 73
[CompilerGenerated]
public class Class71<T, U>
{
	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060001E3 RID: 483 RVA: 0x001766FB File Offset: 0x001748FB
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x060001E4 RID: 484 RVA: 0x00176703 File Offset: 0x00174903
	public U timestamp
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0017670B File Offset: 0x0017490B
	[DebuggerHidden]
	public Class71(T Action, U timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = timestamp;
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0026F6E4 File Offset: 0x0026D8E4
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class71<T, U> @class = value as Class71<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00176721 File Offset: 0x00174921
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (645378412 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0026F734 File Offset: 0x0026D934
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, timestamp = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000C7 RID: 199
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000C8 RID: 200
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
