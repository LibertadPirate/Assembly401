using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Network;

// Token: 0x02001292 RID: 4754
public abstract class GClass2345
{
	// Token: 0x170016C3 RID: 5827
	// (get) Token: 0x0600976A RID: 38762 RVA: 0x001DC6E1 File Offset: 0x001DA8E1
	// (set) Token: 0x0600976B RID: 38763 RVA: 0x001DC6E8 File Offset: 0x001DA8E8
	public static GClass3071 GClass3071_0 { get; set; }

	// Token: 0x170016C4 RID: 5828
	// (get) Token: 0x0600976C RID: 38764 RVA: 0x001DC6F0 File Offset: 0x001DA8F0
	// (set) Token: 0x0600976D RID: 38765 RVA: 0x001DC6F7 File Offset: 0x001DA8F7
	public static ENetLogsLevel LogsLevel { get; set; }

	// Token: 0x0600976E RID: 38766 RVA: 0x004C20D8 File Offset: 0x004C02D8
	public static void Trace(string message, params string[] context)
	{
		if (GClass2345.LogsLevel == ENetLogsLevel.None)
		{
			return;
		}
		AbstractGameSession.Class1100 message2 = new AbstractGameSession.Class1100
		{
			Message = message,
			Context = context
		};
		GClass3071 gclass3071_ = GClass2345.GClass3071_0;
		if (gclass3071_ == null)
		{
			return;
		}
		gclass3071_.Send(NetworkChannel.Reliable, 100, message2);
	}

	// Token: 0x0600976F RID: 38767 RVA: 0x004C2114 File Offset: 0x004C0314
	public static void Trace(byte tracerId, string message, params string[] context)
	{
		if (GClass2345.LogsLevel == ENetLogsLevel.None)
		{
			return;
		}
		AbstractGameSession.Class1100 message2 = new AbstractGameSession.Class1100
		{
			TracerId = tracerId,
			Message = message,
			Context = context
		};
		GClass3071 gclass3071_ = GClass2345.GClass3071_0;
		if (gclass3071_ == null)
		{
			return;
		}
		gclass3071_.Send(NetworkChannel.Reliable, 100, message2);
	}

	// Token: 0x06009770 RID: 38768 RVA: 0x004C2158 File Offset: 0x004C0358
	public static void Trace(ETraceCode code, params string[] context)
	{
		if (GClass2345.LogsLevel == ENetLogsLevel.None)
		{
			return;
		}
		AbstractGameSession.Class1101 message = new AbstractGameSession.Class1101
		{
			Code = code,
			Context = context
		};
		GClass3071 gclass3071_ = GClass2345.GClass3071_0;
		if (gclass3071_ == null)
		{
			return;
		}
		gclass3071_.Send(NetworkChannel.Reliable, 101, message);
	}

	// Token: 0x06009771 RID: 38769 RVA: 0x004C2194 File Offset: 0x004C0394
	public static void Trace(byte tracerId, ETraceCode code, params string[] context)
	{
		if (GClass2345.LogsLevel == ENetLogsLevel.None)
		{
			return;
		}
		AbstractGameSession.Class1101 message = new AbstractGameSession.Class1101
		{
			TracerId = tracerId,
			Code = code,
			Context = context
		};
		GClass3071 gclass3071_ = GClass2345.GClass3071_0;
		if (gclass3071_ == null)
		{
			return;
		}
		gclass3071_.Send(NetworkChannel.Reliable, 101, message);
	}

	// Token: 0x06009772 RID: 38770 RVA: 0x004C21D8 File Offset: 0x004C03D8
	public static void TraceError(string message, params string[] context)
	{
		if (GClass2345.LogsLevel == ENetLogsLevel.None)
		{
			return;
		}
		AbstractGameSession.Class1100 message2 = new AbstractGameSession.Class1100
		{
			Message = message,
			Context = context
		};
		GClass3071 gclass3071_ = GClass2345.GClass3071_0;
		if (gclass3071_ == null)
		{
			return;
		}
		gclass3071_.Send(NetworkChannel.Reliable, 102, message2);
	}

	// Token: 0x06009773 RID: 38771 RVA: 0x004C2214 File Offset: 0x004C0414
	public static void TraceError(byte tracerId, string message, params string[] context)
	{
		if (GClass2345.LogsLevel == ENetLogsLevel.None)
		{
			return;
		}
		AbstractGameSession.Class1100 message2 = new AbstractGameSession.Class1100
		{
			TracerId = tracerId,
			Message = message,
			Context = context
		};
		GClass3071 gclass3071_ = GClass2345.GClass3071_0;
		if (gclass3071_ == null)
		{
			return;
		}
		gclass3071_.Send(NetworkChannel.Reliable, 102, message2);
	}

	// Token: 0x06009774 RID: 38772 RVA: 0x004C2258 File Offset: 0x004C0458
	public static void TraceError(ETraceCode code, Exception e)
	{
		if (GClass2345.LogsLevel == ENetLogsLevel.None)
		{
			return;
		}
		AbstractGameSession.Class1101 message = new AbstractGameSession.Class1101
		{
			Code = code,
			Context = new string[]
			{
				e.ToString()
			}
		};
		GClass3071 gclass3071_ = GClass2345.GClass3071_0;
		if (gclass3071_ == null)
		{
			return;
		}
		gclass3071_.Send(NetworkChannel.Reliable, 103, message);
	}

	// Token: 0x06009775 RID: 38773 RVA: 0x004C22A4 File Offset: 0x004C04A4
	public static void TraceError(ETraceCode code, string message, Exception e)
	{
		if (GClass2345.LogsLevel == ENetLogsLevel.None)
		{
			return;
		}
		AbstractGameSession.Class1101 message2 = new AbstractGameSession.Class1101
		{
			Code = code,
			Context = new string[]
			{
				message,
				e.ToString()
			}
		};
		GClass3071 gclass3071_ = GClass2345.GClass3071_0;
		if (gclass3071_ == null)
		{
			return;
		}
		gclass3071_.Send(NetworkChannel.Reliable, 103, message2);
	}

	// Token: 0x06009776 RID: 38774 RVA: 0x004C22F4 File Offset: 0x004C04F4
	public static void TraceError(ETraceCode code, params string[] context)
	{
		if (GClass2345.LogsLevel == ENetLogsLevel.None)
		{
			return;
		}
		AbstractGameSession.Class1101 message = new AbstractGameSession.Class1101
		{
			Code = code,
			Context = context
		};
		GClass3071 gclass3071_ = GClass2345.GClass3071_0;
		if (gclass3071_ == null)
		{
			return;
		}
		gclass3071_.Send(NetworkChannel.Reliable, 103, message);
	}

	// Token: 0x06009777 RID: 38775 RVA: 0x004C2330 File Offset: 0x004C0530
	public static void TraceError(byte tracerId, ETraceCode code, params string[] context)
	{
		if (GClass2345.LogsLevel == ENetLogsLevel.None)
		{
			return;
		}
		AbstractGameSession.Class1101 message = new AbstractGameSession.Class1101
		{
			TracerId = tracerId,
			Code = code,
			Context = context
		};
		GClass3071 gclass3071_ = GClass2345.GClass3071_0;
		if (gclass3071_ == null)
		{
			return;
		}
		gclass3071_.Send(NetworkChannel.Reliable, 103, message);
	}

	// Token: 0x06009778 RID: 38776 RVA: 0x001DC6FF File Offset: 0x001DA8FF
	public GClass2345()
	{
	}

	// Token: 0x04007C75 RID: 31861
	[CompilerGenerated]
	[NonSerialized]
	public static GClass3071 Gclass3071_0;

	// Token: 0x04007C76 RID: 31862
	[CompilerGenerated]
	[NonSerialized]
	public static ENetLogsLevel EnetLogsLevel_0;

	// Token: 0x02002BF7 RID: 11255
	public class GException18 : Exception
	{
		// Token: 0x06012F12 RID: 77586 RVA: 0x00245D96 File Offset: 0x00243F96
		public GException18(string message) : base(message)
		{
			this.String_0 = new StackTrace(1, true).ToString();
		}

		// Token: 0x17003053 RID: 12371
		// (get) Token: 0x06012F13 RID: 77587 RVA: 0x00245DB1 File Offset: 0x00243FB1
		public override string StackTrace
		{
			get
			{
				return base.StackTrace ?? this.String_0;
			}
		}

		// Token: 0x06012F14 RID: 77588 RVA: 0x00245DC3 File Offset: 0x00243FC3
		public override string ToString()
		{
			return this.Message + "\r\n  " + this.StackTrace;
		}

		// Token: 0x0400F827 RID: 63527
		[NonSerialized]
		public string String_0;
	}
}
