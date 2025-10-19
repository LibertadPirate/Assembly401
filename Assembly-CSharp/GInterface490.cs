using System;

// Token: 0x02001F38 RID: 7992
public interface GInterface490<T> where T : struct
{
	// Token: 0x0600F654 RID: 63060
	void UpdateValue(T value, bool sendCallback = true, T? min = null, T? max = null);

	// Token: 0x0600F655 RID: 63061
	void Bind(Action<T> valueChanged);

	// Token: 0x0600F656 RID: 63062
	T CurrentValue();
}
