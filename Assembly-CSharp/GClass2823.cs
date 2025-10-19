using System;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x0200170C RID: 5900
public class GClass2823 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B9EC RID: 47596 RVA: 0x001F2942 File Offset: 0x001F0B42
	public static GClass2823 CreateInstance()
	{
		return new GClass2823();
	}

	// Token: 0x17001DB0 RID: 7600
	// (get) Token: 0x0600B9ED RID: 47597 RVA: 0x001F2949 File Offset: 0x001F0B49
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Mounting;
		}
	}

	// Token: 0x0600B9EE RID: 47598 RVA: 0x0052BBB4 File Offset: 0x00529DB4
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.IsMounted);
		writer.WriteVector3(this.MountingPoint);
		writer.WriteFloat(this.CurrentMountingPointVerticalOffset);
		writer.WriteInt(this.MountingDirection);
		writer.WriteByte((byte)this.Command);
		writer.WriteFloat(this.TransitionTime);
	}

	// Token: 0x0600B9EF RID: 47599 RVA: 0x0052BC0C File Offset: 0x00529E0C
	public void Deserialize(EFTReaderClass reader)
	{
		this.IsMounted = reader.ReadBool();
		this.MountingPoint = reader.ReadVector3();
		this.CurrentMountingPointVerticalOffset = reader.ReadFloat();
		this.MountingDirection = reader.ReadInt();
		this.Command = (MountingPacketStruct.EMountingCommand)reader.ReadByte();
		this.TransitionTime = reader.ReadFloat();
	}

	// Token: 0x0600B9F0 RID: 47600 RVA: 0x0052BC64 File Offset: 0x00529E64
	public ICommandMessage CloneCommand()
	{
		GClass2823 command = GClass2902.GetCommand<GClass2823>(this.Type);
		command.IsMounted = this.IsMounted;
		command.MountingPoint = this.MountingPoint;
		command.CurrentMountingPointVerticalOffset = this.CurrentMountingPointVerticalOffset;
		command.MountingDirection = this.MountingDirection;
		command.Command = this.Command;
		command.TransitionTime = this.TransitionTime;
		return command;
	}

	// Token: 0x0600B9F1 RID: 47601 RVA: 0x001F294D File Offset: 0x001F0B4D
	public void Dispose()
	{
		this.IsMounted = false;
		this.MountingPoint = default(Vector3);
		this.CurrentMountingPointVerticalOffset = 0f;
		this.MountingDirection = 0;
		this.Command = MountingPacketStruct.EMountingCommand.Enter;
		this.TransitionTime = 0f;
	}

	// Token: 0x04009540 RID: 38208
	public bool IsMounted;

	// Token: 0x04009541 RID: 38209
	public Vector3 MountingPoint;

	// Token: 0x04009542 RID: 38210
	public float CurrentMountingPointVerticalOffset;

	// Token: 0x04009543 RID: 38211
	public int MountingDirection;

	// Token: 0x04009544 RID: 38212
	public MountingPacketStruct.EMountingCommand Command;

	// Token: 0x04009545 RID: 38213
	public float TransitionTime;
}
