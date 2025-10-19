using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200146A RID: 5226
	public class HideoutCamera : MonoBehaviour, IDisposable
	{
		// Token: 0x1700192A RID: 6442
		// (get) Token: 0x0600A766 RID: 42854 RVA: 0x001E734D File Offset: 0x001E554D
		public Transform Transform
		{
			get
			{
				return this._virtualCamera.transform;
			}
		}

		// Token: 0x1700192B RID: 6443
		// (get) Token: 0x0600A767 RID: 42855 RVA: 0x001E735A File Offset: 0x001E555A
		// (set) Token: 0x0600A768 RID: 42856 RVA: 0x004F6658 File Offset: 0x004F4858
		public float Single_0
		{
			get
			{
				return this._virtualCamera.m_Lens.FieldOfView;
			}
			set
			{
				LensSettings lens = this._virtualCamera.m_Lens;
				lens.FieldOfView = value;
				this._virtualCamera.m_Lens = lens;
			}
		}

		// Token: 0x0600A769 RID: 42857 RVA: 0x001E736C File Offset: 0x001E556C
		public void Awake()
		{
			this.float_2 = this._virtualCamera.m_Lens.FieldOfView;
			this.float_3 = this.float_2;
		}

		// Token: 0x0600A76A RID: 42858 RVA: 0x004F6688 File Offset: 0x004F4888
		public void Show(ECameraMoveType cameraMoveType)
		{
			this.ecameraMoveType_0 = cameraMoveType;
			GInterface260 ginterface = this.ginterface260_0;
			if (ginterface != null)
			{
				ginterface.Dispose();
			}
			ECameraMoveType ecameraMoveType = this.ecameraMoveType_0;
			if (ecameraMoveType == ECameraMoveType.FreeSpace)
			{
				this.ginterface260_0 = new GClass2457(this._freeSpaceCameraMoveSettings, base.transform, this.Transform);
				return;
			}
			if (ecameraMoveType != ECameraMoveType.Rail)
			{
				return;
			}
			this.ginterface260_0 = new GClass2459(this._railCameraMoveSettings);
		}

		// Token: 0x0600A76B RID: 42859 RVA: 0x004F66EC File Offset: 0x004F48EC
		public void Zoom(float? zoom)
		{
			if (zoom == null)
			{
				zoom = new float?(this.float_2);
			}
			this.float_3 = Mathf.Clamp(this.float_3 + zoom.Value, 10f, this.float_2);
			DOTween.To(new DOGetter<float>(this.method_0), new DOSetter<float>(this.method_1), this.float_3, 0.5f).SetEase(Ease.Linear);
		}

		// Token: 0x0600A76C RID: 42860 RVA: 0x001E7390 File Offset: 0x001E5590
		public void Tick()
		{
			GInterface260 ginterface = this.ginterface260_0;
			if (ginterface != null)
			{
				ginterface.Rotate();
			}
			GInterface260 ginterface2 = this.ginterface260_0;
			if (ginterface2 == null)
			{
				return;
			}
			ginterface2.MoveAccordingMousePosition();
		}

		// Token: 0x0600A76D RID: 42861 RVA: 0x004F6764 File Offset: 0x004F4964
		public void SetPosition(object position)
		{
			ECameraMoveType ecameraMoveType = this.ecameraMoveType_0;
			if (ecameraMoveType != ECameraMoveType.FreeSpace)
			{
				if (ecameraMoveType == ECameraMoveType.Rail)
				{
					GInterface260 ginterface = this.ginterface260_0;
					if (ginterface == null)
					{
						return;
					}
					ginterface.SetPosition(Mathf.Abs(this._railCameraMoveSettings.DefaultNormalizedTime - (float)((int)position) / 100f));
					return;
				}
			}
			else
			{
				GInterface260 ginterface2 = this.ginterface260_0;
				if (ginterface2 == null)
				{
					return;
				}
				ginterface2.SetPosition(position);
			}
		}

		// Token: 0x0600A76E RID: 42862 RVA: 0x001E73B3 File Offset: 0x001E55B3
		public void SetCameraActive(bool value)
		{
			this._virtualCamera.Priority = (value ? 10 : 0);
		}

		// Token: 0x0600A76F RID: 42863 RVA: 0x001E73C8 File Offset: 0x001E55C8
		public void Move(Vector3 direction)
		{
			GInterface260 ginterface = this.ginterface260_0;
			if (ginterface == null)
			{
				return;
			}
			ginterface.Move(direction);
		}

		// Token: 0x0600A770 RID: 42864 RVA: 0x001E73DB File Offset: 0x001E55DB
		public void Dispose()
		{
			GInterface260 ginterface = this.ginterface260_0;
			if (ginterface != null)
			{
				ginterface.Dispose();
			}
			this.ginterface260_0 = null;
		}

		// Token: 0x0600A772 RID: 42866 RVA: 0x001E73FD File Offset: 0x001E55FD
		[CompilerGenerated]
		public float method_0()
		{
			return this.Single_0;
		}

		// Token: 0x0600A773 RID: 42867 RVA: 0x001E7405 File Offset: 0x001E5605
		[CompilerGenerated]
		public void method_1(float x)
		{
			this.Single_0 = x;
		}

		// Token: 0x0400874E RID: 34638
		private const int int_0 = 10;

		// Token: 0x0400874F RID: 34639
		private const float float_0 = 0.5f;

		// Token: 0x04008750 RID: 34640
		private const float float_1 = 10f;

		// Token: 0x04008751 RID: 34641
		[SerializeField]
		private CinemachineVirtualCamera _virtualCamera;

		// Token: 0x04008752 RID: 34642
		[SerializeField]
		private RailCameraMoveSettings _railCameraMoveSettings;

		// Token: 0x04008753 RID: 34643
		[SerializeField]
		private FreeSpaceCameraMoveSettings _freeSpaceCameraMoveSettings;

		// Token: 0x04008754 RID: 34644
		private float float_2;

		// Token: 0x04008755 RID: 34645
		private float float_3;

		// Token: 0x04008756 RID: 34646
		private ECameraMoveType ecameraMoveType_0;

		// Token: 0x04008757 RID: 34647
		private GInterface260 ginterface260_0;

		// Token: 0x04008758 RID: 34648
		public static bool NegativeDirection;
	}
}
