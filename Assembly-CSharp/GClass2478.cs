using System;
using System.Text;
using EFT.Console.Core;
using EFT.UI;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x020014A8 RID: 5288
public class GClass2478
{
	// Token: 0x0600A9AA RID: 43434 RVA: 0x004FBDF8 File Offset: 0x004F9FF8
	public static SSAA[] smethod_0()
	{
		SSAA[] array = GClass870.FindUnityObjectsOfType<SSAA>();
		if (array.Length == 0)
		{
			Debug.LogWarning("Can't find any SSAA component");
			return null;
		}
		return array;
	}

	// Token: 0x0600A9AB RID: 43435 RVA: 0x004FBE1C File Offset: 0x004FA01C
	public static SSAAImpl[] smethod_1()
	{
		SSAAImpl[] array = GClass870.FindUnityObjectsOfType<SSAAImpl>();
		if (array.Length == 0)
		{
			Debug.LogWarning("Can't find any DLSS controller component");
			return null;
		}
		return array;
	}

	// Token: 0x0600A9AC RID: 43436 RVA: 0x004FBE40 File Offset: 0x004FA040
	[ConsoleCommand("dlssIsSupported", "", null, "", new string[]
	{

	})]
	public static void DlssIsSupported()
	{
		ConsoleScreen.Log("" + "Is DLSS Supported: " + DLSSWrapper.IsDLSSSupported().ToString());
	}

	// Token: 0x0600A9AD RID: 43437 RVA: 0x004FBE70 File Offset: 0x004FA070
	[ConsoleCommand("dlssToggle", "", null, "", new string[]
	{

	})]
	public static void DlssToggle()
	{
		SSAAImpl[] array = GClass2478.smethod_1();
		string text = "";
		if (array != null)
		{
			foreach (SSAAImpl ssaaimpl in array)
			{
				ssaaimpl.EnableDLSS = !ssaaimpl.EnableDLSS;
				ssaaimpl.EnableFSR = false;
				ssaaimpl.EnableFSR2 = false;
				ssaaimpl.EnableFSR3 = false;
				text = text + "DLSS Enabled: " + ssaaimpl.EnableDLSS.ToString();
			}
		}
		ConsoleScreen.Log(text);
	}

	// Token: 0x0600A9AE RID: 43438 RVA: 0x004FBEE8 File Offset: 0x004FA0E8
	[ConsoleCommand("dlssNoJitter", "", null, "", new string[]
	{

	})]
	public static void DlssNoJitter([ConsoleArgument("0", "0,1 - enable/disable jitter")] int enable)
	{
		GClass2478.smethod_1();
		string text = "";
		PostProcessLayer[] array = GClass870.FindUnityObjectsOfType<PostProcessLayer>();
		if (array.Length == 0)
		{
			Debug.LogWarning("Can't find any PostProcessLayer component");
			return;
		}
		foreach (PostProcessLayer postProcessLayer in array)
		{
			if (enable > 0)
			{
				GClass2478.Float_0 = postProcessLayer.temporalAntialiasing.jitterSpread;
				array[0].temporalAntialiasing.jitterSpread = 0f;
				text += "Disabled jittering";
			}
			else if (GClass2478.Float_0 >= 0f)
			{
				postProcessLayer.temporalAntialiasing.jitterSpread = GClass2478.Float_0;
				text = text + "Applied jitter spread: " + GClass2478.Float_0.ToString("G3");
			}
			else
			{
				text += "Can't apply jitter spread because variable is not initialized";
			}
		}
		ConsoleScreen.Log(text);
	}

	// Token: 0x0600A9AF RID: 43439 RVA: 0x004FBFB4 File Offset: 0x004FA1B4
	[ConsoleCommand("upscaleViaFSR", "", null, "", new string[]
	{

	})]
	public static void UpscaleViaFSR([ConsoleArgument("0", "0..4 - Off, Ultra Quality, Quality, Balanced, Performance")] int preset)
	{
		StringBuilder stringBuilder = new StringBuilder("FSR result: ");
		SSAAImpl[] array = GClass2478.smethod_1();
		if (CameraClass.Exist)
		{
			foreach (SSAAImpl ssaaimpl in array)
			{
				ssaaimpl.EnableDLSS = false;
				ssaaimpl.EnableFSR3 = false;
				ssaaimpl.EnableFSR2 = false;
				ssaaimpl.EnableFSR = (preset > 0);
				stringBuilder.Append("FSR Enabled.\n");
			}
			SSAA[] array3 = GClass2478.smethod_0();
			if (array3 != null)
			{
				float superSamplingRatio = 1f;
				switch (preset)
				{
				case 1:
					superSamplingRatio = 0.77f;
					break;
				case 2:
					superSamplingRatio = 0.66f;
					break;
				case 3:
					superSamplingRatio = 0.59f;
					break;
				case 4:
					superSamplingRatio = 0.5f;
					break;
				}
				stringBuilder.Append("Switching to downscale factor: " + superSamplingRatio.ToString());
				SSAA[] array4 = array3;
				for (int i = 0; i < array4.Length; i++)
				{
					array4[i].Switch(superSamplingRatio);
				}
			}
			stringBuilder.Append(string.Format("selected preset {0}\n", preset));
			return;
		}
		stringBuilder.Append("there's no CameraManager or correct input\n");
	}

	// Token: 0x0600A9B0 RID: 43440 RVA: 0x004FC0C8 File Offset: 0x004FA2C8
	[ConsoleCommand("upscaleViaFSR2", "", null, "", new string[]
	{

	})]
	public static void UpscaleViaFSR2([ConsoleArgument("0", "0..4 - Off, Quality, Balanced, Performance, Ultra Performance")] int preset)
	{
		StringBuilder stringBuilder = new StringBuilder("FSR2 result: ");
		SSAAImpl[] array = GClass2478.smethod_1();
		if (CameraClass.Exist)
		{
			foreach (SSAAImpl ssaaimpl in array)
			{
				ssaaimpl.EnableDLSS = false;
				ssaaimpl.EnableFSR = false;
				ssaaimpl.EnableFSR2 = (preset > 0);
				stringBuilder.Append("FSR2 Enabled.\n");
			}
			SSAA[] array3 = GClass2478.smethod_0();
			if (array3 != null)
			{
				float superSamplingRatio = 1f;
				switch (preset)
				{
				case 1:
					superSamplingRatio = 0.6666667f;
					break;
				case 2:
					superSamplingRatio = 0.58823526f;
					break;
				case 3:
					superSamplingRatio = 0.5f;
					break;
				case 4:
					superSamplingRatio = 0.33333334f;
					break;
				}
				stringBuilder.Append("Switching to downscale factor: " + superSamplingRatio.ToString());
				SSAA[] array4 = array3;
				for (int i = 0; i < array4.Length; i++)
				{
					array4[i].Switch(superSamplingRatio);
				}
			}
			stringBuilder.Append(string.Format("selected preset {0}\n", preset));
			return;
		}
		stringBuilder.Append("there's no CameraManager or correct input\n");
	}

	// Token: 0x0600A9B1 RID: 43441 RVA: 0x004FC1D8 File Offset: 0x004FA3D8
	[ConsoleCommand("useJitter", "", null, "", new string[]
	{

	})]
	public static void DlssUseJitter([ConsoleArgument("0", "0,1 - Off, Use Jitter")] int useJitter)
	{
		SSAA[] array = GClass2478.smethod_0();
		string text = "";
		if (array != null)
		{
			foreach (SSAA ssaa in array)
			{
				ssaa.UseJitter = (useJitter > 0);
				text = text + "Jitter Enabled: " + ssaa.UseJitter.ToString();
			}
		}
		ConsoleScreen.Log(text);
	}

	// Token: 0x0600A9B2 RID: 43442 RVA: 0x004FC234 File Offset: 0x004FA434
	[ConsoleCommand("dlssDebugDisable", "", null, "", new string[]
	{

	})]
	public static void DlssDebugDisable()
	{
		SSAAImpl[] array = GClass2478.smethod_1();
		string text = "";
		if (array != null)
		{
			foreach (SSAAImpl ssaaimpl in array)
			{
				ssaaimpl.DLSSDebugDisable = !ssaaimpl.DLSSDebugDisable;
				text = text + "DLSS DebugDisable: " + ssaaimpl.DLSSDebugDisable.ToString();
			}
		}
		ConsoleScreen.Log(text);
	}

	// Token: 0x0600A9B3 RID: 43443 RVA: 0x004FC294 File Offset: 0x004FA494
	[ConsoleCommand("dlssDebugOutput", "", null, "", new string[]
	{

	})]
	public static void DlssDebugOutput()
	{
		SSAAImpl[] array = GClass2478.smethod_1();
		string text = "";
		if (array != null)
		{
			foreach (SSAAImpl ssaaimpl in array)
			{
				ssaaimpl.DLSSDebug = !ssaaimpl.DLSSDebug;
				text = text + "DLSS DebugOutput: " + ssaaimpl.DLSSDebug.ToString();
			}
		}
		ConsoleScreen.Log(text);
	}

	// Token: 0x0600A9B4 RID: 43444 RVA: 0x004FC2F4 File Offset: 0x004FA4F4
	[ConsoleCommand("dlssQuality", "", null, "", new string[]
	{

	})]
	public static void DlssQuality(int quality)
	{
		SSAAImpl[] array = GClass2478.smethod_1();
		string text = "";
		if (array != null)
		{
			foreach (SSAAImpl ssaaimpl in array)
			{
				ssaaimpl.DLSSQualityNext = quality;
				text = text + "DLSS Quality: " + ssaaimpl.DLSSQualityNext.ToString();
			}
		}
		text += "\t4 - ultra quality\n";
		text += "\t3 - ultra perf\n";
		text += "\tExtended PerfQuality modes:\n";
		text += "\t2 - max quality\n";
		text += "\t1 - balanced\n";
		text += "\t0 - max perf\n";
		ConsoleScreen.Log(text);
	}

	// Token: 0x0600A9B5 RID: 43445 RVA: 0x001E8FDD File Offset: 0x001E71DD
	[ConsoleCommand("resampling", "", null, "", new string[]
	{

	})]
	public static void Resampling(float ratio)
	{
		if (CameraClass.Instance != null)
		{
			CameraClass.Instance.SetSuperSampling(Mathf.Sqrt(ratio));
		}
	}

	// Token: 0x0600A9B6 RID: 43446 RVA: 0x004FC394 File Offset: 0x004FA594
	[ConsoleCommand("dlssOpticFixedUpdate", "", null, "", new string[]
	{

	})]
	public static void DlssOpticFixedUpdate([ConsoleArgument("0", "0,1 - Update, FixedUpdate")] int fixedUpdate)
	{
		ConsoleScreen.Log("SSAAOptic.DoFixedUpdate: " + (fixedUpdate != 0).ToString());
	}

	// Token: 0x0600A9B7 RID: 43447 RVA: 0x004FC3BC File Offset: 0x004FA5BC
	[ConsoleCommand("dlssOpticDynamicResolution", "", null, "", new string[]
	{

	})]
	public static void DlssOpticDynamicResolution([ConsoleArgument("0", "0,1 - Static, Dynamic")] int dynamicResolution)
	{
		ConsoleScreen.Log("SSAAOptic.DynamicDLSSOpticResolution: " + (dynamicResolution != 0).ToString());
	}

	// Token: 0x040088D8 RID: 35032
	[NonSerialized]
	public static float Float_0 = -1f;
}
