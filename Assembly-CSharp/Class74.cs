using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200004C RID: 76
[CompilerGenerated]
public class Class74<T, U, V, W, X>
{
	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x060001F8 RID: 504 RVA: 0x001767CA File Offset: 0x001749CA
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x060001F9 RID: 505 RVA: 0x001767D2 File Offset: 0x001749D2
	public U id
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x060001FA RID: 506 RVA: 0x001767DA File Offset: 0x001749DA
	public V areaType
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x060001FB RID: 507 RVA: 0x001767E2 File Offset: 0x001749E2
	public W items
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x060001FC RID: 508 RVA: 0x001767EA File Offset: 0x001749EA
	public X timestamp
	{
		get
		{
			return this.Gparam_4;
		}
	}

	// Token: 0x060001FD RID: 509 RVA: 0x001767F2 File Offset: 0x001749F2
	[DebuggerHidden]
	public Class74(T Action, U id, V areaType, W items, X timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = id;
		this.Gparam_2 = areaType;
		this.Gparam_3 = items;
		this.Gparam_4 = timestamp;
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0026FAA0 File Offset: 0x0026DCA0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class74<T, U, V, W, X> @class = value as Class74<T, U, V, W, X>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3) && EqualityComparer<X>.Default.Equals(this.Gparam_4, @class.Gparam_4));
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0026FB38 File Offset: 0x0026DD38
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((-103327108 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(this.Gparam_4);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0026FBB8 File Offset: 0x0026DDB8
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, id = {1}, areaType = {2}, items = {3}, timestamp = {4} }}";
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

	// Token: 0x040000D0 RID: 208
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000D1 RID: 209
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000D2 RID: 210
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000D3 RID: 211
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;

	// Token: 0x040000D4 RID: 212
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public X Gparam_4;
}
