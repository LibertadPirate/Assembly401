using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BF1 RID: 3057
	public class PerfectCullingMaterialSettings : MonoBehaviour
	{
		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06005ED3 RID: 24275 RVA: 0x001B763D File Offset: 0x001B583D
		public bool IgnoreBatchedWindowsFilter
		{
			get
			{
				return this._ignoreBatchedWindowsFilter;
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06005ED4 RID: 24276 RVA: 0x001B7645 File Offset: 0x001B5845
		public Material[] ForceOpaqueMaterials
		{
			get
			{
				return this._forceOpaqueMaterials;
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06005ED5 RID: 24277 RVA: 0x001B764D File Offset: 0x001B584D
		public Material[] ForceTransparentMaterials
		{
			get
			{
				return this._forceTransparentMaterials;
			}
		}

		// Token: 0x06005ED6 RID: 24278 RVA: 0x003FB25C File Offset: 0x003F945C
		public static bool IsMaterialForcedOpaque(Material mat)
		{
			PerfectCullingMaterialSettings.Class842 @class = new PerfectCullingMaterialSettings.Class842();
			@class.mat = mat;
			return PerfectCullingMaterialSettings.Instance && Array.Find<Material>(PerfectCullingMaterialSettings.perfectCullingMaterialSettings_0._forceOpaqueMaterials, new Predicate<Material>(@class.method_0));
		}

		// Token: 0x06005ED7 RID: 24279 RVA: 0x003FB2A4 File Offset: 0x003F94A4
		public static bool IsMaterialForcedTransparent(Material mat)
		{
			PerfectCullingMaterialSettings.Class841 @class = new PerfectCullingMaterialSettings.Class841();
			@class.mat = mat;
			return PerfectCullingMaterialSettings.Instance && Array.Find<Material>(PerfectCullingMaterialSettings.perfectCullingMaterialSettings_0._forceTransparentMaterials, new Predicate<Material>(@class.method_0));
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06005ED8 RID: 24280 RVA: 0x001B7655 File Offset: 0x001B5855
		public static PerfectCullingMaterialSettings Instance
		{
			get
			{
				if (PerfectCullingMaterialSettings.perfectCullingMaterialSettings_0 == null)
				{
					PerfectCullingMaterialSettings.perfectCullingMaterialSettings_0 = UnityEngine.Object.FindObjectOfType<PerfectCullingMaterialSettings>();
				}
				return PerfectCullingMaterialSettings.perfectCullingMaterialSettings_0;
			}
		}

		// Token: 0x040053EA RID: 21482
		[SerializeField]
		private bool _ignoreBatchedWindowsFilter;

		// Token: 0x040053EB RID: 21483
		[SerializeField]
		private Material[] _forceOpaqueMaterials = Array.Empty<Material>();

		// Token: 0x040053EC RID: 21484
		[SerializeField]
		private Material[] _forceTransparentMaterials = Array.Empty<Material>();

		// Token: 0x040053ED RID: 21485
		private static PerfectCullingMaterialSettings perfectCullingMaterialSettings_0;

		// Token: 0x020026FA RID: 9978
		[CompilerGenerated]
		public class Class841
		{
			// Token: 0x06011B0B RID: 72459 RVA: 0x00238200 File Offset: 0x00236400
			public bool method_0(Material x)
			{
				return this.mat == x;
			}

			// Token: 0x0400E2BA RID: 58042
			public Material mat;
		}

		// Token: 0x020026FB RID: 9979
		[CompilerGenerated]
		public class Class842
		{
			// Token: 0x06011B0D RID: 72461 RVA: 0x00238216 File Offset: 0x00236416
			public bool method_0(Material x)
			{
				return this.mat == x;
			}

			// Token: 0x0400E2BB RID: 58043
			public Material mat;
		}
	}
}
