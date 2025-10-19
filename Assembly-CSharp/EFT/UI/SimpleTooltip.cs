using System;
using System.Threading;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E8E RID: 7822
	public class SimpleTooltip : Tooltip
	{
		// Token: 0x0600F158 RID: 61784 RVA: 0x0021A058 File Offset: 0x00218258
		public override void Awake()
		{
			base.Awake();
			this.layoutElement_0 = base.gameObject.GetComponent<LayoutElement>();
			if (this.layoutElement_0 != null)
			{
				this.float_0 = this.layoutElement_0.preferredWidth;
			}
		}

		// Token: 0x0600F159 RID: 61785 RVA: 0x005D7628 File Offset: 0x005D5828
		public CancellationToken Show(string text, Vector2? offset = null, float delay = 0f, float? maxWidth = null)
		{
			this.SetText(text);
			CancellationToken result = base.Show(offset ?? this.vector2_1, delay);
			this._label.color = new Color(this._label.color.r, this._label.color.g, this._label.color.b, 1f);
			if (this.layoutElement_0 != null)
			{
				this.layoutElement_0.preferredWidth = (maxWidth ?? this.float_0);
			}
			return result;
		}

		// Token: 0x0600F15A RID: 61786 RVA: 0x005D76D8 File Offset: 0x005D58D8
		public void ShowInventoryError(InventoryError error)
		{
			this.Show("<color=red>" + error.GetLocalizedDescription() + "</color>", null, 0f, null);
		}

		// Token: 0x0600F15B RID: 61787 RVA: 0x005D7718 File Offset: 0x005D5918
		public void ShowWarning(InventoryError warning)
		{
			this.Show("<color=orange>" + warning.GetLocalizedDescription() + "</color>", null, 0f, null);
		}

		// Token: 0x0600F15C RID: 61788 RVA: 0x0021A090 File Offset: 0x00218290
		public void SetText(string text)
		{
			this._label.text = text;
		}

		// Token: 0x0400B812 RID: 47122
		private readonly Vector2 vector2_1 = new Vector2(10f, 10f);

		// Token: 0x0400B813 RID: 47123
		[FormerlySerializedAs("_text")]
		[SerializeField]
		private TextMeshProUGUI _label;

		// Token: 0x0400B814 RID: 47124
		private LayoutElement layoutElement_0;

		// Token: 0x0400B815 RID: 47125
		private float float_0;
	}
}
