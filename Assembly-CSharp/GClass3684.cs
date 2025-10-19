using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x02001C80 RID: 7296
public class GClass3684 : GClass3682
{
	// Token: 0x17002653 RID: 9811
	// (get) Token: 0x0600DCA5 RID: 56485 RVA: 0x00209F00 File Offset: 0x00208100
	public override MongoID MainBodyPartItem
	{
		get
		{
			return this.Feet;
		}
	}

	// Token: 0x17002654 RID: 9812
	// (get) Token: 0x0600DCA6 RID: 56486 RVA: 0x00209F08 File Offset: 0x00208108
	public override EBodyModelPart MainBodyPart
	{
		get
		{
			return EBodyModelPart.Feet;
		}
	}

	// Token: 0x17002655 RID: 9813
	// (get) Token: 0x0600DCA7 RID: 56487 RVA: 0x005849D4 File Offset: 0x00582BD4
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
					this.Feet
				});
			}
			return result;
		}
	}

	// Token: 0x0600DCA8 RID: 56488 RVA: 0x00209F0B File Offset: 0x0020810B
	public override void SetClothingsToProfile(GClass2197 customization)
	{
		customization[EBodyModelPart.Feet] = this.Feet;
	}

	// Token: 0x0400A82B RID: 43051
	public MongoID Feet;

	// Token: 0x0400A82C RID: 43052
	public bool DisableForMannequin;
}
