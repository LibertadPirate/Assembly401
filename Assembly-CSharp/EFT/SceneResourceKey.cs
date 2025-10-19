using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x020011F7 RID: 4599
	[GAttribute29]
	[Serializable]
	public class SceneResourceKey : ResourceKey, ISceneResource
	{
		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x06009046 RID: 36934 RVA: 0x001D88D7 File Offset: 0x001D6AD7
		// (set) Token: 0x06009047 RID: 36935 RVA: 0x001D88DF File Offset: 0x001D6ADF
		[GAttribute31]
		public bool onlyOffline
		{
			get
			{
				return this._onlyOffline;
			}
			set
			{
				this._onlyOffline = value;
			}
		}

		// Token: 0x06009048 RID: 36936 RVA: 0x001D88E8 File Offset: 0x001D6AE8
		public bool Equals(SceneResourceKey other)
		{
			return base.Equals(other) && this.onlyOffline == other.onlyOffline;
		}

		// Token: 0x06009049 RID: 36937 RVA: 0x001D8903 File Offset: 0x001D6B03
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((SceneResourceKey)obj)));
		}

		// Token: 0x0400791B RID: 31003
		[SerializeField]
		public bool _onlyOffline;
	}
}
