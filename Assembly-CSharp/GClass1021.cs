using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x0200099C RID: 2460
public abstract class GClass1021
{
	// Token: 0x140000F9 RID: 249
	// (add) Token: 0x0600509B RID: 20635 RVA: 0x003C9A10 File Offset: 0x003C7C10
	// (remove) Token: 0x0600509C RID: 20636 RVA: 0x003C9A44 File Offset: 0x003C7C44
	public static event Action OnFPSChange
	{
		[CompilerGenerated]
		add
		{
			Action action = GClass1021.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass1021.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GClass1021.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass1021.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600509D RID: 20637 RVA: 0x001ADA53 File Offset: 0x001ABC53
	public static void AddLog(string n, object t)
	{
		GClass1021.Dictionary_0.Add(n, t.ToString());
	}

	// Token: 0x0600509E RID: 20638 RVA: 0x003C9A78 File Offset: 0x003C7C78
	public static Dictionary<string, string> GetSystemInfo()
	{
		GClass1021.AddLog("deviceModel", SystemInfo.deviceModel);
		GClass1021.AddLog("deviceType", SystemInfo.deviceType);
		GClass1021.AddLog("graphicsDeviceName", SystemInfo.graphicsDeviceName);
		GClass1021.AddLog("graphicsDeviceVendor", SystemInfo.graphicsDeviceVendor);
		GClass1021.AddLog("graphicsDeviceVersion", SystemInfo.graphicsDeviceVersion);
		GClass1021.AddLog("graphicsMemorySize", SystemInfo.graphicsMemorySize);
		GClass1021.AddLog("graphicsShaderLevel", SystemInfo.graphicsShaderLevel);
		GClass1021.AddLog("maxTextureSize", SystemInfo.maxTextureSize);
		GClass1021.AddLog("processorCount", SystemInfo.processorCount);
		GClass1021.AddLog("processorType", SystemInfo.processorType);
		GClass1021.AddLog("supportedRenderTargetCount", SystemInfo.supportedRenderTargetCount);
		GClass1021.AddLog("supports3DTextures", SystemInfo.supports3DTextures);
		GClass1021.AddLog("supportsImageEffects", SystemInfo.supportsImageEffects);
		GClass1021.AddLog("supportsShadows", SystemInfo.supportsShadows);
		GClass1021.AddLog("systemMemorySize", SystemInfo.systemMemorySize);
		return GClass1021.Dictionary_0;
	}

	// Token: 0x0600509F RID: 20639 RVA: 0x003C9BA0 File Offset: 0x003C7DA0
	static GClass1021()
	{
		Debug.LogError("!!!!!!!!!!!ALLLARM!!!");
		GClass1021.Update();
	}

	// Token: 0x17000BA0 RID: 2976
	// (get) Token: 0x060050A0 RID: 20640 RVA: 0x001ADA66 File Offset: 0x001ABC66
	// (set) Token: 0x060050A1 RID: 20641 RVA: 0x001ADA6D File Offset: 0x001ABC6D
	public static GClass1021.PerfRating PerformanceRating { get; set; }

	// Token: 0x060050A2 RID: 20642 RVA: 0x003C9C14 File Offset: 0x003C7E14
	public static void Update()
	{
		if (Time.time < GClass1021.Float_0)
		{
			return;
		}
		GClass1021.Float_0 = Time.time + 0.25f;
		GClass1021.Float_1 = Mathf.Lerp(GClass1021.Float_1, 1f / Time.deltaTime, 0.033333335f);
		int num = (int)GClass1021.PerformanceRating;
		int num2 = num;
		float num3 = GClass1021.Float_2[num];
		float num4 = GClass1021.Float_3[num];
		if (GClass1021.Float_1 < num3)
		{
			num--;
		}
		else if (GClass1021.Float_1 > num4)
		{
			num++;
		}
		if (num2 != num)
		{
			if (num > 0 && num < 7)
			{
				GClass1021.PerformanceRating = (GClass1021.PerfRating)num;
			}
			GClass1021.action_0();
		}
	}

	// Token: 0x04004746 RID: 18246
	[CompilerGenerated]
	private static Action action_0 = new Action(GClass1021.Class713.class713_0.cctor>b__6_0);

	// Token: 0x04004747 RID: 18247
	[NonSerialized]
	public static Dictionary<string, string> Dictionary_0 = new Dictionary<string, string>();

	// Token: 0x04004748 RID: 18248
	[NonSerialized]
	public static float Float_0 = float.MinValue;

	// Token: 0x04004749 RID: 18249
	[NonSerialized]
	public static float Float_1;

	// Token: 0x0400474A RID: 18250
	[CompilerGenerated]
	[NonSerialized]
	public static GClass1021.PerfRating PerfRating_0;

	// Token: 0x0400474B RID: 18251
	[NonSerialized]
	public static float[] Float_2 = new float[]
	{
		-9999f,
		7f,
		18f,
		28f,
		40f,
		70f,
		130f
	};

	// Token: 0x0400474C RID: 18252
	[NonSerialized]
	public static float[] Float_3 = new float[]
	{
		12f,
		22f,
		32f,
		50f,
		90f,
		170f,
		999999f
	};

	// Token: 0x02002607 RID: 9735
	public enum PerfRating
	{
		// Token: 0x0400DF14 RID: 57108
		FPS4,
		// Token: 0x0400DF15 RID: 57109
		FPS16,
		// Token: 0x0400DF16 RID: 57110
		FPS24,
		// Token: 0x0400DF17 RID: 57111
		FPS36,
		// Token: 0x0400DF18 RID: 57112
		FPS60,
		// Token: 0x0400DF19 RID: 57113
		FPS100,
		// Token: 0x0400DF1A RID: 57114
		FPS200
	}

	// Token: 0x02002608 RID: 9736
	[CompilerGenerated]
	[Serializable]
	public class Class713
	{
		// Token: 0x0601187E RID: 71806 RVA: 0x002366CE File Offset: 0x002348CE
		public void cctor>b__6_0()
		{
		}

		// Token: 0x0400DF1B RID: 57115
		public static readonly GClass1021.Class713 class713_0 = new GClass1021.Class713();
	}
}
