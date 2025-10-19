using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BDD RID: 3037
	[Serializable]
	public class AutocullLODGroupCell : IAutocullAutomated
	{
		// Token: 0x06005E90 RID: 24208 RVA: 0x001B73A0 File Offset: 0x001B55A0
		public AutocullLODGroupCell(List<LODGroup> lodGroups)
		{
			if (lodGroups == null)
			{
				throw new NullReferenceException("lodGroups");
			}
			this._lodGroups = lodGroups;
			this.method_0();
		}

		// Token: 0x06005E91 RID: 24209 RVA: 0x003FAA28 File Offset: 0x003F8C28
		public void method_0()
		{
			if (this._lodGroups.Count > 0)
			{
				Bounds lodgroupBounds = this._lodGroups[0].GetLODGroupBounds(true);
				foreach (LODGroup lodGroup in this._lodGroups)
				{
					lodgroupBounds.Encapsulate(lodGroup.GetLODGroupBounds(true));
				}
				this._bounds = lodgroupBounds;
				return;
			}
			this._bounds = default(Bounds);
		}

		// Token: 0x06005E92 RID: 24210 RVA: 0x001B73C3 File Offset: 0x001B55C3
		public void Union(AutocullLODGroupCell other)
		{
			this._lodGroups.AddRange(other._lodGroups);
			this.method_0();
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06005E93 RID: 24211 RVA: 0x001B73DC File Offset: 0x001B55DC
		// (set) Token: 0x06005E94 RID: 24212 RVA: 0x003FAAB8 File Offset: 0x003F8CB8
		public bool IsAutocullVisible
		{
			get
			{
				return this.IsAutocullVisible_1;
			}
			set
			{
				this.IsAutocullVisible_1 = value;
				foreach (LODGroup lodgroup in this._lodGroups)
				{
					lodgroup.enabled = value;
				}
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06005E95 RID: 24213 RVA: 0x001B73E4 File Offset: 0x001B55E4
		public Bounds AutocullObjectBounds
		{
			get
			{
				return this._bounds;
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06005E96 RID: 24214 RVA: 0x001B73EC File Offset: 0x001B55EC
		public bool IsDynamicCullingObject
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040053A1 RID: 21409
		[SerializeField]
		public List<LODGroup> _lodGroups;

		// Token: 0x040053A2 RID: 21410
		[SerializeField]
		public Bounds _bounds;

		// Token: 0x040053A3 RID: 21411
		[NonSerialized]
		public bool IsAutocullVisible_1;
	}
}
