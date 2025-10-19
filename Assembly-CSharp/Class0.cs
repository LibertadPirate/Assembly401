using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000002 RID: 2
[CompilerGenerated]
public class Class0<T, U, V, W, X, Y, Z>
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000001 RID: 1 RVA: 0x00175443 File Offset: 0x00173643
	public T location
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000002 RID: 2 RVA: 0x0017544B File Offset: 0x0017364B
	public U savage
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000003 RID: 3 RVA: 0x00175453 File Offset: 0x00173653
	public V dt
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000004 RID: 4 RVA: 0x0017545B File Offset: 0x0017365B
	public W keyId
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000005 RID: 5 RVA: 0x00175463 File Offset: 0x00173663
	public X raidMode
	{
		get
		{
			return this.Gparam_4;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000006 RID: 6 RVA: 0x0017546B File Offset: 0x0017366B
	public Y spawnPlace
	{
		get
		{
			return this.Gparam_5;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x06000007 RID: 7 RVA: 0x00175473 File Offset: 0x00173673
	public Z transitionType
	{
		get
		{
			return this.Gparam_6;
		}
	}

	// Token: 0x06000008 RID: 8 RVA: 0x0017547B File Offset: 0x0017367B
	[DebuggerHidden]
	public Class0(T location, U savage, V dt, W keyId, X raidMode, Y spawnPlace, Z transitionType)
	{
		this.Gparam_0 = location;
		this.Gparam_1 = savage;
		this.Gparam_2 = dt;
		this.Gparam_3 = keyId;
		this.Gparam_4 = raidMode;
		this.Gparam_5 = spawnPlace;
		this.Gparam_6 = transitionType;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x0026A43C File Offset: 0x0026863C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class0<T, U, V, W, X, Y, Z> @class = value as Class0<T, U, V, W, X, Y, Z>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3) && EqualityComparer<X>.Default.Equals(this.Gparam_4, @class.Gparam_4) && EqualityComparer<Y>.Default.Equals(this.Gparam_5, @class.Gparam_5) && EqualityComparer<Z>.Default.Equals(this.Gparam_6, @class.Gparam_6));
	}

	// Token: 0x0600000A RID: 10 RVA: 0x0026A50C File Offset: 0x0026870C
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((((1364121452 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(this.Gparam_4)) * -1521134295 + EqualityComparer<Y>.Default.GetHashCode(this.Gparam_5)) * -1521134295 + EqualityComparer<Z>.Default.GetHashCode(this.Gparam_6);
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0026A5BC File Offset: 0x002687BC
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ location = {0}, savage = {1}, dt = {2}, keyId = {3}, raidMode = {4}, spawnPlace = {5}, transitionType = {6} }}";
		object[] array = new object[7];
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
		int num6 = 5;
		Y gparam_6 = this.Gparam_5;
		array[num6] = ((gparam_6 != null) ? gparam_6.ToString() : null);
		int num7 = 6;
		Z gparam_7 = this.Gparam_6;
		array[num7] = ((gparam_7 != null) ? gparam_7.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000001 RID: 1
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000002 RID: 2
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000003 RID: 3
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x04000004 RID: 4
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;

	// Token: 0x04000005 RID: 5
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public X Gparam_4;

	// Token: 0x04000006 RID: 6
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public Y Gparam_5;

	// Token: 0x04000007 RID: 7
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public Z Gparam_6;
}
