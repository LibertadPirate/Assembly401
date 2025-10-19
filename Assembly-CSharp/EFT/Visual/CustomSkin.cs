using System;
using Diz.Skinning;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001353 RID: 4947
	public class CustomSkin<TSkin> : AbstractSkin
	{
		// Token: 0x1700176A RID: 5994
		// (get) Token: 0x06009E85 RID: 40581 RVA: 0x001E1545 File Offset: 0x001DF745
		public override SkinnedMeshRenderer SkinnedMeshRenderer
		{
			get
			{
				return this.Skin.SkinnedMeshRenderer;
			}
		}

		// Token: 0x06009E86 RID: 40582 RVA: 0x001E1552 File Offset: 0x001DF752
		public override void ApplySkin()
		{
			this.Skin.ApplySkin();
		}

		// Token: 0x06009E87 RID: 40583 RVA: 0x001E155F File Offset: 0x001DF75F
		public override void Unskin()
		{
			this.Skin.Unskin();
		}

		// Token: 0x040080C5 RID: 32965
		public Skin Skin;

		// Token: 0x040080C6 RID: 32966
		public TSkin Data;
	}
}
