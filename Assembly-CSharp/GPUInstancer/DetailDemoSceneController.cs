using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GPUInstancer
{
	// Token: 0x02000C30 RID: 3120
	public class DetailDemoSceneController : MonoBehaviour
	{
		// Token: 0x0600609E RID: 24734 RVA: 0x00402698 File Offset: 0x00400898
		public void Awake()
		{
			this.gameObject_0 = GameObject.Find("Canvas");
			this.gameObject_1 = GameObject.Find("SpaceShipControlsPanel");
			this.gameObject_2 = GameObject.Find("GrassMowerControlsPanel");
			this.gameObject_3 = GameObject.Find("LoadingInfoPanel");
			this.text_0 = GameObject.Find("CurrentQualityModeInfoText").GetComponent<Text>();
			this.text_0.text = "Current Quality Mode: " + this.qualityMode_0.ToString() + " Quality";
			this.transform_0 = UnityEngine.Object.FindObjectOfType<SpaceshipController>().transform;
			this.particleSystem_0 = this.transform_0.GetChild(0).GetChild(0).GetComponent<ParticleSystem>();
			this.transform_1 = UnityEngine.Object.FindObjectOfType<GrassMowerController>().transform;
			this.method_1(DetailDemoSceneController.CameraModes.FPMode);
			this.method_4(this.qualityMode_0);
			GClass1257.StartListeningGPUIEvent(GPUInstancerEventType.DetailInitializationFinished, new UnityAction(this.method_2));
		}

		// Token: 0x0600609F RID: 24735 RVA: 0x00402788 File Offset: 0x00400988
		public void Update()
		{
			if (Input.GetKeyUp(KeyCode.C))
			{
				this.method_0();
			}
			if (Input.GetKeyUp(KeyCode.U))
			{
				this.gameObject_0.gameObject.SetActive(!this.gameObject_0.gameObject.activeSelf);
			}
			if (Input.GetKeyUp(KeyCode.F1))
			{
				if (this.detailManager.gameObject.activeSelf && this.persistRemoval)
				{
					this.list_0 = GClass1257.GetDetailMapData(this.detailManager);
				}
				this.detailManager.gameObject.SetActive(!this.detailManager.gameObject.activeSelf);
				if (this.detailManager.gameObject.activeSelf)
				{
					if (this.persistRemoval && this.list_0 != null)
					{
						GClass1257.SetDetailMapData(this.detailManager, this.list_0);
					}
					this.gameObject_3.SetActive(true);
					GClass1257.SetCamera(this.gameObject_4.GetComponentInChildren<Camera>());
					GClass1257.StartListeningGPUIEvent(GPUInstancerEventType.DetailInitializationFinished, new UnityAction(this.method_2));
				}
				this.method_3(this.qualityMode_0);
			}
			if (Input.GetKeyUp(KeyCode.F2))
			{
				this.method_3(DetailDemoSceneController.QualityMode.Low);
			}
			if (Input.GetKeyUp(KeyCode.F3))
			{
				this.method_3(DetailDemoSceneController.QualityMode.Mid);
			}
			if (Input.GetKeyUp(KeyCode.F4))
			{
				this.method_3(DetailDemoSceneController.QualityMode.High);
			}
		}

		// Token: 0x060060A0 RID: 24736 RVA: 0x001B87CA File Offset: 0x001B69CA
		public void method_0()
		{
			this.method_1((this.cameraModes_0 + 1) % (DetailDemoSceneController.CameraModes)3);
		}

		// Token: 0x060060A1 RID: 24737 RVA: 0x004028D4 File Offset: 0x00400AD4
		public void method_1(DetailDemoSceneController.CameraModes cameraMode)
		{
			if (this.fpController && this.spaceshipCamera && this.grassMowerCamera)
			{
				this.fpController.SetActive(false);
				this.spaceshipCamera.SetActive(false);
				this.grassMowerCamera.SetActive(false);
				this.transform_0.GetComponent<SpaceshipController>().enabled = false;
				this.particleSystem_0.gameObject.SetActive(false);
				this.gameObject_1.gameObject.SetActive(false);
				this.transform_1.GetComponent<GrassMowerController>().enabled = false;
				this.transform_1.GetComponent<GPUInstancerInstanceRemover>().enabled = false;
				this.gameObject_2.gameObject.SetActive(false);
				switch (cameraMode)
				{
				case DetailDemoSceneController.CameraModes.FPMode:
					this.fpController.SetActive(true);
					this.gameObject_4 = this.fpController;
					break;
				case DetailDemoSceneController.CameraModes.SpaceshipMode:
					this.spaceshipCamera.SetActive(true);
					this.transform_0.GetComponent<SpaceshipController>().enabled = true;
					this.particleSystem_0.gameObject.SetActive(true);
					this.gameObject_1.gameObject.SetActive(true);
					this.gameObject_4 = this.spaceshipCamera;
					break;
				case DetailDemoSceneController.CameraModes.MowerMode:
					this.grassMowerCamera.SetActive(true);
					this.transform_1.GetComponent<GrassMowerController>().enabled = true;
					this.transform_1.GetComponent<GPUInstancerInstanceRemover>().enabled = true;
					this.gameObject_2.gameObject.SetActive(true);
					this.gameObject_4 = this.grassMowerCamera;
					break;
				}
				this.cameraModes_0 = cameraMode;
				GClass1257.SetCamera(this.gameObject_4.GetComponentInChildren<Camera>());
				return;
			}
			Debug.Log("Not all cameras are set. Please assign the relevant cameras from the inspector");
		}

		// Token: 0x060060A2 RID: 24738 RVA: 0x001B87DC File Offset: 0x001B69DC
		public void method_2()
		{
			this.gameObject_3.SetActive(false);
			GClass1257.StopListeningGPUIEvent(GPUInstancerEventType.DetailInitializationFinished, new UnityAction(this.method_2));
		}

		// Token: 0x060060A3 RID: 24739 RVA: 0x00402A8C File Offset: 0x00400C8C
		public void method_3(DetailDemoSceneController.QualityMode qualityMode)
		{
			if (!this.detailManager.gameObject.activeSelf)
			{
				this.text_0.text = "Current Quality Mode: GPU Instancer disabled (Unity terrain)";
				return;
			}
			this.text_0.text = "Current Quality Mode: " + qualityMode.ToString() + " Quality";
			if (this.qualityMode_0 == qualityMode)
			{
				return;
			}
			this.qualityMode_0 = qualityMode;
			this.method_4(qualityMode);
			GClass1257.UpdateDetailInstances(this.detailManager, true);
		}

		// Token: 0x060060A4 RID: 24740 RVA: 0x00402B08 File Offset: 0x00400D08
		public void method_4(DetailDemoSceneController.QualityMode qualityMode)
		{
			for (int i = 0; i < this.detailManager.prototypeList.Count; i++)
			{
				GPUInstancerDetailPrototype gpuinstancerDetailPrototype = (GPUInstancerDetailPrototype)this.detailManager.prototypeList[i];
				switch (qualityMode)
				{
				case DetailDemoSceneController.QualityMode.Low:
					gpuinstancerDetailPrototype.isBillboard = !gpuinstancerDetailPrototype.usePrototypeMesh;
					gpuinstancerDetailPrototype.useCrossQuads = false;
					gpuinstancerDetailPrototype.isShadowCasting = false;
					gpuinstancerDetailPrototype.maxDistance = 150f;
					break;
				case DetailDemoSceneController.QualityMode.Mid:
					gpuinstancerDetailPrototype.isBillboard = false;
					gpuinstancerDetailPrototype.useCrossQuads = !gpuinstancerDetailPrototype.usePrototypeMesh;
					gpuinstancerDetailPrototype.quadCount = 2;
					gpuinstancerDetailPrototype.isShadowCasting = gpuinstancerDetailPrototype.usePrototypeMesh;
					gpuinstancerDetailPrototype.maxDistance = 250f;
					break;
				case DetailDemoSceneController.QualityMode.High:
					gpuinstancerDetailPrototype.isBillboard = false;
					gpuinstancerDetailPrototype.useCrossQuads = !gpuinstancerDetailPrototype.usePrototypeMesh;
					gpuinstancerDetailPrototype.quadCount = 4;
					gpuinstancerDetailPrototype.isShadowCasting = true;
					gpuinstancerDetailPrototype.maxDistance = 500f;
					break;
				}
			}
		}

		// Token: 0x04005520 RID: 21792
		public GameObject fpController;

		// Token: 0x04005521 RID: 21793
		public GameObject spaceshipCamera;

		// Token: 0x04005522 RID: 21794
		public GameObject grassMowerCamera;

		// Token: 0x04005523 RID: 21795
		public GPUInstancerDetailManager detailManager;

		// Token: 0x04005524 RID: 21796
		public bool persistRemoval;

		// Token: 0x04005525 RID: 21797
		private GameObject gameObject_0;

		// Token: 0x04005526 RID: 21798
		private GameObject gameObject_1;

		// Token: 0x04005527 RID: 21799
		private GameObject gameObject_2;

		// Token: 0x04005528 RID: 21800
		private GameObject gameObject_3;

		// Token: 0x04005529 RID: 21801
		private Text text_0;

		// Token: 0x0400552A RID: 21802
		private Transform transform_0;

		// Token: 0x0400552B RID: 21803
		private Transform transform_1;

		// Token: 0x0400552C RID: 21804
		private GameObject gameObject_4;

		// Token: 0x0400552D RID: 21805
		private DetailDemoSceneController.CameraModes cameraModes_0;

		// Token: 0x0400552E RID: 21806
		private ParticleSystem particleSystem_0;

		// Token: 0x0400552F RID: 21807
		private DetailDemoSceneController.QualityMode qualityMode_0 = DetailDemoSceneController.QualityMode.High;

		// Token: 0x04005530 RID: 21808
		private List<int[,]> list_0;

		// Token: 0x02002724 RID: 10020
		public enum CameraModes
		{
			// Token: 0x0400E357 RID: 58199
			FPMode,
			// Token: 0x0400E358 RID: 58200
			SpaceshipMode,
			// Token: 0x0400E359 RID: 58201
			MowerMode
		}

		// Token: 0x02002725 RID: 10021
		public enum QualityMode
		{
			// Token: 0x0400E35B RID: 58203
			Low,
			// Token: 0x0400E35C RID: 58204
			Mid,
			// Token: 0x0400E35D RID: 58205
			High
		}
	}
}
