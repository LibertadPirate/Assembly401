using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.Utilities;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F3F RID: 7999
	[Serializable]
	public class PlayerProfilePreview : UIElement
	{
		// Token: 0x1700295B RID: 10587
		// (get) Token: 0x0600F692 RID: 63122 RVA: 0x0021E2D2 File Offset: 0x0021C4D2
		public PlayerModelView PlayerModelView
		{
			get
			{
				return this._playerModelView;
			}
		}

		// Token: 0x1700295C RID: 10588
		// (get) Token: 0x0600F693 RID: 63123 RVA: 0x0021E2DA File Offset: 0x0021C4DA
		public XCoordRotation Rotator
		{
			get
			{
				return this._rotator;
			}
		}

		// Token: 0x1700295D RID: 10589
		// (get) Token: 0x0600F694 RID: 63124 RVA: 0x0021E2E2 File Offset: 0x0021C4E2
		public DragTrigger DragTrigger
		{
			get
			{
				return this._dragTrigger;
			}
		}

		// Token: 0x1700295E RID: 10590
		// (get) Token: 0x0600F695 RID: 63125 RVA: 0x0021E2EA File Offset: 0x0021C4EA
		public SideSelectionToggle HoverTrigger
		{
			get
			{
				return this._hoverTrigger;
			}
		}

		// Token: 0x1700295F RID: 10591
		// (get) Token: 0x0600F696 RID: 63126 RVA: 0x0021E2F2 File Offset: 0x0021C4F2
		public EPlayerSide Side
		{
			get
			{
				return this._side;
			}
		}

		// Token: 0x17002960 RID: 10592
		// (get) Token: 0x0600F697 RID: 63127 RVA: 0x0021E2FA File Offset: 0x0021C4FA
		// (set) Token: 0x0600F698 RID: 63128 RVA: 0x0021E302 File Offset: 0x0021C502
		public Profile Profile { get; set; }

		// Token: 0x0600F699 RID: 63129 RVA: 0x005EB2AC File Offset: 0x005E94AC
		public Task Show(Profile profile, float update = 0f)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.Profile = profile;
			this.Rotator.Init(this._cameraContainer);
			this.UI.AddDisposable(this.HoverTrigger.OnHover.Subscribe(new Action<bool>(this.method_1)));
			return this.PlayerModelView.Show(profile.GetVisualEquipmentState(false), null, new Action(PlayerProfilePreview.Class3140.class3140_0.method_0), update, new Vector3?(Vector3.zero), false);
		}

		// Token: 0x0600F69A RID: 63130 RVA: 0x0021E30B File Offset: 0x0021C50B
		public void SetSide(EPlayerSide side)
		{
			this._side = side;
		}

		// Token: 0x0600F69B RID: 63131 RVA: 0x005EB348 File Offset: 0x005E9548
		public PlayerProfilePreview.PlayerProfilePreviewPosition method_0(PlayerProfilePreview.ECameraViewType viewType)
		{
			foreach (PlayerProfilePreview.PlayerProfilePreviewPosition playerProfilePreviewPosition in this._viewPorts)
			{
				if (playerProfilePreviewPosition.CameraType == viewType)
				{
					return playerProfilePreviewPosition;
				}
			}
			return null;
		}

		// Token: 0x0600F69C RID: 63132 RVA: 0x005EB3A8 File Offset: 0x005E95A8
		public Task ChangeCameraPosition(PlayerProfilePreview.ECameraViewType viewType, float duration)
		{
			PlayerProfilePreview.Struct1163 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.playerProfilePreview_0 = this;
			@struct.viewType = viewType;
			@struct.duration = duration;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PlayerProfilePreview.Struct1163>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F69D RID: 63133 RVA: 0x005EB3FC File Offset: 0x005E95FC
		public void ChangeCameraPosition(PlayerProfilePreview.ECameraViewType viewType)
		{
			Transform transform = this._camera.transform;
			PlayerProfilePreview.PlayerProfilePreviewPosition playerProfilePreviewPosition = this.method_0(viewType);
			Transform cameraPosition = playerProfilePreviewPosition.CameraPosition;
			RectTransform viewportPosition = playerProfilePreviewPosition.ViewportPosition;
			this._cameraContainer.DOKill(false);
			transform.DOKill(false);
			this._transform.DOKill(false);
			this._transform.sizeDelta = viewportPosition.sizeDelta;
			this._transform.anchoredPosition = viewportPosition.anchoredPosition;
			this._transform.anchorMin = viewportPosition.anchorMin;
			this._transform.anchorMax = viewportPosition.anchorMax;
			transform.localPosition = cameraPosition.localPosition;
			transform.localRotation = cameraPosition.localRotation;
			this._cameraContainer.localRotation = Quaternion.identity;
			this.Rotator.SetRotation(0f);
		}

		// Token: 0x0600F69E RID: 63134 RVA: 0x0021E314 File Offset: 0x0021C514
		public void SetVisibility(bool visible, float duration)
		{
			this._canvasGroup.DOKill(false);
			if (duration.Positive())
			{
				this._canvasGroup.DOFade((float)(visible ? 1 : 0), duration);
				return;
			}
			this._canvasGroup.alpha = (float)(visible ? 1 : 0);
		}

		// Token: 0x17002961 RID: 10593
		// (get) Token: 0x0600F69F RID: 63135 RVA: 0x0021E354 File Offset: 0x0021C554
		// (set) Token: 0x0600F6A0 RID: 63136 RVA: 0x005EB4C8 File Offset: 0x005E96C8
		public bool RotationEnabled
		{
			get
			{
				return this._dragTrigger.isActiveAndEnabled;
			}
			set
			{
				if (this._dragTrigger.isActiveAndEnabled == value)
				{
					return;
				}
				this._dragTrigger.enabled = value;
				this._dragTrigger.gameObject.SetActive(value);
				if (value && this.Selectable)
				{
					this._hoverTrigger.isOn = false;
					this._hoverTrigger.gameObject.SetActive(false);
					return;
				}
			}
		}

		// Token: 0x17002962 RID: 10594
		// (get) Token: 0x0600F6A1 RID: 63137 RVA: 0x0021E361 File Offset: 0x0021C561
		// (set) Token: 0x0600F6A2 RID: 63138 RVA: 0x005EB52C File Offset: 0x005E972C
		public bool Selectable
		{
			get
			{
				return this._hoverTrigger.isActiveAndEnabled;
			}
			set
			{
				if (this._hoverTrigger.isOn == value && this._hoverTrigger.isActiveAndEnabled == value)
				{
					return;
				}
				this._hoverTrigger.gameObject.SetActive(value);
				if (!value)
				{
					this.SetGodLightStatus(false, 0.5f);
				}
				if (value && this.RotationEnabled)
				{
					this._dragTrigger.enabled = false;
					this._dragTrigger.gameObject.SetActive(false);
					return;
				}
			}
		}

		// Token: 0x0600F6A3 RID: 63139 RVA: 0x005EB5A0 File Offset: 0x005E97A0
		public void SetLightStatus(bool isOn)
		{
			this._selected = isOn;
			this.SetGodLightStatus(isOn, 0.5f);
			foreach (GameObject gameObject in this._lights)
			{
				gameObject.SetActive(isOn);
			}
		}

		// Token: 0x0600F6A4 RID: 63140 RVA: 0x005EB608 File Offset: 0x005E9808
		public void SetGodLightStatus(bool active, float duration = 0.5f)
		{
			if (!this._allowGodLight)
			{
				this._godLight.alpha = 0f;
				return;
			}
			this._godLight.DOKill(false);
			if (duration.Positive())
			{
				this._godLight.DOFade((float)(active ? 1 : 0), duration);
				return;
			}
			this._godLight.alpha = (float)(active ? 1 : 0);
		}

		// Token: 0x0600F6A5 RID: 63141 RVA: 0x005EB66C File Offset: 0x005E986C
		public void method_1(bool isUnderCursor)
		{
			if (!this._selected)
			{
				GameObject[] hoverLights = this._hoverLights;
				for (int i = 0; i < hoverLights.Length; i++)
				{
					hoverLights[i].SetActive(isUnderCursor);
				}
			}
			if (this.Selectable && !this._selected)
			{
				this.SetGodLightStatus(isUnderCursor, 0.5f);
			}
		}

		// Token: 0x0600F6A6 RID: 63142 RVA: 0x0021E36E File Offset: 0x0021C56E
		public override void Close()
		{
			base.Close();
			this._playerModelView.Close();
		}

		// Token: 0x0400BD08 RID: 48392
		[SerializeField]
		private PlayerModelView _playerModelView;

		// Token: 0x0400BD09 RID: 48393
		[SerializeField]
		private RectTransform _transform;

		// Token: 0x0400BD0A RID: 48394
		[SerializeField]
		private XCoordRotation _rotator;

		// Token: 0x0400BD0B RID: 48395
		[SerializeField]
		private DragTrigger _dragTrigger;

		// Token: 0x0400BD0C RID: 48396
		[SerializeField]
		private SideSelectionToggle _hoverTrigger;

		// Token: 0x0400BD0D RID: 48397
		[SerializeField]
		private EPlayerSide _side;

		// Token: 0x0400BD0E RID: 48398
		[SerializeField]
		private Transform _cameraContainer;

		// Token: 0x0400BD0F RID: 48399
		[SerializeField]
		private Camera _camera;

		// Token: 0x0400BD10 RID: 48400
		[SerializeField]
		private CanvasGroup _godLight;

		// Token: 0x0400BD11 RID: 48401
		[SerializeField]
		private List<GameObject> _lights;

		// Token: 0x0400BD12 RID: 48402
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400BD13 RID: 48403
		[SerializeField]
		private List<PlayerProfilePreview.PlayerProfilePreviewPosition> _viewPorts;

		// Token: 0x0400BD14 RID: 48404
		[SerializeField]
		private GameObject[] _hoverLights;

		// Token: 0x0400BD15 RID: 48405
		[SerializeField]
		private bool _allowGodLight = true;

		// Token: 0x0400BD16 RID: 48406
		private bool _selected;

		// Token: 0x0200364F RID: 13903
		public enum ECameraViewType
		{
			// Token: 0x04011CED RID: 72941
			FullBody,
			// Token: 0x04011CEE RID: 72942
			Head,
			// Token: 0x04011CEF RID: 72943
			HalfBody
		}

		// Token: 0x02003650 RID: 13904
		[Serializable]
		public class PlayerProfilePreviewPosition
		{
			// Token: 0x04011CF0 RID: 72944
			public PlayerProfilePreview.ECameraViewType CameraType;

			// Token: 0x04011CF1 RID: 72945
			public Transform CameraPosition;

			// Token: 0x04011CF2 RID: 72946
			public RectTransform ViewportPosition;
		}

		// Token: 0x02003651 RID: 13905
		[CompilerGenerated]
		[Serializable]
		public class Class3140
		{
			// Token: 0x060150F1 RID: 86257 RVA: 0x0025CD88 File Offset: 0x0025AF88
			public void method_0()
			{
			}

			// Token: 0x04011CF3 RID: 72947
			public static readonly PlayerProfilePreview.Class3140 class3140_0 = new PlayerProfilePreview.Class3140();

			// Token: 0x04011CF4 RID: 72948
			public static Action action_0;
		}
	}
}
