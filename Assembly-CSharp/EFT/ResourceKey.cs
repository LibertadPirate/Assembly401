using System;
using System.IO;
using JetBrains.Annotations;

namespace EFT
{
	// Token: 0x020011F8 RID: 4600
	[GAttribute29]
	[Serializable]
	public class ResourceKey
	{
		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x0600904B RID: 36939 RVA: 0x001D8939 File Offset: 0x001D6B39
		public string FileName
		{
			get
			{
				return Path.GetFileNameWithoutExtension(this.path);
			}
		}

		// Token: 0x0600904C RID: 36940 RVA: 0x004AE230 File Offset: 0x004AC430
		[CanBeNull]
		public string ToAssetName()
		{
			if (!string.IsNullOrEmpty(this.rcid))
			{
				return this.rcid;
			}
			if (string.IsNullOrEmpty(this.path))
			{
				return null;
			}
			string text = Path.GetDirectoryName(this.path);
			if (!string.IsNullOrEmpty(text))
			{
				text += "/";
			}
			return (text + Path.GetFileNameWithoutExtension(this.path)).ToLower();
		}

		// Token: 0x0600904D RID: 36941 RVA: 0x004AE298 File Offset: 0x004AC498
		public bool Equals(ResourceKey other)
		{
			return string.Equals(this.path, other.path) && (string.Equals(this.rcid, other.rcid) || (string.IsNullOrEmpty(this.rcid) && string.IsNullOrEmpty(other.rcid)));
		}

		// Token: 0x0600904E RID: 36942 RVA: 0x001D8946 File Offset: 0x001D6B46
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((ResourceKey)obj)));
		}

		// Token: 0x0600904F RID: 36943 RVA: 0x001D8974 File Offset: 0x001D6B74
		public override int GetHashCode()
		{
			return ((!string.IsNullOrEmpty(this.path)) ? this.path.GetHashCode() : 0) * 397 ^ ((!string.IsNullOrEmpty(this.rcid)) ? this.rcid.GetHashCode() : 0);
		}

		// Token: 0x06009050 RID: 36944 RVA: 0x001D89B3 File Offset: 0x001D6BB3
		public static bool operator ==(ResourceKey left, ResourceKey right)
		{
			return object.Equals(left, right);
		}

		// Token: 0x06009051 RID: 36945 RVA: 0x001D89BC File Offset: 0x001D6BBC
		public static bool operator !=(ResourceKey left, ResourceKey right)
		{
			return !object.Equals(left, right);
		}

		// Token: 0x06009052 RID: 36946 RVA: 0x001D89C8 File Offset: 0x001D6BC8
		public override string ToString()
		{
			return string.Format("{0} path='{1}', rcid='{2}'", base.GetType(), this.path, this.rcid);
		}

		// Token: 0x06009053 RID: 36947 RVA: 0x001D89E6 File Offset: 0x001D6BE6
		public bool IsEmpty()
		{
			return string.IsNullOrEmpty(this.path);
		}

		// Token: 0x0400791C RID: 31004
		public static readonly ResourceKey EmptyResourceKey = new ResourceKey();

		// Token: 0x0400791D RID: 31005
		[GAttribute30]
		public string path;

		// Token: 0x0400791E RID: 31006
		[GAttribute30]
		public string rcid;
	}
}
