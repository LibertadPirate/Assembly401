using System;
using EFT;

// Token: 0x02001B24 RID: 6948
public class GClass2002 : BaseDescriptorClass
{
	// Token: 0x0600D2F4 RID: 54004 RVA: 0x002036F1 File Offset: 0x002018F1
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		return new GClass1615(this);
	}

	// Token: 0x0400A31A RID: 41754
	public MongoID ItemId;
}
