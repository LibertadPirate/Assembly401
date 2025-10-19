using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000029 RID: 41
[CompilerGenerated]
public class Class39<T>
{
	// Token: 0x17000063 RID: 99
	// (get) Token: 0x060000FF RID: 255 RVA: 0x00175E58 File Offset: 0x00174058
	public T friend_id
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00175E60 File Offset: 0x00174060
	[DebuggerHidden]
	public Class39(T friend_id)
	{
		this.Gparam_0 = friend_id;
	}

	// Token: 0x06000101 RID: 257 RVA: 0x0026CD54 File Offset: 0x0026AF54
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class39<T> @class = value as Class39<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00175E6F File Offset: 0x0017406F
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -762553166 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x0026CD8C File Offset: 0x0026AF8C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ friend_id = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000063 RID: 99
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
