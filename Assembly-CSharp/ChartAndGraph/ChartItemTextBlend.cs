using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000EE6 RID: 3814
	public class ChartItemTextBlend : ChartItemLerpEffect
	{
		// Token: 0x060075E6 RID: 30182 RVA: 0x00457838 File Offset: 0x00455A38
		public override void Start()
		{
			base.Start();
			this.text_0 = base.GetComponent<Text>();
			this.shadow_0 = base.GetComponents<Shadow>();
			foreach (Shadow shadow in this.shadow_0)
			{
				this.dictionary_0.Add(shadow, shadow.effectColor.a);
			}
			this.ApplyLerp(0f);
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x060075E7 RID: 30183 RVA: 0x001C7022 File Offset: 0x001C5222
		public override Quaternion Quaternion_0
		{
			get
			{
				return Quaternion.identity;
			}
		}

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x060075E8 RID: 30184 RVA: 0x001C7029 File Offset: 0x001C5229
		public override Vector3 Vector3_0
		{
			get
			{
				return new Vector3(1f, 1f, 1f);
			}
		}

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x060075E9 RID: 30185 RVA: 0x001C703F File Offset: 0x001C523F
		public override Vector3 Vector3_1
		{
			get
			{
				return Vector3.zero;
			}
		}

		// Token: 0x060075EA RID: 30186 RVA: 0x001C7046 File Offset: 0x001C5246
		public override float GetStartValue()
		{
			if (this.text_0 != null)
			{
				return this.text_0.color.a;
			}
			return 0f;
		}

		// Token: 0x060075EB RID: 30187 RVA: 0x001C706C File Offset: 0x001C526C
		public CanvasRenderer method_3()
		{
			if (this.canvasRenderer_0 == null)
			{
				this.canvasRenderer_0 = base.GetComponent<CanvasRenderer>();
			}
			return this.canvasRenderer_0;
		}

		// Token: 0x060075EC RID: 30188 RVA: 0x004578A0 File Offset: 0x00455AA0
		public override void ApplyLerp(float value)
		{
			for (int i = 0; i < this.shadow_0.Length; i++)
			{
				Shadow shadow = this.shadow_0[i];
				float b;
				if (this.dictionary_0.TryGetValue(shadow, out b))
				{
					Color effectColor = shadow.effectColor;
					effectColor.a = Mathf.Lerp(0f, b, value);
					shadow.effectColor = effectColor;
				}
			}
			if (this.text_0 != null)
			{
				Color color = this.text_0.color;
				color.a = Mathf.Clamp(value, 0f, 1f);
				this.text_0.color = color;
				CanvasRenderer canvasRenderer = this.method_3();
				if (canvasRenderer != null)
				{
					if (value <= 0f)
					{
						if (!canvasRenderer.cull)
						{
							canvasRenderer.cull = true;
							return;
						}
					}
					else if (canvasRenderer.cull)
					{
						canvasRenderer.cull = false;
					}
				}
			}
		}

		// Token: 0x040064F6 RID: 25846
		private Text text_0;

		// Token: 0x040064F7 RID: 25847
		private Shadow[] shadow_0;

		// Token: 0x040064F8 RID: 25848
		private Dictionary<UnityEngine.Object, float> dictionary_0 = new Dictionary<UnityEngine.Object, float>();

		// Token: 0x040064F9 RID: 25849
		private CanvasRenderer canvasRenderer_0;
	}
}
