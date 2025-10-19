using System;
using EFT.NextObservedPlayer;

// Token: 0x02001720 RID: 5920
public class GClass2842 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600BA76 RID: 47734 RVA: 0x001F30B7 File Offset: 0x001F12B7
	public static GClass2842 CreateInstance()
	{
		return new GClass2842();
	}

	// Token: 0x17001DC5 RID: 7621
	// (get) Token: 0x0600BA77 RID: 47735 RVA: 0x001F30BE File Offset: 0x001F12BE
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.TacticalModeToggle;
		}
	}

	// Token: 0x0600BA78 RID: 47736 RVA: 0x001F30C2 File Offset: 0x001F12C2
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.ID);
		writer.WriteBool(this.SetSilently);
		writer.WriteBool(this.State);
		writer.WriteInt(this.LightMode);
	}

	// Token: 0x0600BA79 RID: 47737 RVA: 0x001F30F4 File Offset: 0x001F12F4
	public void Deserialize(EFTReaderClass reader)
	{
		this.ID = reader.ReadString();
		this.SetSilently = reader.ReadBool();
		this.State = reader.ReadBool();
		this.LightMode = reader.ReadInt();
	}

	// Token: 0x0600BA7A RID: 47738 RVA: 0x001F3126 File Offset: 0x001F1326
	public ICommandMessage CloneCommand()
	{
		GClass2842 command = GClass2902.GetCommand<GClass2842>(this.Type);
		command.ID = this.ID;
		command.SetSilently = this.SetSilently;
		command.State = this.State;
		command.LightMode = this.LightMode;
		return command;
	}

	// Token: 0x0600BA7B RID: 47739 RVA: 0x001F3163 File Offset: 0x001F1363
	public void Dispose()
	{
		this.ID = null;
		this.SetSilently = false;
		this.State = false;
		this.LightMode = 0;
	}

	// Token: 0x04009589 RID: 38281
	public string ID;

	// Token: 0x0400958A RID: 38282
	public bool SetSilently;

	// Token: 0x0400958B RID: 38283
	public bool State;

	// Token: 0x0400958C RID: 38284
	public int LightMode;
}
