using System;
using EFT;

// Token: 0x02001083 RID: 4227
public class GClass1980 : BaseDescriptorClass
{
	// Token: 0x06008460 RID: 33888 RVA: 0x0048854C File Offset: 0x0048674C
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct154<GClass3444> gstruct = player.Profile.ProfileVariables.CreateSetVariableResult(this.VariableId, this.Value, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3499(base.OperationId, player.InventoryController, gstruct.Value);
	}

	// Token: 0x06008461 RID: 33889 RVA: 0x001D02E2 File Offset: 0x001CE4E2
	public override string ToString()
	{
		return string.Format("{0}, VariableId: {1}, Value: {2}", base.ToString(), this.VariableId, this.Value);
	}

	// Token: 0x04006E9C RID: 28316
	public MongoID VariableId;

	// Token: 0x04006E9D RID: 28317
	public int Value;
}
