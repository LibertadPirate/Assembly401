using System;
using EFT.NextObservedPlayer;

// Token: 0x0200171F RID: 5919
public class GClass2841 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DC4 RID: 7620
	// (get) Token: 0x0600BA6F RID: 47727 RVA: 0x001F3035 File Offset: 0x001F1235
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ThrowGrenade;
		}
	}

	// Token: 0x0600BA70 RID: 47728 RVA: 0x001F3039 File Offset: 0x001F1239
	public static ICommandMessage CreateInstance()
	{
		return new GClass2841();
	}

	// Token: 0x0600BA71 RID: 47729 RVA: 0x001F3040 File Offset: 0x001F1240
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.Variation);
		writer.WriteEFTItemDescriptor(this.Item);
	}

	// Token: 0x0600BA72 RID: 47730 RVA: 0x001F305B File Offset: 0x001F125B
	public void Deserialize(EFTReaderClass reader)
	{
		this.Variation = (EGrenadeAttackVariation)reader.ReadByte();
		this.Item = reader.ReadEFTItemDescriptor();
	}

	// Token: 0x0600BA73 RID: 47731 RVA: 0x001F3075 File Offset: 0x001F1275
	public ICommandMessage CloneCommand()
	{
		GClass2841 command = GClass2902.GetCommand<GClass2841>(this.Type);
		command.Variation = this.Variation;
		command.Item = this.Item.Clone();
		return command;
	}

	// Token: 0x0600BA74 RID: 47732 RVA: 0x001F309F File Offset: 0x001F129F
	public void Dispose()
	{
		this.Variation = EGrenadeAttackVariation.None;
		this.Item = null;
	}

	// Token: 0x04009587 RID: 38279
	public EGrenadeAttackVariation Variation;

	// Token: 0x04009588 RID: 38280
	public InventoryDescriptorClass Item;
}
