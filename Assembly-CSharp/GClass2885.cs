using System;
using EFT.NextObservedPlayer;

// Token: 0x0200174B RID: 5963
public class GClass2885 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DF0 RID: 7664
	// (get) Token: 0x0600BBA3 RID: 48035 RVA: 0x001F4272 File Offset: 0x001F2472
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SetFinishReloadInternalMagWithOpenBolt;
		}
	}

	// Token: 0x0600BBA4 RID: 48036 RVA: 0x001F4276 File Offset: 0x001F2476
	public static GClass2885 CreateInstance()
	{
		return new GClass2885();
	}

	// Token: 0x0600BBA5 RID: 48037 RVA: 0x001F427D File Offset: 0x001F247D
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteInt(this.MagazineCount);
		writer.WriteInt(this.ChamberAmmoCount);
		writer.WriteBool(this.InInventory);
	}

	// Token: 0x0600BBA6 RID: 48038 RVA: 0x001F42A3 File Offset: 0x001F24A3
	public void Deserialize(EFTReaderClass reader)
	{
		this.MagazineCount = reader.ReadInt();
		this.ChamberAmmoCount = reader.ReadInt();
		this.InInventory = reader.ReadBool();
	}

	// Token: 0x0600BBA7 RID: 48039 RVA: 0x001F42C9 File Offset: 0x001F24C9
	public ICommandMessage CloneCommand()
	{
		GClass2885 command = GClass2902.GetCommand<GClass2885>(this.Type);
		command.MagazineCount = this.MagazineCount;
		command.ChamberAmmoCount = this.ChamberAmmoCount;
		command.InInventory = this.InInventory;
		return command;
	}

	// Token: 0x0600BBA8 RID: 48040 RVA: 0x001F42FA File Offset: 0x001F24FA
	public void Dispose()
	{
		this.MagazineCount = 0;
		this.ChamberAmmoCount = 0;
		this.InInventory = false;
	}

	// Token: 0x04009625 RID: 38437
	public int MagazineCount;

	// Token: 0x04009626 RID: 38438
	public int ChamberAmmoCount;

	// Token: 0x04009627 RID: 38439
	public bool InInventory;
}
