using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Weather;
using Unity.Jobs;
using UnityEngine;

// Token: 0x0200094D RID: 2381
[ExecuteInEditMode]
public class CullingManager : MonoBehaviour
{
	// Token: 0x17000B57 RID: 2903
	// (get) Token: 0x06004D2F RID: 19759 RVA: 0x001AB56D File Offset: 0x001A976D
	// (set) Token: 0x06004D30 RID: 19760 RVA: 0x001AB574 File Offset: 0x001A9774
	public static CullingManager Instance
	{
		get
		{
			return CullingManager.cullingManager_0;
		}
		set
		{
			CullingManager.cullingManager_0 = value;
			if (CullingManager.cullingManager_0 != null)
			{
				Action action = CullingManager.action_0;
				if (action == null)
				{
					return;
				}
				action();
				return;
			}
			else
			{
				Action action2 = CullingManager.action_1;
				if (action2 == null)
				{
					return;
				}
				action2();
				return;
			}
		}
	}

	// Token: 0x140000F2 RID: 242
	// (add) Token: 0x06004D31 RID: 19761 RVA: 0x003B5114 File Offset: 0x003B3314
	// (remove) Token: 0x06004D32 RID: 19762 RVA: 0x003B5148 File Offset: 0x003B3348
	public static event Action OnInstanceCreated
	{
		[CompilerGenerated]
		add
		{
			Action action = CullingManager.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref CullingManager.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = CullingManager.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref CullingManager.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000F3 RID: 243
	// (add) Token: 0x06004D33 RID: 19763 RVA: 0x003B517C File Offset: 0x003B337C
	// (remove) Token: 0x06004D34 RID: 19764 RVA: 0x003B51B0 File Offset: 0x003B33B0
	public static event Action OnInstanceDestroyed
	{
		[CompilerGenerated]
		add
		{
			Action action = CullingManager.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref CullingManager.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = CullingManager.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref CullingManager.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06004D35 RID: 19765 RVA: 0x003B51E4 File Offset: 0x003B33E4
	public void Awake()
	{
		if (CullingManager.cullingManager_0 != null)
		{
			Debug.LogWarning("Several CullingManager in scenes!", base.gameObject);
			if (Application.isPlaying)
			{
				Debug.LogError("Several CullingManager in scenes!", base.gameObject);
				UnityEngine.Object.DestroyImmediate(CullingManager.cullingManager_0);
			}
		}
		CullingManager.Instance = this;
		this.method_0();
		this.method_1();
	}

	// Token: 0x06004D36 RID: 19766 RVA: 0x003B5244 File Offset: 0x003B3444
	public void Update()
	{
		this.method_11();
		int count = this.list_0.Count;
		for (int i = 0; i < count; i++)
		{
			int num = this.list_0[i];
			this.gstruct69_0[num].CullingObject.SetVisibility(this.gstruct69_0[num].JobVisibilityFlag);
			this.gstruct69_0[num].VisibilityData.InOpticFructum = false;
			if (this.gstruct69_0[num].CullingObject.IsAutocullVisible)
			{
				this.gstruct69_0[num].CullingObject.CustomUpdate();
			}
		}
		this.method_10();
	}

	// Token: 0x06004D37 RID: 19767 RVA: 0x001AB5A8 File Offset: 0x001A97A8
	public void method_0()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_4));
		this.method_3();
		this.method_7();
	}

	// Token: 0x06004D38 RID: 19768 RVA: 0x003B52F4 File Offset: 0x003B34F4
	public void method_1()
	{
		for (int i = 0; i < CullingManager.list_1.Count; i++)
		{
			CullingManager.list_1[i].Register();
		}
		CullingManager.list_1.Clear();
	}

	// Token: 0x06004D39 RID: 19769 RVA: 0x003B5330 File Offset: 0x003B3530
	public int Register(GInterface55 cullableObject)
	{
		if (this.list_0.Count >= 10000)
		{
			Debug.LogError(string.Format("Maximum number ({0}) of active spheres indices exceeded ", 10000), base.gameObject);
			return -1;
		}
		int num;
		if (this.queue_0.Count > 0)
		{
			num = this.queue_0.Dequeue();
		}
		else
		{
			num = this.int_1;
			this.int_1++;
			foreach (KeyValuePair<Camera, CullingGroup> keyValuePair in this.dictionary_0)
			{
				keyValuePair.Value.SetBoundingSphereCount(this.int_1);
			}
		}
		this.list_0.Add(num);
		this.UpdateSphere(cullableObject, num);
		this.method_2(cullableObject, num);
		return num;
	}

	// Token: 0x06004D3A RID: 19770 RVA: 0x001AB5D6 File Offset: 0x001A97D6
	public static void AddEarlyObject(GInterface55 cullableObject)
	{
		if (!CullingManager.list_1.Contains(cullableObject))
		{
			CullingManager.list_1.Add(cullableObject);
		}
	}

	// Token: 0x06004D3B RID: 19771 RVA: 0x001AB5F0 File Offset: 0x001A97F0
	public static void RemoveEarlyObject(GInterface55 cullableObject)
	{
		CullingManager.list_1.Remove(cullableObject);
	}

	// Token: 0x06004D3C RID: 19772 RVA: 0x003B5410 File Offset: 0x003B3610
	public void method_2(GInterface55 cullableObject, int index)
	{
		this.gstruct69_0[index].CullingDistanceSqr = cullableObject.CullDistanceSqr;
		this.gstruct69_0[index].CullingObject = cullableObject;
		this.gstruct69_0[index].VisibilityData.CullingByDistanceOnly = cullableObject.CullByDistanceOnly;
		if (this.dictionary_0.Count == 0)
		{
			this.gstruct69_0[index].CullingObject.SetVisibility(false);
			return;
		}
		foreach (KeyValuePair<Camera, CullingGroup> keyValuePair in this.dictionary_0)
		{
			Camera key = keyValuePair.Key;
			GClass2380 cameraFrustrum = CullingManager.Struct163.JobParameters[key.GetInstanceID()].CameraFrustrum;
			if (!(key == null) && key.enabled && key.gameObject.activeInHierarchy)
			{
				CullingGroup value = keyValuePair.Value;
				bool flag = key.name.Contains("optic");
				float num = Vector3.SqrMagnitude(key.transform.position - this.gstruct69_0[index].CullingObject.ClearTransformPosition);
				bool flag2 = cameraFrustrum.IntersectsSphere(ref this.boundingSphere_0[index], 0f);
				this.gstruct69_0[index].VisibilityData.IsCulledByDistance = (!flag && num > this.gstruct69_0[index].CullingDistanceSqr);
				if (flag)
				{
					this.gstruct69_0[index].VisibilityData.InOpticFructum = flag2;
				}
				else
				{
					this.gstruct69_0[index].VisibilityData.InFpsFrustum = flag2;
				}
				this.gstruct69_0[index].CullingObject.SetVisibility(this.gstruct69_0[index].VisibilityData.IsObjectVisible() && this.gstruct69_0[index].CullingObject.IsAutocullVisible);
				if (key == CameraClass.Instance.Camera)
				{
					this.gstruct69_0[index].CullingObject.SqrCameraDistance = num;
				}
			}
		}
	}

	// Token: 0x06004D3D RID: 19773 RVA: 0x003B5658 File Offset: 0x003B3858
	public void Unregister(GInterface55 o)
	{
		if (CullingManager.list_1.Contains(o))
		{
			CullingManager.list_1.Remove(o);
		}
		if (!this.queue_0.Contains(o.Index))
		{
			this.queue_0.Enqueue(o.Index);
		}
		this.gstruct69_0[o.Index].Reset();
		this.list_0.Remove(o.Index);
	}

	// Token: 0x06004D3E RID: 19774 RVA: 0x003B56CC File Offset: 0x003B38CC
	public void method_3()
	{
		this.queue_0.Clear();
		this.list_0.Clear();
		this.method_6();
		Array.Clear(this.boundingSphere_0, 0, this.boundingSphere_0.Length);
		Array.Clear(this.gstruct69_0, 0, this.gstruct69_0.Length);
		this.camera_0 = null;
		this.int_1 = 0;
	}

	// Token: 0x06004D3F RID: 19775 RVA: 0x001AB5FE File Offset: 0x001A97FE
	public void Reload()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_4));
		this.method_3();
		this.method_0();
	}

	// Token: 0x06004D40 RID: 19776 RVA: 0x003B572C File Offset: 0x003B392C
	public void method_4(Camera cam)
	{
		if (this.bool_0)
		{
			return;
		}
		if (cam == null)
		{
			return;
		}
		bool flag = cam == CameraClass.Instance.Camera;
		bool flag2 = false;
		bool flag3 = false;
		if (WeatherController.Instance != null && WeatherController.Instance.PlayerCamera != null)
		{
			flag3 = (cam == WeatherController.Instance.PlayerCamera);
		}
		bool flag4 = cam == this._debugCamera;
		if (!flag3 && !flag && !flag4 && !flag2)
		{
			return;
		}
		if (flag2)
		{
			this.camera_0 = cam;
		}
		if (!this.dictionary_0.ContainsKey(cam))
		{
			CullingGroup cullingGroup = new CullingGroup();
			cullingGroup.targetCamera = cam;
			cullingGroup.SetBoundingSpheres(this.boundingSphere_0);
			cullingGroup.SetBoundingSphereCount(this.int_1);
			cullingGroup.enabled = false;
			this.method_8(cam);
			this.dictionary_0.Add(cam, cullingGroup);
		}
	}

	// Token: 0x06004D41 RID: 19777 RVA: 0x003B580C File Offset: 0x003B3A0C
	public void method_5(Camera cam, CullingGroup cullingGroup, bool isOpticCam)
	{
		for (int i = 0; i < this.list_0.Count; i++)
		{
			int num = this.list_0[i];
			bool isVisible = this.gstruct69_0[num].CullingObject.IsVisible;
			CullingManager.GStruct69[] array = this.gstruct69_0;
			int num2 = num;
			array[num2].VisibilityData.InOpticFructum = (array[num2].VisibilityData.InOpticFructum & (this.camera_0 != null && this.camera_0.enabled));
			float num3 = Vector3.SqrMagnitude(cam.transform.position - this.gstruct69_0[num].CullingObject.ClearTransformPosition);
			bool flag = cullingGroup.IsVisible(num);
			if (isOpticCam)
			{
				this.gstruct69_0[num].VisibilityData.InOpticFructum = flag;
			}
			else
			{
				this.gstruct69_0[num].VisibilityData.InFpsFrustum = flag;
				this.gstruct69_0[num].VisibilityData.CurrentCameraDistanceSqr = num3;
				this.gstruct69_0[num].CullingObject.SqrCameraDistance = num3;
			}
			this.gstruct69_0[num].VisibilityData.IsCulledByDistance = (!isOpticCam && num3 > this.gstruct69_0[num].CullingDistanceSqr);
			bool visibility;
			if (isVisible != (visibility = (this.gstruct69_0[num].VisibilityData.IsObjectVisible() && this.gstruct69_0[num].CullingObject.IsAutocullVisible)))
			{
				this.gstruct69_0[num].CullingObject.SetVisibility(visibility);
			}
		}
	}

	// Token: 0x06004D42 RID: 19778 RVA: 0x001AB62C File Offset: 0x001A982C
	public float GetCameraDistanceSqr(int index)
	{
		if (this.gstruct69_0 == null)
		{
			return 0f;
		}
		return this.gstruct69_0[index].VisibilityData.CurrentCameraDistanceSqr;
	}

	// Token: 0x06004D43 RID: 19779 RVA: 0x001AB652 File Offset: 0x001A9852
	public bool IsOpticEnabled()
	{
		return this.camera_0 != null && this.camera_0.enabled;
	}

	// Token: 0x06004D44 RID: 19780 RVA: 0x001AB66F File Offset: 0x001A986F
	public void UpdateSphere(GInterface55 cullingObject, int index)
	{
		this.boundingSphere_0[index].radius = cullingObject.Radius;
		this.boundingSphere_0[index].position = cullingObject.Position;
	}

	// Token: 0x06004D45 RID: 19781 RVA: 0x001AB69F File Offset: 0x001A989F
	public void UpdateSphere(GInterface55 cullingObject)
	{
		this.UpdateSphere(cullingObject, cullingObject.Index);
	}

	// Token: 0x06004D46 RID: 19782 RVA: 0x001AB6AE File Offset: 0x001A98AE
	public void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_4));
		this.method_6();
	}

	// Token: 0x06004D47 RID: 19783 RVA: 0x001AB6D6 File Offset: 0x001A98D6
	public void OnDestroy()
	{
		this.method_3();
		CullingManager.Instance = null;
	}

	// Token: 0x06004D48 RID: 19784 RVA: 0x003B59A4 File Offset: 0x003B3BA4
	public void method_6()
	{
		foreach (KeyValuePair<Camera, CullingGroup> keyValuePair in this.dictionary_0)
		{
			if (keyValuePair.Value != null)
			{
				keyValuePair.Value.Dispose();
			}
		}
		this.dictionary_0.Clear();
		this.method_9();
	}

	// Token: 0x06004D49 RID: 19785 RVA: 0x001AB6E4 File Offset: 0x001A98E4
	public void LockState(bool lockState)
	{
		this.bool_0 = lockState;
	}

	// Token: 0x06004D4A RID: 19786 RVA: 0x003B5A18 File Offset: 0x003B3C18
	public void ForceEnable(bool enable)
	{
		for (int i = 0; i < this.list_0.Count; i++)
		{
			int num = this.list_0[i];
			this.gstruct69_0[num].CullingObject.SetVisibility(enable);
		}
	}

	// Token: 0x06004D4B RID: 19787 RVA: 0x001AB6ED File Offset: 0x001A98ED
	public void method_7()
	{
		this.list_2 = new List<JobHandle>();
	}

	// Token: 0x06004D4C RID: 19788 RVA: 0x003B5A60 File Offset: 0x003B3C60
	public void method_8(Camera cam)
	{
		CullingManager.GClass996 gclass = new CullingManager.GClass996();
		gclass.CameraInstance = cam;
		CullingManager.Struct163.JobParameters[cam.GetInstanceID()] = gclass;
		Debug.Log(string.Format("Added camera for job culling {0}, total={1}", cam.gameObject.name, CullingManager.Struct163.JobParameters.Count));
	}

	// Token: 0x06004D4D RID: 19789 RVA: 0x003B5AB4 File Offset: 0x003B3CB4
	public void method_9()
	{
		if (CullingManager.Struct163.JobParameters != null)
		{
			foreach (KeyValuePair<int, CullingManager.GClass996> keyValuePair in CullingManager.Struct163.JobParameters)
			{
				keyValuePair.Value.Clear();
			}
			CullingManager.Struct163.JobParameters.Clear();
		}
	}

	// Token: 0x06004D4E RID: 19790 RVA: 0x003B5B20 File Offset: 0x003B3D20
	public void method_10()
	{
		if (CullingManager.Struct163.JobParameters != null && CullingManager.Struct163.JobParameters.Count != 0)
		{
			foreach (KeyValuePair<int, CullingManager.GClass996> keyValuePair in CullingManager.Struct163.JobParameters)
			{
				if (keyValuePair.Value.UpdateParameters())
				{
					CullingManager.Struct163 jobData;
					jobData.JobId = keyValuePair.Value.CameraInstance.GetInstanceID();
					this.list_2.Add(jobData.Schedule(default(JobHandle)));
				}
			}
			JobHandle.ScheduleBatchedJobs();
			return;
		}
	}

	// Token: 0x06004D4F RID: 19791 RVA: 0x003B5BC8 File Offset: 0x003B3DC8
	public void method_11()
	{
		foreach (JobHandle jobHandle in this.list_2)
		{
			jobHandle.Complete();
		}
		this.list_2.Clear();
	}

	// Token: 0x06004D50 RID: 19792 RVA: 0x003B5C28 File Offset: 0x003B3E28
	public void method_12()
	{
		int count = this.list_0.Count;
		for (int i = 0; i < count; i++)
		{
			int num = this.list_0[i];
		}
	}

	// Token: 0x04004492 RID: 17554
	private static CullingManager cullingManager_0;

	// Token: 0x04004493 RID: 17555
	[CompilerGenerated]
	private static Action action_0;

	// Token: 0x04004494 RID: 17556
	[CompilerGenerated]
	private static Action action_1;

	// Token: 0x04004495 RID: 17557
	[SerializeField]
	private Camera _debugCamera;

	// Token: 0x04004496 RID: 17558
	private const int int_0 = 10000;

	// Token: 0x04004497 RID: 17559
	private int int_1;

	// Token: 0x04004498 RID: 17560
	private readonly Dictionary<Camera, CullingGroup> dictionary_0 = new Dictionary<Camera, CullingGroup>();

	// Token: 0x04004499 RID: 17561
	private readonly Queue<int> queue_0 = new Queue<int>(10000);

	// Token: 0x0400449A RID: 17562
	private readonly BoundingSphere[] boundingSphere_0 = new BoundingSphere[10000];

	// Token: 0x0400449B RID: 17563
	private readonly List<int> list_0 = new List<int>(10000);

	// Token: 0x0400449C RID: 17564
	private readonly CullingManager.GStruct69[] gstruct69_0 = new CullingManager.GStruct69[10000];

	// Token: 0x0400449D RID: 17565
	private static readonly List<GInterface55> list_1 = new List<GInterface55>();

	// Token: 0x0400449E RID: 17566
	private Camera camera_0;

	// Token: 0x0400449F RID: 17567
	private bool bool_0;

	// Token: 0x040044A0 RID: 17568
	private List<JobHandle> list_2;

	// Token: 0x020025D3 RID: 9683
	public struct GStruct69
	{
		// Token: 0x0601180D RID: 71693 RVA: 0x002361E4 File Offset: 0x002343E4
		public void Reset()
		{
			this.CullingObject = null;
			this.CullingDistanceSqr = 0f;
			this.VisibilityData.Reset();
		}

		// Token: 0x0601180E RID: 71694 RVA: 0x00236203 File Offset: 0x00234403
		public override string ToString()
		{
			return string.Format("CullingDistanceSqr: {0}\nCullingObject.IsVisible: {1}", this.CullingDistanceSqr, this.CullingObject.IsVisible) + this.VisibilityData.ToString();
		}

		// Token: 0x0400DE2E RID: 56878
		public GInterface55 CullingObject;

		// Token: 0x0400DE2F RID: 56879
		public float CullingDistanceSqr;

		// Token: 0x0400DE30 RID: 56880
		public CullingManager.GStruct70 VisibilityData;

		// Token: 0x0400DE31 RID: 56881
		public bool JobVisibilityFlag;
	}

	// Token: 0x020025D4 RID: 9684
	public struct GStruct70
	{
		// Token: 0x0601180F RID: 71695 RVA: 0x00236240 File Offset: 0x00234440
		public bool IsObjectVisible()
		{
			if (this.CullingByDistanceOnly)
			{
				return !this.IsCulledByDistance;
			}
			return (!this.IsCulledByDistance && this.InFpsFrustum) || this.InOpticFructum;
		}

		// Token: 0x06011810 RID: 71696 RVA: 0x0023626C File Offset: 0x0023446C
		public void Reset()
		{
			this.InOpticFructum = false;
			this.InFpsFrustum = false;
			this.IsCulledByDistance = true;
			this.CurrentCameraDistanceSqr = 0f;
			this.IsAimingOn = false;
		}

		// Token: 0x06011811 RID: 71697 RVA: 0x0066502C File Offset: 0x0066322C
		public override string ToString()
		{
			return string.Format("InOpticFructum: {0}\nInFpsFrustum: {1}\nIsCulledByDistance: {2}\nCurrentCameraDistanceSqr: {3}\nIsAimingOn: {4}\nCullingByDistanceOnly: {5}\nIsObjectVisible: {6}", new object[]
			{
				this.InOpticFructum,
				this.InFpsFrustum,
				this.IsCulledByDistance,
				this.CurrentCameraDistanceSqr,
				this.IsAimingOn,
				this.CullingByDistanceOnly,
				this.IsObjectVisible()
			});
		}

		// Token: 0x0400DE32 RID: 56882
		public bool InOpticFructum;

		// Token: 0x0400DE33 RID: 56883
		public bool InFpsFrustum;

		// Token: 0x0400DE34 RID: 56884
		public bool IsCulledByDistance;

		// Token: 0x0400DE35 RID: 56885
		public float CurrentCameraDistanceSqr;

		// Token: 0x0400DE36 RID: 56886
		public bool IsAimingOn;

		// Token: 0x0400DE37 RID: 56887
		public bool CullingByDistanceOnly;
	}

	// Token: 0x020025D5 RID: 9685
	public class GClass996
	{
		// Token: 0x06011812 RID: 71698 RVA: 0x00236295 File Offset: 0x00234495
		public void Clear()
		{
			this.CameraFrustrum = null;
			this.CameraInstance = null;
		}

		// Token: 0x06011813 RID: 71699 RVA: 0x006650AC File Offset: 0x006632AC
		public bool UpdateParameters()
		{
			if (this.CameraInstance == null)
			{
				return false;
			}
			this.CameraPosition = this.CameraInstance.transform.position;
			this.IsCameraEnabled = this.CameraInstance.enabled;
			CameraClass instance = CameraClass.Instance;
			UnityEngine.Object x;
			if (instance == null)
			{
				x = null;
			}
			else
			{
				GClass3687 opticCameraManager = instance.OpticCameraManager;
				x = ((opticCameraManager != null) ? opticCameraManager.Camera : null);
			}
			this.IsOpticCamera = (x == this.CameraInstance);
			this.CameraFrustrum.Update(this.CameraInstance.transform.position, this.CameraInstance.transform.rotation, this.CameraInstance.fieldOfView * this.FovMultiplicator, this.CameraInstance.nearClipPlane, this.CameraInstance.farClipPlane, this.CameraInstance.aspect);
			return true;
		}

		// Token: 0x0400DE38 RID: 56888
		public GClass2380 CameraFrustrum = new GClass2380();

		// Token: 0x0400DE39 RID: 56889
		public Camera CameraInstance;

		// Token: 0x0400DE3A RID: 56890
		public bool IsCameraEnabled;

		// Token: 0x0400DE3B RID: 56891
		public Vector3 CameraPosition;

		// Token: 0x0400DE3C RID: 56892
		public bool IsOpticCamera;

		// Token: 0x0400DE3D RID: 56893
		public float FovMultiplicator = 1f;
	}

	// Token: 0x020025D6 RID: 9686
	public struct Struct163 : IJob
	{
		// Token: 0x06011815 RID: 71701 RVA: 0x002362C3 File Offset: 0x002344C3
		public void Execute()
		{
			if (CullingManager.Struct163.JobParameters != null && CullingManager.Struct163.JobParameters.ContainsKey(this.JobId))
			{
				this.method_0(CullingManager.Struct163.JobParameters[this.JobId]);
			}
		}

		// Token: 0x06011816 RID: 71702 RVA: 0x00665180 File Offset: 0x00663380
		public void method_0(CullingManager.GClass996 parameters)
		{
			try
			{
				if (!(CullingManager.Instance == null) && CullingManager.Instance.gstruct69_0 != null && CullingManager.Instance.boundingSphere_0 != null && CullingManager.Instance.list_0 != null)
				{
					if (parameters.IsCameraEnabled)
					{
						GClass2380 cameraFrustrum = parameters.CameraFrustrum;
						CullingManager.GStruct69[] gstruct69_ = CullingManager.Instance.gstruct69_0;
						BoundingSphere[] boundingSphere_ = CullingManager.Instance.boundingSphere_0;
						List<int> list_ = CullingManager.Instance.list_0;
						int count = list_.Count;
						for (int i = 0; i < count; i++)
						{
							int num = list_[i];
							if (gstruct69_ != null && gstruct69_.Length > num)
							{
								float sqrMagnitude = (parameters.CameraPosition - gstruct69_[num].CullingObject.SafeMultithreadedPosition).sqrMagnitude;
								bool flag = cameraFrustrum.IntersectsSphere(ref boundingSphere_[num], 0f);
								gstruct69_[num].VisibilityData.InOpticFructum = (gstruct69_[num].VisibilityData.InOpticFructum || (flag && parameters.IsOpticCamera));
								gstruct69_[num].VisibilityData.InFpsFrustum = flag;
								gstruct69_[num].VisibilityData.CurrentCameraDistanceSqr = sqrMagnitude;
								gstruct69_[num].CullingObject.SqrCameraDistance = sqrMagnitude;
								gstruct69_[num].VisibilityData.IsCulledByDistance = (sqrMagnitude > gstruct69_[num].CullingDistanceSqr);
								gstruct69_[num].JobVisibilityFlag = (gstruct69_[num].VisibilityData.IsObjectVisible() && gstruct69_[num].CullingObject.IsAutocullVisible);
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0400DE3E RID: 56894
		public static readonly Dictionary<int, CullingManager.GClass996> JobParameters = new Dictionary<int, CullingManager.GClass996>();

		// Token: 0x0400DE3F RID: 56895
		public int JobId;
	}
}
