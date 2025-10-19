using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C63 RID: 3171
	public class GPUInstancerDrawCallColorDebugger : MonoBehaviour
	{
		// Token: 0x0600624E RID: 25166 RVA: 0x001B978B File Offset: 0x001B798B
		public void OnEnable()
		{
			if (this.gPUIManager != null)
			{
				base.StartCoroutine(this.method_0());
			}
		}

		// Token: 0x0600624F RID: 25167 RVA: 0x001B97A8 File Offset: 0x001B79A8
		public void OnDisable()
		{
			if (this.gPUIManager != null)
			{
				this.method_1();
			}
		}

		// Token: 0x06006250 RID: 25168 RVA: 0x001B97BE File Offset: 0x001B79BE
		public void Reset()
		{
			if (base.GetComponent<GPUInstancerManager>() != null)
			{
				this.gPUIManager = base.GetComponent<GPUInstancerManager>();
			}
		}

		// Token: 0x06006251 RID: 25169 RVA: 0x001B97DA File Offset: 0x001B79DA
		public IEnumerator method_0()
		{
			GPUInstancerDrawCallColorDebugger.Class889 @class = new GPUInstancerDrawCallColorDebugger.Class889(0);
			@class.gpuinstancerDrawCallColorDebugger_0 = this;
			return @class;
		}

		// Token: 0x06006252 RID: 25170 RVA: 0x0041149C File Offset: 0x0040F69C
		public void ChangeDrawCallColors()
		{
			this.dictionary_0 = new Dictionary<Material, Color>();
			if (this.removeMainTextureWhenColored)
			{
				this.dictionary_1 = new Dictionary<Material, Texture>();
			}
			else
			{
				this.dictionary_1 = null;
			}
			int num = 0;
			foreach (GClass1270 gclass in this.gPUIManager.runtimeDataList)
			{
				for (int i = 0; i < gclass.instanceLODs.Count; i++)
				{
					for (int j = 0; j < gclass.instanceLODs[i].renderers.Count; j++)
					{
						for (int k = 0; k < gclass.instanceLODs[i].renderers[j].materials.Count; k++)
						{
							if (gclass.instanceLODs[i].renderers[j].materials[k].HasProperty("_Color"))
							{
								this.dictionary_0.Add(gclass.instanceLODs[i].renderers[j].materials[k], gclass.instanceLODs[i].renderers[j].materials[k].color);
								gclass.instanceLODs[i].renderers[j].materials[k].color = ((num < this.drawCallColors.Count) ? this.drawCallColors[num] : UnityEngine.Random.ColorHSV());
							}
							if (this.dictionary_1 != null && gclass.instanceLODs[i].renderers[j].materials[k].HasProperty("_MainTex"))
							{
								this.dictionary_1.Add(gclass.instanceLODs[i].renderers[j].materials[k], gclass.instanceLODs[i].renderers[j].materials[k].mainTexture);
								gclass.instanceLODs[i].renderers[j].materials[k].mainTexture = null;
							}
							num++;
						}
					}
				}
			}
		}

		// Token: 0x06006253 RID: 25171 RVA: 0x00411740 File Offset: 0x0040F940
		public void method_1()
		{
			if (this.dictionary_0 == null)
			{
				return;
			}
			foreach (GClass1270 gclass in this.gPUIManager.runtimeDataList)
			{
				for (int i = 0; i < gclass.instanceLODs.Count; i++)
				{
					for (int j = 0; j < gclass.instanceLODs[i].renderers.Count; j++)
					{
						for (int k = 0; k < gclass.instanceLODs[i].renderers[j].materials.Count; k++)
						{
							if (gclass.instanceLODs[i].renderers[j].materials[k].HasProperty("_Color") && this.dictionary_0.ContainsKey(gclass.instanceLODs[i].renderers[j].materials[k]))
							{
								gclass.instanceLODs[i].renderers[j].materials[k].color = this.dictionary_0[gclass.instanceLODs[i].renderers[j].materials[k]];
							}
							if (this.dictionary_1 != null && gclass.instanceLODs[i].renderers[j].materials[k].HasProperty("_MainTex") && this.dictionary_1.ContainsKey(gclass.instanceLODs[i].renderers[j].materials[k]))
							{
								gclass.instanceLODs[i].renderers[j].materials[k].mainTexture = this.dictionary_1[gclass.instanceLODs[i].renderers[j].materials[k]];
							}
						}
					}
				}
			}
		}

		// Token: 0x040057A7 RID: 22439
		public GPUInstancerManager gPUIManager;

		// Token: 0x040057A8 RID: 22440
		public List<Color> drawCallColors = new List<Color>
		{
			Color.red,
			Color.blue,
			Color.yellow,
			Color.green,
			Color.magenta
		};

		// Token: 0x040057A9 RID: 22441
		public bool removeMainTextureWhenColored;

		// Token: 0x040057AA RID: 22442
		private Dictionary<Material, Color> dictionary_0;

		// Token: 0x040057AB RID: 22443
		private Dictionary<Material, Texture> dictionary_1;
	}
}
