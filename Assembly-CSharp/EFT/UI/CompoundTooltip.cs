using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F79 RID: 8057
	public class CompoundTooltip : Tooltip
	{
		// Token: 0x0600F881 RID: 63617 RVA: 0x005F05FC File Offset: 0x005EE7FC
		public void Show(List<GClass3841> textInfos, float delay = 0f)
		{
			this.method_1(textInfos.Count);
			this.method_2(textInfos);
			base.Show(default(Vector2), delay);
		}

		// Token: 0x0600F882 RID: 63618 RVA: 0x005F0630 File Offset: 0x005EE830
		public void method_1(int blocksNeeded)
		{
			int num = blocksNeeded - this.list_0.Count;
			int num2 = blocksNeeded - this.list_1.Count;
			for (int i = 0; i < num; i++)
			{
				CompoundTooltipHeader item = UnityEngine.Object.Instantiate<CompoundTooltipHeader>(this._header, this._header.transform.parent, false);
				this.list_0.Add(item);
			}
			for (int j = 0; j < num2; j++)
			{
				CompoundTooltipText item2 = UnityEngine.Object.Instantiate<CompoundTooltipText>(this._bodyText, this._bodyText.transform.parent, false);
				this.list_1.Add(item2);
			}
			this.list_0.ForEach(new Action<CompoundTooltipHeader>(CompoundTooltip.Class3172.class3172_0.method_0));
			this.list_1.ForEach(new Action<CompoundTooltipText>(CompoundTooltip.Class3172.class3172_0.method_1));
		}

		// Token: 0x0600F883 RID: 63619 RVA: 0x005F0720 File Offset: 0x005EE920
		public void method_2(List<GClass3841> textInfos)
		{
			for (int i = 0; i < textInfos.Count; i++)
			{
				this.list_0[i].Show(textInfos[i].Header);
				this.list_1[i].Show(textInfos[i].Text);
			}
		}

		// Token: 0x0400BE66 RID: 48742
		[SerializeField]
		private CompoundTooltipHeader _header;

		// Token: 0x0400BE67 RID: 48743
		[SerializeField]
		private CompoundTooltipText _bodyText;

		// Token: 0x0400BE68 RID: 48744
		private readonly List<CompoundTooltipHeader> list_0 = new List<CompoundTooltipHeader>();

		// Token: 0x0400BE69 RID: 48745
		private readonly List<CompoundTooltipText> list_1 = new List<CompoundTooltipText>();

		// Token: 0x0200367F RID: 13951
		[CompilerGenerated]
		[Serializable]
		public class Class3172
		{
			// Token: 0x06015180 RID: 86400 RVA: 0x0025D32D File Offset: 0x0025B52D
			public void method_0(CompoundTooltipHeader s)
			{
				s.HideGameObject();
			}

			// Token: 0x06015181 RID: 86401 RVA: 0x0025D335 File Offset: 0x0025B535
			public void method_1(CompoundTooltipText s)
			{
				s.HideGameObject();
			}

			// Token: 0x04011D94 RID: 73108
			public static readonly CompoundTooltip.Class3172 class3172_0 = new CompoundTooltip.Class3172();

			// Token: 0x04011D95 RID: 73109
			public static Action<CompoundTooltipHeader> action_0;

			// Token: 0x04011D96 RID: 73110
			public static Action<CompoundTooltipText> action_1;
		}
	}
}
