using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000028 RID: 40
[CompilerGenerated]
public class Class38<T>
{
	// Token: 0x17000062 RID: 98
	// (get) Token: 0x060000FA RID: 250 RVA: 0x00175E29 File Offset: 0x00174029
	public T dialogs
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00175E31 File Offset: 0x00174031
	[DebuggerHidden]
	public Class38(T dialogs)
	{
		this.Gparam_0 = dialogs;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x0026CCD4 File Offset: 0x0026AED4
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class38<T> @class = value as Class38<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00175E40 File Offset: 0x00174040
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return 1199711325 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x0026CD0C File Offset: 0x0026AF0C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ dialogs = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000062 RID: 98
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
