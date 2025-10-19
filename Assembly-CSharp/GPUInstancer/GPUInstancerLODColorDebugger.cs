using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C68 RID: 3176
	public class GPUInstancerLODColorDebugger : MonoBehaviour
	{
		// Token: 0x06006272 RID: 25202 RVA: 0x001B98C5 File Offset: 0x001B7AC5
		public void OnEnable()
		{
			if (this.gPUIManager != null)
			{
				base.StartCoroutine(this.method_0());
			}
		}

		// Token: 0x06006273 RID: 25203 RVA: 0x001B98E2 File Offset: 0x001B7AE2
		public void OnDisable()
		{
			if (this.gPUIManager != null)
			{
				this.method_1();
			}
		}

		// Token: 0x06006274 RID: 25204 RVA: 0x001B98F8 File Offset: 0x001B7AF8
		public void Reset()
		{
			if (base.GetComponent<GPUInstancerManager>() != null)
			{
				this.gPUIManager = base.GetComponent<GPUInstancerManager>();
			}
		}

		// Token: 0x06006275 RID: 25205 RVA: 0x001B9914 File Offset: 0x001B7B14
		public IEnumerator method_0()
		{
			GPUInstancerLODColorDebugger.Class890 @class = new GPUInstancerLODColorDebugger.Class890(0);
			@class.gpuinstancerLODColorDebugger_0 = this;
			return @class;
		}

		// Token: 0x06006276 RID: 25206 RVA: 0x00412BC0 File Offset: 0x00410DC0
		public void ChangeLODColors()
		{
			this.dictionary_0 = new Dictionary<Material, Color>();
			foreach (GClass1270 gclass in this.gPUIManager.runtimeDataList)
			{
				int num = 1;
				while (num < gclass.instanceLODs.Count && num <= this.lODColors.Count)
				{
					for (int i = 0; i < gclass.instanceLODs[num].renderers.Count; i++)
					{
						for (int j = 0; j < gclass.instanceLODs[num].renderers[i].materials.Count; j++)
						{
							if (gclass.instanceLODs[num].renderers[i].materials[j].HasProperty("_Color"))
							{
								this.dictionary_0.Add(gclass.instanceLODs[num].renderers[i].materials[j], gclass.instanceLODs[num].renderers[i].materials[j].color);
								gclass.instanceLODs[num].renderers[i].materials[j].color = this.lODColors[num - 1];
							}
						}
					}
					num++;
				}
			}
		}

		// Token: 0x06006277 RID: 25207 RVA: 0x00412D78 File Offset: 0x00410F78
		public void method_1()
		{
			if (this.dictionary_0 == null)
			{
				return;
			}
			foreach (GClass1270 gclass in this.gPUIManager.runtimeDataList)
			{
				int num = 1;
				while (num < gclass.instanceLODs.Count && num <= this.lODColors.Count)
				{
					for (int i = 0; i < gclass.instanceLODs[num].renderers.Count; i++)
					{
						for (int j = 0; j < gclass.instanceLODs[num].renderers[i].materials.Count; j++)
						{
							if (gclass.instanceLODs[num].renderers[i].materials[j].HasProperty("_Color") && this.dictionary_0.ContainsKey(gclass.instanceLODs[num].renderers[i].materials[j]))
							{
								gclass.instanceLODs[num].renderers[i].materials[j].color = this.dictionary_0[gclass.instanceLODs[num].renderers[i].materials[j]];
							}
						}
					}
					num++;
				}
			}
		}

		// Token: 0x040057D2 RID: 22482
		public GPUInstancerManager gPUIManager;

		// Token: 0x040057D3 RID: 22483
		public List<Color> lODColors = new List<Color>
		{
			Color.red,
			Color.blue,
			Color.yellow
		};

		// Token: 0x040057D4 RID: 22484
		private Dictionary<Material, Color> dictionary_0;
	}
}
