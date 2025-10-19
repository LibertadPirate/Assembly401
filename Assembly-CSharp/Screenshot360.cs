using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EFT;
using EFT.UI;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000843 RID: 2115
public class Screenshot360 : MonoBehaviour
{
	// Token: 0x06004482 RID: 17538 RVA: 0x0037CD4C File Offset: 0x0037AF4C
	public void method_0()
	{
		PrismEffects component = base.GetComponent<PrismEffects>();
		if (component)
		{
			component.useVignette = false;
		}
		CC_ContrastVignette component2 = base.GetComponent<CC_ContrastVignette>();
		if (component2)
		{
			component2.enabled = false;
		}
		global::ChromaticAberration component3 = base.GetComponent<global::ChromaticAberration>();
		if (component3)
		{
			component3.Shift = 0f;
		}
		SSAA component4 = base.GetComponent<SSAA>();
		if (component4)
		{
			component4.enabled = false;
		}
	}

	// Token: 0x06004483 RID: 17539 RVA: 0x0037CDB8 File Offset: 0x0037AFB8
	public void Setup(int resolution, string saveToFile, Vector3 direction, Vector3 up, int cameraDepth, PrismEffects masterPrismEffect, PostProcessLayer ppLayer)
	{
		this.method_0();
		this._saveToFilePath = saveToFile;
		this.camera_0 = base.GetComponent<Camera>();
		this.renderTexture_0 = new RenderTexture(resolution, resolution, 32, RenderTextureFormat.ARGB32);
		this.camera_0.targetTexture = this.renderTexture_0;
		this.camera_0.fieldOfView = 90f;
		this.camera_0.transform.LookAt(this.camera_0.transform.position + direction, up);
		this.camera_0.depth = (float)cameraDepth;
		this.camera_0.GetComponent<SSAAImpl>();
		if (masterPrismEffect != null && masterPrismEffect.useExposure)
		{
			PrismEffects component = base.GetComponent<PrismEffects>();
			if (component != null && component.useExposure)
			{
				masterPrismEffect.AddDependantEffectExposure(component);
			}
		}
		if (ppLayer != null)
		{
			PostProcessBundle bundle = ppLayer.GetBundle<AutoExposure>();
			if (bundle != null && bundle.settings.enabled.value)
			{
				PostProcessLayer component2 = base.GetComponent<PostProcessLayer>();
				if (component2 != null)
				{
					ppLayer.AddDependedPostProcessExposure(component2);
				}
			}
		}
	}

	// Token: 0x06004484 RID: 17540 RVA: 0x0037CEC4 File Offset: 0x0037B0C4
	public void ReadAndStoreResults()
	{
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = this.renderTexture_0;
		int width = this.renderTexture_0.width;
		Texture2D texture2D = new Texture2D(width, width, TextureFormat.RGB24, false);
		texture2D.ReadPixels(new Rect(0f, 0f, (float)width, (float)width), 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		this.camera_0.targetTexture = null;
		byte[] bytes = texture2D.EncodeToPNG();
		new FileInfo(this._saveToFilePath).Directory.Create();
		File.WriteAllBytes(this._saveToFilePath, bytes);
		RenderTexture.active = active;
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		UnityEngine.Object.DestroyImmediate(base.gameObject);
	}

	// Token: 0x06004485 RID: 17541 RVA: 0x001A547D File Offset: 0x001A367D
	public static IEnumerator smethod_0(Screenshot360[] comp360, int counter)
	{
		Screenshot360.Class597 @class = new Screenshot360.Class597(0);
		@class.comp360 = comp360;
		@class.counter = counter;
		return @class;
	}

	// Token: 0x06004486 RID: 17542 RVA: 0x0037CF74 File Offset: 0x0037B174
	public static Camera smethod_1()
	{
		GameObject gameObject = GameObject.Find("FPS Camera");
		if (gameObject == null)
		{
			Debug.LogError("FPS Camera not found! Can't make 360 screenshot");
			return null;
		}
		return gameObject.GetComponent<Camera>();
	}

	// Token: 0x06004487 RID: 17543 RVA: 0x0037CFA8 File Offset: 0x0037B1A8
	public static void Make360Screenshot(int cubemapSize, bool alignToHorizon)
	{
		Camera camera = Screenshot360.smethod_1();
		if (camera == null)
		{
			return;
		}
		GameObject[] array = new GameObject[]
		{
			UnityEngine.Object.Instantiate<GameObject>(camera.gameObject),
			UnityEngine.Object.Instantiate<GameObject>(camera.gameObject),
			UnityEngine.Object.Instantiate<GameObject>(camera.gameObject),
			UnityEngine.Object.Instantiate<GameObject>(camera.gameObject),
			UnityEngine.Object.Instantiate<GameObject>(camera.gameObject),
			UnityEngine.Object.Instantiate<GameObject>(camera.gameObject)
		};
		Screenshot360[] array2 = new Screenshot360[6];
		for (int i = 0; i < 6; i++)
		{
			array2[i] = array[i].AddComponent<Screenshot360>();
		}
		Vector3 vector = camera.transform.forward;
		Vector3 vector2 = camera.transform.right;
		Vector3 vector3 = camera.transform.up;
		if (alignToHorizon)
		{
			vector = new Vector3(vector.x, 0f, vector.z).normalized;
			vector2 = new Vector3(vector2.x, 0f, vector2.z).normalized;
			vector3 = Vector3.Cross(vector, vector2);
		}
		Debug.Log("360degree Screenshots will be saved to [" + Application.dataPath + "/Backgrounds/] ...");
		array2[0].Setup(cubemapSize, Application.dataPath + "/Backgrounds/Forward.png", vector, camera.transform.up, -100, null, null);
		PrismEffects component = array[0].GetComponent<PrismEffects>();
		PostProcessLayer component2 = array[0].GetComponent<PostProcessLayer>();
		if (component2 != null)
		{
			PostProcessBundle bundle = component2.GetBundle<AutoExposure>();
			if (bundle != null && bundle.settings.enabled.value)
			{
				component2.storeLastExposureTexture = true;
			}
		}
		array2[1].Setup(cubemapSize, Application.dataPath + "/Backgrounds/Right.png", vector2, vector3, -99, component, component2);
		array2[2].Setup(cubemapSize, Application.dataPath + "/Backgrounds/Left.png", -vector2, vector3, -98, component, component2);
		array2[3].Setup(cubemapSize, Application.dataPath + "/Backgrounds/Back.png", -vector, vector3, -97, component, component2);
		array2[4].Setup(cubemapSize, Application.dataPath + "/Backgrounds/Up.png", vector3, -vector, -96, component, component2);
		array2[5].Setup(cubemapSize, Application.dataPath + "/Backgrounds/Down.png", -vector3, vector, -95, component, component2);
		Screenshot360.smethod_4();
		array2[0].StartCoroutine(Screenshot360.smethod_0(array2, 2));
	}

	// Token: 0x06004488 RID: 17544 RVA: 0x0037D214 File Offset: 0x0037B414
	public static void smethod_2(Type monoBehaviourType)
	{
		UnityEngine.Object @object = UnityEngine.Object.FindObjectOfType(monoBehaviourType);
		if (@object != null)
		{
			Screenshot360.list_0.Add(new Screenshot360.Class596((@object as MonoBehaviour).gameObject));
		}
	}

	// Token: 0x06004489 RID: 17545 RVA: 0x001A5493 File Offset: 0x001A3693
	public static void smethod_3(GameObject go)
	{
		Screenshot360.list_0.Add(new Screenshot360.Class596(go));
	}

	// Token: 0x0600448A RID: 17546 RVA: 0x0037D24C File Offset: 0x0037B44C
	public static void smethod_4()
	{
		Player player = UnityEngine.Object.FindObjectOfType<Player>();
		if (player != null)
		{
			Screenshot360.smethod_3(player.HandsController.WeaponRoot.gameObject);
		}
		Screenshot360.smethod_2(typeof(SimpleCharacterController));
		Screenshot360.smethod_2(typeof(EftBattleUIScreen));
		Screenshot360.smethod_2(typeof(ExtractionTimersPanel));
	}

	// Token: 0x0600448B RID: 17547 RVA: 0x0037D2AC File Offset: 0x0037B4AC
	public static void smethod_5()
	{
		foreach (Screenshot360.Class596 @class in Screenshot360.list_0)
		{
			@class.AfterScreenshot();
		}
		Screenshot360.list_0.Clear();
	}

	// Token: 0x04003825 RID: 14373
	public string _saveToFilePath = "";

	// Token: 0x04003826 RID: 14374
	private RenderTexture renderTexture_0;

	// Token: 0x04003827 RID: 14375
	private Camera camera_0;

	// Token: 0x04003828 RID: 14376
	private static List<Screenshot360.Class596> list_0 = new List<Screenshot360.Class596>();

	// Token: 0x02002521 RID: 9505
	public class Class596
	{
		// Token: 0x06011655 RID: 71253 RVA: 0x00234C2B File Offset: 0x00232E2B
		public Class596(GameObject obj)
		{
			this.HiddenGameObject = obj;
			if (this.HiddenGameObject != null)
			{
				this.IsActive = this.HiddenGameObject.activeSelf;
				this.HiddenGameObject.SetActive(false);
			}
		}

		// Token: 0x06011656 RID: 71254 RVA: 0x00234C65 File Offset: 0x00232E65
		public void AfterScreenshot()
		{
			GameObject hiddenGameObject = this.HiddenGameObject;
			if (hiddenGameObject == null)
			{
				return;
			}
			hiddenGameObject.SetActive(this.IsActive);
		}

		// Token: 0x0400DB09 RID: 56073
		public GameObject HiddenGameObject;

		// Token: 0x0400DB0A RID: 56074
		public bool IsActive;
	}
}
