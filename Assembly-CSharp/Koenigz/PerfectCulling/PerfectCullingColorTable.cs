using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BBC RID: 3004
	[CreateAssetMenu]
	public class PerfectCullingColorTable : ScriptableObject
	{
		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06005DB9 RID: 23993 RVA: 0x001B6A54 File Offset: 0x001B4C54
		public static PerfectCullingColorTable Instance
		{
			get
			{
				return PerfectCullingResourcesLocator.Instance.ColorTable;
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06005DBA RID: 23994 RVA: 0x001B6A60 File Offset: 0x001B4C60
		public Color32[] Colors
		{
			get
			{
				return this.m_colors;
			}
		}

		// Token: 0x06005DBB RID: 23995 RVA: 0x003F63EC File Offset: 0x003F45EC
		[ContextMenu("Generate")]
		public void method_0()
		{
			List<Color32> list = new List<Color32>(65535);
			for (int i = 0; i <= 255; i++)
			{
				for (int j = 0; j <= 255; j++)
				{
					Color32 color = new Color32(0, (byte)i, (byte)j, byte.MaxValue);
					if (!(color == GClass1224.ClearColor))
					{
						list.Add(color);
					}
				}
			}
			int k = list.Count;
			while (k > 1)
			{
				k--;
				int num = UnityEngine.Random.Range(0, k + 1);
				List<Color32> list2 = list;
				int index = num;
				List<Color32> list3 = list;
				int index2 = k;
				Color32 value = list[k];
				Color32 value2 = list[num];
				list2[index] = value;
				list3[index2] = value2;
			}
			this.m_colors = list.ToArray();
		}

		// Token: 0x04005310 RID: 21264
		[HideInInspector]
		[SerializeField]
		private Color32[] m_colors;
	}
}
