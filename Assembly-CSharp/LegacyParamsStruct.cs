using System;
using System.Runtime.CompilerServices;

// Token: 0x0200052B RID: 1323
public struct LegacyParamsStruct
{
	// Token: 0x17000766 RID: 1894
	// (get) Token: 0x06002B6C RID: 11116 RVA: 0x001938B6 File Offset: 0x00191AB6
	// (set) Token: 0x06002B6D RID: 11117 RVA: 0x001938BE File Offset: 0x00191ABE
	public object Params { readonly get; set; }

	// Token: 0x17000767 RID: 1895
	// (get) Token: 0x06002B6E RID: 11118 RVA: 0x001938C7 File Offset: 0x00191AC7
	public static int DefaultTimeoutSeconds { get; } = 120;

	// Token: 0x17000768 RID: 1896
	// (get) Token: 0x06002B6F RID: 11119 RVA: 0x003245A0 File Offset: 0x003227A0
	public static byte? NoRetries
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000769 RID: 1897
	// (get) Token: 0x06002B70 RID: 11120 RVA: 0x001938CE File Offset: 0x00191ACE
	// (set) Token: 0x06002B71 RID: 11121 RVA: 0x001938D5 File Offset: 0x00191AD5
	public static int FirstCycleDelaySeconds { get; set; } = 20;

	// Token: 0x1700076A RID: 1898
	// (get) Token: 0x06002B72 RID: 11122 RVA: 0x001938DD File Offset: 0x00191ADD
	// (set) Token: 0x06002B73 RID: 11123 RVA: 0x001938E4 File Offset: 0x00191AE4
	public static int SecondCycleDelaySeconds { get; set; } = 40;

	// Token: 0x1700076B RID: 1899
	// (get) Token: 0x06002B74 RID: 11124 RVA: 0x001938EC File Offset: 0x00191AEC
	// (set) Token: 0x06002B75 RID: 11125 RVA: 0x001938F3 File Offset: 0x00191AF3
	public static int NextCycleDelaySeconds { get; set; } = 60;

	// Token: 0x1700076C RID: 1900
	// (get) Token: 0x06002B76 RID: 11126 RVA: 0x001938FB File Offset: 0x00191AFB
	// (set) Token: 0x06002B77 RID: 11127 RVA: 0x00193902 File Offset: 0x00191B02
	public static int AdditionalRandomDelaySeconds { get; set; } = 10;

	// Token: 0x1700076D RID: 1901
	// (get) Token: 0x06002B78 RID: 11128 RVA: 0x0019390A File Offset: 0x00191B0A
	// (set) Token: 0x06002B79 RID: 11129 RVA: 0x00193911 File Offset: 0x00191B11
	public static byte DefaultRetries { get; set; } = 3;

	// Token: 0x1700076E RID: 1902
	// (get) Token: 0x06002B7A RID: 11130 RVA: 0x00193919 File Offset: 0x00191B19
	// (set) Token: 0x06002B7B RID: 11131 RVA: 0x00193920 File Offset: 0x00191B20
	public static byte MaximumRetries { get; set; } = 5;

	// Token: 0x040022AD RID: 8877
	public string Url;

	// Token: 0x040022AE RID: 8878
	public bool UseCache;

	// Token: 0x040022AF RID: 8879
	public object DefaultObjectInCaseOfCache;

	// Token: 0x040022B0 RID: 8880
	public string CacheId;

	// Token: 0x040022B1 RID: 8881
	public bool RunInMainThread;

	// Token: 0x040022B2 RID: 8882
	public bool ParseInBackground;

	// Token: 0x040022B3 RID: 8883
	public int TimeoutSeconds;

	// Token: 0x040022B4 RID: 8884
	public byte? Retries;

	// Token: 0x040022B5 RID: 8885
	public ERequestHandlingMode HandlingMode;

	// Token: 0x040022B6 RID: 8886
	public bool RequireResponse;

	// Token: 0x040022B7 RID: 8887
	[CompilerGenerated]
	[NonSerialized]
	public object Object_0;

	// Token: 0x040022B8 RID: 8888
	[CompilerGenerated]
	[NonSerialized]
	public static int Int_0;

	// Token: 0x040022B9 RID: 8889
	[CompilerGenerated]
	[NonSerialized]
	public static int Int_1;

	// Token: 0x040022BA RID: 8890
	[CompilerGenerated]
	[NonSerialized]
	public static int Int_2;

	// Token: 0x040022BB RID: 8891
	[CompilerGenerated]
	[NonSerialized]
	public static int Int_3;

	// Token: 0x040022BC RID: 8892
	[CompilerGenerated]
	[NonSerialized]
	public static int Int_4;

	// Token: 0x040022BD RID: 8893
	[CompilerGenerated]
	[NonSerialized]
	public static byte Byte_0;

	// Token: 0x040022BE RID: 8894
	[CompilerGenerated]
	[NonSerialized]
	public static byte Byte_1;
}
