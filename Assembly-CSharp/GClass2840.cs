using System;
using EFT.NextObservedPlayer;

// Token: 0x0200171E RID: 5918
public class GClass2840 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DC3 RID: 7619
	// (get) Token: 0x0600BA68 RID: 47720 RVA: 0x001F2FE3 File Offset: 0x001F11E3
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.SwingGrenade;
		}
	}

	// Token: 0x0600BA69 RID: 47721 RVA: 0x001F2FE7 File Offset: 0x001F11E7
	public static ICommandMessage CreateInstance()
	{
		return new GClass2840();
	}

	// Token: 0x0600BA6A RID: 47722 RVA: 0x001F2FEE File Offset: 0x001F11EE
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.Variation);
	}

	// Token: 0x0600BA6B RID: 47723 RVA: 0x001F2FFD File Offset: 0x001F11FD
	public void Deserialize(EFTReaderClass reader)
	{
		this.Variation = (EGrenadeAttackVariation)reader.ReadByte();
	}

	// Token: 0x0600BA6C RID: 47724 RVA: 0x001F300B File Offset: 0x001F120B
	public ICommandMessage CloneCommand()
	{
		GClass2840 command = GClass2902.GetCommand<GClass2840>(this.Type);
		command.Variation = this.Variation;
		return command;
	}

	// Token: 0x0600BA6D RID: 47725 RVA: 0x001F3024 File Offset: 0x001F1224
	public void Dispose()
	{
		this.Variation = EGrenadeAttackVariation.None;
	}

	// Token: 0x04009586 RID: 38278
	public EGrenadeAttackVariation Variation;
}
