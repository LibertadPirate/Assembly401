using System;
using NLog;

// Token: 0x02001322 RID: 4898
public class Class403 : LoggerClass
{
	// Token: 0x06009D48 RID: 40264 RVA: 0x001E0726 File Offset: 0x001DE926
	public Class403() : base(LogManager.GetLogger("display"), LoggerMode.Add, false)
	{
	}

	// Token: 0x17001750 RID: 5968
	// (get) Token: 0x06009D49 RID: 40265 RVA: 0x001E073A File Offset: 0x001DE93A
	public static LoggerClass LoggerClass
	{
		get
		{
			LoggerClass result;
			if ((result = Class403.LoggerClass_1) == null)
			{
				result = (Class403.LoggerClass_1 = new Class403());
			}
			return result;
		}
	}

	// Token: 0x06009D4A RID: 40266 RVA: 0x001E0750 File Offset: 0x001DE950
	public static void smethod_1(string format, params object[] args)
	{
		Class403.LoggerClass.LogTrace(format, args);
	}

	// Token: 0x04007F99 RID: 32665
	[NonSerialized]
	public const string String_0 = "display";

	// Token: 0x04007F9A RID: 32666
	[NonSerialized]
	public static LoggerClass LoggerClass_1;
}
