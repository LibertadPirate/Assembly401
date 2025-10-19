using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200001F RID: 31
[CompilerGenerated]
public class Class29<T>
{
	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060000C7 RID: 199 RVA: 0x00175BFA File Offset: 0x00173DFA
	public T aidToChange
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00175C02 File Offset: 0x00173E02
	[DebuggerHidden]
	public Class29(T aidToChange)
	{
		this.Gparam_0 = aidToChange;
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x0026C66C File Offset: 0x0026A86C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class29<T> @class = value as Class29<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00175C11 File Offset: 0x00173E11
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -905533145 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x0026C6A4 File Offset: 0x0026A8A4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ aidToChange = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000053 RID: 83
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
