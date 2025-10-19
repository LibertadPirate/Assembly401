using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000018 RID: 24
[CompilerGenerated]
public class Class22<T, U, V, W, X>
{
	// Token: 0x17000045 RID: 69
	// (get) Token: 0x0600009D RID: 157 RVA: 0x00175A19 File Offset: 0x00173C19
	public T location
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x0600009E RID: 158 RVA: 0x00175A21 File Offset: 0x00173C21
	public U savage
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x0600009F RID: 159 RVA: 0x00175A29 File Offset: 0x00173C29
	public V dt
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x060000A0 RID: 160 RVA: 0x00175A31 File Offset: 0x00173C31
	public W servers
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x060000A1 RID: 161 RVA: 0x00175A39 File Offset: 0x00173C39
	public X keyId
	{
		get
		{
			return this.Gparam_4;
		}
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00175A41 File Offset: 0x00173C41
	[DebuggerHidden]
	public Class22(T location, U savage, V dt, W servers, X keyId)
	{
		this.Gparam_0 = location;
		this.Gparam_1 = savage;
		this.Gparam_2 = dt;
		this.Gparam_3 = servers;
		this.Gparam_4 = keyId;
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x0026C0AC File Offset: 0x0026A2AC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class22<T, U, V, W, X> @class = value as Class22<T, U, V, W, X>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3) && EqualityComparer<X>.Default.Equals(this.Gparam_4, @class.Gparam_4));
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x0026C144 File Offset: 0x0026A344
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((1280036834 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(this.Gparam_4);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x0026C1C4 File Offset: 0x0026A3C4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ location = {0}, savage = {1}, dt = {2}, servers = {3}, keyId = {4} }}";
		object[] array = new object[5];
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
		int num5 = 4;
		X gparam_5 = this.Gparam_4;
		array[num5] = ((gparam_5 != null) ? gparam_5.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000045 RID: 69
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000046 RID: 70
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000047 RID: 71
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x04000048 RID: 72
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;

	// Token: 0x04000049 RID: 73
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public X Gparam_4;
}
