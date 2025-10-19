using System;
using UnityEngine;

namespace EFT.CameraControl
{
	// Token: 0x02001C96 RID: 7318
	[ExecuteAlways]
	public class OpticSight : MonoBehaviour
	{
		// Token: 0x0600DDA1 RID: 56737 RVA: 0x00588134 File Offset: 0x00586334
		public void Awake()
		{
			if (this.ScopeData == null)
			{
				this.ScopeData = base.GetComponentInChildren<ScopeData>(true);
			}
			if (this.ScopeData != null)
			{
				this.ScopeData.gameObject.SetActive(false);
			}
			else
			{
				Debug.LogError("ScopeData component is null [" + base.gameObject.name + "]", base.gameObject);
			}
			GInterface466 componentInChildren = base.GetComponentInChildren<GInterface466>(true);
			if (componentInChildren != null)
			{
				this.CameraData = componentInChildren;
			}
		}

		// Token: 0x0600DDA2 RID: 56738 RVA: 0x0020A91E File Offset: 0x00208B1E
		public void LensFade(bool isHide = true)
		{
			this.LensRenderer.sharedMaterial.SetFloat(OpticSight.int_0, isHide ? 0.97f : 0f);
		}

		// Token: 0x0600DDA3 RID: 56739 RVA: 0x005881B4 File Offset: 0x005863B4
		public void OnEnable()
		{
			if (CameraClass.Instance.OpticCameraManager.OpticRetrice != null)
			{
				CameraClass.Instance.OpticCameraManager.OpticRetrice.Clear();
			}
			this.LensFade(false);
			OpticSight.OpticSightState.Value = new OpticSight.GStruct432
			{
				IsEnabled = true,
				OpticSight = this
			};
		}

		// Token: 0x0600DDA4 RID: 56740 RVA: 0x00588218 File Offset: 0x00586418
		public void OnDisable()
		{
			if (CameraClass.Instance.OpticCameraManager.OpticRetrice != null)
			{
				CameraClass.Instance.OpticCameraManager.OpticRetrice.Clear();
			}
			this.LensFade(true);
			OpticSight.OpticSightState.Value = new OpticSight.GStruct432
			{
				IsEnabled = false,
				OpticSight = this
			};
		}

		// Token: 0x0600DDA5 RID: 56741 RVA: 0x0058827C File Offset: 0x0058647C
		[ContextMenu("Calc Distance")]
		public void CalcDistance()
		{
			if (this.ScopeTransform != null)
			{
				this.DistanceToCamera = Vector3.Distance(this.ScopeTransform.position, this.LensRenderer.transform.position);
				return;
			}
			Transform transform = base.transform.Find("mod_aim_camera");
			if (transform == null)
			{
				Debug.Log("Cant set distance for " + base.name);
				return;
			}
			this.DistanceToCamera = Vector3.Distance(transform.position, this.LensRenderer.transform.position);
		}

		// Token: 0x0600DDA6 RID: 56742 RVA: 0x00588310 File Offset: 0x00586510
		public void LookAt(Vector3 point, Vector3 worldUp)
		{
			this.ScopeData.transform.LookAt(point, worldUp);
			if (this.IsThermalSightAvailableAt45Degrees && this.ScopeData.transform.localRotation.eulerAngles.z - 1f > 0f)
			{
				this.ScopeData.transform.Rotate(0f, 0f, -this.ScopeData.transform.localRotation.eulerAngles.z);
			}
		}

		// Token: 0x0400A8FE RID: 43262
		private static readonly int int_0 = Shader.PropertyToID("_SwitchToSight");

		// Token: 0x0400A8FF RID: 43263
		public static BindableStateClass<OpticSight.GStruct432> OpticSightState = new BindableStateClass<OpticSight.GStruct432>();

		// Token: 0x0400A900 RID: 43264
		public Renderer LensRenderer;

		// Token: 0x0400A901 RID: 43265
		public Transform ScopeTransform;

		// Token: 0x0400A902 RID: 43266
		[SerializeField]
		public float DistanceToCamera;

		// Token: 0x0400A903 RID: 43267
		[SerializeField]
		public ScopeData ScopeData;

		// Token: 0x0400A904 RID: 43268
		[Tooltip("ALARM! Consumes a lot of CPU!")]
		[SerializeField]
		public bool IsThermalSightAvailableAt45Degrees;

		// Token: 0x0400A905 RID: 43269
		public GInterface466 CameraData;

		// Token: 0x02003324 RID: 13092
		public struct GStruct432
		{
			// Token: 0x040111A0 RID: 70048
			public OpticSight OpticSight;

			// Token: 0x040111A1 RID: 70049
			public bool IsEnabled;
		}
	}
}
