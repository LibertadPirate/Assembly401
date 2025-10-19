using System;
using System.Runtime.InteropServices;

// Token: 0x02000784 RID: 1924
public class GClass914
{
	// Token: 0x06003FDE RID: 16350
	[DllImport("hwecho", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	public static extern void HWEcho_Json(ref IntPtr output, ref IntPtr errors);

	// Token: 0x06003FDF RID: 16351 RVA: 0x0036B854 File Offset: 0x00369A54
	public static ValueTuple<string, string> GetMetrics()
	{
		IntPtr zero = IntPtr.Zero;
		IntPtr zero2 = IntPtr.Zero;
		string item = string.Empty;
		string item2 = string.Empty;
		GClass914.HWEcho_Json(ref zero, ref zero2);
		if (zero != IntPtr.Zero)
		{
			item = Marshal.PtrToStringBSTR(zero);
			Marshal.FreeBSTR(zero);
		}
		if (zero2 != IntPtr.Zero)
		{
			item2 = Marshal.PtrToStringBSTR(zero2);
			Marshal.FreeBSTR(zero2);
		}
		return new ValueTuple<string, string>(item, item2);
	}
}
