using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200003C RID: 60
[CompilerGenerated]
public class Class58<T, U>
{
	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x0600018B RID: 395 RVA: 0x00176386 File Offset: 0x00174586
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x0600018C RID: 396 RVA: 0x0017638E File Offset: 0x0017458E
	public U events
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00176396 File Offset: 0x00174596
	[DebuggerHidden]
	public Class58(T Action, U events)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = events;
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0026E7F0 File Offset: 0x0026C9F0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class58<T, U> @class = value as Class58<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x0600018F RID: 399 RVA: 0x001763AC File Offset: 0x001745AC
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-178741431 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x0026E840 File Offset: 0x0026CA40
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, events = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000A3 RID: 163
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000A4 RID: 164
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
