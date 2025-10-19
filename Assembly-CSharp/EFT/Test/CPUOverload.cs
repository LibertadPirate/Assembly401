using System;
using System.Threading;
using UnityEngine;

namespace EFT.Test
{
	// Token: 0x02001319 RID: 4889
	public class CPUOverload : MonoBehaviour
	{
		// Token: 0x06009CE4 RID: 40164 RVA: 0x004D7F74 File Offset: 0x004D6174
		public static void SetOverload(int ms)
		{
			if (CPUOverload.gameObject_0 == null)
			{
				CPUOverload.gameObject_0 = new GameObject();
				CPUOverload.gameObject_0.AddComponent<CPUOverload>();
			}
			else if (CPUOverload.gameObject_0.GetComponent<CPUOverload>() == null)
			{
				CPUOverload.gameObject_0.AddComponent<CPUOverload>();
			}
			CPUOverload.int_0 = ((ms <= 0) ? 0 : ms);
			CPUOverload.gameObject_0.SetActive(ms > 0);
		}

		// Token: 0x06009CE5 RID: 40165 RVA: 0x001E0152 File Offset: 0x001DE352
		public void Update()
		{
			if (CPUOverload.int_0 > 0)
			{
				Thread.Sleep(CPUOverload.int_0);
			}
		}

		// Token: 0x04007F66 RID: 32614
		private static GameObject gameObject_0;

		// Token: 0x04007F67 RID: 32615
		private static int int_0;
	}
}
