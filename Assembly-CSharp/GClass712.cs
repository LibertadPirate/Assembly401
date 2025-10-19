using System;

// Token: 0x02000C26 RID: 3110
public class GClass712 : LoggerClass
{
	// Token: 0x06006057 RID: 24663 RVA: 0x001B83F3 File Offset: 0x001B65F3
	public GClass712() : base("autocull", LoggerMode.Add, false)
	{
		GClass712.Instance = this;
	}

	// Token: 0x06006058 RID: 24664 RVA: 0x001B8408 File Offset: 0x001B6608
	public static void Debug(string msg)
	{
		GClass712.Instance.LogDebug(msg, Array.Empty<object>());
	}

	// Token: 0x06006059 RID: 24665 RVA: 0x001B841A File Offset: 0x001B661A
	public static void Error(string msg)
	{
		GClass712.Instance.LogError(msg, Array.Empty<object>());
	}

	// Token: 0x0600605A RID: 24666 RVA: 0x001B842C File Offset: 0x001B662C
	public static void Throw(string msg)
	{
		throw new GException8(msg);
	}

	// Token: 0x0600605B RID: 24667 RVA: 0x001B8434 File Offset: 0x001B6634
	public static void Warning(string msg)
	{
		GClass712.Instance.LogWarn(msg, Array.Empty<object>());
	}

	// Token: 0x040054B5 RID: 21685
	public const string LOG_TYPE = "autocull";

	// Token: 0x040054B6 RID: 21686
	public static GClass712 Instance = new GClass712();
}
