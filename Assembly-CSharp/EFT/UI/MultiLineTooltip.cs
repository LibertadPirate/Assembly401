using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F80 RID: 8064
	public class MultiLineTooltip : Tooltip
	{
		// Token: 0x0600F896 RID: 63638 RVA: 0x005F0EC0 File Offset: 0x005EF0C0
		public void Show(GClass3843 multiLineInfo)
		{
			if (multiLineInfo.Header == null && multiLineInfo.Lines == null)
			{
				return;
			}
			GClass3842[] lines = multiLineInfo.Lines;
			this.method_1(multiLineInfo.Header.Localized(null));
			this.method_2(lines.Length, this.list_0);
			this.method_3(lines, this.list_0);
			base.Show(default(Vector2), 0f);
		}

		// Token: 0x0600F897 RID: 63639 RVA: 0x0021FC37 File Offset: 0x0021DE37
		public void method_1(string header)
		{
			this._header.text = header;
		}

		// Token: 0x0600F898 RID: 63640 RVA: 0x005F0F28 File Offset: 0x005EF128
		public void method_2(int rowsNeededCount, List<MultiLineRow> rowList)
		{
			int num = rowsNeededCount - rowList.Count;
			for (int i = 0; i < num; i++)
			{
				MultiLineRow item = UnityEngine.Object.Instantiate<MultiLineRow>(this._multiLineRow, this._multiLineRow.transform.parent, false);
				rowList.Add(item);
			}
			rowList.ForEach(new Action<MultiLineRow>(MultiLineTooltip.Class3174.class3174_0.method_0));
		}

		// Token: 0x0600F899 RID: 63641 RVA: 0x005F0F94 File Offset: 0x005EF194
		public void method_3(GClass3842[] singleLineInfo, List<MultiLineRow> rowList)
		{
			for (int i = 0; i < singleLineInfo.Length; i++)
			{
				rowList[i].Show(singleLineInfo[i]);
			}
		}

		// Token: 0x0400BE78 RID: 48760
		[SerializeField]
		private MultiLineRow _multiLineRow;

		// Token: 0x0400BE79 RID: 48761
		[SerializeField]
		private TextMeshProUGUI _header;

		// Token: 0x0400BE7A RID: 48762
		private readonly List<MultiLineRow> list_0 = new List<MultiLineRow>();

		// Token: 0x02003681 RID: 13953
		[CompilerGenerated]
		[Serializable]
		public class Class3174
		{
			// Token: 0x0601518A RID: 86410 RVA: 0x0025D37D File Offset: 0x0025B57D
			public void method_0(MultiLineRow s)
			{
				s.HideGameObject();
			}

			// Token: 0x04011D9C RID: 73116
			public static readonly MultiLineTooltip.Class3174 class3174_0 = new MultiLineTooltip.Class3174();

			// Token: 0x04011D9D RID: 73117
			public static Action<MultiLineRow> action_0;
		}
	}
}
