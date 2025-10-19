using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using JetBrains.Annotations;

// Token: 0x02000E80 RID: 3712
public readonly struct OperationDataStruct : IInventoryEventResult
{
	// Token: 0x17000FFA RID: 4090
	// (get) Token: 0x060072A5 RID: 29349 RVA: 0x001C4EE3 File Offset: 0x001C30E3
	[CanBeNull]
	public Error Error { get; }

	// Token: 0x17000FFB RID: 4091
	// (get) Token: 0x060072A6 RID: 29350 RVA: 0x001C4EEB File Offset: 0x001C30EB
	public bool Succeeded
	{
		get
		{
			return this.Error == null;
		}
	}

	// Token: 0x17000FFC RID: 4092
	// (get) Token: 0x060072A7 RID: 29351 RVA: 0x001C4EF6 File Offset: 0x001C30F6
	public bool Failed
	{
		get
		{
			return this.Error != null;
		}
	}

	// Token: 0x060072A8 RID: 29352 RVA: 0x001C4F01 File Offset: 0x001C3101
	public OperationDataStruct(BaseInventoryOperationClass value)
	{
		this.Value = value;
		this.Error = null;
	}

	// Token: 0x060072A9 RID: 29353 RVA: 0x001C4F11 File Offset: 0x001C3111
	public OperationDataStruct(Error error)
	{
		this.Value = null;
		this.Error = error;
	}

	// Token: 0x060072AA RID: 29354 RVA: 0x001C4F21 File Offset: 0x001C3121
	public static implicit operator OperationDataStruct(BaseInventoryOperationClass value)
	{
		return new OperationDataStruct(value);
	}

	// Token: 0x060072AB RID: 29355 RVA: 0x001C4F29 File Offset: 0x001C3129
	public static implicit operator OperationDataStruct(Error error)
	{
		return new OperationDataStruct(error);
	}

	// Token: 0x04006376 RID: 25462
	public readonly BaseInventoryOperationClass Value;

	// Token: 0x04006377 RID: 25463
	[CompilerGenerated]
	[NonSerialized]
	public Error Error_0;
}
