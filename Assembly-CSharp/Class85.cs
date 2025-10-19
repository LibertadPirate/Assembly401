using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000057 RID: 87
[CompilerGenerated]
public class Class85<T, U, V>
{
	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x06000248 RID: 584 RVA: 0x00176A82 File Offset: 0x00174C82
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x06000249 RID: 585 RVA: 0x00176A8A File Offset: 0x00174C8A
	public U poses
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x0600024A RID: 586 RVA: 0x00176A92 File Offset: 0x00174C92
	public V timestamp
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00176A9A File Offset: 0x00174C9A
	[DebuggerHidden]
	public Class85(T Action, U poses, V timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = poses;
		this.Gparam_2 = timestamp;
	}

	// Token: 0x0600024C RID: 588 RVA: 0x002709B8 File Offset: 0x0026EBB8
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class85<T, U, V> @class = value as Class85<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00270A20 File Offset: 0x0026EC20
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((374293024 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00270A74 File Offset: 0x0026EC74
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, poses = {1}, timestamp = {2} }}";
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

	// Token: 0x040000F4 RID: 244
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000F5 RID: 245
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000F6 RID: 246
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
