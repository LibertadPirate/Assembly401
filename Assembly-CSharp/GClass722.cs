using System;
using NLog;

// Token: 0x02000F8B RID: 3979
public class GClass722 : LoggerClass
{
	// Token: 0x17001246 RID: 4678
	// (get) Token: 0x06007C74 RID: 31860 RVA: 0x001CB1C2 File Offset: 0x001C93C2
	public static GClass722 Instance
	{
		get
		{
			GClass722 result;
			if ((result = GClass722.Gclass722_0) == null)
			{
				result = (GClass722.Gclass722_0 = new GClass722(LoggerMode.Add));
			}
			return result;
		}
	}

	// Token: 0x06007C75 RID: 31861 RVA: 0x001CB1D9 File Offset: 0x001C93D9
	public GClass722(LoggerMode mode) : base(LogManager.GetLogger("spatial-audio"), mode, false)
	{
	}

	// Token: 0x040069C4 RID: 27076
	[NonSerialized]
	public static GClass722 Gclass722_0;
}
