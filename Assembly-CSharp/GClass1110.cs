using System;
using Audio;

// Token: 0x02000A3F RID: 2623
public class GClass1110 : GInterface68
{
	// Token: 0x17000C46 RID: 3142
	// (get) Token: 0x060054C9 RID: 21705 RVA: 0x001B0B64 File Offset: 0x001AED64
	public static GInterface68 Instance
	{
		get
		{
			GInterface68 result;
			if ((result = GClass1110.Ginterface68_0) == null)
			{
				result = (GClass1110.Ginterface68_0 = new GClass1110());
			}
			return result;
		}
	}

	// Token: 0x060054CB RID: 21707 RVA: 0x001B0B82 File Offset: 0x001AED82
	public void Log(EAudioLogLevel level, string message)
	{
	}

	// Token: 0x060054CC RID: 21708 RVA: 0x001B0B84 File Offset: 0x001AED84
	public void SetLogLevel(EAudioLogLevel levelMask)
	{
	}

	// Token: 0x060054CD RID: 21709 RVA: 0x001B0B86 File Offset: 0x001AED86
	public EAudioLogLevel GetCurrentLogLevelMask()
	{
		return EAudioLogLevel.None;
	}

	// Token: 0x04004AD0 RID: 19152
	[NonSerialized]
	public static GInterface68 Ginterface68_0;
}
