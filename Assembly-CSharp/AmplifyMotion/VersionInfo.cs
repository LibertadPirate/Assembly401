using System;
using UnityEngine;

namespace AmplifyMotion
{
	// Token: 0x020021C4 RID: 8644
	[Serializable]
	public class VersionInfo
	{
		// Token: 0x06010C45 RID: 68677 RVA: 0x0022E540 File Offset: 0x0022C740
		public static string StaticToString()
		{
			return string.Format("{0}.{1}.{2}", 1, 8, 1) + VersionInfo.StageSuffix + VersionInfo.TrialSuffix;
		}

		// Token: 0x06010C46 RID: 68678 RVA: 0x0022E56D File Offset: 0x0022C76D
		public override string ToString()
		{
			return string.Format("{0}.{1}.{2}", this.m_major, this.m_minor, this.m_release) + VersionInfo.StageSuffix + VersionInfo.TrialSuffix;
		}

		// Token: 0x17002C91 RID: 11409
		// (get) Token: 0x06010C47 RID: 68679 RVA: 0x0022E5A9 File Offset: 0x0022C7A9
		public int Number
		{
			get
			{
				return this.m_major * 100 + this.m_minor * 10 + this.m_release;
			}
		}

		// Token: 0x06010C48 RID: 68680 RVA: 0x0022E5C5 File Offset: 0x0022C7C5
		public VersionInfo()
		{
			this.m_major = 1;
			this.m_minor = 8;
			this.m_release = 1;
		}

		// Token: 0x06010C49 RID: 68681 RVA: 0x0022E5E2 File Offset: 0x0022C7E2
		public VersionInfo(byte major, byte minor, byte release)
		{
			this.m_major = (int)major;
			this.m_minor = (int)minor;
			this.m_release = (int)release;
		}

		// Token: 0x06010C4A RID: 68682 RVA: 0x0022E5FF File Offset: 0x0022C7FF
		public static VersionInfo Current()
		{
			return new VersionInfo(1, 8, 1);
		}

		// Token: 0x06010C4B RID: 68683 RVA: 0x0022E609 File Offset: 0x0022C809
		public static bool Matches(VersionInfo version)
		{
			return 1 == version.m_major && 8 == version.m_minor && 1 == version.m_release;
		}

		// Token: 0x0400CDA3 RID: 52643
		public const byte Major = 1;

		// Token: 0x0400CDA4 RID: 52644
		public const byte Minor = 8;

		// Token: 0x0400CDA5 RID: 52645
		public const byte Release = 1;

		// Token: 0x0400CDA6 RID: 52646
		[NonSerialized]
		public static string StageSuffix = "_dev003";

		// Token: 0x0400CDA7 RID: 52647
		[NonSerialized]
		public static string TrialSuffix = "";

		// Token: 0x0400CDA8 RID: 52648
		[SerializeField]
		public int m_major;

		// Token: 0x0400CDA9 RID: 52649
		[SerializeField]
		public int m_minor;

		// Token: 0x0400CDAA RID: 52650
		[SerializeField]
		public int m_release;
	}
}
