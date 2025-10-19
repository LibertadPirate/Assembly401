using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000970 RID: 2416
[ExecuteInEditMode]
public class ScreenshotCreator : MonoBehaviour
{
	// Token: 0x06004EBB RID: 20155 RVA: 0x001AC63C File Offset: 0x001AA83C
	public void Create()
	{
		this.list.Add(new ScreenshotCreator.CameraObject());
	}

	// Token: 0x06004EBC RID: 20156 RVA: 0x001AC64E File Offset: 0x001AA84E
	public void RequestDelete(int id)
	{
		this.list[id].deleteQuestion = true;
	}

	// Token: 0x06004EBD RID: 20157 RVA: 0x001AC662 File Offset: 0x001AA862
	public void Delete(int id)
	{
		this.list.Remove(this.list[id]);
		if (this.list.Count == 0)
		{
			this.Create();
		}
	}

	// Token: 0x06004EBE RID: 20158 RVA: 0x001AC68F File Offset: 0x001AA88F
	public void Awake()
	{
		if (this.list.Count == 0)
		{
			this.Create();
			this.list[0].cam = Camera.main.gameObject;
		}
	}

	// Token: 0x06004EBF RID: 20159 RVA: 0x003BFE2C File Offset: 0x003BE02C
	public void LateUpdate()
	{
		if (Input.anyKeyDown)
		{
			for (int i = 0; i < this.list.Count; i++)
			{
				if (this.list[i].hotkey != ScreenshotCreator.CameraObject.Hotkey.Hotkey && Input.GetKeyDown(this.list[i].hotkey.ToString().ToLower()))
				{
					if (this.list[i] != null)
					{
						if (this.captureMethod == ScreenshotCreator.CaptureMethod.RenderTexture)
						{
							Camera component = this.list[i].cam.GetComponent<Camera>();
							if (component == null)
							{
								this.CaptureScreenshots(i, true);
							}
							else
							{
								this.CaptureRenderTexture(component, i);
							}
						}
						else if (this.captureMethod == ScreenshotCreator.CaptureMethod.CaptureScreenshot)
						{
							this.CaptureScreenshots(i, false);
						}
						else
						{
							base.StartCoroutine(this.CaptureCutout(i));
						}
						this.lastCam = this.list[this.lastCamID].cam.GetComponent<Camera>();
					}
					else
					{
						Debug.Log("Screenshot by Hotkey (" + this.list[i].hotkey.ToString() + ") could not be created! Camera not available.");
					}
				}
			}
		}
	}

	// Token: 0x06004EC0 RID: 20160 RVA: 0x003BFF64 File Offset: 0x003BE164
	public void method_0(int id)
	{
		for (int i = 0; i < this.list.Count; i++)
		{
			if (this.list[i].cam != null)
			{
				this.list[i].cam.SetActive(false);
			}
		}
		this.list[id].cam.SetActive(true);
	}

	// Token: 0x06004EC1 RID: 20161 RVA: 0x003BFFD0 File Offset: 0x003BE1D0
	public string getSaveDirectory()
	{
		string str = (this.customDirectory != "") ? this.customDirectory : "Screenshots";
		if (this.applicationPath)
		{
			return Application.persistentDataPath + "/" + str + "/";
		}
		return Directory.GetCurrentDirectory() + "/" + str + "/";
	}

	// Token: 0x06004EC2 RID: 20162 RVA: 0x003C0030 File Offset: 0x003BE230
	public string method_1()
	{
		string saveDirectory = this.getSaveDirectory();
		if (!Directory.Exists(saveDirectory))
		{
			Directory.CreateDirectory(saveDirectory);
		}
		return saveDirectory;
	}

	// Token: 0x06004EC3 RID: 20163 RVA: 0x003C0054 File Offset: 0x003BE254
	public void method_2()
	{
		this.guistyle_0 = new GUIStyle(GUI.skin.box);
		int num = 16;
		Color[] array = new Color[256];
		for (int i = 0; i < num; i++)
		{
			int j = 0;
			while (j < num)
			{
				if (i == 0 || i == num - 1 || j == 0)
				{
					goto IL_69;
				}
				if (j == num - 1)
				{
					goto IL_69;
				}
				array[i * num + j] = new Color(1f, 1f, 1f, 0.1f);
				IL_7A:
				j++;
				continue;
				IL_69:
				array[i * num + j] = Color.white;
				goto IL_7A;
			}
		}
		Texture2D texture2D = new Texture2D(num, num);
		texture2D.name = "ScreenshotCreator";
		texture2D.SetPixels(array);
		texture2D.Apply();
		this.guistyle_0.normal.background = texture2D;
	}

	// Token: 0x06004EC4 RID: 20164 RVA: 0x003C0120 File Offset: 0x003BE320
	public void method_3()
	{
		this.cutoutPosition.x = Mathf.Clamp(this.cutoutPosition.x, this.cutoutSize.x / 2f, (float)Screen.width - this.cutoutSize.x / 2f);
		this.cutoutPosition.y = Mathf.Clamp(this.cutoutPosition.y, this.cutoutSize.y / 2f, (float)Screen.height - this.cutoutSize.y / 2f);
		this.cutoutSize.x = Mathf.Clamp(this.cutoutSize.x, 0f, (float)Screen.width);
		this.cutoutSize.y = Mathf.Clamp(this.cutoutSize.y, 0f, (float)Screen.height);
	}

	// Token: 0x06004EC5 RID: 20165 RVA: 0x003C0204 File Offset: 0x003BE404
	public void OnGUI()
	{
		if (this.vector2_0.x == this.cutoutPosition.x && this.vector2_0.y == this.cutoutPosition.y && this.vector2_1.x == this.cutoutSize.x && this.vector2_1.y == this.cutoutSize.y)
		{
			this.float_0 -= Time.deltaTime;
		}
		else
		{
			this.float_0 = 1f;
		}
		this.vector2_0 = this.cutoutPosition;
		this.vector2_1 = this.cutoutSize;
		if (this.float_0 <= 0f)
		{
			return;
		}
		if (this.captureMethod == ScreenshotCreator.CaptureMethod.Cutout)
		{
			this.method_2();
			this.method_3();
			GUI.Box(new Rect(this.cutoutPosition.x - this.cutoutSize.x / 2f, this.cutoutPosition.y - this.cutoutSize.y / 2f, this.cutoutSize.x, this.cutoutSize.y), "", this.guistyle_0);
		}
	}

	// Token: 0x06004EC6 RID: 20166 RVA: 0x001AC6BF File Offset: 0x001AA8BF
	public void CaptureCutoutVoid(int id)
	{
		if (this.singleCamera)
		{
			this.method_0(id);
		}
		base.StartCoroutine(this.CaptureCutout(id));
	}

	// Token: 0x06004EC7 RID: 20167 RVA: 0x001AC6DE File Offset: 0x001AA8DE
	public IEnumerator CaptureCutout(int id)
	{
		ScreenshotCreator.Class704 @class = new ScreenshotCreator.Class704(0);
		@class.screenshotCreator_0 = this;
		@class.id = id;
		return @class;
	}

	// Token: 0x06004EC8 RID: 20168 RVA: 0x003C0330 File Offset: 0x003BE530
	public void method_4()
	{
		if (this.cutoutSize.x <= 8f || this.cutoutSize.y <= 8f)
		{
			Debug.Log("[ScreenshotCreator] A size of less than 8x8 pixels for Cutout has been detected!");
			if (Screen.width < 500 || Screen.height < 500)
			{
				Debug.Log("[ScreenshotCreator] Reset to 500x500 pixels!");
				this.cutoutSize = new Vector2(500f, 500f);
				return;
			}
			Debug.Log(string.Concat(new string[]
			{
				"[ScreenshotCreator] Reset to ",
				Screen.width.ToString(),
				"x",
				Screen.height.ToString(),
				" pixels!"
			}));
			this.cutoutSize = new Vector2((float)Screen.width, (float)Screen.height);
		}
	}

	// Token: 0x06004EC9 RID: 20169 RVA: 0x003C0408 File Offset: 0x003BE608
	public void CaptureScreenshots(int id, bool fallback)
	{
		if (this.singleCamera)
		{
			this.method_0(id);
		}
		string text = this.method_1() + this.getFileName(id);
		ScreenCapture.CaptureScreenshot(text, this.captureSizeMultiplier);
		if (fallback)
		{
			Debug.Log("Fallback to Application.CaptureScreenshot because a GameObject without Camera (or Camera group) was used. Screenshot saved to: " + text);
			return;
		}
		Debug.Log("Screenshot saved to: " + text);
	}

	// Token: 0x06004ECA RID: 20170 RVA: 0x003C0468 File Offset: 0x003BE668
	public void CaptureRenderTexture(Camera attachedCam, int id)
	{
		for (int i = 0; i < this.list.Count; i++)
		{
			if (this.list[i].cam != null)
			{
				this.list[i].cam.SetActive(false);
			}
		}
		this.list[id].cam.SetActive(true);
		string text = this.method_1() + this.getFileName(id);
		int num = (int)((float)attachedCam.pixelWidth * this.renderSizeMultiplier);
		int num2 = (int)((float)attachedCam.pixelHeight * this.renderSizeMultiplier);
		RenderTexture renderTexture = new RenderTexture(num, num2, 24);
		renderTexture.name = "ScreenshotCreater RT";
		attachedCam.targetTexture = renderTexture;
		Texture2D texture2D = new Texture2D(num, num2, TextureFormat.RGB24, false);
		texture2D.name = "ScreenshotCreator";
		attachedCam.Render();
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, (float)num, (float)num2), 0, 0);
		attachedCam.targetTexture = null;
		RenderTexture.active = null;
		UnityEngine.Object.DestroyImmediate(renderTexture);
		byte[] bytes = texture2D.EncodeToPNG();
		File.WriteAllBytes(text, bytes);
		Debug.Log("Screenshot saved to: " + text);
	}

	// Token: 0x06004ECB RID: 20171 RVA: 0x003C0594 File Offset: 0x003BE794
	public string getFileName(int camID)
	{
		string text = "";
		if (this.customName != "")
		{
			text += this.customName;
		}
		else
		{
			string[] array = Application.dataPath.Split("/"[0], StringSplitOptions.None);
			text += array[array.Length - 2];
		}
		if (this.includeCamName)
		{
			text += "_";
			if (camID >= 0 && camID < this.list.Count && this.list[camID] != null && !(this.list[camID].cam == null))
			{
				text += this.list[camID].cam.name;
				this.lastCamID = camID;
			}
			else
			{
				text += "CameraName";
				this.lastCamID = 0;
			}
		}
		if (this.includeDate)
		{
			text += "_";
			text += EFTDateTimeClass.Now.ToString("yyyy-MM-dd-HH-mm-ss");
		}
		if (this.includeResolution)
		{
			text += "_";
			text += this.getResolution();
		}
		if (this.fileType == ScreenshotCreator.FileType.JPG)
		{
			text += ".jpg";
		}
		else if (this.fileType == ScreenshotCreator.FileType.PNG)
		{
			text += ".png";
		}
		return text;
	}

	// Token: 0x06004ECC RID: 20172 RVA: 0x003C06F0 File Offset: 0x003BE8F0
	public string getResolution()
	{
		if (this.lastCam == null || this.list[this.lastCamID].cam != this.lastCam.gameObject)
		{
			if (this.list[this.lastCamID].cam != null)
			{
				this.lastCam = this.list[this.lastCamID].cam.GetComponentInChildren<Camera>();
			}
			else
			{
				for (int i = 0; i < this.list.Count; i++)
				{
					if (this.list[i] != null && !(this.list[i].cam == null))
					{
						this.lastCam = this.list[i].cam.GetComponentInChildren<Camera>();
						if (this.lastCam != null)
						{
							break;
						}
					}
				}
			}
		}
		if (this.lastCam == null)
		{
			return "-x-";
		}
		if (this.captureMethod == ScreenshotCreator.CaptureMethod.RenderTexture)
		{
			return ((int)((float)this.lastCam.pixelWidth * this.renderSizeMultiplier)).ToString() + "x" + ((int)((float)this.lastCam.pixelHeight * this.renderSizeMultiplier)).ToString();
		}
		return (this.lastCam.pixelWidth * this.captureSizeMultiplier).ToString() + "x" + (this.lastCam.pixelHeight * this.captureSizeMultiplier).ToString();
	}

	// Token: 0x040045ED RID: 17901
	[HideInInspector]
	public Color signatureColor = new Color(1f, 0f, 0.5f);

	// Token: 0x040045EE RID: 17902
	public List<ScreenshotCreator.CameraObject> list = new List<ScreenshotCreator.CameraObject>();

	// Token: 0x040045EF RID: 17903
	[HideInInspector]
	public bool foldoutSettings;

	// Token: 0x040045F0 RID: 17904
	[Tooltip("The name of your screenshot or screenshot session. Camera name and current date will be added automatically.")]
	public string customName = "";

	// Token: 0x040045F1 RID: 17905
	public string customDirectory = "";

	// Token: 0x040045F2 RID: 17906
	[HideInInspector]
	public int lastCamID;

	// Token: 0x040045F3 RID: 17907
	[HideInInspector]
	public Camera lastCam;

	// Token: 0x040045F4 RID: 17908
	public bool includeCamName = true;

	// Token: 0x040045F5 RID: 17909
	public bool includeDate = true;

	// Token: 0x040045F6 RID: 17910
	public bool includeResolution = true;

	// Token: 0x040045F7 RID: 17911
	public ScreenshotCreator.FileType fileType;

	// Token: 0x040045F8 RID: 17912
	public ScreenshotCreator.CaptureMethod captureMethod;

	// Token: 0x040045F9 RID: 17913
	public bool singleCamera;

	// Token: 0x040045FA RID: 17914
	public float renderSizeMultiplier = 1f;

	// Token: 0x040045FB RID: 17915
	public int captureSizeMultiplier = 1;

	// Token: 0x040045FC RID: 17916
	public Vector2 cutoutPosition;

	// Token: 0x040045FD RID: 17917
	public Vector2 cutoutSize;

	// Token: 0x040045FE RID: 17918
	private GUIStyle guistyle_0;

	// Token: 0x040045FF RID: 17919
	public bool applicationPath;

	// Token: 0x04004600 RID: 17920
	private Vector2 vector2_0;

	// Token: 0x04004601 RID: 17921
	private Vector2 vector2_1;

	// Token: 0x04004602 RID: 17922
	private float float_0;

	// Token: 0x020025F5 RID: 9717
	[Serializable]
	public class CameraObject
	{
		// Token: 0x0400DEB5 RID: 57013
		public GameObject cam;

		// Token: 0x0400DEB6 RID: 57014
		public bool deleteQuestion;

		// Token: 0x0400DEB7 RID: 57015
		public ScreenshotCreator.CameraObject.Hotkey hotkey;

		// Token: 0x02003951 RID: 14673
		public enum Hotkey
		{
			// Token: 0x040126FB RID: 75515
			Hotkey,
			// Token: 0x040126FC RID: 75516
			A,
			// Token: 0x040126FD RID: 75517
			B,
			// Token: 0x040126FE RID: 75518
			C,
			// Token: 0x040126FF RID: 75519
			D,
			// Token: 0x04012700 RID: 75520
			E,
			// Token: 0x04012701 RID: 75521
			F,
			// Token: 0x04012702 RID: 75522
			G,
			// Token: 0x04012703 RID: 75523
			H,
			// Token: 0x04012704 RID: 75524
			I,
			// Token: 0x04012705 RID: 75525
			J,
			// Token: 0x04012706 RID: 75526
			K,
			// Token: 0x04012707 RID: 75527
			L,
			// Token: 0x04012708 RID: 75528
			M,
			// Token: 0x04012709 RID: 75529
			N,
			// Token: 0x0401270A RID: 75530
			O,
			// Token: 0x0401270B RID: 75531
			P,
			// Token: 0x0401270C RID: 75532
			Q,
			// Token: 0x0401270D RID: 75533
			R,
			// Token: 0x0401270E RID: 75534
			S,
			// Token: 0x0401270F RID: 75535
			T,
			// Token: 0x04012710 RID: 75536
			U,
			// Token: 0x04012711 RID: 75537
			V,
			// Token: 0x04012712 RID: 75538
			W,
			// Token: 0x04012713 RID: 75539
			X,
			// Token: 0x04012714 RID: 75540
			Y,
			// Token: 0x04012715 RID: 75541
			Z
		}
	}

	// Token: 0x020025F6 RID: 9718
	public enum FileType
	{
		// Token: 0x0400DEB9 RID: 57017
		PNG,
		// Token: 0x0400DEBA RID: 57018
		JPG
	}

	// Token: 0x020025F7 RID: 9719
	public enum CaptureMethod
	{
		// Token: 0x0400DEBC RID: 57020
		CaptureScreenshot,
		// Token: 0x0400DEBD RID: 57021
		RenderTexture,
		// Token: 0x0400DEBE RID: 57022
		Cutout
	}
}
