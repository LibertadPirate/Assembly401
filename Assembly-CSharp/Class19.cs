using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000015 RID: 21
[CompilerGenerated]
public class Class19<T>
{
	// Token: 0x17000041 RID: 65
	// (get) Token: 0x0600008D RID: 141 RVA: 0x00175966 File Offset: 0x00173B66
	public T conditions
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x0600008E RID: 142 RVA: 0x0017596E File Offset: 0x00173B6E
	[DebuggerHidden]
	public Class19(T conditions)
	{
		this.Gparam_0 = conditions;
	}

	// Token: 0x0600008F RID: 143 RVA: 0x0026BEEC File Offset: 0x0026A0EC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class19<T> @class = value as Class19<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x06000090 RID: 144 RVA: 0x0017597D File Offset: 0x00173B7D
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return 861877474 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0026BF24 File Offset: 0x0026A124
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ conditions = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000041 RID: 65
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
