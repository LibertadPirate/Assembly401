using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000025 RID: 37
[CompilerGenerated]
public class Class35<T>
{
	// Token: 0x1700005E RID: 94
	// (get) Token: 0x060000EA RID: 234 RVA: 0x00175D76 File Offset: 0x00173F76
	public T dialogId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00175D7E File Offset: 0x00173F7E
	[DebuggerHidden]
	public Class35(T dialogId)
	{
		this.Gparam_0 = dialogId;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x0026CB14 File Offset: 0x0026AD14
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class35<T> @class = value as Class35<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00175D8D File Offset: 0x00173F8D
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return 1559138263 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x0026CB4C File Offset: 0x0026AD4C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ dialogId = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400005E RID: 94
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
