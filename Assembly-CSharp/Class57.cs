using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200003B RID: 59
[CompilerGenerated]
public class Class57<T, U, V>
{
	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000184 RID: 388 RVA: 0x00176351 File Offset: 0x00174551
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x06000185 RID: 389 RVA: 0x00176359 File Offset: 0x00174559
	public U repairKitsInfo
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x06000186 RID: 390 RVA: 0x00176361 File Offset: 0x00174561
	public V target
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00176369 File Offset: 0x00174569
	[DebuggerHidden]
	public Class57(T Action, U repairKitsInfo, V target)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = repairKitsInfo;
		this.Gparam_2 = target;
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0026E69C File Offset: 0x0026C89C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class57<T, U, V> @class = value as Class57<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0026E704 File Offset: 0x0026C904
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((1190959077 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x0026E758 File Offset: 0x0026C958
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, repairKitsInfo = {1}, target = {2} }}";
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

	// Token: 0x040000A0 RID: 160
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000A1 RID: 161
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000A2 RID: 162
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
