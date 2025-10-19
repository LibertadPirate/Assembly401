using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Koenigz.PerfectCulling.EFT;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BA7 RID: 2983
	[RequireComponent(typeof(Camera))]
	public class PerfectCullingCamera : MonoBehaviour
	{
		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06005D1F RID: 23839 RVA: 0x001B6534 File Offset: 0x001B4734
		// (set) Token: 0x06005D20 RID: 23840 RVA: 0x001B653C File Offset: 0x001B473C
		public bool VisualizeFrustumCulling { get; set; } = true;

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06005D21 RID: 23841 RVA: 0x001B6545 File Offset: 0x001B4745
		// (set) Token: 0x06005D22 RID: 23842 RVA: 0x001B654D File Offset: 0x001B474D
		public Vector3 ObservePosition { get; set; }

		// Token: 0x06005D23 RID: 23843 RVA: 0x001B6556 File Offset: 0x001B4756
		public void Awake()
		{
			this.camera_0 = base.GetComponent<Camera>();
		}

		// Token: 0x06005D24 RID: 23844 RVA: 0x003F55C4 File Offset: 0x003F37C4
		public void OnEnable()
		{
			this.ObservePosition = base.transform.position;
			this.method_5();
			PerfectCullingCamera.AllCameras.Add(this);
			RenderPipelineManager.beginCameraRendering += this.method_0;
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_4));
		}

		// Token: 0x06005D25 RID: 23845 RVA: 0x003F5624 File Offset: 0x003F3824
		public void OnDisable()
		{
			RenderPipelineManager.beginCameraRendering -= this.method_0;
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_4));
			this.method_5();
			PerfectCullingCamera.AllCameras.Remove(this);
		}

		// Token: 0x06005D26 RID: 23846 RVA: 0x001B6564 File Offset: 0x001B4764
		public void Update()
		{
			this.ObservePosition = base.transform.position;
		}

		// Token: 0x06005D27 RID: 23847 RVA: 0x001B6577 File Offset: 0x001B4777
		public void method_0(ScriptableRenderContext context, Camera camera)
		{
			this.method_4(camera);
		}

		// Token: 0x06005D28 RID: 23848 RVA: 0x001B6580 File Offset: 0x001B4780
		public void method_1(Camera camera)
		{
		}

		// Token: 0x06005D29 RID: 23849 RVA: 0x001B6582 File Offset: 0x001B4782
		public void method_2()
		{
			this.gclass1222_0 = new VisibilityIndicesClass<int>(4096);
			this.gclass1222_1 = new VisibilityIndicesClass<int>(4096);
		}

		// Token: 0x06005D2A RID: 23850 RVA: 0x003F5674 File Offset: 0x003F3874
		public void method_3()
		{
			JobHandle? jobHandle = this.nullable_0;
			if (jobHandle != null)
			{
				JobHandle valueOrDefault = jobHandle.GetValueOrDefault();
				PerfectCullingCrossSceneSampler instance = PerfectCullingCrossSceneSampler.Instance;
				bool flag = instance == null || instance.FinishJob(valueOrDefault);
				this.nullable_0 = null;
				if (flag)
				{
					PerfectCullingCamera.int_1 = PerfectCullingCamera.int_2;
				}
			}
			this.gclass1222_0.Clear();
			this.gclass1222_1.Clear();
			int frameHashNoOrientation = PerfectCullingCrossSceneVolume.GetFrameHashNoOrientation(this.ObservePosition, this.gclass1222_0, this.gclass1222_1);
			if (PerfectCullingCamera.int_1 == frameHashNoOrientation)
			{
				return;
			}
			for (int i = 0; i < this.gclass1222_1.Count; i++)
			{
				PerfectCullingCrossSceneGroup.AllCrossGroups[this.gclass1222_1.Buffer[i]].counterMainThread++;
			}
			if (PerfectCullingCrossSceneSampler.Instance != null)
			{
				PerfectCullingCamera.int_2 = frameHashNoOrientation;
				this.nullable_0 = PerfectCullingCrossSceneSampler.Instance.ScheduleJob(this.gclass1222_0, this.gclass1222_1);
				if (this.nullable_0 == null)
				{
					PerfectCullingCamera.int_1 = PerfectCullingCamera.int_2;
					return;
				}
			}
			else
			{
				PerfectCullingCamera.int_1 = frameHashNoOrientation;
				this.nullable_0 = null;
			}
		}

		// Token: 0x06005D2B RID: 23851 RVA: 0x001B65A4 File Offset: 0x001B47A4
		public void method_4(Camera camera)
		{
			if (camera != this.camera_0)
			{
				this.method_1(camera);
				return;
			}
			this.method_3();
		}

		// Token: 0x06005D2C RID: 23852 RVA: 0x001B65C2 File Offset: 0x001B47C2
		public void method_5()
		{
			PerfectCullingCamera.int_1 = -1;
		}

		// Token: 0x040052D8 RID: 21208
		public static List<PerfectCullingCamera> AllCameras = new List<PerfectCullingCamera>();

		// Token: 0x040052D9 RID: 21209
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x040052DA RID: 21210
		[CompilerGenerated]
		private Vector3 vector3_0;

		// Token: 0x040052DB RID: 21211
		private static int int_0 = -1;

		// Token: 0x040052DC RID: 21212
		private static int int_1 = -1;

		// Token: 0x040052DD RID: 21213
		private static int int_2 = -1;

		// Token: 0x040052DE RID: 21214
		private Camera camera_0;

		// Token: 0x040052DF RID: 21215
		private VisibilityIndicesClass<int> gclass1222_0 = new VisibilityIndicesClass<int>(4096);

		// Token: 0x040052E0 RID: 21216
		private VisibilityIndicesClass<int> gclass1222_1 = new VisibilityIndicesClass<int>(4096);

		// Token: 0x040052E1 RID: 21217
		private JobHandle? nullable_0;
	}
}
