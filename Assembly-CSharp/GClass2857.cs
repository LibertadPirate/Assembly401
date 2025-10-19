using System;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;

// Token: 0x0200172F RID: 5935
public class GClass2857 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DD4 RID: 7636
	// (get) Token: 0x0600BADF RID: 47839 RVA: 0x001F365B File Offset: 0x001F185B
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ChangeFireMode;
		}
	}

	// Token: 0x0600BAE0 RID: 47840 RVA: 0x001F365F File Offset: 0x001F185F
	public static ICommandMessage CreateInstance()
	{
		return new GClass2857();
	}

	// Token: 0x0600BAE1 RID: 47841 RVA: 0x001F3666 File Offset: 0x001F1866
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.FireMode);
	}

	// Token: 0x0600BAE2 RID: 47842 RVA: 0x001F3674 File Offset: 0x001F1874
	public void Deserialize(EFTReaderClass reader)
	{
		this.FireMode = (Weapon.EFireMode)reader.ReadByte();
	}

	// Token: 0x0600BAE3 RID: 47843 RVA: 0x001F3682 File Offset: 0x001F1882
	public ICommandMessage CloneCommand()
	{
		GClass2857 command = GClass2902.GetCommand<GClass2857>(this.Type);
		command.FireMode = this.FireMode;
		return command;
	}

	// Token: 0x0600BAE4 RID: 47844 RVA: 0x001F369B File Offset: 0x001F189B
	public void Dispose()
	{
		this.FireMode = Weapon.EFireMode.fullauto;
	}

	// Token: 0x040095A6 RID: 38310
	public Weapon.EFireMode FireMode;
}
