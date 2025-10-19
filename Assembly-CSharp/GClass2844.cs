using System;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001722 RID: 5922
public class GClass2844 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DC7 RID: 7623
	// (get) Token: 0x0600BA84 RID: 47748 RVA: 0x001F31DD File Offset: 0x001F13DD
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ThrowPatronAsLoot;
		}
	}

	// Token: 0x0600BA85 RID: 47749 RVA: 0x001F31E1 File Offset: 0x001F13E1
	public static ICommandMessage CreateInstance()
	{
		return new GClass2844();
	}

	// Token: 0x0600BA86 RID: 47750 RVA: 0x001F31E8 File Offset: 0x001F13E8
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteVector3(this.Position);
		writer.WriteQuaternion(this.Rotation);
		writer.WriteVector3(this.Velocity);
		writer.WriteVector3(this.AngularVelocity);
		writer.WriteEFTItemDescriptor(this.Item);
	}

	// Token: 0x0600BA87 RID: 47751 RVA: 0x001F3226 File Offset: 0x001F1426
	public void Deserialize(EFTReaderClass reader)
	{
		this.Position = reader.ReadVector3();
		this.Rotation = reader.ReadQuaternion();
		this.Velocity = reader.ReadVector3();
		this.AngularVelocity = reader.ReadVector3();
		this.Item = reader.ReadEFTItemDescriptor();
	}

	// Token: 0x0600BA88 RID: 47752 RVA: 0x0052C440 File Offset: 0x0052A640
	public ICommandMessage CloneCommand()
	{
		GClass2844 command = GClass2902.GetCommand<GClass2844>(this.Type);
		command.Item = this.Item.Clone();
		command.Position = this.Position;
		command.Rotation = this.Rotation;
		command.Velocity = this.Velocity;
		command.AngularVelocity = this.AngularVelocity;
		return command;
	}

	// Token: 0x0600BA89 RID: 47753 RVA: 0x001F3264 File Offset: 0x001F1464
	public void Dispose()
	{
		this.Item = null;
		this.Position = default(Vector3);
		this.Rotation = default(Quaternion);
		this.Velocity = default(Vector3);
		this.AngularVelocity = default(Vector3);
	}

	// Token: 0x0400958E RID: 38286
	public InventoryDescriptorClass Item;

	// Token: 0x0400958F RID: 38287
	public Vector3 Position;

	// Token: 0x04009590 RID: 38288
	public Quaternion Rotation;

	// Token: 0x04009591 RID: 38289
	public Vector3 Velocity;

	// Token: 0x04009592 RID: 38290
	public Vector3 AngularVelocity;
}
