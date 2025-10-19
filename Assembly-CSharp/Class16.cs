using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000012 RID: 18
[CompilerGenerated]
public class Class16<T, U, V>
{
	// Token: 0x17000037 RID: 55
	// (get) Token: 0x06000077 RID: 119 RVA: 0x001758B7 File Offset: 0x00173AB7
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x06000078 RID: 120 RVA: 0x001758BF File Offset: 0x00173ABF
	public U items
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x06000079 RID: 121 RVA: 0x001758C7 File Offset: 0x00173AC7
	public V tid
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x0600007A RID: 122 RVA: 0x001758CF File Offset: 0x00173ACF
	[DebuggerHidden]
	public Class16(T Action, U items, V tid)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = items;
		this.Gparam_2 = tid;
	}

	// Token: 0x0600007B RID: 123 RVA: 0x0026BA9C File Offset: 0x00269C9C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class16<T, U, V> @class = value as Class16<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x0600007C RID: 124 RVA: 0x0026BB04 File Offset: 0x00269D04
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((1528087257 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x0026BB58 File Offset: 0x00269D58
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, items = {1}, tid = {2} }}";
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

	// Token: 0x04000037 RID: 55
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000038 RID: 56
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000039 RID: 57
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
