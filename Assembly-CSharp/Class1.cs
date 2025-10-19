using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000003 RID: 3
[CompilerGenerated]
public class Class1<T, U, V>
{
	// Token: 0x17000008 RID: 8
	// (get) Token: 0x0600000C RID: 12 RVA: 0x001754B8 File Offset: 0x001736B8
	public T location
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x0600000D RID: 13 RVA: 0x001754C0 File Offset: 0x001736C0
	public U raidMode
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x0600000E RID: 14 RVA: 0x001754C8 File Offset: 0x001736C8
	public V spawnPlace
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x0600000F RID: 15 RVA: 0x001754D0 File Offset: 0x001736D0
	[DebuggerHidden]
	public Class1(T location, U raidMode, V spawnPlace)
	{
		this.Gparam_0 = location;
		this.Gparam_1 = raidMode;
		this.Gparam_2 = spawnPlace;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0026A6F8 File Offset: 0x002688F8
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class1<T, U, V> @class = value as Class1<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x06000011 RID: 17 RVA: 0x0026A760 File Offset: 0x00268960
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((26680824 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0026A7B4 File Offset: 0x002689B4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ location = {0}, raidMode = {1}, spawnPlace = {2} }}";
		object[] array = new object[3];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		int num3 = 2;
		V gparam_3 = this.Gparam_2;
		array[num3] = ((gparam_3 != null) ? gparam_3.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000008 RID: 8
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000009 RID: 9
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x0400000A RID: 10
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
