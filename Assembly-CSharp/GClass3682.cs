using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Customization;
using JetBrains.Annotations;

// Token: 0x02001C7E RID: 7294
public class GClass3682 : GClass3672
{
	// Token: 0x1700264B RID: 9803
	// (get) Token: 0x0600DC99 RID: 56473 RVA: 0x00209EB3 File Offset: 0x002080B3
	public virtual MongoID MainBodyPartItem { get; }

	// Token: 0x1700264C RID: 9804
	// (get) Token: 0x0600DC9A RID: 56474 RVA: 0x00209EBB File Offset: 0x002080BB
	public virtual EBodyModelPart MainBodyPart
	{
		get
		{
			return EBodyModelPart.Body;
		}
	}

	// Token: 0x1700264D RID: 9805
	// (get) Token: 0x0600DC9B RID: 56475 RVA: 0x00209EBE File Offset: 0x002080BE
	public override ECustomizationItemCategory Category
	{
		get
		{
			return ECustomizationItemCategory.Clothing;
		}
	}

	// Token: 0x1700264E RID: 9806
	// (get) Token: 0x0600DC9C RID: 56476 RVA: 0x00209EC1 File Offset: 0x002080C1
	[CanBeNull]
	public virtual MongoID[] Clothings
	{
		get
		{
			return null;
		}
	}

	// Token: 0x0600DC9D RID: 56477 RVA: 0x00209EC4 File Offset: 0x002080C4
	public virtual void SetClothingsToProfile(GClass2197 customization)
	{
	}

	// Token: 0x0400A827 RID: 43047
	[NonSerialized]
	public MongoID[] MongoID_0;

	// Token: 0x0400A828 RID: 43048
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_1;
}
