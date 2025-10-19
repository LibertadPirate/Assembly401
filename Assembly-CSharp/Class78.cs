using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000050 RID: 80
[CompilerGenerated]
public class Class78<T, U, V, W, X>
{
	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x0600021A RID: 538 RVA: 0x001768FE File Offset: 0x00174AFE
	public T serverId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x0600021B RID: 539 RVA: 0x00176906 File Offset: 0x00174B06
	public U results
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x0600021C RID: 540 RVA: 0x0017690E File Offset: 0x00174B0E
	public V lostInsuredItems
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x0600021D RID: 541 RVA: 0x00176916 File Offset: 0x00174B16
	public W transferItems
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x0600021E RID: 542 RVA: 0x0017691E File Offset: 0x00174B1E
	public X locationTransit
	{
		get
		{
			return this.Gparam_4;
		}
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00176926 File Offset: 0x00174B26
	[DebuggerHidden]
	public Class78(T serverId, U results, V lostInsuredItems, W transferItems, X locationTransit)
	{
		this.Gparam_0 = serverId;
		this.Gparam_1 = results;
		this.Gparam_2 = lostInsuredItems;
		this.Gparam_3 = transferItems;
		this.Gparam_4 = locationTransit;
	}

	// Token: 0x06000220 RID: 544 RVA: 0x002701F0 File Offset: 0x0026E3F0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class78<T, U, V, W, X> @class = value as Class78<T, U, V, W, X>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3) && EqualityComparer<X>.Default.Equals(this.Gparam_4, @class.Gparam_4));
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00270288 File Offset: 0x0026E488
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((-1193681589 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(this.Gparam_4);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00270308 File Offset: 0x0026E508
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ serverId = {0}, results = {1}, lostInsuredItems = {2}, transferItems = {3}, locationTransit = {4} }}";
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

	// Token: 0x040000E2 RID: 226
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000E3 RID: 227
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000E4 RID: 228
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000E5 RID: 229
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;

	// Token: 0x040000E6 RID: 230
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public X Gparam_4;
}
