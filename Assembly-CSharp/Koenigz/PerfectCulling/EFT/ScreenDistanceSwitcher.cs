using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C08 RID: 3080
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public class ScreenDistanceSwitcher : MonoBehaviour
	{
		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06005F49 RID: 24393 RVA: 0x001B79B0 File Offset: 0x001B5BB0
		public float Size
		{
			get
			{
				if (!(this._controlLodGroup == null))
				{
					return this._controlLodGroup.GetWorldSpaceSize();
				}
				return 1f;
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06005F4A RID: 24394 RVA: 0x003FCC7C File Offset: 0x003FAE7C
		public float RelativeScreenSwitchHeight
		{
			get
			{
				if (this._controlLodGroup == null)
				{
					return 0f;
				}
				LOD[] lods = this._controlLodGroup.GetLODs();
				if (lods != null && lods.Length != 0)
				{
					return ((lods.Length == 1) ? lods[0] : lods[lods.Length - 2]).screenRelativeTransitionHeight;
				}
				return 0f;
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06005F4B RID: 24395 RVA: 0x001B79D1 File Offset: 0x001B5BD1
		public float RuntimeSize
		{
			get
			{
				return this.float_0;
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06005F4C RID: 24396 RVA: 0x001B79D9 File Offset: 0x001B5BD9
		public Vector3 RuntimeCenter
		{
			get
			{
				return this.vector3_0;
			}
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06005F4D RID: 24397 RVA: 0x001B79E1 File Offset: 0x001B5BE1
		public float RuntimeRelativeScreenSwitchHeight
		{
			get
			{
				return this.float_1;
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06005F4E RID: 24398 RVA: 0x001B79E9 File Offset: 0x001B5BE9
		public int NumRenderersSwitch
		{
			get
			{
				return this._numRenderersSwitch;
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06005F4F RID: 24399 RVA: 0x001B79F1 File Offset: 0x001B5BF1
		public bool IsVisible
		{
			get
			{
				return this.bool_0;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06005F50 RID: 24400 RVA: 0x001B79FB File Offset: 0x001B5BFB
		// (set) Token: 0x06005F51 RID: 24401 RVA: 0x001B7A02 File Offset: 0x001B5C02
		public static bool Boolean_0 { get; set; }

		// Token: 0x06005F52 RID: 24402 RVA: 0x001B7A0A File Offset: 0x001B5C0A
		public void Awake()
		{
			this.method_3();
		}

		// Token: 0x06005F53 RID: 24403 RVA: 0x001B7A12 File Offset: 0x001B5C12
		public void OnDestroy()
		{
			this.method_4();
		}

		// Token: 0x06005F54 RID: 24404 RVA: 0x001B7A1A File Offset: 0x001B5C1A
		public void Update()
		{
			if (Application.isPlaying && this._enableSwitch)
			{
				this.method_5();
			}
		}

		// Token: 0x06005F55 RID: 24405 RVA: 0x001B7A31 File Offset: 0x001B5C31
		public void method_0()
		{
			this.vector3_0 = this.CenterPoint;
			this.float_0 = this.Size;
			this.float_1 = this.RelativeScreenSwitchHeight;
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06005F56 RID: 24406 RVA: 0x001B7A57 File Offset: 0x001B5C57
		public static bool Boolean_1
		{
			get
			{
				return Application.isPlaying && PerfectCullingCrossSceneSampler.Exists && PerfectCullingCrossSceneSampler.Instance.IsUpdatingVisibility;
			}
		}

		// Token: 0x06005F57 RID: 24407 RVA: 0x003FCCD8 File Offset: 0x003FAED8
		public void method_1(bool flag)
		{
			if (flag)
			{
				this._enableSwitch = true;
				if (this._controlLodGroup != null)
				{
					this._controlLodGroup.gameObject.SetActive(true);
					return;
				}
			}
			else
			{
				this._enableSwitch = false;
				this.Show(false);
				if (this._controlLodGroup != null)
				{
					this._controlLodGroup.gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x06005F58 RID: 24408 RVA: 0x001B7A73 File Offset: 0x001B5C73
		public MeshRenderer[] GetBakedLodRenderers()
		{
			if (this._controlLodGroup == null)
			{
				return Array.Empty<MeshRenderer>();
			}
			return this._controlLodGroup.GetComponentsInChildren<MeshRenderer>(true);
		}

		// Token: 0x06005F59 RID: 24409 RVA: 0x003FCD3C File Offset: 0x003FAF3C
		public void method_2()
		{
			if (!this._firstSetupWasPerformed && this._controlLodGroup != null)
			{
				this.renderer_0 = this._controlLodGroup.GetComponentsInChildren<Renderer>(true);
				if (this._controlLodGroup != null)
				{
					this._controlLodGroup.enabled = false;
				}
			}
			if (this._firstSetupWasPerformed && this._controlLodGroup == null)
			{
				this._firstSetupWasPerformed = false;
			}
		}

		// Token: 0x06005F5A RID: 24410 RVA: 0x003FCDA8 File Offset: 0x003FAFA8
		public void method_3()
		{
			this.IsBakedAutocullVisible = true;
			this.IsAutocullVisible = false;
			ScreenDistanceSwitcher.list_0.Add(this);
			this.ginterface116_0 = base.GetComponents<GInterface116>();
			if (this._controlLodGroup != null)
			{
				this.renderer_0 = this._controlLodGroup.GetComponentsInChildren<Renderer>(true);
				this._controlLodGroup.enabled = false;
			}
			this.method_0();
			this.Show(false);
		}

		// Token: 0x06005F5B RID: 24411 RVA: 0x001B7A95 File Offset: 0x001B5C95
		public void method_4()
		{
			ScreenDistanceSwitcher.list_0.Remove(this);
			this.ginterface116_0 = null;
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06005F5C RID: 24412 RVA: 0x001B7AAA File Offset: 0x001B5CAA
		public Vector3 CenterPoint
		{
			get
			{
				if (this._controlLodGroup == null)
				{
					return base.transform.position;
				}
				return this._controlLodGroup.transform.TransformPoint(this._controlLodGroup.localReferencePoint);
			}
		}

		// Token: 0x06005F5D RID: 24413 RVA: 0x003FCE18 File Offset: 0x003FB018
		public void Show(bool flag)
		{
			this.bool_0 = flag;
			if (this.renderer_0 != null)
			{
				foreach (Renderer renderer in this.renderer_0)
				{
					if (renderer != null)
					{
						renderer.enabled = flag;
					}
				}
			}
			if (!ScreenDistanceSwitcher.Boolean_1)
			{
				MeshRenderer[] componentsInChildren = base.GetComponentsInChildren<MeshRenderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].forceRenderingOff = flag;
				}
				return;
			}
			if (this.ginterface116_0 != null)
			{
				foreach (GInterface116 ginterface in this.ginterface116_0)
				{
					if (ginterface != null)
					{
						ginterface.OnBakedLODVisbilityChanged(this, flag);
					}
				}
			}
		}

		// Token: 0x06005F5E RID: 24414 RVA: 0x001B7AE1 File Offset: 0x001B5CE1
		public void method_5()
		{
			if (!ScreenDistanceSwitcher.Boolean_0)
			{
				return;
			}
			if (!this._enableSwitch)
			{
				return;
			}
			if (this.bool_0 != this.IsAutocullVisible)
			{
				this.Show(this.IsAutocullVisible);
			}
		}

		// Token: 0x04005412 RID: 21522
		[SerializeField]
		private bool _enableSwitch;

		// Token: 0x04005413 RID: 21523
		[SerializeField]
		private LODGroup _controlLodGroup;

		// Token: 0x04005414 RID: 21524
		[NonSerialized]
		private float float_0;

		// Token: 0x04005415 RID: 21525
		[NonSerialized]
		private Vector3 vector3_0;

		// Token: 0x04005416 RID: 21526
		[NonSerialized]
		private float float_1;

		// Token: 0x04005417 RID: 21527
		[SerializeField]
		private int _numRenderersSwitch = 10;

		// Token: 0x04005418 RID: 21528
		[NonSerialized]
		private volatile bool bool_0;

		// Token: 0x04005419 RID: 21529
		[NonSerialized]
		public volatile bool IsAutocullVisible;

		// Token: 0x0400541A RID: 21530
		[NonSerialized]
		public volatile bool IsBakedAutocullVisible;

		// Token: 0x0400541B RID: 21531
		private GInterface116[] ginterface116_0;

		// Token: 0x0400541C RID: 21532
		private Renderer[] renderer_0;

		// Token: 0x0400541D RID: 21533
		internal static readonly List<ScreenDistanceSwitcher> list_0 = new List<ScreenDistanceSwitcher>();

		// Token: 0x0400541E RID: 21534
		[CompilerGenerated]
		private static bool bool_1;

		// Token: 0x0400541F RID: 21535
		[HideInInspector]
		[SerializeField]
		private bool _firstSetupWasPerformed;
	}
}
