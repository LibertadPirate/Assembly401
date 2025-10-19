using System;
using UnityEngine;
using UnityEngine.UI;

namespace GPUInstancer
{
	// Token: 0x02000C35 RID: 3125
	public class TreeDemoSceneController : MonoBehaviour
	{
		// Token: 0x060060C6 RID: 24774 RVA: 0x001B898F File Offset: 0x001B6B8F
		public void Awake()
		{
			this.fps_0 = base.GetComponent<FPS>();
		}

		// Token: 0x060060C7 RID: 24775 RVA: 0x001B899D File Offset: 0x001B6B9D
		public void Start()
		{
			QualitySettings.shadowDistance = 450f;
		}

		// Token: 0x060060C8 RID: 24776 RVA: 0x001B89A9 File Offset: 0x001B6BA9
		public void Update()
		{
			this.FPSCountTextText.text = "FPS: " + this.fps_0.FPSCount.ToString();
		}

		// Token: 0x060060C9 RID: 24777 RVA: 0x00403838 File Offset: 0x00401A38
		public void ToggleManager()
		{
			this.manager.gameObject.SetActive(!this.manager.gameObject.activeSelf);
			this.GPUIStateText.text = (this.manager.gameObject.activeSelf ? "GPU Instancer ON" : "GPU Instancer OFF");
			this.GPUIStateText.color = (this.manager.gameObject.activeSelf ? Color.green : Color.red);
		}

		// Token: 0x04005563 RID: 21859
		public GPUInstancerTreeManager manager;

		// Token: 0x04005564 RID: 21860
		public Text GPUIStateText;

		// Token: 0x04005565 RID: 21861
		public Text FPSCountTextText;

		// Token: 0x04005566 RID: 21862
		private FPS fps_0;
	}
}
