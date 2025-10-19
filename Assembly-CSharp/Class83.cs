using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000055 RID: 85
[CompilerGenerated]
public class Class83<T, U, V>
{
	// Token: 0x170000EE RID: 238
	// (get) Token: 0x0600023A RID: 570 RVA: 0x00176A18 File Offset: 0x00174C18
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x0600023B RID: 571 RVA: 0x00176A20 File Offset: 0x00174C20
	public U items
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x0600023C RID: 572 RVA: 0x00176A28 File Offset: 0x00174C28
	public V timestamp
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00176A30 File Offset: 0x00174C30
	[DebuggerHidden]
	public Class83(T Action, U items, V timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = items;
		this.Gparam_2 = timestamp;
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00270710 File Offset: 0x0026E910
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class83<T, U, V> @class = value as Class83<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00270778 File Offset: 0x0026E978
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-1208261026 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x002707CC File Offset: 0x0026E9CC
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, items = {1}, timestamp = {2} }}";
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

	// Token: 0x040000EE RID: 238
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000EF RID: 239
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000F0 RID: 240
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
