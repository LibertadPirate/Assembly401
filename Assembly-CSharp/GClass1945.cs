using System;
using EFT;

// Token: 0x02001058 RID: 4184
[GAttribute29]
public class GClass1945
{
	// Token: 0x04006CB2 RID: 27826
	public string Id;

	// Token: 0x04006CB3 RID: 27827
	public ClassVector3 Position;

	// Token: 0x04006CB4 RID: 27828
	public ClassVector3 Rotation;

	// Token: 0x04006CB5 RID: 27829
	public InventoryDescriptorClass Item;

	// Token: 0x04006CB6 RID: 27830
	[GAttribute30]
	public MongoID[] ValidProfiles;

	// Token: 0x04006CB7 RID: 27831
	public bool IsContainer;

	// Token: 0x04006CB8 RID: 27832
	public bool UseGravity;

	// Token: 0x04006CB9 RID: 27833
	public bool RandomRotation;

	// Token: 0x04006CBA RID: 27834
	public ClassVector3 Shift = new ClassVector3();

	// Token: 0x04006CBB RID: 27835
	public short PlatformId;
}
