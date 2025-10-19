using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Settings.Graphics;
using NVIDIA;
using UnityEngine;

// Token: 0x02001C8C RID: 7308
public class GClass3692 : IDisposable
{
	// Token: 0x17002678 RID: 9848
	// (get) Token: 0x0600DD62 RID: 56674 RVA: 0x0020A6E3 File Offset: 0x002088E3
	public Camera Camera_0
	{
		get
		{
			return CameraClass.Instance.OpticCameraManager.Camera;
		}
	}

	// Token: 0x17002679 RID: 9849
	// (get) Token: 0x0600DD63 RID: 56675 RVA: 0x0020A6F4 File Offset: 0x002088F4
	public Camera Camera_1
	{
		get
		{
			return CameraClass.Instance.Camera;
		}
	}

	// Token: 0x0600DD64 RID: 56676 RVA: 0x00587C3C File Offset: 0x00585E3C
	public static bool IsReflexAvailable()
	{
		bool result;
		try
		{
			if (GClass3692.Bool_0)
			{
				result = false;
			}
			else
			{
				Reflex.NvReflex_Status nvReflex_Status;
				bool flag = GClass3692.IsReflexAvailable(out nvReflex_Status);
				if (nvReflex_Status == Reflex.NvReflex_Status.NvReflex_ERROR)
				{
					GClass3692.Bool_0 = true;
				}
				result = flag;
			}
		}
		catch
		{
			GClass3692.Bool_0 = true;
			result = false;
		}
		return result;
	}

	// Token: 0x0600DD65 RID: 56677 RVA: 0x0020A700 File Offset: 0x00208900
	public static bool IsReflexAvailable(out Reflex.NvReflex_Status reflexStatus)
	{
		return ReflexHelper.IsReflexAvailable(out reflexStatus);
	}

	// Token: 0x0600DD66 RID: 56678 RVA: 0x0020A708 File Offset: 0x00208908
	public static bool IsAutomaticReflexAnalyzerSupported()
	{
		return Reflex.IsAutomaticReflexAnalyzerSupported() == Reflex.NvReflex_Status.NvReflex_OK;
	}

	// Token: 0x0600DD67 RID: 56679 RVA: 0x00587C84 File Offset: 0x00585E84
	public void SetNvidiaReflexModeInstant(ENvidiaReflexMode nvidiaReflexMode)
	{
		foreach (Tuple<Camera, Reflex> tuple in this.List_0)
		{
			Reflex item = tuple.Item2;
			if (nvidiaReflexMode != ENvidiaReflexMode.On)
			{
				if (nvidiaReflexMode != ENvidiaReflexMode.OnAndBoost)
				{
					item.isLowLatencyMode = false;
					item.isLowLatencyBoost = false;
					continue;
				}
			}
			item.isLowLatencyMode = true;
			item.isLowLatencyBoost = (nvidiaReflexMode == ENvidiaReflexMode.OnAndBoost);
		}
	}

	// Token: 0x0600DD68 RID: 56680 RVA: 0x00587D04 File Offset: 0x00585F04
	public void OnOffReflexIfCan()
	{
		foreach (Tuple<Camera, Reflex> tuple in this.List_0)
		{
			Reflex item = tuple.Item2;
			if (item.isLowLatencyMode)
			{
				GClass3692.smethod_1(item).HandleExceptions();
			}
		}
	}

	// Token: 0x0600DD69 RID: 56681 RVA: 0x0020A712 File Offset: 0x00208912
	public void DoReflexTriggerFlash()
	{
		Reflex.TriggerFlash();
	}

	// Token: 0x0600DD6A RID: 56682 RVA: 0x00587D6C File Offset: 0x00585F6C
	public void RefreshReflexCmdBuffers()
	{
		if (this.List_0.Count == 0)
		{
			return;
		}
		this.List_1.Clear();
		if (this.Camera_0.gameObject.activeSelf)
		{
			this.List_1.Add(this.Camera_0);
		}
		else
		{
			GClass3692.smethod_0(this.List_0.First(new Func<Tuple<Camera, Reflex>, bool>(this.method_1)).Item2, false, false);
		}
		this.List_1.Add(this.Camera_1);
		GClass3692.Class2642 @class = new GClass3692.Class2642();
		@class.gclass3692_0 = this;
		@class.i = 0;
		while (@class.i < this.List_1.Count)
		{
			Reflex item = this.List_0.First(new Func<Tuple<Camera, Reflex>, bool>(@class.method_0)).Item2;
			if (this.List_1.Count == 1)
			{
				GClass3692.smethod_0(item, true, true);
			}
			else if (@class.i == 0)
			{
				GClass3692.smethod_0(item, true, false);
			}
			else if (@class.i == this.List_1.Count - 1)
			{
				GClass3692.smethod_0(item, false, true);
			}
			else
			{
				GClass3692.smethod_0(item, false, false);
			}
			int i = @class.i;
			@class.i = i + 1;
		}
	}

	// Token: 0x0600DD6B RID: 56683 RVA: 0x0020A719 File Offset: 0x00208919
	public static void smethod_0(Reflex reflex, bool isFirstCamera, bool isLastCamera)
	{
		reflex.isFirstCamera = isFirstCamera;
		reflex.isLastCamera = isLastCamera;
	}

	// Token: 0x0600DD6C RID: 56684 RVA: 0x0020A729 File Offset: 0x00208929
	public IEnumerator InitNvidiaReflex(ENvidiaReflexMode nvidiaReflexMode)
	{
		bool flag = false;
		try
		{
			flag = GClass3692.IsReflexAvailable();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
		if (flag && nvidiaReflexMode != ENvidiaReflexMode.Off)
		{
			yield return new WaitForSeconds(2f);
			this.method_0(this.Camera_0, nvidiaReflexMode);
			this.method_0(this.Camera_1, nvidiaReflexMode);
			this.RefreshReflexCmdBuffers();
			yield break;
		}
		yield break;
	}

	// Token: 0x0600DD6D RID: 56685 RVA: 0x00587E98 File Offset: 0x00586098
	public void method_0(Camera cam, ENvidiaReflexMode nvidiaReflexMode)
	{
		Reflex reflex = cam.gameObject.AddComponent<Reflex>();
		if (nvidiaReflexMode != ENvidiaReflexMode.On)
		{
			if (nvidiaReflexMode != ENvidiaReflexMode.OnAndBoost)
			{
				reflex.isLowLatencyMode = false;
				reflex.isLowLatencyBoost = false;
				goto IL_37;
			}
		}
		reflex.isLowLatencyMode = true;
		reflex.isLowLatencyBoost = (nvidiaReflexMode == ENvidiaReflexMode.OnAndBoost);
		IL_37:
		this.List_0.Add(new Tuple<Camera, Reflex>(cam, reflex));
	}

	// Token: 0x0600DD6E RID: 56686 RVA: 0x0020A73F File Offset: 0x0020893F
	public void Dispose()
	{
		this.List_0.Clear();
		this.List_1.Clear();
		GClass3692.Bool_0 = false;
	}

	// Token: 0x0600DD70 RID: 56688 RVA: 0x00587EF0 File Offset: 0x005860F0
	[CompilerGenerated]
	public static Task smethod_1(Reflex reflex)
	{
		GClass3692.Struct963 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.reflex = reflex;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3692.Struct963>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DD71 RID: 56689 RVA: 0x0020A77D File Offset: 0x0020897D
	[CompilerGenerated]
	public bool method_1(Tuple<Camera, Reflex> x)
	{
		return x.Item1 == this.Camera_0;
	}

	// Token: 0x0400A8AB RID: 43179
	[NonSerialized]
	public List<Tuple<Camera, Reflex>> List_0 = new List<Tuple<Camera, Reflex>>(3);

	// Token: 0x0400A8AC RID: 43180
	[NonSerialized]
	public List<Camera> List_1 = new List<Camera>(3);

	// Token: 0x0400A8AD RID: 43181
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x02003322 RID: 13090
	[CompilerGenerated]
	public class Class2642
	{
		// Token: 0x0601472D RID: 83757 RVA: 0x00256214 File Offset: 0x00254414
		public bool method_0(Tuple<Camera, Reflex> x)
		{
			return x.Item1 == this.gclass3692_0.List_1[this.i];
		}

		// Token: 0x0401119A RID: 70042
		public int i;

		// Token: 0x0401119B RID: 70043
		public GClass3692 gclass3692_0;
	}
}
