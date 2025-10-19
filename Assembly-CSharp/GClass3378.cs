using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001A65 RID: 6757
public class GClass3378 : ItemAttributeClass
{
	// Token: 0x17002309 RID: 8969
	// (get) Token: 0x0600CE02 RID: 52738 RVA: 0x001FFB33 File Offset: 0x001FDD33
	public bool RangeIsInverted
	{
		get
		{
			return this.Range.x > this.Range.y;
		}
	}

	// Token: 0x0600CE03 RID: 52739 RVA: 0x0055FE48 File Offset: 0x0055E048
	public GClass3378(EItemAttributeId id) : base(id)
	{
	}

	// Token: 0x0600CE04 RID: 52740 RVA: 0x001FFB4D File Offset: 0x001FDD4D
	public override ItemAttributeClass Clone()
	{
		GClass3378 gclass = new GClass3378((EItemAttributeId)this.Id);
		gclass.CopyFrom(this);
		return gclass;
	}

	// Token: 0x0600CE05 RID: 52741 RVA: 0x0055FE9C File Offset: 0x0055E09C
	public override void CopyFrom(ItemAttributeClass source)
	{
		base.CopyFrom(source);
		GClass3378 gclass = source as GClass3378;
		if (gclass != null)
		{
			this.Delta = gclass.Delta;
			this.Range = gclass.Range;
		}
	}

	// Token: 0x0400A0D1 RID: 41169
	public Func<float> Delta = new Func<float>(GClass3378.Class2418.class2418_0.method_0);

	// Token: 0x0400A0D2 RID: 41170
	public Vector2 Range = new Vector2(0f, 100f);

	// Token: 0x02003185 RID: 12677
	[CompilerGenerated]
	[Serializable]
	public class Class2418
	{
		// Token: 0x0601416D RID: 82285 RVA: 0x00252456 File Offset: 0x00250656
		public float method_0()
		{
			return 0f;
		}

		// Token: 0x04010BB9 RID: 68537
		public static readonly GClass3378.Class2418 class2418_0 = new GClass3378.Class2418();

		// Token: 0x04010BBA RID: 68538
		public static Func<float> func_0;
	}
}
