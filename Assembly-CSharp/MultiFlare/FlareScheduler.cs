using System;
using UnityEngine;

namespace MultiFlare
{
	// Token: 0x020009BB RID: 2491
	public class FlareScheduler : MonoBehaviour
	{
		// Token: 0x0600517D RID: 20861 RVA: 0x001AE797 File Offset: 0x001AC997
		public void Awake()
		{
			GClass1023.Instance.IsRenderingEnabled = true;
			GClass1023.Instance.Initialize();
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x0600517E RID: 20862 RVA: 0x001AE7B9 File Offset: 0x001AC9B9
		public void OnDestroy()
		{
			GClass1023.Instance.Dispose();
		}

		// Token: 0x0600517F RID: 20863 RVA: 0x001AE7C5 File Offset: 0x001AC9C5
		public void Update()
		{
			GClass1023.Instance.StartRendering();
		}

		// Token: 0x06005180 RID: 20864 RVA: 0x001AE7D1 File Offset: 0x001AC9D1
		public void LateUpdate()
		{
			GClass1023.Instance.CompleteRendering();
			GClass1023.Instance.RenderInstantBatches();
		}
	}
}
