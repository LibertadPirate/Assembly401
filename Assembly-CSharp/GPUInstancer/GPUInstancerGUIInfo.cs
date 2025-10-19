using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C65 RID: 3173
	public class GPUInstancerGUIInfo : MonoBehaviour
	{
		// Token: 0x06006258 RID: 25176 RVA: 0x00411AB4 File Offset: 0x0040FCB4
		public void OnGUI()
		{
			if (GPUInstancerManager.activeManagerList != null)
			{
				if (GPUInstancerManager.showRenderedAmount != this.showRenderedAmount)
				{
					GPUInstancerManager.showRenderedAmount = this.showRenderedAmount;
				}
				int num = 0;
				string name = "";
				Color color = GUI.color;
				GUI.color = Color.red;
				if (this.showRenderedAmount)
				{
					GUI.Label(new Rect(10f, (float)(Screen.height - 30), 700f, 30f), "SHOWING RENDERED AMOUNTS! FRAME RATE WILL DROP!");
					num += 30;
				}
				foreach (GPUInstancerManager gpuinstancerManager in GPUInstancerManager.activeManagerList)
				{
					int enabledCount = 0;
					if (gpuinstancerManager is GPUInstancerPrefabManager)
					{
						if (!this.showPrefabManagers)
						{
							continue;
						}
						name = "prefab";
						enabledCount = ((GPUInstancerPrefabManager)gpuinstancerManager).GetEnabledPrefabCount();
					}
					else if (gpuinstancerManager is GPUInstancerTreeManager)
					{
						if (!this.showTreeManagers)
						{
							continue;
						}
						name = "tree";
					}
					else if (gpuinstancerManager is GPUInstancerDetailManager)
					{
						if (!this.showDetailManagers)
						{
							continue;
						}
						name = "detail";
					}
					if (this.showPrototypesSeparate)
					{
						using (List<GClass1270>.Enumerator enumerator2 = gpuinstancerManager.runtimeDataList.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								GClass1270 gclass = enumerator2.Current;
								GPUInstancerGUIInfo.list_0[0] = gclass;
								GPUInstancerGUIInfo.smethod_0(gclass.prototype.ToString(), GPUInstancerGUIInfo.list_0, this.showRenderedAmount, num, enabledCount);
								num += GClass1262.DEBUG_INFO_SIZE;
							}
							continue;
						}
					}
					GPUInstancerGUIInfo.smethod_0(name, gpuinstancerManager.runtimeDataList, this.showRenderedAmount, num, enabledCount);
					num += GClass1262.DEBUG_INFO_SIZE;
				}
				GUI.color = color;
			}
		}

		// Token: 0x06006259 RID: 25177 RVA: 0x001B9810 File Offset: 0x001B7A10
		public void OnDisable()
		{
			if (this.showRenderedAmount)
			{
				GPUInstancerManager.showRenderedAmount = false;
			}
		}

		// Token: 0x0600625A RID: 25178 RVA: 0x00411C90 File Offset: 0x0040FE90
		public static void smethod_0(string name, List<GClass1270> runtimeDataList, bool showRenderedAmount, int startPos, int enabledCount)
		{
			if (runtimeDataList != null && runtimeDataList.Count != 0)
			{
				int num = 0;
				for (int i = 0; i < runtimeDataList.Count; i++)
				{
					num += runtimeDataList[i].instanceCount;
				}
				GUI.Label(new Rect(10f, (float)(Screen.height - startPos - 45), 700f, 30f), "Total " + name + " prototype count: " + runtimeDataList.Count.ToString());
				GUI.Label(new Rect(10f, (float)(Screen.height - startPos - 25), 700f, 30f), "Total " + name + " instance count: " + num.ToString());
				if (showRenderedAmount)
				{
					GUI.Label(new Rect(10f, (float)(Screen.height - startPos - 65), 700f, 30f), "Rendered " + name + " instance count: " + GPUInstancerGUIInfo.smethod_1<GClass1270>(runtimeDataList, false));
					GUI.Label(new Rect(10f, (float)(Screen.height - startPos - 85), 700f, 30f), "Rendered Shadow " + name + " instance count: " + GPUInstancerGUIInfo.smethod_1<GClass1270>(runtimeDataList, true));
				}
				if (enabledCount > 0)
				{
					GUI.Label(new Rect(10f, (float)(Screen.height - startPos - 105), 700f, 30f), "Instancing disabled " + name + " instance count: " + enabledCount.ToString());
				}
				return;
			}
			GUI.Label(new Rect(10f, (float)(Screen.height - startPos - 25), 700f, 30f), "There are no " + name + " instance prototypes to render!");
		}

		// Token: 0x0600625B RID: 25179 RVA: 0x00411E3C File Offset: 0x0041003C
		public static string smethod_1<T>(List<T> runtimeData, bool isShadow = false) where T : GClass1270
		{
			int num = 0;
			int num2 = 1;
			for (int i = 0; i < runtimeData.Count; i++)
			{
				if (num2 < runtimeData[i].instanceLODs.Count)
				{
					num2 = runtimeData[i].instanceLODs.Count;
				}
			}
			int[] array = new int[num2];
			for (int j = 0; j < runtimeData.Count; j++)
			{
				if (isShadow)
				{
					if (runtimeData[j].shadowArgs != null && runtimeData[j].shadowArgs.Length != 0)
					{
						for (int k = 0; k < runtimeData[j].instanceLODs.Count; k++)
						{
							array[k] += (int)runtimeData[j].shadowArgs[runtimeData[j].instanceLODs[k].argsBufferOffset + 1];
						}
					}
				}
				else if (runtimeData[j].args != null && runtimeData[j].args.Length != 0)
				{
					for (int l = 0; l < runtimeData[j].instanceLODs.Count; l++)
					{
						array[l] += (int)runtimeData[j].args[runtimeData[j].instanceLODs[l].argsBufferOffset + 1];
					}
				}
			}
			string text = "";
			for (int m = 0; m < array.Length; m++)
			{
				num += array[m];
				text = string.Concat(new string[]
				{
					text,
					"LOD",
					m.ToString(),
					": ",
					array[m].ToString(),
					(m == array.Length - 1) ? "" : ", "
				});
			}
			return num.ToString() + " (" + text + ")";
		}

		// Token: 0x040057AE RID: 22446
		public bool showRenderedAmount;

		// Token: 0x040057AF RID: 22447
		public bool showPrototypesSeparate;

		// Token: 0x040057B0 RID: 22448
		public bool showPrefabManagers = true;

		// Token: 0x040057B1 RID: 22449
		public bool showDetailManagers = true;

		// Token: 0x040057B2 RID: 22450
		public bool showTreeManagers = true;

		// Token: 0x040057B3 RID: 22451
		private static List<GClass1270> list_0 = new List<GClass1270>
		{
			null
		};
	}
}
