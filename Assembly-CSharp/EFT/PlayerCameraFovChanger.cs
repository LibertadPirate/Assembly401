using System;
using System.Collections;
using Comfort.Common;
using EFT.CameraControl;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200129C RID: 4764
	public class PlayerCameraFovChanger : MonoBehaviour
	{
		// Token: 0x06009860 RID: 39008 RVA: 0x001DD1B9 File Offset: 0x001DB3B9
		public void ChangeFov(float targetFov, float changeTime)
		{
			this._changingTime = Mathf.Clamp(changeTime, 0.3f, 3f);
			this._changingTime *= this.float_1;
			this.ChangeFov(targetFov);
		}

		// Token: 0x06009861 RID: 39009 RVA: 0x004C4960 File Offset: 0x004C2B60
		public void ChangeFov(float targetFov)
		{
			if (!Singleton<PlayerCameraController>.Instantiated)
			{
				return;
			}
			this.camera_0 = Singleton<PlayerCameraController>.Instance.Camera;
			this.float_0 = Singleton<PlayerCameraController>.Instance.Camera.fieldOfView;
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
			this.coroutine_0 = base.StartCoroutine(this.method_0(this.float_0, targetFov));
		}

		// Token: 0x06009862 RID: 39010 RVA: 0x004C49C8 File Offset: 0x004C2BC8
		public void ReturnFov(float changeTime)
		{
			if (!Singleton<PlayerCameraController>.Instantiated)
			{
				return;
			}
			if (this.camera_0 == null)
			{
				return;
			}
			this._changingTime = changeTime;
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
			this.coroutine_0 = base.StartCoroutine(this.method_0(this.camera_0.fieldOfView, this.float_0));
		}

		// Token: 0x06009863 RID: 39011 RVA: 0x001DD1EB File Offset: 0x001DB3EB
		public IEnumerator method_0(float from, float to)
		{
			PlayerCameraFovChanger.Class1671 @class = new PlayerCameraFovChanger.Class1671(0);
			@class.playerCameraFovChanger_0 = this;
			@class.from = from;
			@class.to = to;
			return @class;
		}

		// Token: 0x06009864 RID: 39012 RVA: 0x001DD208 File Offset: 0x001DB408
		public void OnDestroy()
		{
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
		}

		// Token: 0x04007CD3 RID: 31955
		[Header("Use only two keys")]
		[SerializeField]
		private AnimationCurve _changeFovCurve;

		// Token: 0x04007CD4 RID: 31956
		[SerializeField]
		private float _changingTime;

		// Token: 0x04007CD5 RID: 31957
		private float float_0;

		// Token: 0x04007CD6 RID: 31958
		private Camera camera_0;

		// Token: 0x04007CD7 RID: 31959
		private Coroutine coroutine_0;

		// Token: 0x04007CD8 RID: 31960
		private readonly float float_1 = 0.65f;
	}
}
