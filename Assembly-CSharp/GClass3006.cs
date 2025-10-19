using System;
using BitPacking;
using EFT;

// Token: 0x0200181D RID: 6173
public abstract class GClass3006
{
	// Token: 0x0600C1E0 RID: 49632 RVA: 0x00541150 File Offset: 0x0053F350
	public static void Serialize(this ISerializer stream, ref GStruct378 operationStatus)
	{
		stream.Serialize(ref operationStatus.Id);
		stream.Serialize<EOperationStatus>(ref operationStatus.Status);
		if (operationStatus.Status == EOperationStatus.Failed)
		{
			stream.SerializeLimitedString(ref operationStatus.Error, ' ', '\u007f', BitPackingTag.InventoryOperationStatusError, new uint?(1600U));
		}
		stream.Serialize(ref operationStatus.InventoryHashSum);
		stream.Serialize(ref operationStatus.BadBeforeExecuting);
	}
}
