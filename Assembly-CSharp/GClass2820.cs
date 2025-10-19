using System;
using EFT.NextObservedPlayer;

// Token: 0x02001709 RID: 5897
public class GClass2820 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DAD RID: 7597
	// (get) Token: 0x0600B9D7 RID: 47575 RVA: 0x001F2788 File Offset: 0x001F0988
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.LeftHandInfo;
		}
	}

	// Token: 0x0600B9D8 RID: 47576 RVA: 0x001F278C File Offset: 0x001F098C
	public static GClass2820 CreateInstance()
	{
		return new GClass2820();
	}

	// Token: 0x0600B9D9 RID: 47577 RVA: 0x001F2793 File Offset: 0x001F0993
	public ICommandMessage CloneCommand()
	{
		GClass2820 command = GClass2902.GetCommand<GClass2820>(this.Type);
		command.Remove = this.Remove;
		command.RemoveSpeed = this.RemoveSpeed;
		command.Item = this.Item.Clone();
		return command;
	}

	// Token: 0x0600B9DA RID: 47578 RVA: 0x001F27C9 File Offset: 0x001F09C9
	public void Deserialize(EFTReaderClass reader)
	{
		this.Remove = reader.ReadBool();
		this.RemoveSpeed = reader.ReadFloat();
		if (!this.Remove)
		{
			this.Item = reader.ReadEFTItemDescriptor();
		}
	}

	// Token: 0x0600B9DB RID: 47579 RVA: 0x001F27F7 File Offset: 0x001F09F7
	public void Dispose()
	{
		this.Item = null;
		this.Remove = false;
		this.RemoveSpeed = 0f;
	}

	// Token: 0x0600B9DC RID: 47580 RVA: 0x001F2812 File Offset: 0x001F0A12
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.Remove);
		writer.WriteFloat(this.RemoveSpeed);
		if (!this.Remove)
		{
			writer.WriteEFTItemDescriptor(this.Item);
		}
	}

	// Token: 0x04009539 RID: 38201
	[GAttribute30]
	public InventoryDescriptorClass Item;

	// Token: 0x0400953A RID: 38202
	public bool Remove;

	// Token: 0x0400953B RID: 38203
	public float RemoveSpeed;
}
