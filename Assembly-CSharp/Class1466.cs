using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200120B RID: 4619
public abstract class Class1466
{
	// Token: 0x17001606 RID: 5638
	// (get) Token: 0x060090F7 RID: 37111 RVA: 0x001D90B3 File Offset: 0x001D72B3
	// (set) Token: 0x060090F8 RID: 37112 RVA: 0x001D90BA File Offset: 0x001D72BA
	public static LoggerClass LoggerClass { get; set; }

	// Token: 0x060090F9 RID: 37113 RVA: 0x004B034C File Offset: 0x004AE54C
	public static void Close(this GClass3071 connection, string reason, bool isError)
	{
		if (connection == null)
		{
			return;
		}
		LoggerClass gclass708_ = Class1466.LoggerClass;
		Class1466.Delegate10 @delegate;
		if (gclass708_ != null)
		{
			@delegate = (isError ? new Class1466.Delegate10(gclass708_.LogError) : new Class1466.Delegate10(gclass708_.LogInfo));
		}
		else
		{
			@delegate = (isError ? new Class1466.Delegate10(Debug.LogErrorFormat) : new Class1466.Delegate10(Debug.LogFormat));
		}
		@delegate("Connection.Disconnect() TransportId:{0} address:{1} Reason:{2}", new object[]
		{
			connection.smethod_0(),
			connection.Address,
			reason
		});
		connection.Disconnect();
	}

	// Token: 0x060090FA RID: 37114 RVA: 0x001D90C2 File Offset: 0x001D72C2
	public static long smethod_0(this GClass3071 connection)
	{
		if (connection == null)
		{
			return -1L;
		}
		return (long)connection.HostIndex << 32 | (long)((ulong)connection.ConnectionIndex);
	}

	// Token: 0x060090FB RID: 37115 RVA: 0x001D90E3 File Offset: 0x001D72E3
	public static int HostId(this long transportId)
	{
		return (int)(transportId >> 32);
	}

	// Token: 0x060090FC RID: 37116 RVA: 0x001D90EA File Offset: 0x001D72EA
	public static int ConnectionId(this long transportId)
	{
		return (int)(transportId & 4294967295L);
	}

	// Token: 0x04007970 RID: 31088
	[CompilerGenerated]
	[NonSerialized]
	public static LoggerClass LoggerClass_1;

	// Token: 0x02002A93 RID: 10899
	// (Invoke) Token: 0x06012A68 RID: 76392
	public delegate void Delegate10(string format, params object[] args);
}
