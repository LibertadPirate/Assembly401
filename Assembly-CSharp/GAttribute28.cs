using System;

// Token: 0x02001C9F RID: 7327
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum)]
public class GAttribute28 : Attribute
{
	// Token: 0x0600DF0F RID: 57103 RVA: 0x0020BCAC File Offset: 0x00209EAC
	public GAttribute28(string extensionReadMethodName, string extensionWriteMethodName)
	{
		this.ExtensionReadMethodName = extensionReadMethodName;
		this.ExtensionWriteMethodName = extensionWriteMethodName;
	}

	// Token: 0x0400A93E RID: 43326
	public readonly string ExtensionReadMethodName;

	// Token: 0x0400A93F RID: 43327
	public readonly string ExtensionWriteMethodName;
}
