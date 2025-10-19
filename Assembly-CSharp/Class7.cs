using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000009 RID: 9
[CompilerGenerated]
public class Class7<T>
{
	// Token: 0x1700001A RID: 26
	// (get) Token: 0x06000036 RID: 54 RVA: 0x00175640 File Offset: 0x00173840
	public T containerId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00175648 File Offset: 0x00173848
	[DebuggerHidden]
	public Class7(T containerId)
	{
		this.Gparam_0 = containerId;
	}

	// Token: 0x06000038 RID: 56 RVA: 0x0026AE90 File Offset: 0x00269090
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class7<T> @class = value as Class7<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00175657 File Offset: 0x00173857
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -1313119596 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x0026AEC8 File Offset: 0x002690C8
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ containerId = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400001A RID: 26
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
