using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NLog;

// Token: 0x02000536 RID: 1334
public class GClass651
{
	// Token: 0x17000776 RID: 1910
	// (get) Token: 0x06002BB0 RID: 11184 RVA: 0x00193A44 File Offset: 0x00191C44
	public static TimeSpan EmptyResponseRepeatDelay
	{
		get
		{
			return TimeSpan.FromSeconds(10.0);
		}
	}

	// Token: 0x17000777 RID: 1911
	// (get) Token: 0x06002BB1 RID: 11185 RVA: 0x00193A54 File Offset: 0x00191C54
	public static int EmptyResponseLimit
	{
		get
		{
			return 5;
		}
	}

	// Token: 0x17000778 RID: 1912
	// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x00193A57 File Offset: 0x00191C57
	// (set) Token: 0x06002BB3 RID: 11187 RVA: 0x00193A5E File Offset: 0x00191C5E
	public static string PhpSessionId { get; set; }

	// Token: 0x17000779 RID: 1913
	// (get) Token: 0x06002BB4 RID: 11188 RVA: 0x00193A66 File Offset: 0x00191C66
	// (set) Token: 0x06002BB5 RID: 11189 RVA: 0x00193A6D File Offset: 0x00191C6D
	public static string AppVersion { get; set; }

	// Token: 0x1700077A RID: 1914
	// (get) Token: 0x06002BB6 RID: 11190 RVA: 0x00193A75 File Offset: 0x00191C75
	public static Interface2 Interface2_0
	{
		get
		{
			return GClass651.Dictionary_0[GClass651.EConnectionType.Default];
		}
	}

	// Token: 0x06002BB7 RID: 11191 RVA: 0x00193A82 File Offset: 0x00191C82
	public static void SetSenderType(GClass651.EConnectionType type)
	{
		GClass651.EconnectionType_0 = type;
	}

	// Token: 0x040022DB RID: 8923
	public const string SESSION_COOKIE_KEY = "PHPSESSID=";

	// Token: 0x040022DC RID: 8924
	public const string FAILED_TO_RECEIVE_DATA = "Failed to receive data";

	// Token: 0x040022DD RID: 8925
	public static readonly GClass651.GClass711 Logger = new GClass651.GClass711();

	// Token: 0x040022DE RID: 8926
	public static long NextRequestIndex;

	// Token: 0x040022DF RID: 8927
	[NonSerialized]
	public static Class320 Class320_0 = new Class320();

	// Token: 0x040022E0 RID: 8928
	[NonSerialized]
	public static Class319 Class319_0 = new Class319();

	// Token: 0x040022E1 RID: 8929
	[NonSerialized]
	public static GClass651.EConnectionType EconnectionType_0 = GClass651.EConnectionType.Default;

	// Token: 0x040022E2 RID: 8930
	[NonSerialized]
	public static Dictionary<GClass651.EConnectionType, Interface2> Dictionary_0 = new Dictionary<GClass651.EConnectionType, Interface2>
	{
		{
			GClass651.EConnectionType.Default,
			GClass651.Class320_0
		},
		{
			GClass651.EConnectionType.HttpConnection,
			GClass651.Class319_0
		}
	};

	// Token: 0x040022E3 RID: 8931
	[CompilerGenerated]
	[NonSerialized]
	public static string String_0;

	// Token: 0x040022E4 RID: 8932
	[CompilerGenerated]
	[NonSerialized]
	public static string String_1;

	// Token: 0x02002315 RID: 8981
	public class GClass711 : LoggerClass
	{
		// Token: 0x06010FE4 RID: 69604 RVA: 0x00230E08 File Offset: 0x0022F008
		public GClass711() : base(LogManager.GetLogger("backend"), LoggerMode.Add, false)
		{
		}
	}

	// Token: 0x02002316 RID: 8982
	public enum EConnectionType
	{
		// Token: 0x0400D2BF RID: 53951
		Default,
		// Token: 0x0400D2C0 RID: 53952
		HttpConnection
	}
}
