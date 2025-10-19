using System;
using EFT;
using EFT.Customization;
using JetBrains.Annotations;

// Token: 0x02001C7F RID: 7295
public class GClass3683 : GClass3682
{
	// Token: 0x1700264F RID: 9807
	// (get) Token: 0x0600DC9F RID: 56479 RVA: 0x00209ECE File Offset: 0x002080CE
	public override MongoID MainBodyPartItem
	{
		get
		{
			return this.Body;
		}
	}

	// Token: 0x17002650 RID: 9808
	// (get) Token: 0x0600DCA0 RID: 56480 RVA: 0x00209ED6 File Offset: 0x002080D6
	public override EBodyModelPart MainBodyPart
	{
		get
		{
			return EBodyModelPart.Body;
		}
	}

	// Token: 0x17002651 RID: 9809
	// (get) Token: 0x0600DCA1 RID: 56481 RVA: 0x00209ED9 File Offset: 0x002080D9
	public override ECustomizationItemCategory Category
	{
		get
		{
			return ECustomizationItemCategory.Clothing;
		}
	}

	// Token: 0x17002652 RID: 9810
	// (get) Token: 0x0600DCA2 RID: 56482 RVA: 0x00584994 File Offset: 0x00582B94
	[CanBeNull]
	public override MongoID[] Clothings
	{
		get
		{
			MongoID[] result;
			if ((result = this.MongoID_0) == null)
			{
				result = (this.MongoID_0 = new MongoID[]
				{
					this.Body,
					this.Hands
				});
			}
			return result;
		}
	}

	// Token: 0x0600DCA3 RID: 56483 RVA: 0x00209EDC File Offset: 0x002080DC
	public override void SetClothingsToProfile(GClass2197 customization)
	{
		customization[EBodyModelPart.Body] = this.Body;
		customization[EBodyModelPart.Hands] = this.Hands;
	}

	// Token: 0x0400A829 RID: 43049
	public MongoID Body;

	// Token: 0x0400A82A RID: 43050
	public MongoID Hands;
}
