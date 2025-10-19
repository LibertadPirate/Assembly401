using System;
using BattlEye;

// Token: 0x0200187A RID: 6266
public class PacketEncryptorAbstractClass : GClass3066
{
	// Token: 0x0600C447 RID: 50247 RVA: 0x001F97DC File Offset: 0x001F79DC
	public PacketEncryptorAbstractClass(bool encryptionEnabled, bool decryptionEnabled) : base(encryptionEnabled, decryptionEnabled)
	{
	}

	// Token: 0x0600C448 RID: 50248 RVA: 0x001F97E6 File Offset: 0x001F79E6
	public override void Encrypt(byte[] sourceArray, int sourceIndex, int sourceLength, byte[] destinationArray, int destinationIndex, out int destinationLength)
	{
		destinationLength = destinationArray.Length;
		if (this.Bool_0)
		{
			BEClient.EncryptPacket(sourceArray, sourceIndex, sourceLength, destinationArray, destinationIndex, ref destinationLength);
			return;
		}
	}

	// Token: 0x0600C449 RID: 50249 RVA: 0x001F9806 File Offset: 0x001F7A06
	public override void Decrypt(byte[] sourceArray, int sourceIndex, int sourceLength, byte[] destinationArray, int destinationIndex, out int destinationLength)
	{
		destinationLength = destinationArray.Length;
		if (this.Bool_1)
		{
			BEClient.DecryptPacket(sourceArray, sourceIndex, sourceLength, destinationArray, destinationIndex, ref destinationLength);
			return;
		}
	}
}
