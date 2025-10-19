using System;
using UnityEngine;

// Token: 0x020006ED RID: 1773
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class GuidComponent : MonoBehaviour, ISerializationCallbackReceiver
{
	// Token: 0x17000954 RID: 2388
	// (get) Token: 0x06003A76 RID: 14966 RVA: 0x0019E37B File Offset: 0x0019C57B
	public byte[] AsByteGuid
	{
		get
		{
			return this.serializedGuid;
		}
	}

	// Token: 0x06003A77 RID: 14967 RVA: 0x0019E383 File Offset: 0x0019C583
	public bool IsGuidAssigned()
	{
		return this.guid_0 != Guid.Empty;
	}

	// Token: 0x06003A78 RID: 14968 RVA: 0x00353BEC File Offset: 0x00351DEC
	public void method_0()
	{
		if (this.serializedGuid != null)
		{
			if (this.serializedGuid.Length == 16)
			{
				if (this.guid_0 == Guid.Empty)
				{
					this.guid_0 = new Guid(this.serializedGuid);
					goto IL_57;
				}
				goto IL_57;
			}
		}
		this.guid_0 = Guid.NewGuid();
		this.serializedGuid = this.guid_0.ToByteArray();
		IL_57:
		if (this.guid_0 != Guid.Empty && !GClass875.Add(this))
		{
			this.serializedGuid = null;
			this.guid_0 = Guid.Empty;
			this.method_0();
		}
	}

	// Token: 0x06003A79 RID: 14969 RVA: 0x0019E395 File Offset: 0x0019C595
	public void OnBeforeSerialize()
	{
		if (this.guid_0 != Guid.Empty)
		{
			this.serializedGuid = this.guid_0.ToByteArray();
		}
	}

	// Token: 0x06003A7A RID: 14970 RVA: 0x0019E3BA File Offset: 0x0019C5BA
	public void OnAfterDeserialize()
	{
		if (this.serializedGuid != null && this.serializedGuid.Length == 16)
		{
			this.guid_0 = new Guid(this.serializedGuid);
		}
	}

	// Token: 0x06003A7B RID: 14971 RVA: 0x0019E3E1 File Offset: 0x0019C5E1
	public void Awake()
	{
		this.method_0();
	}

	// Token: 0x06003A7C RID: 14972 RVA: 0x0019E3E9 File Offset: 0x0019C5E9
	public void OnValidate()
	{
		this.method_0();
	}

	// Token: 0x06003A7D RID: 14973 RVA: 0x0019E3F1 File Offset: 0x0019C5F1
	public Guid GetGuid()
	{
		if (this.guid_0 == Guid.Empty && this.serializedGuid != null && this.serializedGuid.Length == 16)
		{
			this.guid_0 = new Guid(this.serializedGuid);
		}
		return this.guid_0;
	}

	// Token: 0x06003A7E RID: 14974 RVA: 0x0019E430 File Offset: 0x0019C630
	public void OnDestroy()
	{
		GClass875.Remove(this.guid_0);
	}

	// Token: 0x04002ED0 RID: 11984
	private Guid guid_0 = Guid.Empty;

	// Token: 0x04002ED1 RID: 11985
	[SerializeField]
	private byte[] serializedGuid;
}
