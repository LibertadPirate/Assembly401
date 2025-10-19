using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DE9 RID: 7657
	public class EnvironmentUIRoot : MonoBehaviour
	{
		// Token: 0x17002828 RID: 10280
		// (get) Token: 0x0600EA91 RID: 60049 RVA: 0x00214B04 File Offset: 0x00212D04
		public VRamUsageWrapper VRamWrapper
		{
			get
			{
				return this.vramUsageWrapper_0;
			}
		}

		// Token: 0x0600EA92 RID: 60050 RVA: 0x00214B0C File Offset: 0x00212D0C
		public virtual void Init(Camera alignmentCamera, IReadOnlyCollection<EEventType> events, bool isMain, ESessionMode sessionMode)
		{
			this.method_0(alignmentCamera);
			this.SetEvents(events);
			this.SetMain(isMain);
			this.SetCameraActive(true);
			this.SetSessionMode(sessionMode);
		}

		// Token: 0x0600EA93 RID: 60051 RVA: 0x00214B33 File Offset: 0x00212D33
		public void SetSessionMode(ESessionMode sessionMode)
		{
			if (!(this._regularLogo == null) && !(this._pveLogo == null))
			{
				this._regularLogo.SetActive(sessionMode == ESessionMode.Regular);
				this._pveLogo.SetActive(sessionMode == ESessionMode.Pve);
				return;
			}
		}

		// Token: 0x0600EA94 RID: 60052 RVA: 0x005BA534 File Offset: 0x005B8734
		public void method_0(Camera newCam)
		{
			if (this.ScreenAnchors.IsNullOrEmpty<ScreenPositionAnchor>())
			{
				return;
			}
			ScreenPositionAnchor[] screenAnchors = this.ScreenAnchors;
			for (int i = 0; i < screenAnchors.Length; i++)
			{
				screenAnchors[i].SetCamera(newCam);
			}
		}

		// Token: 0x0600EA95 RID: 60053 RVA: 0x005BA570 File Offset: 0x005B8770
		public void SetCameraActive(bool value)
		{
			this.CameraContainer.gameObject.SetActive(value);
			if (this.vramUsageWrapper_0 == null)
			{
				Camera componentInChildren = this.CameraContainer.gameObject.GetComponentInChildren<Camera>();
				this.vramUsageWrapper_0 = new VRamUsageWrapper();
				this.vramUsageWrapper_0.Init(componentInChildren);
			}
		}

		// Token: 0x0600EA96 RID: 60054 RVA: 0x005BA5C0 File Offset: 0x005B87C0
		public void SetMain(bool isMain)
		{
			if (isMain)
			{
				this.method_2();
			}
			else
			{
				this.RandomRotate();
			}
			if (!this.MainScreenLights.IsNullOrEmpty<Light>())
			{
				Light[] mainScreenLights = this.MainScreenLights;
				for (int i = 0; i < mainScreenLights.Length; i++)
				{
					mainScreenLights[i].enabled = isMain;
				}
			}
			if (!this.MainScreenObjects.IsNullOrEmpty<GameObject>())
			{
				GameObject[] mainScreenObjects = this.MainScreenObjects;
				for (int i = 0; i < mainScreenObjects.Length; i++)
				{
					mainScreenObjects[i].SetActive(isMain);
				}
			}
		}

		// Token: 0x0600EA97 RID: 60055 RVA: 0x005BA634 File Offset: 0x005B8834
		public bool SetEvents(IReadOnlyCollection<EEventType> events)
		{
			bool result = false;
			foreach (EnvironmentUIRoot.EnvironmentEventObject environmentEventObject in this.EventObjects)
			{
				foreach (GameObject gameObject in environmentEventObject.GameObjects)
				{
					bool active;
					if (gameObject.activeSelf != (active = events.Contains(environmentEventObject.EventType)))
					{
						gameObject.SetActive(active);
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x0600EA98 RID: 60056 RVA: 0x005BA6A8 File Offset: 0x005B88A8
		public void RandomRotate()
		{
			if (this.CameraContainer.gameObject.activeInHierarchy)
			{
				this.CameraContainer.DOComplete(false);
				this.CameraContainer.DORotate(this.method_1(), 1f, RotateMode.LocalAxisAdd);
				return;
			}
			this.CameraContainer.Rotate(this.method_1(), Space.Self);
		}

		// Token: 0x0600EA99 RID: 60057 RVA: 0x005BA700 File Offset: 0x005B8900
		public Vector3 method_1()
		{
			bool flag = UnityEngine.Random.value > 0.5f;
			float minInclusive = flag ? 70f : -110f;
			float maxInclusive = flag ? 110f : -70f;
			return Vector3.up * UnityEngine.Random.Range(minInclusive, maxInclusive);
		}

		// Token: 0x0600EA9A RID: 60058 RVA: 0x00214B70 File Offset: 0x00212D70
		public void method_2()
		{
			if (this.CameraContainer.gameObject.activeInHierarchy)
			{
				this.CameraContainer.DOKill(false);
				this.CameraContainer.DORotateQuaternion(Quaternion.identity, 1f);
				return;
			}
			this.ResetRotation();
		}

		// Token: 0x0600EA9B RID: 60059 RVA: 0x00214BAE File Offset: 0x00212DAE
		public void ResetRotation()
		{
			this.CameraContainer.localRotation = Quaternion.identity;
		}

		// Token: 0x0400B22F RID: 45615
		private const float float_0 = 1f;

		// Token: 0x0400B230 RID: 45616
		public CanvasGroup Shading;

		// Token: 0x0400B231 RID: 45617
		[SerializeField]
		private Transform CameraContainer;

		// Token: 0x0400B232 RID: 45618
		[SerializeField]
		private Light[] MainScreenLights;

		// Token: 0x0400B233 RID: 45619
		[SerializeField]
		private GameObject[] MainScreenObjects;

		// Token: 0x0400B234 RID: 45620
		[SerializeField]
		private ScreenPositionAnchor[] ScreenAnchors;

		// Token: 0x0400B235 RID: 45621
		[SerializeField]
		private EnvironmentUIRoot.EnvironmentEventObject[] EventObjects;

		// Token: 0x0400B236 RID: 45622
		[SerializeField]
		private GameObject _regularLogo;

		// Token: 0x0400B237 RID: 45623
		[SerializeField]
		private GameObject _pveLogo;

		// Token: 0x0400B238 RID: 45624
		private VRamUsageWrapper vramUsageWrapper_0;

		// Token: 0x02003458 RID: 13400
		[Serializable]
		public struct EnvironmentEventObject
		{
			// Token: 0x0401164B RID: 71243
			public EEventType EventType;

			// Token: 0x0401164C RID: 71244
			public GameObject[] GameObjects;
		}
	}
}
