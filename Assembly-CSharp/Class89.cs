using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200005B RID: 91
[CompilerGenerated]
public class Class89<T, U>
{
	// Token: 0x170000FE RID: 254
	// (get) Token: 0x06000262 RID: 610 RVA: 0x00176B96 File Offset: 0x00174D96
	public T Source
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000FF RID: 255
	// (get) Token: 0x06000263 RID: 611 RVA: 0x00176B9E File Offset: 0x00174D9E
	public U Destination
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00176BA6 File Offset: 0x00174DA6
	[DebuggerHidden]
	public Class89(T Source, U Destination)
	{
		this.Gparam_0 = Source;
		this.Gparam_1 = Destination;
	}

	// Token: 0x06000265 RID: 613 RVA: 0x00270DE0 File Offset: 0x0026EFE0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class89<T, U> @class = value as Class89<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00176BBC File Offset: 0x00174DBC
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-1052906871 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00270E30 File Offset: 0x0026F030
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Source = {0}, Destination = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000FE RID: 254
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000FF RID: 255
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
