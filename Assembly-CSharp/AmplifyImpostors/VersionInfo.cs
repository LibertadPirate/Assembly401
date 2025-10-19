using System;

namespace AmplifyImpostors
{
	// Token: 0x020021E1 RID: 8673
	[Serializable]
	public class VersionInfo
	{
		// Token: 0x06010CA7 RID: 68775 RVA: 0x00640D70 File Offset: 0x0063EF70
		public static string StaticToString()
		{
			return string.Format("{0}.{1}.{2}", 0, 9, 7) + ((VersionInfo.Revision > 0) ? ("r" + VersionInfo.Revision.ToString()) : "");
		}

		// Token: 0x17002C98 RID: 11416
		// (get) Token: 0x06010CA8 RID: 68776 RVA: 0x0022E8D6 File Offset: 0x0022CAD6
		public static int FullNumber
		{
			get
			{
				return 9700 + (int)VersionInfo.Revision;
			}
		}

		// Token: 0x17002C99 RID: 11417
		// (get) Token: 0x06010CA9 RID: 68777 RVA: 0x00640DC4 File Offset: 0x0063EFC4
		public static string FullLabel
		{
			get
			{
				return "Version=" + VersionInfo.FullNumber.ToString();
			}
		}

		// Token: 0x0400CE9A RID: 52890
		public const byte Major = 0;

		// Token: 0x0400CE9B RID: 52891
		public const byte Minor = 9;

		// Token: 0x0400CE9C RID: 52892
		public const byte Release = 7;

		// Token: 0x0400CE9D RID: 52893
		public static byte Revision = 11;
	}
}
