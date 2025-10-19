using System;
using EFT.NextObservedPlayer;

// Token: 0x02001711 RID: 5905
public class GClass2828 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600BA0F RID: 47631 RVA: 0x001F2B23 File Offset: 0x001F0D23
	public static GClass2828 CreateInstance()
	{
		return new GClass2828();
	}

	// Token: 0x17001DB5 RID: 7605
	// (get) Token: 0x0600BA10 RID: 47632 RVA: 0x001F2B2A File Offset: 0x001F0D2A
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ScopeModeToggle;
		}
	}

	// Token: 0x0600BA11 RID: 47633 RVA: 0x001F2B2E File Offset: 0x001F0D2E
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.ID);
		writer.WriteBool(this.SetSilently);
		writer.WriteInt(this.ScopeMode);
		writer.WriteInt(this.ScopeIndexInsideSight);
		writer.WriteInt(this.ScopeCalibrationIndex);
	}

	// Token: 0x0600BA12 RID: 47634 RVA: 0x001F2B6C File Offset: 0x001F0D6C
	public void Deserialize(EFTReaderClass reader)
	{
		this.ID = reader.ReadString();
		this.SetSilently = reader.ReadBool();
		this.ScopeMode = reader.ReadInt();
		this.ScopeIndexInsideSight = reader.ReadInt();
		this.ScopeCalibrationIndex = reader.ReadInt();
	}

	// Token: 0x0600BA13 RID: 47635 RVA: 0x0052BE4C File Offset: 0x0052A04C
	public ICommandMessage CloneCommand()
	{
		GClass2828 command = GClass2902.GetCommand<GClass2828>(this.Type);
		command.ID = this.ID;
		command.SetSilently = this.SetSilently;
		command.ScopeMode = this.ScopeMode;
		command.ScopeIndexInsideSight = this.ScopeIndexInsideSight;
		command.ScopeCalibrationIndex = this.ScopeCalibrationIndex;
		return command;
	}

	// Token: 0x0600BA14 RID: 47636 RVA: 0x001F2BAA File Offset: 0x001F0DAA
	public void Dispose()
	{
		this.ID = null;
		this.SetSilently = false;
		this.ScopeMode = 0;
		this.ScopeIndexInsideSight = 0;
		this.ScopeCalibrationIndex = 0;
	}

	// Token: 0x04009553 RID: 38227
	public string ID;

	// Token: 0x04009554 RID: 38228
	public bool SetSilently;

	// Token: 0x04009555 RID: 38229
	public int ScopeMode;

	// Token: 0x04009556 RID: 38230
	public int ScopeIndexInsideSight;

	// Token: 0x04009557 RID: 38231
	public int ScopeCalibrationIndex;
}
