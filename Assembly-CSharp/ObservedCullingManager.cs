using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Unity.Jobs;
using UnityEngine;

// Token: 0x0200095B RID: 2395
public class ObservedCullingManager : MonoBehaviour
{
	// Token: 0x17000B73 RID: 2931
	// (get) Token: 0x06004DDE RID: 19934 RVA: 0x001ABE64 File Offset: 0x001AA064
	// (set) Token: 0x06004DDF RID: 19935 RVA: 0x001ABE6C File Offset: 0x001AA06C
	public bool IsUsingGrid { get; set; }

	// Token: 0x06004DE0 RID: 19936 RVA: 0x003B6B48 File Offset: 0x003B4D48
	public void Awake()
	{
		this.gclass998_0 = new GClass998<ObservedCullingManager.Struct165>(512);
		ObservedCullingManager.Struct164.Instance = this;
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_5));
		Singleton<ObservedCullingManager>.Create(this);
		this.IsUsingGrid = (GClass1238.Instance != null);
		GClass1238.OnCullingGridCreated -= this.method_1;
		if (!this.IsUsingGrid)
		{
			GClass1238.OnCullingGridCreated += this.method_1;
		}
	}

	// Token: 0x06004DE1 RID: 19937 RVA: 0x001ABE75 File Offset: 0x001AA075
	public void Update()
	{
		this.method_3();
		this.method_4();
		this.method_0();
		this.method_2();
	}

	// Token: 0x06004DE2 RID: 19938 RVA: 0x003B6BCC File Offset: 0x003B4DCC
	public int Register(GClass999 o)
	{
		ObservedCullingManager.Struct165 item = new ObservedCullingManager.Struct165
		{
			Sphere = new BoundingSphere(o.Position, o.Radius),
			Data = new CullingManager.GStruct69
			{
				CullingDistanceSqr = o.CullDistanceSqr,
				CullingObject = o,
				VisibilityData = new CullingManager.GStruct70
				{
					CullingByDistanceOnly = o.CullByDistanceOnly
				},
				JobVisibilityFlag = true
			}
		};
		this.list_0.Add(o);
		return this.gclass998_0.Add(item);
	}

	// Token: 0x06004DE3 RID: 19939 RVA: 0x001ABE8F File Offset: 0x001AA08F
	public void Unregister(GClass999 o)
	{
		this.gclass998_0.Data[o.Index].Data.Reset();
		this.gclass998_0.Remove(o.Index);
		this.list_0.Remove(o);
	}

	// Token: 0x06004DE4 RID: 19940 RVA: 0x003B6C60 File Offset: 0x003B4E60
	public void method_0()
	{
		int count = this.gclass998_0.Count;
		for (int i = 0; i < count; i++)
		{
			this.gclass998_0[i].Data.CullingObject.CustomUpdate();
		}
	}

	// Token: 0x06004DE5 RID: 19941 RVA: 0x003B6CA0 File Offset: 0x003B4EA0
	public void method_1()
	{
		this.IsUsingGrid = true;
		foreach (GClass999 gclass in this.list_0)
		{
			gclass.SetAutocullingWorkingStatus(true);
		}
		GClass1238.OnCullingGridCreated -= this.method_1;
	}

	// Token: 0x06004DE6 RID: 19942 RVA: 0x003B6D0C File Offset: 0x003B4F0C
	public void method_2()
	{
		if (!ObservedCullingManager.Struct164.JobParameters.UpdateParameters())
		{
			return;
		}
		this.jobHandle_0 = default(ObservedCullingManager.Struct164).Schedule(default(JobHandle));
		JobHandle.ScheduleBatchedJobs();
	}

	// Token: 0x06004DE7 RID: 19943 RVA: 0x001ABECF File Offset: 0x001AA0CF
	public void method_3()
	{
		this.jobHandle_0.Complete();
	}

	// Token: 0x06004DE8 RID: 19944 RVA: 0x003B6D48 File Offset: 0x003B4F48
	public void method_4()
	{
		int count = this.gclass998_0.Count;
		for (int i = 0; i < count; i++)
		{
			CullingManager.GStruct69 data = this.gclass998_0[i].Data;
			data.CullingObject.SetVisibility(data.JobVisibilityFlag);
			data.CullingObject.IsVisibleByCamera = data.VisibilityData.InFpsFrustum;
		}
	}

	// Token: 0x06004DE9 RID: 19945 RVA: 0x001ABEDC File Offset: 0x001AA0DC
	public void method_5(Camera cam)
	{
		if (!(cam == null) && !(cam == this.camera_0))
		{
			if (cam == CameraClass.Instance.Camera)
			{
				this.method_6(cam);
			}
			return;
		}
	}

	// Token: 0x06004DEA RID: 19946 RVA: 0x001ABF0F File Offset: 0x001AA10F
	public void UpdateSphere(GInterface55 o)
	{
		this.UpdateSphere(o, o.Index);
	}

	// Token: 0x06004DEB RID: 19947 RVA: 0x003B6DA8 File Offset: 0x003B4FA8
	public void UpdateSphere(GInterface55 o, int index)
	{
		ObservedCullingManager.Struct165 dataByIndex = this.gclass998_0.GetDataByIndex(index);
		dataByIndex.Sphere.radius = o.Radius;
		dataByIndex.Sphere.position = o.Position;
		this.gclass998_0.SetDataByIndex(index, dataByIndex);
	}

	// Token: 0x06004DEC RID: 19948 RVA: 0x001ABF1E File Offset: 0x001AA11E
	public void method_6(Camera cam)
	{
		this.camera_0 = cam;
		ObservedCullingManager.Struct164.JobParameters.CameraInstance = this.camera_0;
	}

	// Token: 0x06004DED RID: 19949 RVA: 0x003B6DF4 File Offset: 0x003B4FF4
	public void OnDestroy()
	{
		GClass1238.OnCullingGridCreated -= this.method_1;
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_5));
		ObservedCullingManager.Struct164.Instance = null;
		this.method_6(null);
		this.list_0.Clear();
		this.gclass998_0.Dispose();
		Singleton<ObservedCullingManager>.Release(this);
	}

	// Token: 0x040044EE RID: 17646
	private Camera camera_0;

	// Token: 0x040044EF RID: 17647
	private GClass998<ObservedCullingManager.Struct165> gclass998_0;

	// Token: 0x040044F0 RID: 17648
	private JobHandle jobHandle_0;

	// Token: 0x040044F1 RID: 17649
	private List<GClass999> list_0 = new List<GClass999>();

	// Token: 0x040044F2 RID: 17650
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x020025D9 RID: 9689
	public struct Struct164 : IJob
	{
		// Token: 0x0601181F RID: 71711 RVA: 0x00665590 File Offset: 0x00663790
		public void Execute()
		{
			if (ObservedCullingManager.Struct164.Instance == null || ObservedCullingManager.Struct164.JobParameters.CameraInstance == null)
			{
				return;
			}
			if (!ObservedCullingManager.Struct164.JobParameters.IsCameraEnabled)
			{
				return;
			}
			GClass2380 cameraFrustrum = ObservedCullingManager.Struct164.JobParameters.CameraFrustrum;
			int count = ObservedCullingManager.Struct164.Instance.gclass998_0.Count;
			for (int i = 0; i < count; i++)
			{
				ObservedCullingManager.Struct165 @struct = ObservedCullingManager.Struct164.Instance.gclass998_0[i];
				float sqrMagnitude = (ObservedCullingManager.Struct164.JobParameters.CameraPosition - @struct.Data.CullingObject.SafeMultithreadedPosition).sqrMagnitude;
				bool flag = cameraFrustrum.IntersectsSphere(ref @struct.Sphere, 0f);
				@struct.Data.VisibilityData.InFpsFrustum = flag;
				@struct.Data.VisibilityData.CurrentCameraDistanceSqr = sqrMagnitude;
				@struct.Data.CullingObject.SqrCameraDistance = sqrMagnitude;
				@struct.Data.VisibilityData.IsCulledByDistance = (sqrMagnitude > @struct.Data.CullingDistanceSqr);
				@struct.Data.JobVisibilityFlag = true;
				if (@struct.Data.VisibilityData.IsCulledByDistance && (ObservedCullingManager.Struct164.Instance.IsUsingGrid || !flag))
				{
					@struct.Data.JobVisibilityFlag = false;
				}
				ObservedCullingManager.Struct164.Instance.gclass998_0[i] = @struct;
			}
		}

		// Token: 0x0400DE4F RID: 56911
		public static readonly CullingManager.GClass996 JobParameters = new CullingManager.GClass996
		{
			FovMultiplicator = 1.5f
		};

		// Token: 0x0400DE50 RID: 56912
		public static ObservedCullingManager Instance;
	}

	// Token: 0x020025DA RID: 9690
	public struct Struct165
	{
		// Token: 0x0400DE51 RID: 56913
		public BoundingSphere Sphere;

		// Token: 0x0400DE52 RID: 56914
		public CullingManager.GStruct69 Data;
	}
}
