using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000046 RID: 70
[CompilerGenerated]
public class Class68<T, U>
{
	// Token: 0x170000BD RID: 189
	// (get) Token: 0x060001CD RID: 461 RVA: 0x0017661C File Offset: 0x0017481C
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x060001CE RID: 462 RVA: 0x00176624 File Offset: 0x00174824
	public U points
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0017662C File Offset: 0x0017482C
	[DebuggerHidden]
	public Class68(T Action, U points)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = points;
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0026F2D0 File Offset: 0x0026D4D0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class68<T, U> @class = value as Class68<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00176642 File Offset: 0x00174842
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-1683518721 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0026F320 File Offset: 0x0026D520
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, points = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000BD RID: 189
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000BE RID: 190
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
