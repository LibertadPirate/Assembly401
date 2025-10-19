using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000013 RID: 19
[CompilerGenerated]
public class Class17<T, U, V, W>
{
	// Token: 0x1700003A RID: 58
	// (get) Token: 0x0600007E RID: 126 RVA: 0x001758EC File Offset: 0x00173AEC
	public T side
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x0600007F RID: 127 RVA: 0x001758F4 File Offset: 0x00173AF4
	public U nickname
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x06000080 RID: 128 RVA: 0x001758FC File Offset: 0x00173AFC
	public V headId
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x06000081 RID: 129 RVA: 0x00175904 File Offset: 0x00173B04
	public W voiceId
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x06000082 RID: 130 RVA: 0x0017590C File Offset: 0x00173B0C
	[DebuggerHidden]
	public Class17(T side, U nickname, V headId, W voiceId)
	{
		this.Gparam_0 = side;
		this.Gparam_1 = nickname;
		this.Gparam_2 = headId;
		this.Gparam_3 = voiceId;
	}

	// Token: 0x06000083 RID: 131 RVA: 0x0026BBF0 File Offset: 0x00269DF0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class17<T, U, V, W> @class = value as Class17<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x06000084 RID: 132 RVA: 0x0026BC70 File Offset: 0x00269E70
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((1019736681 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x0026BCD8 File Offset: 0x00269ED8
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ side = {0}, nickname = {1}, headId = {2}, voiceId = {3} }}";
		object[] array = new object[4];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		int num3 = 2;
		V gparam_3 = this.Gparam_2;
		array[num3] = ((gparam_3 != null) ? gparam_3.ToString() : null);
		int num4 = 3;
		W gparam_4 = this.Gparam_3;
		array[num4] = ((gparam_4 != null) ? gparam_4.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400003A RID: 58
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400003B RID: 59
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x0400003C RID: 60
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x0400003D RID: 61
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
