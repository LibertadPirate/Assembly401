using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000026 RID: 38
[CompilerGenerated]
public class Class36<T>
{
	// Token: 0x1700005F RID: 95
	// (get) Token: 0x060000EF RID: 239 RVA: 0x00175DA5 File Offset: 0x00173FA5
	public T uid
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00175DAD File Offset: 0x00173FAD
	[DebuggerHidden]
	public Class36(T uid)
	{
		this.Gparam_0 = uid;
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x0026CB94 File Offset: 0x0026AD94
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class36<T> @class = value as Class36<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00175DBC File Offset: 0x00173FBC
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return 1936524608 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x0026CBCC File Offset: 0x0026ADCC
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ uid = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400005F RID: 95
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
