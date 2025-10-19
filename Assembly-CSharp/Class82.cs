using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000054 RID: 84
[CompilerGenerated]
public class Class82<T>
{
	// Token: 0x170000ED RID: 237
	// (get) Token: 0x06000235 RID: 565 RVA: 0x001769E9 File Offset: 0x00174BE9
	public T surveyId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x06000236 RID: 566 RVA: 0x001769F1 File Offset: 0x00174BF1
	[DebuggerHidden]
	public Class82(T surveyId)
	{
		this.Gparam_0 = surveyId;
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00270690 File Offset: 0x0026E890
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class82<T> @class = value as Class82<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00176A00 File Offset: 0x00174C00
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -1182111299 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x002706C8 File Offset: 0x0026E8C8
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ surveyId = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000ED RID: 237
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
