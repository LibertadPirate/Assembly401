using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200146C RID: 5228
	public class HideoutCameraController : UIElement
	{
		// Token: 0x1700192C RID: 6444
		// (get) Token: 0x0600A774 RID: 42868 RVA: 0x001E740E File Offset: 0x001E560E
		public HideoutCamera HideoutCamera_0
		{
			get
			{
				return this._camerasWithPath[this.int_3];
			}
		}

		// Token: 0x1700192D RID: 6445
		// (get) Token: 0x0600A775 RID: 42869 RVA: 0x001E741D File Offset: 0x001E561D
		// (set) Token: 0x0600A776 RID: 42870 RVA: 0x001E7425 File Offset: 0x001E5625
		public bool EnableFlashLightForce
		{
			get
			{
				return this.bool_2;
			}
			set
			{
				this.bool_2 = value;
				this.method_0();
			}
		}

		// Token: 0x1700192E RID: 6446
		// (get) Token: 0x0600A777 RID: 42871 RVA: 0x001E7434 File Offset: 0x001E5634
		// (set) Token: 0x0600A778 RID: 42872 RVA: 0x001E743C File Offset: 0x001E563C
		public bool NightVisionState
		{
			get
			{
				return this.bool_1;
			}
			set
			{
				this.bool_1 = value;
				this.method_0();
			}
		}

		// Token: 0x1700192F RID: 6447
		// (get) Token: 0x0600A779 RID: 42873 RVA: 0x004F67C4 File Offset: 0x004F49C4
		public bool CameraIsInThirdPerson
		{
			get
			{
				return (double)(this.HideoutCamera_0.Transform.position - CameraClass.Instance.Camera.transform.position).magnitude < 0.02;
			}
		}

		// Token: 0x17001930 RID: 6448
		// (get) Token: 0x0600A77A RID: 42874 RVA: 0x001E744B File Offset: 0x001E564B
		// (set) Token: 0x0600A77B RID: 42875 RVA: 0x001E7453 File Offset: 0x001E5653
		public bool AreaSelected
		{
			get
			{
				return this.bool_3;
			}
			set
			{
				this.bool_3 = value;
				this.method_0();
			}
		}

		// Token: 0x17001931 RID: 6449
		// (get) Token: 0x0600A77C RID: 42876 RVA: 0x001E7462 File Offset: 0x001E5662
		// (set) Token: 0x0600A77D RID: 42877 RVA: 0x001E746A File Offset: 0x001E566A
		public bool SurroundingIllumination
		{
			get
			{
				return this.bool_4;
			}
			set
			{
				this.bool_4 = value;
				this.method_0();
			}
		}

		// Token: 0x0600A77E RID: 42878 RVA: 0x001E7479 File Offset: 0x001E5679
		public void Awake()
		{
			CameraClass.Instance.OnFovChanged += this.method_3;
			this.UI.AddDisposable(new Action(this.method_4));
		}

		// Token: 0x0600A77F RID: 42879 RVA: 0x004F6810 File Offset: 0x004F4A10
		public void ResetPlayerPosition(Player player)
		{
			Vector3 position = CameraClass.Instance.Camera.transform.position;
			Quaternion rotation = player.CameraContainer.transform.rotation;
			this.SetPositionAndRotation(position, rotation);
			this.Show();
		}

		// Token: 0x0600A780 RID: 42880 RVA: 0x001E74A8 File Offset: 0x001E56A8
		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
			this._playerCamera.transform.SetPositionAndRotation(position, rotation);
		}

		// Token: 0x0600A781 RID: 42881 RVA: 0x004F6854 File Offset: 0x004F4A54
		public void MoveCamera(Vector3 direction)
		{
			HideoutCamera[] camerasWithPath = this._camerasWithPath;
			for (int i = 0; i < camerasWithPath.Length; i++)
			{
				camerasWithPath[i].Move(direction);
			}
		}

		// Token: 0x0600A782 RID: 42882 RVA: 0x004F6880 File Offset: 0x004F4A80
		public void SwitchCamera()
		{
			if (this._cameraMoveType != ECameraMoveType.Rail)
			{
				return;
			}
			int num = this.int_3 + 1;
			if (num >= this._camerasWithPath.Length)
			{
				num = 0;
			}
			this.method_1(num);
		}

		// Token: 0x0600A783 RID: 42883 RVA: 0x004F68B4 File Offset: 0x004F4AB4
		public void LateUpdate()
		{
			if (this.bool_0)
			{
				HideoutCamera[] camerasWithPath = this._camerasWithPath;
				for (int i = 0; i < camerasWithPath.Length; i++)
				{
					camerasWithPath[i].Tick();
				}
			}
		}

		// Token: 0x0600A784 RID: 42884 RVA: 0x004F68E8 File Offset: 0x004F4AE8
		public void method_0()
		{
			HideoutCameraFlashlight flashlight = CameraClass.Instance.Flashlight;
			if (flashlight == null)
			{
				return;
			}
			flashlight.SetState(this.bool_2 || (!this.bool_4 && !this.NightVisionState && this.bool_3));
		}

		// Token: 0x0600A785 RID: 42885 RVA: 0x004F6934 File Offset: 0x004F4B34
		public void Show()
		{
			HideoutCamera[] camerasWithPath = this._camerasWithPath;
			for (int i = 0; i < camerasWithPath.Length; i++)
			{
				camerasWithPath[i].Dispose();
			}
			this.method_1(0);
			this.SetActiveState(true);
			ECameraMoveType cameraMoveType = this._cameraMoveType;
			if (cameraMoveType == ECameraMoveType.FreeSpace)
			{
				this._camerasWithPath[0].Show(this._cameraMoveType);
				this.SetCameraPosition(this.vector3_0);
				return;
			}
			if (cameraMoveType != ECameraMoveType.Rail)
			{
				return;
			}
			camerasWithPath = this._camerasWithPath;
			for (int i = 0; i < camerasWithPath.Length; i++)
			{
				camerasWithPath[i].Show(this._cameraMoveType);
			}
			this.SetCameraPosition(68);
		}

		// Token: 0x0600A786 RID: 42886 RVA: 0x001E74BC File Offset: 0x001E56BC
		public void SetActiveState(bool state)
		{
			this._playerCamera.Priority = (state ? 5 : 15);
			this.bool_0 = state;
		}

		// Token: 0x0600A787 RID: 42887 RVA: 0x004F69D0 File Offset: 0x004F4BD0
		public void SetCameraPosition(object position)
		{
			HideoutCamera[] camerasWithPath = this._camerasWithPath;
			for (int i = 0; i < camerasWithPath.Length; i++)
			{
				camerasWithPath[i].SetPosition(position);
			}
		}

		// Token: 0x0600A788 RID: 42888 RVA: 0x004F69FC File Offset: 0x004F4BFC
		public void Zoom(float? value)
		{
			HideoutCamera[] camerasWithPath = this._camerasWithPath;
			for (int i = 0; i < camerasWithPath.Length; i++)
			{
				camerasWithPath[i].Zoom(value);
			}
		}

		// Token: 0x0600A789 RID: 42889 RVA: 0x001E74D8 File Offset: 0x001E56D8
		public void method_1(int index)
		{
			this.HideoutCamera_0.SetCameraActive(false);
			HideoutCamera.NegativeDirection = (index > 0);
			this.int_3 = index;
			this.HideoutCamera_0.SetCameraActive(true);
		}

		// Token: 0x0600A78A RID: 42890 RVA: 0x001E7502 File Offset: 0x001E5702
		public void method_2()
		{
			this.Show();
		}

		// Token: 0x0600A78C RID: 42892 RVA: 0x004F6A28 File Offset: 0x004F4C28
		[CompilerGenerated]
		public void method_3(float fov)
		{
			if (this._playerCamera == null)
			{
				return;
			}
			LensSettings lens = this._playerCamera.m_Lens;
			lens.FieldOfView = fov;
			this._playerCamera.m_Lens = lens;
		}

		// Token: 0x0600A78D RID: 42893 RVA: 0x001E7533 File Offset: 0x001E5733
		[CompilerGenerated]
		public void method_4()
		{
			CameraClass.Instance.OnFovChanged -= this.method_3;
		}

		// Token: 0x0400875C RID: 34652
		public const float TRANSITION_TIME = 0.8f;

		// Token: 0x0400875D RID: 34653
		private const int int_0 = 5;

		// Token: 0x0400875E RID: 34654
		private const int int_1 = 15;

		// Token: 0x0400875F RID: 34655
		private const int int_2 = 68;

		// Token: 0x04008760 RID: 34656
		private readonly Vector3 vector3_0 = new Vector3(-2.5f, 15f, -4f);

		// Token: 0x04008761 RID: 34657
		[SerializeField]
		private HideoutCamera[] _camerasWithPath;

		// Token: 0x04008762 RID: 34658
		[SerializeField]
		private CinemachineVirtualCamera _playerCamera;

		// Token: 0x04008763 RID: 34659
		[SerializeField]
		private ECameraMoveType _cameraMoveType;

		// Token: 0x04008764 RID: 34660
		private int int_3;

		// Token: 0x04008765 RID: 34661
		private bool bool_0;

		// Token: 0x04008766 RID: 34662
		private bool bool_1;

		// Token: 0x04008767 RID: 34663
		private bool bool_2;

		// Token: 0x04008768 RID: 34664
		private bool bool_3;

		// Token: 0x04008769 RID: 34665
		private bool bool_4 = true;
	}
}
