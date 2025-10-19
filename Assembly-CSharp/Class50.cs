using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000034 RID: 52
[CompilerGenerated]
public class Class50<T, U>
{
	// Token: 0x1700007E RID: 126
	// (get) Token: 0x06000146 RID: 326 RVA: 0x0017614D File Offset: 0x0017434D
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x06000147 RID: 327 RVA: 0x00176155 File Offset: 0x00174355
	public U offers
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x06000148 RID: 328 RVA: 0x0017615D File Offset: 0x0017435D
	[DebuggerHidden]
	public Class50(T Action, U offers)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = offers;
	}

	// Token: 0x06000149 RID: 329 RVA: 0x0026D874 File Offset: 0x0026BA74
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class50<T, U> @class = value as Class50<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00176173 File Offset: 0x00174373
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-677011901 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x0026D8C4 File Offset: 0x0026BAC4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, offers = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400007E RID: 126
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400007F RID: 127
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
