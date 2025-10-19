using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000027 RID: 39
[CompilerGenerated]
public class Class37<T, U>
{
	// Token: 0x17000060 RID: 96
	// (get) Token: 0x060000F4 RID: 244 RVA: 0x00175DD4 File Offset: 0x00173FD4
	public T dialogId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x060000F5 RID: 245 RVA: 0x00175DDC File Offset: 0x00173FDC
	public U uid
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00175DE4 File Offset: 0x00173FE4
	[DebuggerHidden]
	public Class37(T dialogId, U uid)
	{
		this.Gparam_0 = dialogId;
		this.Gparam_1 = uid;
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x0026CC14 File Offset: 0x0026AE14
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class37<T, U> @class = value as Class37<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00175DFA File Offset: 0x00173FFA
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-523800145 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x0026CC64 File Offset: 0x0026AE64
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ dialogId = {0}, uid = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000060 RID: 96
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000061 RID: 97
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
