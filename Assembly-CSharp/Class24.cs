using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200001A RID: 26
[CompilerGenerated]
public class Class24<T>
{
	// Token: 0x1700004C RID: 76
	// (get) Token: 0x060000AC RID: 172 RVA: 0x00175AC3 File Offset: 0x00173CC3
	public T groupId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00175ACB File Offset: 0x00173CCB
	[DebuggerHidden]
	public Class24(T groupId)
	{
		this.Gparam_0 = groupId;
	}

	// Token: 0x060000AE RID: 174 RVA: 0x0026C36C File Offset: 0x0026A56C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class24<T> @class = value as Class24<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00175ADA File Offset: 0x00173CDA
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return 1339384840 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x0026C3A4 File Offset: 0x0026A5A4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ groupId = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400004C RID: 76
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
